using JobBoard.Api.Services;
namespace JobBoard.Tests.Unit;

public class SavedJobsRulesTests
{
    [Theory]
    [InlineData("Active","Open",true)]
    [InlineData("Active","Closed",false)]
    [InlineData("Suspended","Open",false)]
    [InlineData("Active","Removed",false)]
    public void OnlyVisibleJobsCanBeSaved(string account,string state,bool expected)
    {
        var date=new DateOnly(2030,1,1);
        Assert.Equal(expected,SavedJobs.Eligible(account,state,date,Availability.Midnight(date)));
        Assert.False(SavedJobs.Eligible(account,state,date,Availability.Midnight(date.AddDays(1))));
    }
}
