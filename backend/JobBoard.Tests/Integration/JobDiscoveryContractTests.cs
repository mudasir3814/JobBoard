using System.Net.Http.Json;
using System.Text.Json;
using JobBoard.Api.Data;
using JobBoard.Api.DTOs;
using JobBoard.Api.Entities;
using JobBoard.Tests.Fixtures;
using Microsoft.EntityFrameworkCore;

namespace JobBoard.Tests.Integration;

public class JobDiscoveryContractTests
{
    [Fact]
    public async Task PublicContractAndVisibility()
    {
        var ct = TestContext.Current.CancellationToken;
        await using var db = await TestDatabaseGuard.OpenAsync();
        await CategorySeed.Initialize(db);
        var category = await db.Categories.OrderBy(c=>c.Name).FirstAsync(ct);
        var marker = Guid.NewGuid().ToString("N");
        var owner = Guid.NewGuid();
        var day = DateOnly.FromDateTime(DateTime.UtcNow.AddDays(7));
        var posted = DateTimeOffset.Parse("2026-01-01T19:00:00Z");
        db.Users.Add(new(){Id=owner,UserName=marker,NormalizedUserName=marker,NormalizedEmail=marker});
        db.Companies.Add(new(){UserId=owner,Name="Willow"+marker,Location="City",Description="Studio"});
        var rows = Enumerable.Range(0,29).Select(i=>new Job {
            CompanyId=owner, CategoryId=category.Id, Title=i==0?"Architect %_":"Engineer",
            Description=i==1?"Research":"Technical", JobType=i<10?"remote":"internship",
            Location=i<5?"Lahore":"Karachi", RequiredSkills=["Design"],
            MinSalary=50000, MaxSalary=80000+i, PostedAt=posted.AddDays(-(i/10)),
            DeadlineDate=i==28?day.AddDays(-10):day.AddDays(i),
            State=i switch {25=>"Closed",26=>"Deleted",27=>"Removed",_=>"Open"}
        }).ToArray();
        db.Jobs.AddRange(rows);
        await db.SaveChangesAsync(ct);
        await using var host = new ApiFactory();
        using var client = host.Client();
        const string path="/api/v1/jobs";
        var query=path+"?q=LoW"+marker.ToUpperInvariant();
        async Task<DiscoveryPage> List(string suffix="") =>
            (await client.GetFromJsonAsync<DiscoveryPage>(query+suffix,ct))!;
        var first=await List();
        Assert.Equal(25,first.Total);
        Assert.Equal(12,first.Items.Length);
        var second=await List("&page=2");
        var last=await List("&page=99");
        Assert.Equal(3,last.Page);
        Assert.Equal(12,second.Items.Length);
        Assert.Single(last.Items);
        var all=first.Items.Concat(second.Items).Concat(last.Items).Select(x=>x.Id);
        Assert.Equal(rows.Take(25).OrderByDescending(x=>x.PostedAt).ThenBy(x=>x.Id).Select(x=>x.Id),all);
        Assert.Equal(first.Items.Select(x=>x.Id),(await List()).Items.Select(x=>x.Id));
        Assert.Equal(5,(await List("&location=Lahore")).Total);
        Assert.Equal(10,(await List("&jobType=remote")).Total);
        Assert.Equal(25,(await List("&categoryId="+category.Id)).Total);
        Assert.Equal(0,(await List("&categoryId="+Guid.NewGuid())).Total);
        Assert.Equal(25,(await List("&minSalary=80000")).Total);
        Assert.Equal(24,(await List("&minSalary=80001")).Total);
        Assert.Equal(0,(await List("&maxSalary=49999")).Total);
        Assert.Equal(10,(await List("&postedFrom=2026-01-02&postedTo=2026-01-02")).Total);
        Assert.Equal(4,(await List($"&categoryId={category.Id}&location=Lahore&jobType=remote&minSalary=80001&maxSalary=90000&postedFrom=2026-01-02")).Total);
        Assert.Equal(rows.Take(25).Reverse().Select(x=>x.Id),(await List("&sort=salary&pageSize=100")).Items.Select(x=>x.Id));
        Assert.Equal(rows.Take(25).Select(x=>x.Id),(await List("&sort=deadline&pageSize=100")).Items.Select(x=>x.Id));
        foreach(var (keyword,index) in new[]{("cHiTe",0),("sEaRc",1),("%25_",0)})
        {
            var result=await client.GetFromJsonAsync<DiscoveryPage>(path+"?location=Lahore&q="+keyword+"&pageSize=100",ct);
            Assert.Contains(result!.Items,x=>x.Id==rows[index].Id);
            Assert.DoesNotContain(result.Items,x=>x.Id==rows[2].Id);
        }
        var detail=path+"/"+rows[0].Id;
        var response=await client.GetAsync(detail,ct);
        Assert.Equal("\"1\"",response.Headers.ETag!.Tag);
        var json=await response.Content.ReadFromJsonAsync<JsonElement>(ct);
        var keys="id title description categoryId location jobType minSalary maxSalary requiredSkills deadlineDate companyName logoUrl categoryName postedAt availability version";
        Assert.Equal(keys.Split(' ').Order(),json.EnumerateObject().Select(x=>x.Name).Order());
        foreach(var row in rows.Skip(25))
            Assert.Equal(404,(int)(await client.GetAsync(path+"/"+row.Id,ct)).StatusCode);
        foreach(var bad in new[]{"page=0","pageSize=101","jobType=unknown","sort=old","minSalary=-1","minSalary=5&maxSalary=4",
            "postedFrom=2026-05-01&postedTo=2026-04-01","postedFrom=bad","categoryId=no","maxSalary=abc"})
            Assert.Equal(400,(int)(await client.GetAsync(path+"?"+bad,ct)).StatusCode);
        var user=await db.Users.FindAsync([owner],ct);
        foreach(var state in new[]{"Suspended","Deleted"})
        {
            user!.State=state;
            if(state=="Deleted") user.UserName=user.NormalizedUserName=user.NormalizedEmail=user.SecurityStamp=null;
            await db.SaveChangesAsync(ct);
            Assert.Equal(0,(await List()).Total);
            Assert.Equal(404,(int)(await client.GetAsync(detail,ct)).StatusCode);
        }
    }
}
