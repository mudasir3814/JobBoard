using JobBoard.Api.DTOs;
using JobBoard.Api.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace JobBoard.Api.Controllers;

[Authorize(Roles="Candidate")]
public sealed class ProfileResumeController(IProfilesService profiles) : ProfileBase
{
    [HttpPut("candidate/profile/resume"), Consumes("multipart/form-data"), RequestSizeLimit(6100000)]
    public async Task<CandidateView> Upload(IFormFile file, [FromHeader(Name="If-Match")] string? version)
    {
        var p = await profiles.Resume(Owner,SingleFile(file),Tag);
        return Tagged(p,p.Version);
    }

    [HttpGet("candidate/profile/resume"), Produces("application/pdf")]
    public async Task<IActionResult> Download()
    {
        Response.Headers.CacheControl = "private, no-store";
        Response.Headers.XContentTypeOptions = "nosniff";
        return File(await profiles.ReadResume(Owner),"application/pdf","resume.pdf");
    }
}
