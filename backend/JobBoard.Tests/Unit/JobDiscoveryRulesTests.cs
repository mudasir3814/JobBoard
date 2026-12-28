using JobBoard.Api.Services;
namespace JobBoard.Tests.Unit;

public class JobDiscoveryRulesTests
{
    [Theory]
    [InlineData("  ","")]
    [InlineData("  Test ","%Test%")]
    [InlineData("10%_!", "%10!%!_!!%")]
    public void LiteralKeywords(string value,string expected) =>
        Assert.Equal(expected,JobDiscovery.Pattern(value));
}
