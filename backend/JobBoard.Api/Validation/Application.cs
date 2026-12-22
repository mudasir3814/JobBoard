using JobBoard.Api.Entities;
using JobBoard.Api.Services;

namespace JobBoard.Api.Validation;

public static class ApplicationRules
{
    public static void RequireProfile(CandidateProfile? p)
    {
        var missing=new Dictionary<string,string[]>();
        if(string.IsNullOrWhiteSpace(p?.FullName)) missing["fullName"]=["Add your full name."];
        if(string.IsNullOrWhiteSpace(p?.Headline)) missing["headline"]=["Add a professional headline."];
        if(p?.Skills.Any(s=>!string.IsNullOrWhiteSpace(s))!=true) missing["skills"]=["Add a skill."];
        if(string.IsNullOrWhiteSpace(p?.ResumeKey)) missing["resume"]=["Upload your profile PDF."];
        if(missing.Count>0) throw new BoardError(409,"incomplete","Complete your profile before applying.") {Errors=missing};
    }

    public static void RequireOpen(Job job,string employer,DateTimeOffset now)
    {
        if(job.DeadlineDate is not DateOnly day || Availability.For(employer,job.State,day,now)!="Open")
            throw new BoardError(409,"unavailable","This job is no longer accepting applications.");
    }
}
