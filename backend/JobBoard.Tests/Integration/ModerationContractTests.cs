using Microsoft.AspNetCore.Hosting;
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

[CollectionDefinition("Erasure",DisableParallelization=true)]
public class ErasureCollection { }

[Collection("Erasure")]
public class ModerationContractTests
{

    private sealed class OfflineDisk : IFileStorage
    {
        public Task<string> Write(byte[] data,string ext)=>throw new IOException();
        public Task<byte[]> Read(string key)=>throw new IOException();
        public void Remove(string key)=>throw new IOException();
        public IEnumerable<string> OlderThan(DateTimeOffset threshold)=>[];
    }

    [Fact]
    public async Task ErasureSurvivesOfflineStorageAndRestart()
    {
        await using var db=await TestDatabaseGuard.OpenAsync();
        await using var host=new ApiFactory();
        using var candidate=await Account(host,"Candidate");
        using var owner=await Account(host,"Employer");
        var job=(await Jobs(db,owner,1))[0];
        var profile=await Complete(db,host,candidate,ProfilesRulesTests.Pdf());
        var entry=await Body(await Apply(candidate,job),201);
        var id=entry.GetProperty("id").GetGuid();
        var snapshot=await db.Applications.Where(a=>a.Id==id).Select(a=>a.ResumeKey).SingleAsync(CT);
        await using(var offline=host.WithWebHostBuilder(b=>b.ConfigureServices(s=>s.AddSingleton<IFileStorage>(new OfflineDisk()))))
        {
            using var scope=offline.Services.CreateScope();
            await scope.ServiceProvider.GetRequiredService<JobBoard.Api.Interfaces.IModerationService>().Erase(job.CompanyId);
        }
        Assert.True(await db.PendingFiles.AnyAsync(x=>x.StorageKey==snapshot && x.Attempts>0,CT));
        await Body(await candidate.GetAsync("/api/v1/applications/"+id+"/resume",CT),404);
        await using var restarted=host.WithWebHostBuilder(_=>{});
        await Cleanup.Retry(restarted.Services,true);
        Assert.False(await db.PendingFiles.AnyAsync(x=>x.StorageKey==snapshot,CT));
        Assert.Equal(profile.ResumeKey,Assert.Single(host.Storage.GetFiles()).Name);
    }
    const string Users="/api/v1/admin/users";
    const string Postings="/api/v1/admin/jobs";
    internal static async Task<HttpClient> Admin(ApiFactory host)
    {
        using var scope=host.Services.CreateScope();
        var manager=scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>();
        var email=Guid.NewGuid()+"@example.invalid";
        var password=Guid.NewGuid()+"Aa1!";
        var user=new ApplicationUser{UserName=email,Email=email};
        Assert.True((await manager.CreateAsync(user,password)).Succeeded);
        Assert.True((await manager.AddToRoleAsync(user,"Administrator")).Succeeded);
        var client=host.Client();
        var result=await Body(await client.PostAsJsonAsync("/api/v1/auth/login",new {email,password},CT));
        client.DefaultRequestHeaders.Authorization=new("Bearer",result.GetProperty("accessToken").GetString());
        return client;
    }

