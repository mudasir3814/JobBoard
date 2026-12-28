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

public class SavedJobsContractTests
{
    [Theory]
    [InlineData("",true)]
    [InlineData("{}",false)]
    public async Task UnknownLengthSaveAcceptsOnlyEmptyContent(string body,bool empty)
    {
        var http=new Microsoft.AspNetCore.Http.DefaultHttpContext();
        http.Features.Set<Microsoft.AspNetCore.Http.Features.IHttpRequestBodyDetectionFeature>(new PossibleBody());
        http.Request.Body=new MemoryStream(System.Text.Encoding.UTF8.GetBytes(body));
        var id=Guid.NewGuid();
        if(empty) Assert.Equal(id,await JobBoard.Api.DTOs.PageRequest.Target(http.Request,id));
        else await Assert.ThrowsAsync<JobBoard.Api.Services.BoardError>(async ()=>{
            await JobBoard.Api.DTOs.PageRequest.Target(http.Request,id);
        });
    }

    private sealed class PossibleBody : Microsoft.AspNetCore.Http.Features.IHttpRequestBodyDetectionFeature
    {
        public bool CanHaveBody=>true;
    }

    const string Saved="/api/v1/candidate/saved";

    [Fact]
    public async Task FiftyConcurrentPairs()
    {
        await using var db=await TestDatabaseGuard.OpenAsync();
        await using var host=new ApiFactory();
        using var candidate=await Account(host,"Candidate");
        using var owner=await Account(host,"Employer");
        var jobs=await Jobs(db,owner,50);
        var results=await Task.WhenAll(jobs.Select(async job=>{
            var url=Saved+"/"+job.Id;
            var pair=await Task.WhenAll(candidate.PutAsync(url,null,CT),candidate.PutAsync(url,null,CT));
            Assert.Equal([200,201],pair.Select(r=>(int)r.StatusCode).Order().ToArray());
            return job.Id;
        }));
        Assert.Equal(50,await db.SavedJobs.CountAsync(s=>results.Contains(s.JobId),CT));
    }

    [Fact]
    public async Task PrivateListErasedJobAndRemoval()
    {
        await using var db=await TestDatabaseGuard.OpenAsync();
        await using var host=new ApiFactory();
        using var candidate=await Account(host,"Candidate");
        using var other=await Account(host,"Candidate");
        using var owner=await Account(host,"Employer");
        var jobs=await Jobs(db,owner,2);
        var url=Saved+"/"+jobs[0].Id;
        await Body(await owner.PutAsync(url,null,CT),403);
        await Body(await candidate.PutAsJsonAsync(url,new {candidateId=await Id(other)},CT),400);
        await Body(await candidate.GetAsync(Saved+"?pageSize=101",CT),400);
        var item=await Body(await candidate.PutAsync(url,null,CT),201);
        Assert.Equal(jobs[0].Id,item.GetProperty("job").GetProperty("id").GetGuid());
        Assert.Equal(0,(await Body(await other.GetAsync(Saved,CT))).GetProperty("total").GetInt32());
        await Body(await other.DeleteAsync(url,CT),404);
        await Body(await candidate.PutAsync(Saved+"/"+jobs[1].Id,null,CT),201);
        Assert.Equal(2,(await Body(await candidate.GetAsync(Saved+"?pageSize=1&page=9",CT))).GetProperty("page").GetInt32());
        using var scope=host.Services.CreateScope();
        await scope.ServiceProvider.GetRequiredService<JobBoard.Api.Interfaces.IModerationService>().Erase(jobs[0].CompanyId);
        await Body(await candidate.PutAsync(url,null,CT),404);
        var list=(await Body(await candidate.GetAsync(Saved,CT))).GetProperty("items");
        Assert.All(list.EnumerateArray(),x=>{
            Assert.Equal("Unavailable",x.GetProperty("availability").GetString());
            Assert.False(x.TryGetProperty("job",out var value) && value.ValueKind!=JsonValueKind.Null);
        });
        Assert.Equal(204,(int)(await candidate.DeleteAsync(url,CT)).StatusCode);
        Assert.False(await db.Jobs.AnyAsync(x=>x.Id==jobs[0].Id,CT));
        Assert.Single((await Body(await candidate.GetAsync(Saved,CT))).GetProperty("items").EnumerateArray());
    }
}
