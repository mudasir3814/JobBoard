using JobBoard.Api.Entities;
using JobBoard.Api.Services;
using JobBoard.Api.Validation;

namespace JobBoard.Tests.Unit;

public class ApplicationsRulesTests
{
    [Theory]
    [InlineData(0)]
    [InlineData(1)]
    [InlineData(2)]
    [InlineData(3)]
    public void MandatoryProfile(int missing)
    {
        var profile=new CandidateProfile {FullName="Name",Headline="Title",Skills=["Design"],ResumeKey="document"};
        ApplicationRules.RequireProfile(profile);
        if(missing==0) profile.FullName=null;
        if(missing==1) profile.Headline=null;
        if(missing==2) profile.Skills=[];
        if(missing==3) profile.ResumeKey=null;
        Assert.Equal(409,Assert.Throws<BoardError>(()=>ApplicationRules.RequireProfile(profile)).Status);
    }
}
