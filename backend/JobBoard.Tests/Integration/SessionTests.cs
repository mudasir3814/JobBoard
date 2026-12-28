using JobBoard.Api.Services;
using JobBoard.Tests.Fixtures;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.IdentityModel.JsonWebTokens;
using Microsoft.IdentityModel.Tokens;
using Microsoft.EntityFrameworkCore;
using System.Net;
using System.Net.Http.Json;

namespace JobBoard.Tests.Integration;

public class SessionTests
{
    [Fact]
    public async Task RejectsInvalidSessionAndInactiveAccounts()
    {
        var ct = TestContext.Current.CancellationToken;
        await using var db = await TestDatabaseGuard.OpenAsync();
        await using var host = new ApiFactory();
        using var client = host.Client();
        var settings = host.Services.GetRequiredService<SessionSettings>();
        var email = $"{Guid.NewGuid():N}@example.invalid";
        var password = Guid.NewGuid().ToString("N") + "aA1!";
        (await client.PostAsJsonAsync("/api/v1/auth/register", new { email, password, role = "Candidate" }, ct)).EnsureSuccessStatusCode();
        var user = await db.Users.SingleAsync(u => u.Email == email, ct);
        const string endpoint = "/api/v1/auth/me";
        Assert.Equal(HttpStatusCode.Unauthorized, (await client.GetAsync(endpoint, ct)).StatusCode);
        foreach (var scenario in new[] { "unsigned", "key", "algorithm", "issuer", "audience", "expired",
            "future", "duration", "invalid-sub", "sub", "iat", "exp", "role", "sessionVersion", "jti",
            "wrong-role", "wrong-version", "valid", "Suspended", "Deleted" })
        {
            var claims = new Dictionary<string, object>
            {
                ["sub"] = scenario == "invalid-sub" ? "invalid" : user.Id.ToString(),
                ["jti"] = Guid.NewGuid().ToString(), ["role"] = scenario == "wrong-role" ? "Employer" : "Candidate",
                ["sessionVersion"] = user.SessionVersion + (scenario == "wrong-version" ? 1 : 0)
            };
            claims.Remove(scenario);
            var start = DateTime.UtcNow.AddSeconds(scenario == "expired" ? -900 : scenario == "future" ? 30 : -1);
            var handler = new JsonWebTokenHandler { SetDefaultTimesOnTokenCreation = false };
            var token = handler.CreateToken(new SecurityTokenDescriptor
            {
                Issuer = scenario == "issuer" ? "other" : settings.Issuer,
                Audience = scenario == "audience" ? "other" : settings.Audience,
                NotBefore = start, IssuedAt = scenario == "iat" ? null : start,
                Expires = scenario == "exp" ? null : start.AddMinutes(scenario == "duration" ? 16 : 15),
                SigningCredentials = scenario == "unsigned" ? null : new SigningCredentials(
                    scenario is "key" or "algorithm" ? new SymmetricSecurityKey(System.Security.Cryptography.RandomNumberGenerator.GetBytes(64)) : settings.Key,
                    scenario == "algorithm" ? SecurityAlgorithms.HmacSha512 : SecurityAlgorithms.HmacSha256),
                Claims = claims
            });
            if (scenario is "Suspended" or "Deleted")
            {
                user.State = scenario;
                if (scenario == "Deleted")
                {
                    user.Email = user.NormalizedEmail = user.UserName = user.NormalizedUserName = null;
                    user.PasswordHash = user.SecurityStamp = user.ConcurrencyStamp = null;
                }
                await db.SaveChangesAsync(ct);
            }
            client.DefaultRequestHeaders.Authorization = new("Bearer", token);
            var response = await client.GetAsync(endpoint, ct);
            Assert.Equal(scenario == "valid" ? HttpStatusCode.OK : HttpStatusCode.Unauthorized, response.StatusCode);
        }
    }
}
