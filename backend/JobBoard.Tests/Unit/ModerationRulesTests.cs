using JobBoard.Api.Services;
namespace JobBoard.Tests.Unit;
public class ModerationRulesTests
{
    [Fact]
    public void OnlyOrdinaryAccountsCanChangeState()
    {
        Assert.Equal("Suspended",Moderation.Next("Employer","Active",true));
        Assert.Equal("Active",Moderation.Next("Candidate","Suspended",false));
        Assert.Throws<BoardError>(()=>Moderation.Next("Administrator","Active",true));
        Assert.Throws<BoardError>(()=>Moderation.Next("Candidate","Active",false));
    }
}
