using JobBoard.Api.DTOs;
using JobBoard.Api.Entities;
using JobBoard.Api.Validation;
using Microsoft.EntityFrameworkCore;

namespace JobBoard.Api.Services;

public sealed partial class Profiles
{
    private static CompanyView View(CompanyProfile p) =>
        new(p.Name,p.Description,p.Location,p.Website,
            p.LogoKey == null ? null : $"/api/v1/companies/{p.UserId}/logo",p.Version.ToString());

    private async Task<CompanyProfile> OwnCompany(Guid id) => await db.Companies.FindAsync(id) ?? throw Missing();
    public async Task<CompanyView> Company(Guid id) => View(await OwnCompany(id));

    public async Task<(CompanyView Result, bool Created)> SaveCompany(Guid id, CompanyInput input, string tag)
    {
        var website = Clean(input.Website);
        if (website != null && (!Uri.TryCreate(website,UriKind.Absolute,out var uri) ||
            uri.Scheme is not ("http" or "https") || uri.UserInfo.Length > 0 ||
            website.Any(char.IsWhiteSpace) || website.Contains('\\') || uri.Host.Length == 0))
            throw new BoardError(400,"invalid_website","Enter a valid HTTP or HTTPS website.");
        var p = await db.Companies.FindAsync(id);
        var create = p == null;
        if (p == null)
        {
            if (tag.Length != 0) throw Stale();
            p = new() { UserId=id };
            db.Companies.Add(p);
        }
        else Check(p.Version,tag);
        p.Name = input.Name.Trim();
        p.Location = input.Location.Trim();
        p.Description = input.Description.Trim();
        p.Website = website;
        await Commit();
        return (View(p),create);
    }

    public async Task<CompanyView> Logo(Guid id, IFormFile file, string tag)
    {
        var p = await OwnCompany(id);
        Check(p.Version,tag);
        await Replace(file,false,p.LogoKey,key=>p.LogoKey=key);
        return View(p);
    }

    public async Task<(byte[] Data,string Mime)> ReadLogo(Guid id)
    {
        var key = await db.Companies.Where(p=>p.UserId==id && db.Users.Any(u=>u.Id==id && u.State=="Active"))
            .Select(p=>p.LogoKey).SingleOrDefaultAsync() ?? throw Missing();
        return (await files.Read(key),Upload.Mime(key));
    }
}
