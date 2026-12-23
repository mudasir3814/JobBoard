using JobBoard.Api.Data;
using JobBoard.Api.Services;
using JobBoard.Api.DTOs;
using JobBoard.Api.Entities;
using JobBoard.Api.FileStorage;
using JobBoard.Tests.Fixtures;
using JobBoard.Tests.Unit;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using System.Net.Http.Json;
using System.Text.Json;
using static JobBoard.Tests.Integration.ProfilesContractTests;

namespace JobBoard.Tests.Integration;

public class ApplicationsContractTests
{
    internal const string Mine="/api/v1/candidate/applications";
    internal static CancellationToken CT => TestContext.Current.CancellationToken;
    internal static async Task<Guid> Id(HttpClient client) =>
        (await client.GetFromJsonAsync<Account>("/api/v1/auth/me",CT))!.Id;
    internal static async Task<JsonElement> Body(HttpResponseMessage response,int status=200)
    {
        Assert.Equal(status,(int)response.StatusCode);
        return await response.Content.ReadFromJsonAsync<JsonElement>(CT);
    }

    internal static async Task<Job[]> Jobs(JobBoardContext db,HttpClient owner,int count)
    {
        await CategorySeed.Initialize(db);
        var category=await db.Categories.Select(x=>x.Id).FirstAsync(CT);
        var employer=await Id(owner);
        db.Companies.Add(new(){UserId=employer,Name="Studio",Location="City",Description="Synthetic"});
        var jobs=Enumerable.Range(1,count).Select(i=>new Job {
            CompanyId=employer,Title="Designer "+i,Location="City",CategoryId=category,JobType="remote",
            RequiredSkills=["Design"],Description="Test",MinSalary=0,MaxSalary=1,
            DeadlineDate=DateOnly.FromDateTime(DateTime.UtcNow.AddDays(10)),PostedAt=DateTimeOffset.UtcNow
        }).ToArray();
        db.Jobs.AddRange(jobs);
        await db.SaveChangesAsync(CT);
        return jobs;
    }

    internal static async Task<CandidateProfile> Complete(JobBoardContext db,ApiFactory host,HttpClient client,byte[] pdf)
    {
        var person=await db.Candidates.FindAsync([await Id(client)],CT);
        person!.FullName="Demo Graduate";
        person.Headline="Designer";
        person.Skills=["Design"];
        person.ResumeKey=await host.Services.GetRequiredService<IFileStorage>().Write(pdf,".pdf");
        await db.SaveChangesAsync(CT);
        return person;
    }

    internal static async Task<HttpResponseMessage> Apply(HttpClient client,Job job,byte[]? pdf=null,string letter="My letter")
    {
        using var form=new MultipartFormDataContent();
        form.Add(new StringContent(letter),"coverLetter");
        if(pdf!=null)
        {
            var part=new ByteArrayContent(pdf);
            part.Headers.ContentType=new("application/pdf");
            form.Add(part,"resume","alternate.pdf");
        }
        return await client.PostAsync($"/api/v1/jobs/{job.Id}/applications",form,CT);
    }

    internal static Task<HttpResponseMessage> Withdraw(HttpClient client,Guid id,int? version=1)
    {
        var request=new HttpRequestMessage(HttpMethod.Post,$"{Mine}/{id}/withdraw");
        if(version.HasValue) request.Headers.IfMatch.ParseAdd($"\"{version}\"");
        return client.SendAsync(request,CT);
    }

    private sealed class DeadlineClock : TimeProvider
    {
        private int calls;
        public override DateTimeOffset GetUtcNow() => DateTimeOffset.UtcNow.AddDays(calls++==0?0:15);
    }

    [Fact]
    public async Task ExpiryAfterStagingRollsBackAndDiscardsSnapshot()
    {
        await using var db=await TestDatabaseGuard.OpenAsync();
        await using var host=new ApiFactory();
        using var owner=await Account(host,"Employer");
        using var candidate=await Account(host,"Candidate");
        var job=(await Jobs(db,owner,1))[0];
        var profile=await Complete(db,host,candidate,ProfilesRulesTests.Pdf());
        var service=new Applications(db,new DeadlineClock(),new ResumeSnapshot(host.Services.GetRequiredService<IFileStorage>()));
        var error=await Assert.ThrowsAsync<BoardError>(()=>service.Submit(profile.UserId,0,job.Id,new Submission {CoverLetter="Example"}));
        Assert.Equal("unavailable",error.Code);
        Assert.Single(host.Storage.GetFiles());
        Assert.False(await db.Applications.AnyAsync(a=>a.JobId==job.Id,CT));
    }

