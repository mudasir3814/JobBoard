using JobBoard.Api.DTOs;
using JobBoard.Api.Entities;
using Microsoft.EntityFrameworkCore;

namespace JobBoard.Api.Services;

public sealed partial class JobManagement
{
    private static BoardError Missing() => new(404,"missing","Posting unavailable.");

    // Serialize writes in user, company, job order. Recheck the session after waiting.
    private async Task<CompanyProfile?> LockOwner(Guid owner,long session)
    {
        var user = await db.Users.FromSqlInterpolated(
            $"""SELECT * FROM "AspNetUsers" WHERE "Id"={owner} FOR UPDATE""").SingleOrDefaultAsync();
        if (user == null || user.State!="Active" || user.SessionVersion!=session)
            throw BoardError.InvalidSession();
        return await db.Companies.FromSqlInterpolated(
            $"""SELECT * FROM "Companies" WHERE "UserId"={owner} FOR UPDATE""").SingleOrDefaultAsync();
    }

    private async Task<Job> LockJob(Guid owner,Guid id,string tag,bool openOnly)
    {
        var job = await db.Jobs.FromSqlInterpolated(
            $"""SELECT * FROM "Jobs" WHERE "Id"={id} AND "CompanyId"={owner} FOR UPDATE""").SingleOrDefaultAsync();
        if (job == null || job.State is "Deleted" or "Removed") throw Missing();
        if (tag.Length == 0) throw new BoardError(428,"version_required","Load the current posting first.");
        if (tag != $"\"{job.Version}\"") throw new BoardError(409,"stale_version","The posting changed. Review it again.");
        if (openOnly && Availability.For("Active",job.State,job.DeadlineDate!.Value,clock.GetUtcNow())!="Open")
            throw new BoardError(409,"unavailable","Only open jobs can be edited or closed.");
        return job;
    }

    public async Task<Managed> Close(Guid owner,long session,Guid id,string tag)
    {
        await using var tx = await db.Database.BeginTransactionAsync();
        await LockOwner(owner,session);
        var job = await LockJob(owner,id,tag,true);
        job.State = "Closed";
        job.ClosedAt = clock.GetUtcNow();
        await db.SaveChangesAsync();
        var result = await Detail(owner,id);
        await tx.CommitAsync();
        return result;
    }

    public async Task Delete(Guid owner,long session,Guid id,string tag)
    {
        await using var tx = await db.Database.BeginTransactionAsync();
        await LockOwner(owner,session);
        var job = await LockJob(owner,id,tag,false);
        job.State = "Deleted";
        job.RemovedAt = clock.GetUtcNow();
        await db.SaveChangesAsync();
        await tx.CommitAsync();
    }
}
