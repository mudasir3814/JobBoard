using JobBoard.Api.Services;
namespace JobBoard.Tests.Unit;

public class ApplicantReviewRulesTests
{
    [Theory]
    [InlineData("Pending","Shortlisted Hired Rejected")]
    [InlineData("Shortlisted","Pending Hired Rejected")]
    [InlineData("Hired","")]
    [InlineData("Rejected","")]
    [InlineData("Withdrawn","")]
    public void DecisionMatrix(string current,string allowed)
    {
        foreach(var next in new[]{"Pending","Shortlisted","Hired","Rejected","Withdrawn","other"})
            Assert.Equal(allowed.Split(' ').Contains(next),Decision.Permitted(current,next));
    }
}
