using System.ComponentModel.DataAnnotations;
using JobBoard.Api.Entities;

namespace JobBoard.Api.DTOs;

public record RegisterInput([Required, EmailAddress, MaxLength(256)] string Email,
    [Required, MaxLength(256)] string Password, [Required] string Role)
{
    public static bool IsPublic(string role) => role is "Candidate" or "Employer";
}

public record LoginInput([Required, EmailAddress, MaxLength(256)] string Email,
    [Required, MaxLength(256)] string Password);

public record Account(Guid Id, string Email, string Role, string State)
{
    public static Account From(ApplicationUser user, string role) =>
        new(user.Id, user.Email!, role, user.State);
}

public record SessionToken(string AccessToken, DateTimeOffset ExpiresAt, Account User);
