using JobBoard.Api.Authorization;
using JobBoard.Api.DTOs;
using JobBoard.Api.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace JobBoard.Api.Controllers;

[ApiController,Authorize(Roles="Employer"),Route("api/v1/employer"),ResponseCache(NoStore=true,Location=ResponseCacheLocation.None)]
public sealed class EmployerApplicationsController(IApplicantReviewService reviews) : ControllerBase
{
    private Guid Owner => HttpContext.Current().Id;

    [HttpGet("jobs/{id}/applications")]
    public Task<HistoryPage<IApplicantRow>> ForJob(Guid id,int page=1,int pageSize=12) =>
        reviews.Applicants(Owner,id,page,pageSize);

    [HttpGet("applications")]
    public Task<HistoryPage<IApplicantRow>> All(int page=1,int pageSize=12) =>
        reviews.Applicants(Owner,null,page,pageSize);

    [HttpGet("applications/{id}")]
    public async Task<Review> Detail(Guid id)
    {
        var result=await reviews.Detail(Owner,id);
        Response.Headers.ETag=$"\"{result.Version}\"";
        return result;
    }

    [HttpPatch("applications/{id}")]
    public async Task<ApplicationView> Decide(Guid id,DecisionInput input,[FromHeader(Name="If-Match")] string? tag)
    {
        var result=await reviews.Decide(Owner,HttpContext.SessionNumber(),id,tag??"",input.Status);
        Response.Headers.ETag=$"\"{result.Version}\"";
        return result;
    }
}