    [Fact]
    public async Task FiftyPairedSubmissions()
    {
        await using var db=await TestDatabaseGuard.OpenAsync();
        await using var host=new ApiFactory();
        using var owner=await Account(host,"Employer");
        using var candidate=await Account(host,"Candidate");
        var jobs=await Jobs(db,owner,50);
        var person=await Complete(db,host,candidate,ProfilesRulesTests.Pdf());
        foreach(var job in jobs)
        {
            var responses=await Task.WhenAll(Apply(candidate,job),Apply(candidate,job));
            Assert.Equal(new[]{201,409},responses.Select(x=>(int)x.StatusCode).Order());
        }
        Assert.Equal(50,await db.Applications.CountAsync(x=>x.CandidateId==person.UserId,CT));
        Assert.Equal(51,host.Storage.GetFiles().Length);
    }

    [Fact]
    public async Task SelectionHistoryAndWithdrawal()
    {
        await using var db=await TestDatabaseGuard.OpenAsync();
        await using var host=new ApiFactory();
        using var owner=await Account(host,"Employer");
        using var candidate=await Account(host,"Candidate");
        using var other=await Account(host,"Candidate");
        var jobs=await Jobs(db,owner,8);
        var pdf=ProfilesRulesTests.Pdf();
        var alternate=pdf.Concat(new byte[]{10}).ToArray();
        await Body(await Apply(candidate,jobs[0],alternate),409);
        var person=await Complete(db,host,candidate,pdf);
        await Body(await Apply(candidate,jobs[0],null," "),400);
        await Body(await Apply(candidate,jobs[0],[1,2]),400);
        await Body(await Apply(candidate,jobs[0],new byte[5000001]),413);
        Assert.Single(host.Storage.GetFiles());
        var first=await Body(await Apply(candidate,jobs[0]),201);
        var second=await Body(await Apply(candidate,jobs[1],alternate),201);
        Assert.Equal("Pending",first.GetProperty("status").GetString());
        var id=first.GetProperty("id").GetGuid();
        var id2=second.GetProperty("id").GetGuid();
        var storage=host.Services.GetRequiredService<IFileStorage>();
        var key=person.ResumeKey!;
        person.ResumeKey=await storage.Write(alternate,".pdf");
        await db.SaveChangesAsync(CT);
        storage.Remove(key);
        Assert.Equal(pdf,await storage.Read((await db.Applications.FindAsync([id],CT))!.ResumeKey!));
        Assert.Equal(alternate,await storage.Read((await db.Applications.FindAsync([id2],CT))!.ResumeKey!));
        Assert.Equal(2,(await Body(await candidate.GetAsync(Mine,CT))).GetProperty("total").GetInt32());
        Assert.Equal(0,(await Body(await other.GetAsync(Mine,CT))).GetProperty("total").GetInt32());
        await Body(await owner.GetAsync(Mine,CT),403);
        await Body(await Withdraw(other,id),404);
        await Body(await Withdraw(candidate,id,null),428);
        await Body(await Withdraw(candidate,id,2),409);
        Assert.Equal("Withdrawn",(await Body(await Withdraw(candidate,id))).GetProperty("status").GetString());
        await Body(await Withdraw(candidate,id,2),409);
        await Body(await Apply(candidate,jobs[0]),409);
        jobs[1].State="Deleted";
        jobs[2].State="Closed";
        jobs[3].State="Removed";
        jobs[4].State="Deleted";
        jobs[5].DeadlineDate=DateOnly.FromDateTime(DateTime.UtcNow.AddDays(-2));
        await db.SaveChangesAsync(CT);
        foreach(var job in jobs[2..6]) await Body(await Apply(candidate,job),409);
        await Body(await Withdraw(candidate,id2),409);
        var active=await Body(await Apply(candidate,jobs[6]),201);
        var employer=await db.Users.FindAsync([jobs[0].CompanyId],CT);
        employer!.State="Suspended";
        await db.SaveChangesAsync(CT);
        await Body(await Apply(candidate,jobs[7]),409);
        await Body(await Withdraw(candidate,active.GetProperty("id").GetGuid()),409);
        Assert.Equal(4,host.Storage.GetFiles().Length);
    }
}
