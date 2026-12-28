using JobBoard.Api.Services;
using JobBoard.Api.Validation;
using JobBoard.Api.Entities;

namespace JobBoard.Tests.Unit;

public class JobManagementRulesTests
{
    [Fact]
    public void KarachiMidnightIsExclusive()
    {
        var day = new DateOnly(2028,2,29);
        var cutoff = DateTimeOffset.Parse("2028-02-29T19:00:00Z");
        Assert.Equal("Open",Availability.For("Active","Open",day,cutoff.AddTicks(-1)));
        Assert.Equal("Expired",Availability.For("Active","Open",day,cutoff));
        Assert.Equal("Closed",Availability.For("Active","Closed",day,cutoff));
        Assert.Equal("Unavailable",Availability.For("Suspended","Open",day,cutoff.AddDays(-1)));
        Assert.Equal("Unavailable",Availability.For("Active","Deleted",day,cutoff));
    }

    [Theory]
    [InlineData(null,"Text","City")]
    [InlineData("Studio",null,"City")]
    [InlineData("Studio","Text"," ")]
    public void CoreCompanyFields(string? name,string? description,string? location) =>
        Assert.Throws<BoardError>(()=>JobTerms.RequireCompany(new CompanyProfile
            {Name=name,Description=description,Location=location}));
}
