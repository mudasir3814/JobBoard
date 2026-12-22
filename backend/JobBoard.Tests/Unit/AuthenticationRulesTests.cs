using JobBoard.Api.DTOs;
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
}
