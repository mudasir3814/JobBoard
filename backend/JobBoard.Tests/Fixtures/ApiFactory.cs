using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace JobBoard.Tests.Fixtures;

public sealed class ApiFactory(string environment = "Testing", bool ready = true,
    string? resumeUrl=null,string? identity=null)
    : WebApplicationFactory<Program>
{
    public DirectoryInfo Storage { get; } = Directory.CreateTempSubdirectory("jb-fixture-");

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.UseEnvironment(environment);
        builder.UseSetting("Fixture:DisableCleanup","true");
        builder.UseSetting("Jwt:SigningKey", Convert.ToBase64String(System.Security.Cryptography.RandomNumberGenerator.GetBytes(32)));
        builder.UseSetting("Jwt:Issuer", "test");
        builder.UseSetting("Jwt:Audience", "test-ui");
        builder.UseSetting("ConnectionStrings:JobBoard", TestDatabaseGuard.Connection);
        builder.UseSetting("Cors:AllowedOrigins:0", "https://localhost:5173");
        builder.UseSetting("Storage:Root", Storage.FullName);
        if(resumeUrl!=null)
        {
            builder.UseSetting("Resume:Url",resumeUrl);
            builder.UseSetting("Resume:Identity",identity);
        }
        builder.ConfigureServices(services =>
        {
            services.Replace(ServiceDescriptor.Singleton<TimeProvider>(new FixtureClock()));
            // Never inherit an operator's remote volume in ordinary tests.
            if(resumeUrl==null)
                services.Replace(ServiceDescriptor.Singleton<JobBoard.Api.FileStorage.IFileStorage,
                    JobBoard.Api.FileStorage.LocalFileStorage>());
            if (!ready) services.Replace(ServiceDescriptor.Singleton<IReadiness>(new Unavailable()));
            if (environment == "Testing")
            {
                services.AddControllers().AddApplicationPart(typeof(FaultController).Assembly);
                services.AddRateLimiter(o => o.AddFixedWindowLimiter("fixture", window =>
                {
                    window.Window = TimeSpan.FromMinutes(1);
                    window.PermitLimit = 1;
                }));
            }
        });
    }

    public HttpClient Client() => CreateClient(new WebApplicationFactoryClientOptions
    {
        BaseAddress = new Uri("https://localhost"), AllowAutoRedirect = false
    });

    protected override void Dispose(bool disposing)
    {
        base.Dispose(disposing);
        if (disposing && Storage.Exists)
        {
            foreach (var file in Storage.GetFiles()) file.Delete();
            Storage.Delete(false);
        }
    }

    private sealed class FixtureClock : TimeProvider
    {
        public override DateTimeOffset GetUtcNow() => DateTimeOffset.UtcNow;
    }

    private sealed class Unavailable : IReadiness
    {
        public Task<bool> CheckAsync(CancellationToken ct) => Task.FromResult(false);
    }
}
