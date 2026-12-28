using JobBoard.Api.Authorization;
using JobBoard.Api.DTOs;
using JobBoard.Api.Interfaces;
using JobBoard.Api.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace JobBoard.Api.Controllers;

[ApiController,ResponseCache(NoStore=true,Location=ResponseCacheLocation.None)]
[Authorize(Roles="Administrator"),Route("api/v1/admin/users")]
public sealed class AdminUsersController(IModerationService service) : ControllerBase
{
    [HttpGet]
    public Task<UserPage> List([FromQuery] PageRequest request)=>service.Users(request);

    [HttpPost("{id}/suspend")]
    [ProducesResponseType(204)]
    public async Task<IActionResult> Suspend(Guid id)
    {
        await service.Suspend(await PageRequest.Target(Request,id));
        return NoContent();
    }

    [HttpPost("{id}/reinstate")]
    [ProducesResponseType(204)]
    public async Task<IActionResult> Reinstate(Guid id)
    {
        await service.Reinstate(await PageRequest.Target(Request,id));
        return NoContent();
    }

    [HttpDelete("{id}")]
    [ProducesResponseType(204)]
    public async Task<IActionResult> Erase(Guid id)
    {
        await service.Erase(await PageRequest.Target(Request,id));
        return NoContent();
    }
}
