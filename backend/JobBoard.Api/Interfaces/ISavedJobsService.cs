using JobBoard.Api.DTOs;
namespace JobBoard.Api.Interfaces;

public interface ISavedJobsService
{
    Task<(Saved Item,bool Created)> Save(Guid candidate,long session,Guid jobId);
    Task<SavedPage> List(Guid candidate,PageRequest request);
    Task Remove(Guid candidate,long session,Guid jobId);
}
