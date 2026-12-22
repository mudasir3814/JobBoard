using JobBoard.Api.Authorization;
using JobBoard.Api.DTOs;
using JobBoard.Api.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace JobBoard.Api.Controllers;

[ApiController, Authorize(Roles="Employer"), Route("api/v1/employer/jobs")]
[ResponseCache(NoStore=true,Location=ResponseCacheLocation.None)]
public sealed class EmployerJobsController(IJobManagementService jobs) : ControllerBase
{
    private Guid Owner => HttpContext.Current().Id;
    private long Session => HttpContext.SessionNumber();

    private Managed Tagged(Managed job)
    {
        Response.Headers.ETag = $"\"{job.Version}\"";
        return job;
    }

    [HttpGet]
    public Task<JobPage> List(int page=1,int pageSize=12) => jobs.List(Owner,page,pageSize);

    [HttpGet("{id}")]
    public async Task<Managed> Detail(Guid id) => Tagged(await jobs.Detail(Owner,id));

    [HttpPost, ProducesResponseType<Managed>(201)]
    public async Task<ActionResult<Managed>> Publish(Terms input)
    {
        var job = Tagged(await jobs.Publish(Owner,Session,input));
        return CreatedAtAction(nameof(Detail),new { id=job.Id },job);
    }

    [HttpPut("{id}")]
    public async Task<Managed> Edit(Guid id,Terms input,[FromHeader(Name="If-Match")] string? tag) =>
        Tagged(await jobs.Edit(Owner,Session,id,tag ?? "",input));

    [HttpPost("{id}/close")]
    public async Task<Managed> Close(Guid id,[FromHeader(Name="If-Match")] string? tag) =>
        Tagged(await jobs.Close(Owner,Session,id,tag ?? ""));

    [HttpDelete("{id}"), ProducesResponseType(204)]
    public async Task<IActionResult> Delete(Guid id,[FromHeader(Name="If-Match")] string? tag)
    {
        await jobs.Delete(Owner,Session,id,tag ?? "");
        return NoContent();
    }
}
