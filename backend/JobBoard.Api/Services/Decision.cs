using JobBoard.Api.DTOs;

namespace JobBoard.Api.Services;

public static class Decision
{
    public static bool Permitted(string current,string next) => current switch
    {
        "Pending" => next is "Shortlisted" or "Hired" or "Rejected",
        "Shortlisted" => next is "Pending" or "Hired" or "Rejected",
        _ => false
    };
}

public sealed partial class Applications
{
    public Task<ApplicationView> Decide(Guid owner,long session,Guid id,string tag,string status) =>
        Change(owner,session,id,tag,true,current=>Decision.Permitted(current,status) ? status :
            throw new BoardError(409,"invalid_transition","That decision is not available for this status."));
}
