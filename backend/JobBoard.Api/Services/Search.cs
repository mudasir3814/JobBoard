using JobBoard.Api.Data;
using JobBoard.Api.DTOs;
using JobBoard.Api.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace JobBoard.Api.Services;

public sealed partial class JobDiscovery(JobBoardContext db,TimeProvider clock) : IJobDiscoveryService
{
    public static string Pattern(string? value) => string.IsNullOrWhiteSpace(value) ? "" :
        "%" + value.Trim().Replace("!","!!").Replace("%","!%").Replace("_","!_") + "%";

    internal IQueryable<PublicJob> Available(string? keyword)
    {
        var today = Availability.Today(clock.GetUtcNow());
        var pattern = Pattern(keyword);
        var source = from j in db.Jobs.AsNoTracking()
                     join c in db.Companies on j.CompanyId equals c.UserId
                     join a in db.Users on c.UserId equals a.Id
                     join category in db.Categories on j.CategoryId equals category.Id
                     where a.State=="Active" && j.State=="Open" && j.DeadlineDate>=today
                     select new { j,c,category };
        if (pattern.Length>0)
            source=source.Where(x=>EF.Functions.ILike(x.j.Title!,pattern,"!") ||
                EF.Functions.ILike(x.c.Name!,pattern,"!") || EF.Functions.ILike(x.j.Description!,pattern,"!"));

        return source.Select(x=>new PublicJob
        {
            Id=x.j.Id, Title=x.j.Title!, Description=x.j.Description!, CategoryId=x.category.Id,
            Location=x.j.Location!, JobType=x.j.JobType!, MinSalary=x.j.MinSalary!.Value,
            MaxSalary=x.j.MaxSalary!.Value, RequiredSkills=x.j.RequiredSkills!,
            DeadlineDate=x.j.DeadlineDate!.Value, CompanyName=x.c.Name!,
            LogoUrl=x.c.LogoKey==null ? null : "/api/v1/companies/"+x.c.UserId+"/logo",
            CategoryName=x.category.Name, PostedAt=x.j.PostedAt!.Value, Availability="Open",
            Version=x.j.Version.ToString()
        });
    }
}
