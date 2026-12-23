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

public class ApplicantReviewContractTests
{
    const string Reviews="/api/v1/employer/applications";
    static string FilePath(Guid id)=>$"/api/v1/applications/{id}/resume";
    internal static Task<HttpResponseMessage> Decide(HttpClient client,Guid id,string status,int? version=1)
    {
        var request=new HttpRequestMessage(HttpMethod.Patch,Reviews+"/"+id){ Content=JsonContent.Create(new {status}) };
        if(version.HasValue) request.Headers.IfMatch.ParseAdd($"\"{version}\"");
        return client.SendAsync(request,CT);
    }

    [Fact]
    public async Task OwnerReviewDecisionsAndPrivacy()
    {
        await using var db=await TestDatabaseGuard.OpenAsync();
        await using var host=new ApiFactory();
        using var employer=await Account(host,"Employer");
        using var foreign=await Account(host,"Employer");
        using var candidate=await Account(host,"Candidate");
        using var second=await Account(host,"Candidate");
        using var guest=host.Client();
        var jobs=await Jobs(db,employer,8);
        var pdf=ProfilesRulesTests.Pdf();
        var alt=pdf.Concat(new byte[]{10}).ToArray();
        var person=await Complete(db,host,candidate,pdf);
        await Complete(db,host,second,pdf);
        var ids=new List<Guid>();
        foreach(var job in jobs)
            ids.Add((await Body(await Apply(candidate,job,ids.Count==1?alt:null),201)).GetProperty("id").GetGuid());
        await Body(await Apply(second,jobs[0]),201);
        var store=host.Services.GetRequiredService<IFileStorage>();
        var old=person.ResumeKey!;
        person.ResumeKey=await store.Write(pdf.Concat(new byte[]{10,10}).ToArray(),".pdf");
        await db.SaveChangesAsync(CT);
        store.Remove(old);
        var id=ids[0];
        var jobPath=$"/api/v1/employer/jobs/{jobs[0].Id}/applications";
        var list=await Body(await employer.GetAsync(jobPath,CT));
        Assert.Equal(2,list.GetProperty("total").GetInt32());
        Assert.Equal("fullName id jobId readOnly status submittedAt title version".Split(' '),
            list.GetProperty("items")[0].EnumerateObject().Select(x=>x.Name).Order());
        Assert.Equal(9,(await Body(await employer.GetAsync(Reviews,CT))).GetProperty("total").GetInt32());
        Assert.Equal(0,(await Body(await foreign.GetAsync(Reviews,CT))).GetProperty("total").GetInt32());
        await Body(await foreign.GetAsync(jobPath,CT),404);
        await Body(await foreign.GetAsync(Reviews+"/"+id,CT),404);
        await Body(await Decide(foreign,id,"Hired"),404);
        await Body(await Decide(candidate,id,"Hired"),403);
        await Body(await candidate.GetAsync(Reviews,CT),403);
        await Body(await guest.GetAsync(FilePath(id),CT),401);
        await Body(await foreign.GetAsync(FilePath(id),CT),404);
        await Body(await second.GetAsync(FilePath(id),CT),404);
        var detail=await Body(await employer.GetAsync(Reviews+"/"+id,CT));
        Assert.Equal("My letter",detail.GetProperty("coverLetter").GetString());
        Assert.Equal("Demo Graduate",detail.GetProperty("candidate").GetProperty("fullName").GetString());
        Assert.DoesNotContain("email",detail.GetRawText(),StringComparison.OrdinalIgnoreCase);
        Assert.DoesNotContain("resumeKey",detail.GetRawText(),StringComparison.OrdinalIgnoreCase);
        foreach(var client in new[]{candidate,employer})
        {
            var file=await client.GetAsync(FilePath(id),CT);
            Assert.Equal(pdf,await file.Content.ReadAsByteArrayAsync(CT));
            Assert.Equal(alt,await client.GetByteArrayAsync(FilePath(ids[1]),CT));
            Assert.True(file.Headers.CacheControl!.NoStore);
            Assert.Equal("attachment",file.Content.Headers.ContentDisposition!.DispositionType);
            Assert.Equal("nosniff",file.Headers.GetValues("X-Content-Type-Options").Single());
        }

        await Body(await Decide(employer,id,"Hired",null),428);
        await Body(await Decide(employer,id,"Withdrawn"),409);
        await Body(await Decide(employer,id,"Shortlisted"));
        await Body(await Withdraw(candidate,id,2),409);
        await Body(await Decide(employer,id,"Rejected"),409);
        await Body(await Decide(employer,id,"Pending",2));
        jobs[0].State="Closed";
        jobs[1].DeadlineDate=DateOnly.FromDateTime(DateTime.UtcNow.AddDays(-3));
        jobs[2].State="Deleted";
        jobs[3].State="Removed";
        await db.SaveChangesAsync(CT);
        await Body(await Decide(employer,id,"Hired",3));
        await Body(await Decide(employer,ids[1],"Rejected"));
        await Body(await Decide(employer,id,"Pending",4),409);
        foreach(var frozen in ids.Skip(2).Take(2))
        {
            Assert.True((await Body(await employer.GetAsync(Reviews+"/"+frozen,CT))).GetProperty("readOnly").GetBoolean());
            await Body(await Decide(employer,frozen,"Hired"),409);
            await Body(await Withdraw(candidate,frozen),409);
        }
        var race=await Task.WhenAll(Withdraw(candidate,ids[4]),Decide(employer,ids[4],"Shortlisted"));
        Assert.Equal(new[]{200,409},race.Select(x=>(int)x.StatusCode).Order());
        var history=(await Body(await candidate.GetAsync(Mine,CT))).GetProperty("items").EnumerateArray().ToArray();
        Assert.Equal("Hired",history.Single(x=>x.GetProperty("id").GetGuid()==id).GetProperty("status").GetString());
        var erased=await db.Applications.FindAsync([ids[5]],CT);
        erased!.AnonymizedAt=DateTimeOffset.UtcNow;
        erased.CoverLetter=erased.ResumeKey=null;
        erased.HistoryRef=Guid.NewGuid();
        await db.SaveChangesAsync(CT);
        foreach(var response in new[]{await employer.GetAsync(Reviews,CT),await candidate.GetAsync(Mine,CT)})
        {
            var anonymous=(await Body(response)).GetProperty("items").EnumerateArray().Single(x=>x.TryGetProperty("historyRef",out _));
            Assert.Equal(new[]{"applicationDate","historyRef","status"},anonymous.EnumerateObject().Select(x=>x.Name).Order());
        }
        await Body(await employer.GetAsync(Reviews+"/"+ids[5],CT),404);
        await Body(await employer.GetAsync(FilePath(ids[5]),CT),404);
        await Body(await Decide(employer,ids[5],"Hired"),404);
        await Body(await Withdraw(candidate,ids[5]),404);
    }
}
