using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using JobBoard.Tests.Fixtures;
using Microsoft.EntityFrameworkCore;

namespace JobBoard.Tests.Integration;

public class AuthenticationContractTests
{
    [Theory]
    [InlineData("Candidate")]
    [InlineData("Employer")]
    public async Task RegistrationAndRevocation(string role)
    {
        var ct = TestContext.Current.CancellationToken;
        await using var db = await TestDatabaseGuard.OpenAsync();
        await using var host = new ApiFactory();
        using var client = host.Client();
        var email = $"{Guid.NewGuid():N}@example.invalid";
        var password = Guid.NewGuid().ToString("N") + "aA1!";
        var input = new { email, password, role };
        var created = await client.PostAsJsonAsync("/api/v1/auth/register", input, ct);
        Assert.Equal(HttpStatusCode.Created, created.StatusCode);
        var user = await created.Content.ReadFromJsonAsync<JsonElement>(ct);
        var id = user.GetProperty("id").GetGuid();
        Assert.Equal(role, user.GetProperty("role").GetString());
        Assert.Equal(role == "Candidate", await db.Candidates.AnyAsync(x => x.UserId == id, ct));
        Assert.Equal(HttpStatusCode.Conflict, (await client.PostAsJsonAsync("/api/v1/auth/register", input, ct)).StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized, (await client.PostAsJsonAsync("/api/v1/auth/login", new { email, password = password + "x" }, ct)).StatusCode);
        using var second = host.Client();
        foreach (var session in new[] { client, second })
        {
            var token = await session.PostAsJsonAsync("/api/v1/auth/login", new { email, password }, ct);
            var body = await token.Content.ReadFromJsonAsync<JsonElement>(ct);
            session.DefaultRequestHeaders.Authorization = new("Bearer", body.GetProperty("accessToken").GetString());
            Assert.Equal(HttpStatusCode.OK, (await session.GetAsync("/api/v1/auth/me", ct)).StatusCode);
        }
        Assert.Equal(HttpStatusCode.NoContent, (await client.PostAsync("/api/v1/auth/logout", null, ct)).StatusCode);
        foreach (var session in new[] { client, second })
            Assert.Equal(HttpStatusCode.Unauthorized, (await session.GetAsync("/api/v1/auth/me", ct)).StatusCode);
    }

    [Fact]
    public async Task NoSelfPromotion()
    {
        var ct = TestContext.Current.CancellationToken;
        await using var db = await TestDatabaseGuard.OpenAsync();
        await using var host = new ApiFactory();
        using var client = host.Client();
        var email = $"{Guid.NewGuid():N}@example.invalid";
        var password = Guid.NewGuid().ToString("N") + "aA1!";
        foreach (object body in new object[] {
            new { email, password, role = "Administrator" },
            new { email, password, role = "Candidate", state = "Active" },
            new { email, password = "short", role = "Candidate" } })
            Assert.Equal(HttpStatusCode.BadRequest, (await client.PostAsJsonAsync("/api/v1/auth/register", body, ct)).StatusCode);
        Assert.False(await db.Users.AnyAsync(x => x.Email == email, ct));
    }
}
