using JobBoard.Api.Authorization;
using JobBoard.Api.DTOs;
using JobBoard.Api.Interfaces;
using JobBoard.Api.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace JobBoard.Api.Controllers;

[ApiController,ResponseCache(NoStore=true,Location=ResponseCacheLocation.None)]
[Authorize(Roles="Candidate"),Route("api/v1/candidate/saved")]
public sealed class SavedJobsController(ISavedJobsService service) : ControllerBase
{
    private Guid Owner=>HttpContext.Current().Id;

    [HttpGet]
    public Task<SavedPage> List([FromQuery] PageRequest request)=>service.List(Owner,request);

    [HttpPut("{jobId}")]
    [ProducesResponseType<Saved>(201),ProducesResponseType<Saved>(200)]
    public async Task<ActionResult<Saved>> Save(Guid jobId)
    {
        var (item,created)=await service.Save(Owner,HttpContext.SessionNumber(),await PageRequest.Target(Request,jobId));
        return StatusCode(created?201:200,item);
    }

    [HttpDelete("{jobId}"),ProducesResponseType(204)]
    public async Task<IActionResult> Remove(Guid jobId)
    {
        await service.Remove(Owner,HttpContext.SessionNumber(),await PageRequest.Target(Request,jobId));
        return NoContent();
    }
}
