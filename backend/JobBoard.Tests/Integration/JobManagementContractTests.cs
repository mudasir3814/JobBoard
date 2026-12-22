using JobBoard.Api.Data;
using JobBoard.Api.DTOs;
using JobBoard.Tests.Fixtures;
using Microsoft.EntityFrameworkCore;
using System.Net.Http.Json;
using System.Text.Json;
using static JobBoard.Tests.Integration.ProfilesContractTests;

namespace JobBoard.Tests.Integration;

public class JobManagementContractTests
{
    const string Jobs = "/api/v1/employer/jobs", Categories = "/api/v1/categories";
    static CancellationToken CT => TestContext.Current.CancellationToken;
    static async Task<T> Body<T>(HttpResponseMessage response,int status = 200)
    {
        Assert.Equal(status,(int)response.StatusCode);
        return (await response.Content.ReadFromJsonAsync<T>(CT))!;
    }

    [Fact]
    public async Task CatalogAndOwnerLifecycle()
    {
        await using var db = await TestDatabaseGuard.OpenAsync();
        await using var host = new ApiFactory();
        using var guest = host.Client();
        var before = await Body<Category[]>(await guest.GetAsync(Categories,CT));
        Assert.Equal(await db.Categories.CountAsync(CT),before.Length);
        await CategorySeed.Initialize(db);
        var catalog = await Body<Category[]>(await guest.GetAsync(Categories,CT));
        await CategorySeed.Initialize(db);
        Assert.Equal(catalog,await Body<Category[]>(await guest.GetAsync(Categories,CT)));
        Assert.Equal(catalog.Length,catalog.Select(c=>c.Name.ToUpperInvariant()).Distinct().Count());
        using var employer = await Account(host,"Employer");
        using var other = await Account(host,"Employer");
        using var candidate = await Account(host,"Candidate");
        var deadline = DateOnly.FromDateTime(DateTime.UtcNow.AddDays(5));
        var terms = new Terms("Developer","Build tools",catalog.First().Id,"Lahore","full-time",0,0,["C#"],deadline);
        Assert.Equal(409,(int)(await employer.PostAsJsonAsync(Jobs,terms,CT)).StatusCode);
        foreach (var client in new[]{ employer,other })
            (await client.PutAsJsonAsync("/api/v1/employer/company",
                new { name="Studio",description="Design",location="Lahore" },CT)).EnsureSuccessStatusCode();
        foreach (var bad in new object[]{new {},new { employerId=Guid.NewGuid() },terms with { CategoryId=Guid.NewGuid() },
            terms with { Title=" " },terms with { JobType="other" },terms with { RequiredSkills=[] },
            terms with { MinSalary=-1 },terms with { MinSalary=1 },terms with { MaxSalary=1.005m },
            terms with { DeadlineDate=deadline.AddDays(-10) } })
        {
            var problem = await Body<JsonElement>(await employer.PostAsJsonAsync(Jobs,bad,CT),400);
            Assert.True(problem.TryGetProperty("errors",out _));
        }
        var payload = JsonSerializer.SerializeToElement(terms,JsonSerializerOptions.Web)
            .Deserialize<Dictionary<string,JsonElement>>()!;
        foreach (var key in payload.Keys)
        {
            var incomplete = new Dictionary<string,JsonElement>(payload);
            incomplete.Remove(key);
            Assert.Equal(400,(int)(await employer.PostAsJsonAsync(Jobs,incomplete,CT)).StatusCode);
        }
        payload.Add("employerId",JsonSerializer.SerializeToElement(Guid.NewGuid()));
        Assert.Equal(400,(int)(await employer.PostAsJsonAsync(Jobs,payload,CT)).StatusCode);
        var jobs = new List<Managed>();
        foreach (var type in new[]{"full-time","part-time","internship","remote"})
        {
            var result = await employer.PostAsJsonAsync(Jobs,terms with { JobType=type },CT);
            var created = await Body<Managed>(result,201);
            Assert.Equal(type,created.JobType);
            Assert.Equal("Open",created.Availability);
            Assert.Equal(deadline,created.DeadlineDate);
            Assert.Equal($"\"{created.Version}\"",result.Headers.ETag!.Tag);
            jobs.Add(created);
        }
        var last = await Body<JobPage>(await employer.GetAsync(Jobs+"?page=99&pageSize=2",CT));
        Assert.Equal(2,last.Page);
        Assert.Equal(2,last.Items.Length);
        var job = jobs[0];
        var url = $"{Jobs}/{job.Id}";
        Assert.Equal(400,(int)(await employer.GetAsync(Jobs+"?pageSize=101",CT)).StatusCode);
        Assert.Equal(0,(await Body<JobPage>(await other.GetAsync(Jobs,CT))).Total);
        foreach (var (client,status) in new[]{ (guest,401),(candidate,403),(other,404) })
        {
            client.DefaultRequestHeaders.IfMatch.ParseAdd("\"1\"");
            Assert.Equal(status,(int)(await client.GetAsync(url,CT)).StatusCode);
            Assert.Equal(status,(int)(await client.PutAsJsonAsync(url,terms,CT)).StatusCode);
            Assert.Equal(status,(int)(await client.PostAsync(url+"/close",null,CT)).StatusCode);
            Assert.Equal(status,(int)(await client.DeleteAsync(url,CT)).StatusCode);
        }
        Assert.Equal(428,(int)(await employer.PutAsJsonAsync(url,terms,CT)).StatusCode);
        employer.DefaultRequestHeaders.IfMatch.ParseAdd("\"1\"");
        var edited = await Body<Managed>(await employer.PutAsJsonAsync(url,terms with { Title="Lead" },CT));
        Assert.Equal(job.PostedAt,edited.PostedAt);
        Assert.Equal("Lead",edited.Title);
        Assert.Equal("2",edited.Version);
        foreach (var response in new[]{await employer.PutAsJsonAsync(url,terms,CT),
            await employer.PostAsync(url+"/close",null,CT),await employer.DeleteAsync(url,CT)})
            Assert.Equal("stale_version",(await Body<JsonElement>(response,409)).GetProperty("code").GetString());

        using var second = await Account(host,"Candidate");
        foreach (var person in new[]{candidate,second})
        {
            var id = (await person.GetFromJsonAsync<Account>("/api/v1/auth/me",CT))!.Id;
            db.Applications.Add(new(){CandidateId=id,JobId=job.Id,CoverLetter="Synthetic",
                ResumeKey=Guid.NewGuid().ToString("N"),Status=person==candidate?"Pending":"Withdrawn"});
            if (person==candidate) db.SavedJobs.Add(new(){CandidateId=id,JobId=job.Id});
        }
        await db.SaveChangesAsync(CT);
        var page = await Body<JobPage>(await employer.GetAsync(Jobs,CT));
        Assert.Equal(4,page.Total);
        Assert.Equal(2,page.Items.Single(x=>x.Id==job.Id).ApplicantCount);
        var detail = await Body<Managed>(await employer.GetAsync(url,CT));
        Assert.Equal(2,detail.ApplicantCount);
        Assert.Equal("Lead",detail.Title);
        employer.DefaultRequestHeaders.IfMatch.Clear();
        employer.DefaultRequestHeaders.IfMatch.ParseAdd("\"2\"");
        var closed = await Body<Managed>(await employer.PostAsync(url+"/close",null,CT));
        Assert.Equal("Closed",closed.Availability);
        employer.DefaultRequestHeaders.IfMatch.Clear();
        employer.DefaultRequestHeaders.IfMatch.ParseAdd("\"3\"");
        Assert.Equal(409,(int)(await employer.PutAsJsonAsync(url,terms,CT)).StatusCode);
        Assert.Equal(409,(int)(await employer.PostAsync(url+"/close",null,CT)).StatusCode);
        Assert.Equal(204,(int)(await employer.DeleteAsync(url,CT)).StatusCode);
        Assert.Equal(404,(int)(await employer.GetAsync(url,CT)).StatusCode);
        Assert.Equal(3,(await Body<JobPage>(await employer.GetAsync(Jobs,CT))).Total);
        var archived = await db.Jobs.AsNoTracking().SingleAsync(x=>x.Id==job.Id,CT);
        Assert.Equal("Deleted",archived.State);
        Assert.Equal(terms.CategoryId,archived.CategoryId);
        Assert.Equal(2,await db.Applications.CountAsync(x=>x.JobId==job.Id && x.Version==1,CT));
        Assert.Equal(1,await db.SavedJobs.CountAsync(x=>x.JobId==job.Id,CT));

        var expired = jobs[1];
        await db.Jobs.Where(x=>x.Id==expired.Id)
            .ExecuteUpdateAsync(s=>s.SetProperty(x=>x.DeadlineDate,deadline.AddDays(-10)),CT);
        var expiredUrl = Jobs+"/"+expired.Id;
        Assert.Equal("Expired",(await Body<Managed>(await employer.GetAsync(expiredUrl,CT))).Availability);
        employer.DefaultRequestHeaders.IfMatch.Clear();
        employer.DefaultRequestHeaders.IfMatch.ParseAdd("\"1\"");
        Assert.Equal(409,(int)(await employer.PutAsJsonAsync(expiredUrl,terms,CT)).StatusCode);
        Assert.Equal(409,(int)(await employer.PostAsync(expiredUrl+"/close",null,CT)).StatusCode);
        Assert.Equal(204,(int)(await employer.DeleteAsync(expiredUrl,CT)).StatusCode);

        var raceUrl = Jobs+"/"+jobs[2].Id;
        var results = await Task.WhenAll(
            employer.PutAsJsonAsync(raceUrl,terms with { Title="First" },CT),
            employer.PutAsJsonAsync(raceUrl,terms with { Title="Second" },CT));
        Assert.Equal(new[]{200,409},results.Select(r=>(int)r.StatusCode).Order());
    }
}
