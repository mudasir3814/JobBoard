using JobBoard.Api.DTOs;
namespace JobBoard.Api.Interfaces;

public interface IApplicationsService
{
    Task<ApplicationView> Submit(Guid candidate,long session,Guid job,Submission input);
    Task<HistoryPage<ICandidateRow>> History(Guid candidate,int page,int pageSize);
    Task<ApplicationView> Withdraw(Guid candidate,long session,Guid id,string tag);
}
