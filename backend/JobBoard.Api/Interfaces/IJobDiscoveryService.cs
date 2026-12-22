using JobBoard.Api.DTOs;

namespace JobBoard.Api.Interfaces;

public interface IJobDiscoveryService
{
    Task<DiscoveryPage> List(DiscoveryQuery query,CancellationToken ct);
    Task<PublicJob> Detail(Guid id,CancellationToken ct);
}
