using System.Net.Http.Json;
using System.Net;
using JobBoard.Tests.Fixtures;
using JobBoard.Tests.Unit;
using JobBoard.Api.DTOs;
using Microsoft.EntityFrameworkCore;

namespace JobBoard.Tests.Integration;

public class ProfilesContractTests
{
    const string Candidate = "/api/v1/candidate/profile", Company = "/api/v1/employer/company";
    static CancellationToken CT => TestContext.Current.CancellationToken;

    internal static async Task<HttpClient> Account(ApiFactory host, string role)
    {
        var client = host.Client();
        var email = $"{Guid.NewGuid():N}@example.invalid";
        var password = Guid.NewGuid().ToString("N") + "aA1!";
        (await client.PostAsJsonAsync("/api/v1/auth/register", new { email, password, role }, CT)).EnsureSuccessStatusCode();
        var token = await (await client.PostAsJsonAsync("/api/v1/auth/login", new { email, password }, CT))
            .Content.ReadFromJsonAsync<SessionToken>(CT);
        client.DefaultRequestHeaders.Authorization = new("Bearer", token!.AccessToken);
        return client;
    }

    internal static async Task<HttpResponseMessage> Upload(HttpClient client, string path, byte[] bytes, bool pdf)
    {
        using var body = new MultipartFormDataContent();
        var data = new ByteArrayContent(bytes);
        data.Headers.ContentType = new(pdf ? "application/pdf" : "image/png");
        body.Add(data, "file", pdf ? "sample.pdf" : "sample.png");
        return await client.PutAsync(path, body, CT);
    }

    [Fact]
    public async Task CandidateOwnershipVersionAndReplacement()
    {
        await using var db = await TestDatabaseGuard.OpenAsync();
        await using var host = new ApiFactory();
        using var client = await Account(host, "Candidate");
        using var other = await Account(host, "Candidate");
        using var guest = host.Client();
        var resume = Candidate + "/resume";
        Assert.Equal(HttpStatusCode.Unauthorized, (await guest.GetAsync(resume, CT)).StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, (await client.GetAsync(Company, CT)).StatusCode);
        var version = (await client.GetAsync(Candidate, CT)).Headers.ETag!;
        var input = new { fullName = "Test Person", headline = "Graduate", skills = new[] { "Design" } };
        Assert.Equal(428, (int)(await client.PutAsJsonAsync(Candidate, input, CT)).StatusCode);
        client.DefaultRequestHeaders.IfMatch.Add(version);
        Assert.Equal(HttpStatusCode.BadRequest, (await client.PutAsJsonAsync(Candidate, new { userId = Guid.NewGuid(), skills = Array.Empty<string>() }, CT)).StatusCode);
        Assert.Equal(HttpStatusCode.BadRequest, (await client.PutAsJsonAsync(Candidate,
            new { skills = new[] { "Design", " design " } }, CT)).StatusCode);
        var saved = (await client.PutAsJsonAsync(Candidate, input, CT)).EnsureSuccessStatusCode();
        Assert.Equal(HttpStatusCode.Conflict, (await client.PutAsJsonAsync(Candidate, input, CT)).StatusCode);
        client.DefaultRequestHeaders.IfMatch.Clear();
        client.DefaultRequestHeaders.IfMatch.Add(saved.Headers.ETag!);
        Assert.Equal(saved.Headers.ETag, (await client.PutAsJsonAsync(Candidate, input, CT)).Headers.ETag);
        var first = (await Upload(client, resume, ProfilesRulesTests.Pdf(), true)).EnsureSuccessStatusCode();
        Assert.Equal(HttpStatusCode.Conflict,(await Upload(client,resume,ProfilesRulesTests.Pdf(),true)).StatusCode);
        var original = host.Storage.GetFiles().Single();
        client.DefaultRequestHeaders.IfMatch.Clear();
        client.DefaultRequestHeaders.IfMatch.Add(first.Headers.ETag!);
        Assert.Equal(HttpStatusCode.BadRequest, (await Upload(client, resume, [1], true)).StatusCode);
        Assert.Equal(HttpStatusCode.RequestEntityTooLarge, (await Upload(client, resume, new byte[5000001], true)).StatusCode);
        Assert.True(File.Exists(original.FullName));
        (await Upload(client, resume, ProfilesRulesTests.Pdf(), true)).EnsureSuccessStatusCode();
        Assert.False(File.Exists(original.FullName));
        var download = await client.GetAsync(resume, CT);
        Assert.Equal("attachment", download.Content.Headers.ContentDisposition!.DispositionType);
        Assert.True(download.Headers.CacheControl!.NoStore);
        Assert.Equal(HttpStatusCode.NotFound, (await other.GetAsync(resume, CT)).StatusCode);
        var id = (await client.GetFromJsonAsync<Account>( "/api/v1/auth/me", CT))!.Id;
        Assert.Equal("Test Person", (await db.Candidates.SingleAsync(c=>c.UserId==id, CT)).FullName);
        var otherId = (await other.GetFromJsonAsync<Account>("/api/v1/auth/me", CT))!.Id;
        await db.Candidates.Where(c=>c.UserId==otherId).ExecuteDeleteAsync(CT);
        Assert.Equal(HttpStatusCode.Conflict, (await other.GetAsync(Candidate, CT)).StatusCode);
    }

    [Fact]
    public async Task CompanyAndPublicLogo()
    {
        await using var db = await TestDatabaseGuard.OpenAsync();
        await using var host = new ApiFactory();
        using var client = await Account(host,"Employer");
        using var guest = host.Client();
        Assert.Equal(HttpStatusCode.Forbidden, (await client.GetAsync(Candidate+"/resume", CT)).StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, (await client.GetAsync(Company, CT)).StatusCode);
        var input = new { name="Studio", description="Design", location="Test City" };
        Assert.Equal(HttpStatusCode.BadRequest, (await client.PutAsJsonAsync(Company, new { name="Studio" }, CT)).StatusCode);
        Assert.Equal(HttpStatusCode.BadRequest, (await client.PutAsJsonAsync(Company,
            new { input.name, input.description, input.location, website="file:///example" }, CT)).StatusCode);
        var created = await client.PutAsJsonAsync(Company, input, CT);
        Assert.Equal(HttpStatusCode.Created, created.StatusCode);
        client.DefaultRequestHeaders.IfMatch.Add(created.Headers.ETag!);
        var updated = await client.PutAsJsonAsync(Company, new { input.name, input.description, location="City" }, CT);
        client.DefaultRequestHeaders.IfMatch.Clear();
        client.DefaultRequestHeaders.IfMatch.Add(updated.Headers.ETag!);
        var image = ProfilesRulesTests.ImageBytes("png");
        var response = (await Upload(client, Company+"/logo", image, false)).EnsureSuccessStatusCode();
        var logo = (await response.Content.ReadFromJsonAsync<CompanyView>(CT))!.LogoUrl;
        Assert.Equal(image, await guest.GetByteArrayAsync(logo, CT));
        var id = (await client.GetFromJsonAsync<Account>("/api/v1/auth/me", CT))!.Id;
        await db.Users.Where(u=>u.Id==id).ExecuteUpdateAsync(s=>s.SetProperty(u=>u.State,"Suspended"), CT);
        Assert.Equal(HttpStatusCode.NotFound, (await guest.GetAsync(logo, CT)).StatusCode);
    }
}
