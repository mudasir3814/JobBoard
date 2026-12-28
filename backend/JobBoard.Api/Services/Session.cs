using JobBoard.Api.DTOs;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.JsonWebTokens;
using Microsoft.IdentityModel.Tokens;

namespace JobBoard.Api.Services;

public sealed record SessionSettings(string Issuer, string Audience, SymmetricSecurityKey Key)
{
    public static SessionSettings Read(IConfiguration config)
    {
        var raw = Convert.FromBase64String(config["Jwt:SigningKey"] ?? "");
        if (raw.Length < 32 || string.IsNullOrWhiteSpace(config["Jwt:Issuer"]) ||
            string.IsNullOrWhiteSpace(config["Jwt:Audience"]))
            throw new InvalidOperationException("Configure the JWT issuer, audience and signing key.");
        return new(config["Jwt:Issuer"]!, config["Jwt:Audience"]!, new(raw));
    }
}

public sealed partial class Accounts
{
    public async Task<SessionToken> LoginAsync(LoginInput input)
    {
        var user = await users.FindByEmailAsync(input.Email.Trim());
        if (user is null || user.State != "Active" ||
            !(await signIn.CheckPasswordSignInAsync(user, input.Password, lockoutOnFailure: true)).Succeeded)
            throw new BoardError(401, "invalid_credentials", "Email or password is incorrect.");
        var role = (await users.GetRolesAsync(user)).SingleOrDefault();
        if (role is not ("Candidate" or "Employer" or "Administrator")) throw BoardError.InvalidSession();
        var now = clock.GetUtcNow().UtcDateTime;
        var expiry = now.AddMinutes(15);
        var token = new JsonWebTokenHandler().CreateToken(new SecurityTokenDescriptor
        {
            Issuer = settings.Issuer, Audience = settings.Audience, IssuedAt = now,
            NotBefore = now, Expires = expiry,
            SigningCredentials = new(settings.Key, SecurityAlgorithms.HmacSha256),
            Claims = new Dictionary<string,object>
            {
                ["sub"] = user.Id.ToString(), ["jti"] = Guid.NewGuid().ToString(),
                ["role"] = role, ["sessionVersion"] = user.SessionVersion
            }
        });
        return new(token, expiry, Account.From(user, role));
    }

    public async Task LogoutAsync(Account account, long version)
    {
        var now = clock.GetUtcNow();
        var changed = await db.Users.Where(x => x.Id == account.Id &&
            x.State == "Active" && x.SessionVersion == version)
            .ExecuteUpdateAsync(s => s.SetProperty(x => x.SessionVersion, version + 1)
                .SetProperty(x => x.Version, x => x.Version + 1).SetProperty(x => x.UpdatedAt, now));
        if (changed != 1) throw BoardError.InvalidSession();
    }
}
