using JobBoard.Api.Data;
using JobBoard.Api.DTOs;
using JobBoard.Api.Entities;
using JobBoard.Api.Interfaces;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Npgsql;

namespace JobBoard.Api.Services;

public sealed class BoardError(int status, string code, string message) : Exception(message)
{
    public Dictionary<string,string[]>? Errors { get; init; }
    public int Status { get; } = status;
    public string Code { get; } = code;
    public static BoardError InvalidSession() => new(401, "invalid_session", "Please sign in again.");
}

public sealed partial class Accounts(JobBoardContext db, UserManager<ApplicationUser> users,
    SignInManager<ApplicationUser> signIn, IServiceProvider services, IHostEnvironment env, SessionSettings settings, TimeProvider clock)
    : IAuthenticationService
{
    public async Task<Account> RegisterAsync(RegisterInput input)
    {
        if (!RegisterInput.IsPublic(input.Role))
            throw new BoardError(400, "invalid_role", "Choose Candidate or Employer.");
        await IdentitySeed.InitializeAsync(services, false, env);
        return await CreateAsync(input);
    }

    internal async Task<Account> CreateAsync(RegisterInput input)
    {
        var email = input.Email.Trim();
        var user = new ApplicationUser { Id = Guid.NewGuid(), Email = email, UserName = email };
        await using var tx = await db.Database.BeginTransactionAsync();
        try
        {
            var result = await users.CreateAsync(user, input.Password);
            if (!result.Succeeded)
            {
                if (result.Errors.Any(e => e.Code.StartsWith("Duplicate"))) throw Duplicate();
                throw new BoardError(400, "invalid_registration", "Check your email and password requirements.")
                {
                    Errors = RegistrationErrors(result.Errors)
                };
            }
            if (input.Role == "Candidate") db.Candidates.Add(new() { UserId = user.Id });
            if (!(await users.AddToRoleAsync(user, input.Role)).Succeeded)
                throw new InvalidOperationException("Unable to assign account role.");
            await tx.CommitAsync();
            return Account.From(user, input.Role);
        }
        catch (DbUpdateException ex) when (ex.InnerException is PostgresException { SqlState: "23505" })
        {
            throw Duplicate();
        }
    }

    internal static Dictionary<string,string[]> RegistrationErrors(IEnumerable<IdentityError> errors) =>
        errors.GroupBy(error => error.Code.StartsWith("Password", StringComparison.Ordinal) ? "password"
                : error.Code is "InvalidEmail" or "InvalidUserName" ? "email" : "registration")
            .ToDictionary(group => group.Key, group => group.Select(error => error.Description).ToArray());

    private static BoardError Duplicate() => new(409, "duplicate", "An account already uses this email.");
}
