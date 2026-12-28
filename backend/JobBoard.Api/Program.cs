using JobBoard.Api.FileStorage;
using JobBoard.Api.Authorization;
using JobBoard.Api.Services;
using JobBoard.Api.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using System.Threading.RateLimiting;
using Microsoft.EntityFrameworkCore;
using JobBoard.Api.Data;
using JobBoard.Api.Configuration;
using JobBoard.Api.Middleware;

var builder = WebApplication.CreateBuilder(args);
var settings = PlatformOptions.Read(builder.Configuration);
builder.Services.AddSingleton(TimeProvider.System);
builder.Services.AddDbContext<JobBoardContext>(options => options.UseNpgsql(settings.Database));
builder.Services.AddIdentityCore<ApplicationUser>(o =>
{
    o.User.RequireUniqueEmail = true;
    o.Password.RequiredLength = 8;
}).AddRoles<IdentityRole<Guid>>().AddEntityFrameworkStores<JobBoardContext>().AddSignInManager();
builder.Services.ConfigureSessions(builder.Configuration);
builder.Services.AddScoped<JobBoard.Api.Interfaces.IModerationService,Moderation>();
builder.Services.AddScoped<JobBoard.Api.Interfaces.ISavedJobsService,SavedJobs>();
builder.Services.AddScoped<Accounts>();
builder.Services.AddScoped<ResumeSnapshot>();
builder.Services.AddScoped<Applications>();
builder.Services.AddScoped<JobBoard.Api.Interfaces.IApplicantReviewService>(s=>s.GetRequiredService<Applications>());
builder.Services.AddScoped<JobBoard.Api.Interfaces.IApplicationsService>(s=>s.GetRequiredService<Applications>());
builder.Services.AddScoped<JobBoard.Api.Interfaces.IJobDiscoveryService, JobDiscovery>();
builder.Services.AddScoped<JobBoard.Api.Interfaces.IJobManagementService, JobManagement>();
builder.Services.AddScoped<JobBoard.Api.Interfaces.IProfilesService, Profiles>();
builder.Services.AddHttpContextAccessor();
builder.Services.AddSingleton<LocalFileStorage>();
builder.Services.AddSingleton<IFileStorage>(sp =>
{
    var local=sp.GetRequiredService<LocalFileStorage>();
    var config=sp.GetRequiredService<IConfiguration>();
    if(config["Resume:Url"] is null && config["Resume:Identity"] is null) return local;
    var http=ResumeTransport.Connect(config["Resume:Url"]!,config["Resume:Identity"]!);
    return new ResumeClient(http,local,sp.GetRequiredService<IHttpContextAccessor>());
});
builder.Services.AddScoped<Cleanup>();
if (!builder.Environment.IsEnvironment("Testing") && !builder.Configuration.GetValue<bool>("Fixture:DisableCleanup"))
    builder.Services.AddHostedService<CleanupWorker>();
builder.Services.AddScoped<JobBoard.Api.Interfaces.IAuthenticationService>(s => s.GetRequiredService<Accounts>());
builder.Services.AddCors(options => options.AddDefaultPolicy(policy =>
    policy.WithOrigins(settings.Origin)
        .WithMethods("GET", "POST", "PUT", "PATCH", "DELETE")
        .WithHeaders("Authorization", "Content-Type", "If-Match")
        .WithExposedHeaders("ETag")));

builder.Services.AddScoped<IReadiness, DatabaseReadiness>();
builder.Services.AddControllers().AddJsonOptions(o =>
    o.JsonSerializerOptions.UnmappedMemberHandling = System.Text.Json.Serialization.JsonUnmappedMemberHandling.Disallow)
    .ConfigureApiBehaviorOptions(o => o.InvalidModelStateResponseFactory = action =>
    {
        var problem = ProblemMiddleware.Problem(action.HttpContext, 400, "invalid", "Check the submitted fields");
        problem.Extensions["errors"] = action.ModelState.Where(x => x.Value?.Errors.Count > 0)
            .ToDictionary(x => x.Key, _ => new[] { "Invalid value." });
        return new BadRequestObjectResult(problem) { ContentTypes = { "application/problem+json" } };
    });
