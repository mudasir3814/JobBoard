using JobBoard.Api.Authorization;
using JobBoard.Api.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace JobBoard.Api.Controllers;

[ApiController,Authorize(Roles="Candidate,Employer"),Route("api/v1/applications")]
public sealed class ApplicationResumeController(IApplicantReviewService reviews) : ControllerBase
{
    [HttpGet("{id}/resume"),Produces("application/pdf"),ProducesResponseType(typeof(FileContentResult),200)]
    public async Task<IActionResult> Download(Guid id)
    {
        var bytes=await reviews.Download(HttpContext.Current(),id);
        Response.Headers.CacheControl="private, no-store";
        Response.Headers.XContentTypeOptions="nosniff";
        return File(bytes,"application/pdf","application-resume.pdf");
    }
}
