using JobBoard.Tests.Fixtures;
using System.Net;
using System.Text.Json;

namespace JobBoard.Tests.Integration;

public class ReadinessTests
{
    private static CancellationToken Token => TestContext.Current.CancellationToken;

    [Theory]
    [InlineData(true, 200)]
    [InlineData(false, 503)]
    public async Task ReadinessIsMinimal(bool ready, int expected)
    {
        await using var db = await TestDatabaseGuard.OpenAsync();
        await using var factory = new ApiFactory(ready: ready);
        using var client = factory.Client();
        var response = await client.GetAsync("/health/ready", Token);
        Assert.Equal(expected, (int)response.StatusCode);
        Assert.Equal(ready ? "{\"ready\":true}" : "{\"ready\":false}", await response.Content.ReadAsStringAsync(Token));
    }

    [Fact]
    public async Task ReturnsSafeProblems()
    {
        await using var factory = new ApiFactory();
        using var client = factory.Client();
        using var first = await client.GetAsync("/__fixture/limit", Token);
        first.EnsureSuccessStatusCode();
        foreach (var (path, status) in new[] { ("validate?count=oops", 400), ("error", 500), ("limit", 429) })
        {
            var response = await client.GetAsync("/__fixture/" + path, Token);
            Assert.Equal(status, (int)response.StatusCode);
            Assert.Equal("application/problem+json", response.Content.Headers.ContentType?.MediaType);
            var body = await response.Content.ReadAsStringAsync(Token);
            Assert.DoesNotContain("INTERNAL_DIAGNOSTIC", body);
            using var json = JsonDocument.Parse(body);
            Assert.Equal(status, json.RootElement.GetProperty("status").GetInt32());
            Assert.True(json.RootElement.TryGetProperty("traceId", out _));
            Assert.True(json.RootElement.TryGetProperty("code", out _));
        }
    }

    [Theory]
    [InlineData("https://localhost:5173", true)]
    [InlineData("https://other.invalid", false)]
    public async Task PreflightIsOriginSpecific(string origin, bool allowed)
    {
        await using var factory = new ApiFactory();
        using var client = factory.Client();
        using var request = new HttpRequestMessage(HttpMethod.Options, "/health/ready");
        request.Headers.Add("Origin", origin);
        request.Headers.Add("Access-Control-Request-Method", "GET");
        var response = await client.SendAsync(request, Token);
        Assert.Equal(allowed, response.Headers.Contains("Access-Control-Allow-Origin"));
        Assert.False(response.Headers.Contains("Access-Control-Allow-Credentials"));
    }

    [Fact]
    public async Task OpenApiOnlyInDevelopment()
    {
        foreach (var environment in new[] { "Development", "Production" })
        {
            await using var factory = new ApiFactory(environment);
            using var client = factory.Client();
            var result = await client.GetAsync("/swagger/v1/swagger.json", Token);
            var ui = await client.GetAsync("/swagger/index.html", Token);
            if (environment == "Development")
            {
                result.EnsureSuccessStatusCode();
                ui.EnsureSuccessStatusCode();
                string schema = await result.Content.ReadAsStringAsync(Token);
                Assert.Contains("/health/ready", schema);
                Assert.Contains("Bearer", schema);
                Assert.DoesNotContain("__fixture", schema);
            }
            else
            {
                Assert.Equal(HttpStatusCode.NotFound, result.StatusCode);
                Assert.Equal(HttpStatusCode.NotFound, ui.StatusCode);
                foreach (var header in new[] { "Content-Security-Policy", "Strict-Transport-Security",
                    "X-Content-Type-Options", "Referrer-Policy" })
                    Assert.True(result.Headers.Contains(header), header);
            }
            Assert.Equal(HttpStatusCode.NotFound, (await client.GetAsync("/__fixture/error", Token)).StatusCode);
        }
    }
}
