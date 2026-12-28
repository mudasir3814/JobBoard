using JobBoard.Api.Authorization;
using JobBoard.Api.DTOs;
using JobBoard.Api.Interfaces;
using JobBoard.Api.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace JobBoard.Api.Controllers;

[ApiController,Authorize(Roles="Candidate"),Route("api/v1"),ResponseCache(NoStore=true,Location=ResponseCacheLocation.None)]
public sealed class CandidateApplicationsController(IApplicationsService applications) : ControllerBase
{
    private Guid Owner => HttpContext.Current().Id;

    [HttpPost("jobs/{id}/applications"),Consumes("multipart/form-data"),RequestSizeLimit(6100000)]
    [ProducesResponseType<ApplicationView>(201)]
    public async Task<ActionResult<ApplicationView>> Submit(Guid id,[FromForm] Submission input)
    {
        var form=Request.Form;
        if(form.Count!=1 || form["coverLetter"].Count!=1 || form.Files.Count>1 ||
            form.Files.Any(f=>f.Name!="resume") || form.Files.Count!=(input.Resume==null?0:1))
            throw new BoardError(400,"invalid","Send a cover letter and at most one resume.");
        var result=await applications.Submit(Owner,HttpContext.SessionNumber(),id,input);
        Response.Headers.ETag=$"\"{result.Version}\"";
        return StatusCode(201,result);
    }

    [HttpGet("candidate/applications")]
    public Task<HistoryPage<ICandidateRow>> History(int page=1,int pageSize=12) =>
        applications.History(Owner,page,pageSize);

    [HttpPost("candidate/applications/{id}/withdraw")]
    public async Task<ApplicationView> Withdraw(Guid id,[FromHeader(Name="If-Match")] string? tag)
    {
        var result=await applications.Withdraw(Owner,HttpContext.SessionNumber(),id,tag??"");
        Response.Headers.ETag=$"\"{result.Version}\"";
        return result;
    }
}
