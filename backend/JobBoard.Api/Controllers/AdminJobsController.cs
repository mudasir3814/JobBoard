using JobBoard.Api.Authorization;
using JobBoard.Api.DTOs;
using JobBoard.Api.Interfaces;
using JobBoard.Api.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace JobBoard.Api.Controllers;

[ApiController,ResponseCache(NoStore=true,Location=ResponseCacheLocation.None)]
[Authorize(Roles="Administrator"),Route("api/v1/admin/jobs")]
public sealed class AdminJobsController(IModerationService service) : ControllerBase
{
    [HttpGet]
    public Task<JobPage> List([FromQuery] PageRequest request)=>service.Jobs(request);

    [HttpDelete("{id}")]
    [ProducesResponseType(204)]
    public async Task<IActionResult> Remove(Guid id)
    {
        await service.Remove(await PageRequest.Target(Request,id));
        return NoContent();
    }
}
