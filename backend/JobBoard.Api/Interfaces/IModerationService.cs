using JobBoard.Api.DTOs;
namespace JobBoard.Api.Interfaces;

public interface IModerationService
{
    Task<UserPage> Users(PageRequest request);
    Task<JobPage> Jobs(PageRequest request);
    Task Suspend(Guid id);
    Task Reinstate(Guid id);
    Task Erase(Guid id);
    Task Remove(Guid id);
}
