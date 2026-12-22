using JobBoard.Api.DTOs;

namespace JobBoard.Api.Interfaces;

public interface IJobManagementService
{
    Task<Category[]> Categories();
    Task<JobPage> List(Guid owner, int page, int pageSize);
    Task<Managed> Detail(Guid owner, Guid id);
    Task<Managed> Publish(Guid owner, long session, Terms terms);
    Task<Managed> Edit(Guid owner, long session, Guid id, string tag, Terms terms);
    Task<Managed> Close(Guid owner, long session, Guid id, string tag);
    Task Delete(Guid owner, long session, Guid id, string tag);
}
