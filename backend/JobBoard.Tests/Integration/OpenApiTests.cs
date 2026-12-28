using JobBoard.Api.Data;
using Swashbuckle.AspNetCore.Swagger;
using Microsoft.OpenApi;
using JobBoard.Api.Entities;
using Microsoft.AspNetCore.Identity;
using JobBoard.Api.FileStorage;
using JobBoard.Tests.Fixtures;
using JobBoard.Tests.Unit;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using System.Net.Http.Json;
using System.Text.Json;
using static JobBoard.Tests.Integration.ApplicationsContractTests;
using static JobBoard.Tests.Integration.ProfilesContractTests;

namespace JobBoard.Tests.Integration;


public class OpenApiTests
{
    [Fact]
    public async Task BusinessOperationsMatchLiveResponses()
    {
        await using var db=await TestDatabaseGuard.OpenAsync();
        await using var host=new ApiFactory();
        using var guest=host.Client();
        var doc=host.Services.GetRequiredService<ISwaggerProvider>().GetSwagger("v1");
        var operations=doc.Paths!.Where(x=>x.Key.StartsWith("/api/v1/"))
            .SelectMany(x=>x.Value.Operations!.Select(y=>(Name:y.Key.Method+" "+x.Key[7..],Operation:y.Value)))
            .ToDictionary(x=>x.Name,x=>x.Operation);
        Assert.Equal(38,operations.Count);
        var seen=new HashSet<string>();
        async Task<JsonElement> Send(HttpClient client,string key,int status=200,Guid? id=null,
            object? data=null,int? version=null)
        {
            var op=operations[key];
            var parts=key.Split(' ');
            var path=parts[1].Replace("{id}",id.ToString()).Replace("{jobId}",id.ToString());
            using var req=new HttpRequestMessage(new HttpMethod(parts[0]),"/api/v1"+path);
            if(version!=null) req.Headers.IfMatch.ParseAdd($"\"{version}\"");
            if(data!=null) req.Content=data as HttpContent ?? JsonContent.Create(data);
            using var res=await client.SendAsync(req,CT);
            Assert.True((int)res.StatusCode==status,$"{key} expected {status}, received {(int)res.StatusCode}");
            Assert.True(op.Responses!.ContainsKey(status.ToString()),key+" undocumented status "+status);
            var schema=op.Responses[status.ToString()];
            if(status>=400){
                var problem=await Body(res,status);
                Assert.Equal(status,problem.GetProperty("status").GetInt32());
                Assert.True(problem.TryGetProperty("code",out _));
                Assert.Equal("application/problem+json",res.Content.Headers.ContentType!.MediaType);
                return default;
            }
            seen.Add(key);
            if(status==204){ Assert.Empty(await res.Content.ReadAsByteArrayAsync(CT)); return default; }
            var type=res.Content.Headers.ContentType!.MediaType!;
            Assert.True(schema.Content!.ContainsKey(type),key+" missing "+type);
            if(type!="application/json"){ Assert.NotEmpty(await res.Content.ReadAsByteArrayAsync(CT)); return default; }
            var json=await Body(res,status);
            Check(json,schema.Content[type].Schema!,doc);
            return json;
        }
        async Task<HttpClient> Register(string role)
        {
            var email=Guid.NewGuid()+"@example.invalid";
            var password=Guid.NewGuid()+"Aa1!";
            await Send(guest,"POST /auth/register",201,data:new {role,email,password});
            var token=await Send(guest,"POST /auth/login",data:new {email,password});
            var client=host.Client();
            client.DefaultRequestHeaders.Authorization=new("Bearer",token.GetProperty("accessToken").GetString());
            return client;
        }
        using var c=await Register("Candidate");
        using var e=await Register("Employer");
        using var a=await ModerationContractTests.Admin(host);
        var user=(await Send(c,"GET /auth/me")).GetProperty("id").GetGuid();
        var owner=await Id(e);
        await Send(c,"GET /candidate/profile");
        await Send(c,"PUT /candidate/profile",data:new {fullName="Sample",headline="Designer",skills=new[]{"Design"}},version:1);
        static MultipartFormDataContent FilePart(byte[] bytes,string mime,string name)
        {
            var form=new MultipartFormDataContent();
            var part=new ByteArrayContent(bytes);
            part.Headers.ContentType=new(mime);
            form.Add(part,"file",name);
            return form;
        }
        await Send(c,"PUT /candidate/profile/resume",data:FilePart(ProfilesRulesTests.Pdf(),"application/pdf","cv.pdf"),version:2);
        await Send(c,"GET /candidate/profile/resume");
        await Send(e,"PUT /employer/company",201,data:new {name="Studio",location="Lahore",description="Sample"});
        await Send(e,"GET /employer/company");
        await Send(e,"PUT /employer/company/logo",data:FilePart(ProfilesRulesTests.ImageBytes("png"),"image/png","logo.png"),version:1);
        await Send(guest,"GET /companies/{id}/logo",id:owner);
        await CategorySeed.Initialize(db);
        var categoryId=(await Send(guest,"GET /categories"))[0].GetProperty("id").GetGuid();
        var terms=new {categoryId,title="Designer",description="Design work",location="Lahore",jobType="remote",
            requiredSkills=new[]{"Design"},minSalary=1,maxSalary=2,deadlineDate=DateOnly.FromDateTime(DateTime.UtcNow.AddDays(7))};
        async Task<Guid> Publish()=>(await Send(e,"POST /employer/jobs",201,data:terms)).GetProperty("id").GetGuid();
        var job=await Publish();
        var other=await Publish();
        await Send(e,"GET /employer/jobs");
        await Send(e,"GET /employer/jobs/{id}",id:job);
        var updated=await Send(e,"PUT /employer/jobs/{id}",200,job,terms with {title="Designer II"},1);
        await Send(guest,"GET /jobs");
        await Send(guest,"GET /jobs/{id}",id:job);
        await Send(c,"PUT /candidate/saved/{jobId}",201,job);
        await Send(c,"GET /candidate/saved");
        await Send(c,"DELETE /candidate/saved/{jobId}",204,job);
        async Task<Guid> ApplyTo(Guid key)
        {
            var form=new MultipartFormDataContent();
            form.Add(new StringContent("Synthetic letter"),"coverLetter");
            return (await Send(c,"POST /jobs/{id}/applications",201,key,form)).GetProperty("id").GetGuid();
        }
        var app=await ApplyTo(job);
        var second=await ApplyTo(other);
        await Send(c,"GET /candidate/applications");
        await Send(c,"POST /candidate/applications/{id}/withdraw",200,second,version:1);
        await Send(e,"GET /employer/jobs/{id}/applications",id:job);
        await Send(e,"GET /employer/applications");
        await Send(e,"GET /employer/applications/{id}",id:app);
        await Send(e,"GET /applications/{id}/resume",id:app);
        await Send(e,"PATCH /employer/applications/{id}",200,app,new {status="Hired"},1);
        var closed=await Send(e,"POST /employer/jobs/{id}/close",200,job,version:int.Parse(updated.GetProperty("version").GetString()!));
        await Send(e,"DELETE /employer/jobs/{id}",204,job,version:int.Parse(closed.GetProperty("version").GetString()!));
        await Send(a,"GET /admin/jobs");
        await Send(a,"DELETE /admin/jobs/{id}",204,other);
        await Send(a,"GET /admin/users");
        await Send(a,"POST /admin/users/{id}/suspend",204,user);
        await Send(a,"POST /admin/users/{id}/reinstate",204,user);
        await Send(a,"DELETE /admin/users/{id}",204,user);
        await Send(e,"POST /auth/logout",204);
        await Send(guest,"GET /auth/me",401);
        await Send(guest,"GET /jobs/{id}",404,job);
        Assert.Equal(operations.Count,seen.Count);
    }

    private static void Check(JsonElement value,IOpenApiSchema schema,OpenApiDocument doc)
    {
        IOpenApiSchema Resolve(IOpenApiSchema s)=>s is OpenApiSchemaReference r ? doc.Components!.Schemas![r.Reference.Id!] : s;
        schema=Resolve(schema);
        if(value.ValueKind==JsonValueKind.Null) return;
        if(schema.OneOf?.Count>0)
            schema=schema.OneOf.Select(Resolve).Single(s=>s.Properties!.ContainsKey(value.TryGetProperty("historyRef",out _)?"historyRef":"id"));
        if(value.ValueKind==JsonValueKind.Array)
            foreach(var item in value.EnumerateArray()) Check(item,schema.Items!,doc);
        if(value.ValueKind!=JsonValueKind.Object)return;
        foreach(var field in value.EnumerateObject()){
            Assert.True(schema.Properties!.ContainsKey(field.Name),"Unexpected field "+field.Name);
            Check(field.Value,schema.Properties[field.Name],doc);
        }
        foreach(var field in schema.Required??new HashSet<string>()) Assert.True(value.TryGetProperty(field,out _),field);
    }
}
