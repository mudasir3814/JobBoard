using JobBoard.Api.DTOs;
using JobBoard.Api.Services;
using Microsoft.AspNetCore.Identity;
namespace JobBoard.Tests.Unit;

public class AuthenticationRulesTests
{
    [Theory]
    [InlineData("Administrator", false)]
    [InlineData("Candidate", true)]
    [InlineData("Employer", true)]
    [InlineData("candidate", false)]
    public void PublicRoleAllowlist(string role, bool expected) =>
        Assert.Equal(expected, RegisterInput.IsPublic(role));

    [Fact]
    public void RegistrationIdentityErrorsAreGroupedByField()
    {
        var mapped=Accounts.RegistrationErrors([
            new IdentityError { Code="PasswordTooShort", Description="Password is too short." },
            new IdentityError { Code="PasswordRequiresDigit", Description="Password needs a digit." },
            new IdentityError { Code="InvalidEmail", Description="Email is invalid." },
            new IdentityError { Code="Unexpected", Description="Registration could not be completed." }
        ]);

        Assert.Equal(["Password is too short.","Password needs a digit."],mapped["password"]);
        Assert.Equal(["Email is invalid."],mapped["email"]);
        Assert.Equal(["Registration could not be completed."],mapped["registration"]);
    }
}
