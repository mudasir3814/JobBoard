using JobBoard.Api.DTOs;
using Microsoft.EntityFrameworkCore;

namespace JobBoard.Api.Services;

public sealed partial class JobManagement
{
    public Task<Category[]> Categories() => db.Categories.OrderBy(c=>c.NormalizedName)
        .Select(c=>new Category(c.Id,c.Name)).ToArrayAsync();

    internal IQueryable<Managed> Owned(Guid? owner, Guid? id = null)
    {
        var now = clock.GetUtcNow();
        return from j in db.Jobs.AsNoTracking()
               join c in db.Companies on j.CompanyId equals c.UserId
               join a in db.Users on c.UserId equals a.Id
               join category in db.Categories on j.CategoryId equals category.Id
               where (id == null || j.Id == id) && (owner == null || j.CompanyId == owner) && (j.State == "Open" || j.State == "Closed")
               orderby j.PostedAt descending, j.Id
               select new Managed(j.Id,j.Title!,j.Description!,category.Id,j.Location!,j.JobType!,
                   j.MinSalary!.Value,j.MaxSalary!.Value,j.RequiredSkills!,j.DeadlineDate!.Value,c.Name!,
                   c.LogoKey == null ? null : "/api/v1/companies/" + c.UserId + "/logo",
                   category.Name,j.PostedAt!.Value,Availability.For(a.State,j.State,j.DeadlineDate.Value,now),
                   j.Version.ToString(),db.Applications.Where(x=>x.JobId==j.Id)
                       .Select(x=>x.CandidateId).Distinct().Count(),j.CompanyId);
    }

    public async Task<JobPage> List(Guid owner, int page, int pageSize)
    {
        if (page < 1 || pageSize is < 1 or > 100) throw new BoardError(400,"invalid","Invalid page or page size.");
        var query = Owned(owner);
        var total = await query.CountAsync();
        page = Math.Min(page,1 + Math.Max(0,total-1)/pageSize);
        var items = await query.Skip((page-1)*pageSize).Take(pageSize).ToArrayAsync();
        return new(items,page,pageSize,total);
    }

    public async Task<Managed> Detail(Guid owner, Guid id) =>
        await Owned(owner,id).SingleOrDefaultAsync() ?? throw Missing();
}
