using JobBoard.Api.DTOs;

namespace JobBoard.Api.Interfaces;

public interface IApplicantReviewService
{
    Task<HistoryPage<IApplicantRow>> Applicants(Guid owner,Guid? job,int page,int pageSize);
    Task<Review> Detail(Guid owner,Guid id);
    Task<ApplicationView> Decide(Guid owner,long session,Guid id,string tag,string status);
    Task<byte[]> Download(Account actor,Guid id);
}
