using JobBoard.Api.Data;
using JobBoard.Api.DTOs;
using JobBoard.Api.Middleware;
using JobBoard.Api.Services;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;

namespace JobBoard.Api.Authorization;

public static class ActiveAccount
{
    public static Account Current(this HttpContext context) =>
        context.Items[typeof(Account)] as Account ?? throw BoardError.InvalidSession();

    public static long SessionNumber(this HttpContext context) => (long)context.Items["sessionVersion"]!;

    public static void ConfigureSessions(this IServiceCollection services, IConfiguration config)
    {
        var settings = SessionSettings.Read(config);
        services.AddSingleton(settings);
        services.AddAuthorization();
        services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme).AddJwtBearer(options =>
        {
            options.MapInboundClaims = false;
            options.SaveToken = false;
            options.IncludeErrorDetails = false;
            options.TokenValidationParameters = new()
            {
                RequireSignedTokens = true, ValidateIssuerSigningKey = true, IssuerSigningKey = settings.Key,
                ValidAlgorithms = [SecurityAlgorithms.HmacSha256],
                ValidateAudience = true, ValidAudience = settings.Audience, IgnoreTrailingSlashWhenValidatingAudience = false,
                ValidateIssuer = true, ValidIssuer = settings.Issuer,
                ValidateLifetime = true, RequireExpirationTime = true, ClockSkew = TimeSpan.Zero,
                NameClaimType = "sub", RoleClaimType = "role"
            };
            options.Events = new()
            {
                OnTokenValidated = Validate,
                OnChallenge = async c =>
                {
                    c.HandleResponse();
                    c.Response.Headers.WWWAuthenticate = "Bearer";
                    await Results.Problem(ProblemMiddleware.Problem(c.HttpContext, 401,
                        "invalid_session", "Please sign in again.")).ExecuteAsync(c.HttpContext);
                },
                OnForbidden = c => Results.Problem(ProblemMiddleware.Problem(c.HttpContext, 403,
                    "forbidden", "This account cannot perform that action.")).ExecuteAsync(c.HttpContext)
            };
        });
    }

    private static async Task Validate(TokenValidatedContext context)
    {
        var principal = context.Principal!;
        string? Value(string name) => principal.FindFirst(name)?.Value;
        var now = context.HttpContext.RequestServices.GetRequiredService<TimeProvider>()
            .GetUtcNow().ToUnixTimeSeconds();
        if (!Guid.TryParse(Value("sub"), out var id) || !Guid.TryParse(Value("jti"), out _) ||
            !long.TryParse(Value("sessionVersion"), out var version) ||
            !long.TryParse(Value("iat"), out var issued) || !long.TryParse(Value("exp"), out var expiry) ||
            (Value("nbf") is string start && (!long.TryParse(start, out var before) || before > now)) ||
            issued > now || issued <= now - 900 || expiry != issued + 900 ||
            principal.FindAll("role").Count() != 1)
        {
            context.Fail("Invalid claims");
            return;
        }
        var db = context.HttpContext.RequestServices.GetRequiredService<JobBoardContext>();
        var role = Value("role");
        var account = await (from u in db.Users.AsNoTracking()
                             join link in db.UserRoles on u.Id equals link.UserId
                             join r in db.Roles on link.RoleId equals r.Id
                             where u.Id == id && u.State == "Active" && u.SessionVersion == version && r.Name == role
                             select new Account(u.Id, u.Email!, r.Name!, u.State))
                             .SingleOrDefaultAsync(context.HttpContext.RequestAborted);
        if (account is null) { context.Fail("Session revoked"); return; }
        context.HttpContext.Items[typeof(Account)] = account;
        context.HttpContext.Items["sessionVersion"] = version;
    }
}
