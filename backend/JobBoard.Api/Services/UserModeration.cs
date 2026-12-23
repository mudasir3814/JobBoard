using JobBoard.Api.Data;
using JobBoard.Api.DTOs;
using JobBoard.Api.Entities;
using JobBoard.Api.Interfaces;
using JobBoard.Api.FileStorage;
using Microsoft.EntityFrameworkCore;

namespace JobBoard.Api.Services;

public sealed partial class Moderation(JobBoardContext db,TimeProvider clock,IServiceProvider provider) : IModerationService
{
    private IQueryable<Account> Current() =>
        from u in db.Users join link in db.UserRoles on u.Id equals link.UserId
        join role in db.Roles on link.RoleId equals role.Id
        where u.State!="Deleted"
        orderby u.CreatedAt descending,u.Id
        select new Account(u.Id,u.Email!,role.Name!,u.State);

    public async Task<UserPage> Users(PageRequest request)
    {
        var query=Current();
        var total=await query.CountAsync();
        var page=request.Clamp(total);
        return new(await query.Skip((page-1)*request.PageSize).Take(request.PageSize).ToArrayAsync(),
            page,request.PageSize,total);
    }

    private static void Ordinary(string role)
    {
        if(role is not ("Candidate" or "Employer"))
            throw new BoardError(403,"protected","Administrator accounts are protected.");
    }

    private async Task<(ApplicationUser User,string Role)> Lock(Guid id)
    {
        var user=await db.Users.FromSqlInterpolated(
            $"""SELECT * FROM "AspNetUsers" WHERE "Id"={id} FOR UPDATE""").SingleOrDefaultAsync();
        var role=await (from link in db.UserRoles join r in db.Roles on link.RoleId equals r.Id
                        where link.UserId==id select r.Name).SingleOrDefaultAsync();
        if(user==null || user.State=="Deleted" || role==null)
            throw new BoardError(404,"missing","Account unavailable.");
        Ordinary(role);
        return (user,role);
    }
}
