using JobBoard.Api.DTOs;
using JobBoard.Api.Interfaces;
using JobBoard.Api.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace JobBoard.Api.Controllers;

[ApiController,AllowAnonymous,Route("api/v1/jobs"),ResponseCache(NoStore=true,Location=ResponseCacheLocation.None)]
public sealed class PublicJobsController(IJobDiscoveryService jobs) : ControllerBase
{
    [HttpGet,ProducesResponseType<DiscoveryPage>(200),ProducesResponseType<ProblemDetails>(400)]
    public Task<DiscoveryPage> List([FromQuery] DiscoveryQuery query,CancellationToken ct)
    {
        foreach (var (key,value) in Request.Query)
        {
            if (value.Count!=1 || !typeof(DiscoveryQuery).GetProperties().Any(p=>p.Name.Equals(key,StringComparison.OrdinalIgnoreCase))
                || (key.ToLowerInvariant() is "postedfrom" or "postedto" &&
                    !DateOnly.TryParseExact(value.ToString(),"yyyy-MM-dd",out _)))
                throw new BoardError(400,"invalid","Invalid query parameter.");
        }
        return jobs.List(query,ct);
    }

    [HttpGet("{id}"),ProducesResponseType<PublicJob>(200),ProducesResponseType<ProblemDetails>(404)]
    public async Task<PublicJob> Detail(Guid id,CancellationToken ct)
    {
        var job=await jobs.Detail(id,ct);
        Response.Headers.ETag=$"\"{job.Version}\"";
        return job;
    }
}
