using JobBoard.Api.Authorization;
using JobBoard.Api.DTOs;
using JobBoard.Api.Interfaces;
using JobBoard.Api.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace JobBoard.Api.Controllers;

[ApiController, Route("api/v1")]
public abstract class ProfileBase : ControllerBase
{
    protected Guid Owner => HttpContext.Current().Id;
    protected string Tag => Request.Headers.IfMatch.ToString();

    protected IFormFile SingleFile(IFormFile file)
    {
        if (Request.Form.Count != 0 || Request.Form.Files.Count != 1 || file.Name != "file")
            throw new BoardError(400,"invalid_file","Send one file only.");
        return file;
    }

    protected T Tagged<T>(T value,string version)
    {
        Response.Headers.ETag = $"\"{version}\"";
        Response.Headers.CacheControl = "no-store";
        return value;
    }
}

public sealed class ProfilesController(IProfilesService profiles) : ProfileBase
{
    [Authorize(Roles="Candidate"), HttpGet("candidate/profile")]
    public async Task<CandidateView> Candidate()
    {
        var p = await profiles.Candidate(Owner);
        return Tagged(p,p.Version);
    }

    [Authorize(Roles="Candidate"), HttpPut("candidate/profile")]
    public async Task<CandidateView> Update(CandidateInput input, [FromHeader(Name="If-Match")] string? version)
    {
        var p = await profiles.SaveCandidate(Owner,input,Tag);
        return Tagged(p,p.Version);
    }

    [Authorize(Roles="Employer"), HttpGet("employer/company")]
    public async Task<CompanyView> Company()
    {
        var p = await profiles.Company(Owner);
        return Tagged(p,p.Version);
    }

    [Authorize(Roles="Employer"), HttpPut("employer/company")]
    [ProducesResponseType<CompanyView>(200), ProducesResponseType<CompanyView>(201)]
    public async Task<ActionResult<CompanyView>> Save(CompanyInput input, [FromHeader(Name="If-Match")] string? version)
    {
        var (p,created) = await profiles.SaveCompany(Owner,input,Tag);
        return StatusCode(created ? 201 : 200, Tagged(p,p.Version));
    }

    [Authorize(Roles="Employer"), HttpPut("employer/company/logo"), Consumes("multipart/form-data")]
    [RequestSizeLimit(6100000)]
    public async Task<CompanyView> Logo(IFormFile file, [FromHeader(Name="If-Match")] string? version)
    {
        var p = await profiles.Logo(Owner,SingleFile(file),Tag);
        return Tagged(p,p.Version);
    }

    [HttpGet("companies/{id}/logo"), Produces("image/png","image/jpeg","image/webp")]
    public async Task<IActionResult> ReadLogo(Guid id)
    {
        var (data,mime) = await profiles.ReadLogo(id);
        Response.Headers.CacheControl = "no-cache, must-revalidate";
        Response.Headers.XContentTypeOptions = "nosniff";
        return File(data,mime);
    }
}