    [Fact]
    public async Task RevocationAndRemovalTenTrials()
    {
        await using var db=await TestDatabaseGuard.OpenAsync();
        await using var host=new ApiFactory();
        using var owner=await Account(host,"Employer");
        using var admin=await Admin(host);
        using var candidate=await Account(host,"Candidate");
        await Complete(db,host,candidate,ProfilesRulesTests.Pdf());
        var jobs=await Jobs(db,owner,10);
        await Body(await owner.GetAsync(Users,CT),403);
        await Body(await candidate.GetAsync(Postings,CT),403);
        await Body(await admin.DeleteAsync(Users+"/"+await Id(admin),CT),403);
        await Body(await admin.GetAsync(Users+"?page=0",CT),400);
        await Body(await admin.PostAsJsonAsync(Users+"/"+await Id(owner)+"/suspend",new {role="Administrator"},CT),400);
        var first=(await Body(await admin.GetAsync(Users,CT))).GetProperty("items")[0];
        Assert.Equal(["email","id","role","state"],first.EnumerateObject().Select(x=>x.Name).Order().ToArray());
        Assert.NotEmpty((await Body(await admin.GetAsync(Postings,CT))).GetProperty("items").EnumerateArray());
        foreach(var job in jobs)
        {
            using var target=await Account(host,"Candidate");
            var url=Users+"/"+await Id(target);
            (await admin.PostAsync(url+"/suspend",null,CT)).EnsureSuccessStatusCode();
            await Body(await target.GetAsync(Mine,CT),401);
            (await admin.PostAsync(url+"/reinstate",null,CT)).EnsureSuccessStatusCode();
            await Body(await target.GetAsync(Mine,CT),401);
            (await admin.DeleteAsync(Postings+"/"+job.Id,CT)).EnsureSuccessStatusCode();
            await Body(await Apply(candidate,job),409);
        }
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public async Task FrozenHistoryAndErasure(bool eraseOwner)
    {
        await using var db=await TestDatabaseGuard.OpenAsync();
        await using var host=new ApiFactory();
        using var owner=await Account(host,"Employer");
        using var candidate=await Account(host,"Candidate");
        using var admin=await Admin(host);
        var jobs=await Jobs(db,owner,6);
        var profile=await Complete(db,host,candidate,ProfilesRulesTests.Pdf());
        var ids=new List<Guid>();
        foreach(var job in jobs.Take(5))
            ids.Add((await Body(await Apply(candidate,job),201)).GetProperty("id").GetGuid());
        var statuses=new[]{"Pending","Shortlisted","Hired","Rejected","Withdrawn"};
        foreach(var app in await db.Applications.Where(x=>ids.Contains(x.Id)).ToListAsync(CT))
            app.Status=statuses[ids.IndexOf(app.Id)];
        await db.SaveChangesAsync(CT);
        var url=Users+"/"+jobs[0].CompanyId;
        (await admin.PostAsync(url+"/suspend",null,CT)).EnsureSuccessStatusCode();
        await Body(await admin.PostAsync(url+"/suspend",null,CT),409);
        await Body(await Withdraw(candidate,ids[0]),409);
        await Body(await Apply(candidate,jobs[5]),409);
        await Body(await owner.GetAsync("/api/v1/auth/me",CT),401);
        Assert.All((await Body(await candidate.GetAsync(Mine,CT))).GetProperty("items").EnumerateArray(),
            x=>Assert.True(x.GetProperty("readOnly").GetBoolean()));
        jobs[5].DeadlineDate=new DateOnly(2001,1,1);
        await db.SaveChangesAsync(CT);
        (await admin.PostAsync(url+"/reinstate",null,CT)).EnsureSuccessStatusCode();
        await Body(await candidate.GetAsync("/api/v1/jobs/"+jobs[5].Id,CT),404);
        (await Withdraw(candidate,ids[0])).EnsureSuccessStatusCode();
        (await admin.DeleteAsync(Postings+"/"+jobs[1].Id,CT)).EnsureSuccessStatusCode();
        (await admin.DeleteAsync(eraseOwner?url:Users+"/"+profile.UserId,CT)).EnsureSuccessStatusCode();
        db.ChangeTracker.Clear();
        Assert.All(await db.Applications.Where(x=>ids.Contains(x.Id)).ToArrayAsync(CT),x=>{
            Assert.Null(x.ResumeKey); Assert.Null(x.CoverLetter); Assert.NotNull(x.HistoryRef);
        });
        if(eraseOwner)
        {
            Assert.Equal(profile.ResumeKey,(await db.Candidates.FindAsync([profile.UserId],CT))!.ResumeKey);
            Assert.Null((await db.Jobs.FindAsync([jobs[0].Id],CT))!.CategoryId);
            var rows=(await Body(await candidate.GetAsync(Mine,CT))).GetProperty("items");
            Assert.Equal(5,rows.GetArrayLength());
            Assert.All(rows.EnumerateArray(),x=>Assert.Equal(["applicationDate","historyRef","status"],
                x.EnumerateObject().Select(p=>p.Name).Order().ToArray()));
            await Body(await candidate.GetAsync("/api/v1/applications/"+ids[0]+"/resume",CT),404);
        }
        else await Body(await candidate.GetAsync(Mine,CT),401);
    }
}