builder.Services.AddBoardDocumentation();
builder.Services.AddRateLimiter(o =>
{
    o.GlobalLimiter = PartitionedRateLimiter.Create<HttpContext, string>(ctx =>
        RateLimitPartition.GetFixedWindowLimiter(ctx.Connection.RemoteIpAddress?.ToString() ?? "local",
            _ => new FixedWindowRateLimiterOptions { PermitLimit = 120, Window = TimeSpan.FromMinutes(1) }));
    o.OnRejected = async (ctx, _) =>
        await Results.Problem(ProblemMiddleware.Problem(ctx.HttpContext, 429, "limited", "Try again later"))
            .ExecuteAsync(ctx.HttpContext);
});

var app = builder.Build();
if (args.Contains("--analytics-demo"))
{
    if (!app.Environment.IsDevelopment()) throw new InvalidOperationException("Development only.");
    using var cancellation = new CancellationTokenSource();
    Console.CancelKeyPress += (_, e) => { e.Cancel = true; cancellation.Cancel(); };
    await JobBoard.Api.Analytics.AnalyticsDemo.RunAsync(app.Services,
        builder.Configuration.GetValue("Analytics:Workers", 4), cancellation.Token);
    return;
}
if (args.Contains("--migrate-local"))
{
    if (!app.Environment.IsDevelopment()) throw new InvalidOperationException("Development only.");
    await using var scope = app.Services.CreateAsyncScope();
    var db = scope.ServiceProvider.GetRequiredService<JobBoardContext>();
    await LocalDatabase.VerifyAsync(db, "Development");
    await db.Database.MigrateAsync();
    Console.WriteLine("Verified jobboard_dev: " + string.Join(", ", await db.Database.GetAppliedMigrationsAsync()));
    return;
}
if (args.Contains("--seed-discovery-only"))
{
    await using var seedScope = app.Services.CreateAsyncScope();
    await DiscoverySeed.Initialize(seedScope.ServiceProvider, app.Environment);
    return;
}
if (args.Contains("--seed-development"))
{
    if (!app.Environment.IsDevelopment() || !app.Configuration.GetValue<bool>("Seed:Enabled"))
        throw new InvalidOperationException("Explicit Development opt-in required.");
    await IdentitySeed.InitializeAsync(app.Services, true, app.Environment);
    if (args.Contains("--seed-discovery"))
    {
        await using var seedScope = app.Services.CreateAsyncScope();
        await DiscoverySeed.Initialize(seedScope.ServiceProvider,app.Environment);
    }
    return;
}
PndcTelemetry.Instrument(app,"jobboard-api",ctx =>
    ctx.RequestServices.GetRequiredService<IReadiness>().CheckAsync(ctx.RequestAborted));
if (app.Environment.IsProduction()) app.UseMiddleware<SecurityHeaders>();
app.UseHttpsRedirection();
app.UseMiddleware<ProblemMiddleware>();
app.UseRouting();
app.UseCors();
app.UseRateLimiter();
if (app.Environment.IsEnvironment("Testing"))
{
    app.Use(async (http,next) =>
    {
        if (http.Request.Path.StartsWithSegments("/api/v1"))
            await LocalDatabase.VerifyAsync(http.RequestServices.GetRequiredService<JobBoardContext>(), "Testing");
        await next();
    });
}
app.UseAuthentication();
app.UseAuthorization();
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}
app.MapControllers();
app.MapGet("/health/ready", async (IReadiness probe, CancellationToken ct) =>
{
    var ready = await probe.CheckAsync(ct);
    return Results.Json(new ReadinessResult(ready), statusCode: ready ? 200 : 503);
}).Produces<ReadinessResult>().Produces<ReadinessResult>(503).ProducesProblem(429).ProducesProblem(500);
app.Run();

public partial class Program { }
