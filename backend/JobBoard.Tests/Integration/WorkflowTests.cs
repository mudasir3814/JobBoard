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


public class WorkflowTests
{
    [Fact]
    public async Task FiftyCompetingDecisionsPersistOneOutcome()
    {
        await using var db=await TestDatabaseGuard.OpenAsync();
        await using var host=new ApiFactory();
        using var candidate=await Account(host,"Candidate");
        using var owner=await Account(host,"Employer");
        var jobs=await Jobs(db,owner,50);
        await Complete(db,host,candidate,ProfilesRulesTests.Pdf());
        var profile=await Id(candidate);
        var entries=jobs.Select(j=>new JobApplication{JobId=j.Id,CandidateId=profile,
            CoverLetter="Synthetic",ResumeKey=Guid.NewGuid().ToString("N")+".pdf"}).ToArray();
        db.Applications.AddRange(entries);
        await db.SaveChangesAsync(CT);
        foreach(var row in entries){
            var pair=await Task.WhenAll(ApplicantReviewContractTests.Decide(owner,row.Id,"Hired"),
                ApplicantReviewContractTests.Decide(owner,row.Id,"Rejected"));
            Assert.Equal([200,409],pair.Select(r=>(int)r.StatusCode).Order().ToArray());
            var accepted=await Body(pair.Single(r=>r.IsSuccessStatusCode));
            Assert.Equal(accepted.GetProperty("status").GetString(),
                await db.Applications.AsNoTracking().Where(x=>x.Id==row.Id).Select(x=>x.Status).SingleAsync(CT));
        }
    }

    [Fact]
    public async Task FiveIndependentOutcomesAgreeAfterReinstatement()
    {
        await using var db=await TestDatabaseGuard.OpenAsync();
        await using var host=new ApiFactory();
        using var candidate=await Account(host,"Candidate");
        using var owner=host.Client();
        var credentials=new {email=Guid.NewGuid()+"@example.invalid",password=Guid.NewGuid()+"Aa1!"};
        await Body(await owner.PostAsJsonAsync("/api/v1/auth/register",new {credentials.email,credentials.password,role="Employer"},CT),201);
        async Task Login(){
            var token=await Body(await owner.PostAsJsonAsync("/api/v1/auth/login",credentials,CT));
            owner.DefaultRequestHeaders.Authorization=new("Bearer",token.GetProperty("accessToken").GetString());
        }
        await Login();
        using var admin=await ModerationContractTests.Admin(host);
        var jobs=await Jobs(db,owner,5);
        await Complete(db,host,candidate,ProfilesRulesTests.Pdf());
        var ids=new List<Guid>();
        foreach(var job in jobs)
            ids.Add((await Body(await Apply(candidate,job),201)).GetProperty("id").GetGuid());
        const string reviews="/api/v1/employer/applications";
        Task<HttpResponseMessage> Decide(int i,string status,int version=1) =>
            ApplicantReviewContractTests.Decide(owner,ids[i],status,version);
        await Body(await Decide(1,"Shortlisted"));
        await Body(await Decide(2,"Hired"));
        await Body(await Decide(3,"Rejected"));
        await Body(await Withdraw(candidate,ids[4]));
        var path="/api/v1/admin/users/"+jobs[0].CompanyId;
        (await admin.PostAsync(path+"/suspend",null,CT)).EnsureSuccessStatusCode();
        await Body(await Withdraw(candidate,ids[0]),409);
        await Body(await owner.GetAsync(reviews,CT),401);
        (await admin.PostAsync(path+"/reinstate",null,CT)).EnsureSuccessStatusCode();
        await Login();
        await Body(await Withdraw(candidate,ids[0]));
        await Body(await Decide(1,"Pending",2));
        for(int i=2;i<5;i++) await Body(await Decide(i,"Pending",2),409);
        var expected=new[]{"Withdrawn","Pending","Hired","Rejected","Withdrawn"};
        foreach(var response in new[]{await candidate.GetAsync(Mine,CT),await owner.GetAsync(reviews,CT)})
        {
            var page=await Body(response);
            Assert.Equal(5,page.GetProperty("total").GetInt32());
            foreach(var row in page.GetProperty("items").EnumerateArray())
                Assert.Equal(expected[ids.IndexOf(row.GetProperty("id").GetGuid())],row.GetProperty("status").GetString());
        }
        var managed=await Body(await owner.GetAsync("/api/v1/employer/jobs",CT));
        Assert.All(managed.GetProperty("items").EnumerateArray(),j=>Assert.Equal(1,j.GetProperty("applicantCount").GetInt32()));
    }
}
