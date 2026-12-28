using JobBoard.Api.Data;
using JobBoard.Api.DTOs;
using JobBoard.Api.Entities;
using JobBoard.Api.Interfaces;
using JobBoard.Api.FileStorage;
using Microsoft.EntityFrameworkCore;

namespace JobBoard.Api.Services;

public sealed partial class Moderation
{
    public async Task<JobPage> Jobs(PageRequest request)
    {
        var query=new JobManagement(db,clock).Owned(null);
        var total=await query.CountAsync();
        var page=request.Clamp(total);
        return new(await query.Skip((page-1)*request.PageSize).Take(request.PageSize).ToArrayAsync(),
            page,request.PageSize,total);
    }

    public async Task Remove(Guid id)
    {
        await using var tx=await db.Database.BeginTransactionAsync();
        var job=await db.Jobs.FromSqlInterpolated(
            $"""SELECT * FROM "Jobs" WHERE "Id"={id} FOR UPDATE""").SingleOrDefaultAsync();
        if(job==null || job.State is "Deleted" or "Removed")
            throw new BoardError(404,"missing","Posting unavailable.");
        job.State="Removed";
        job.RemovedAt=clock.GetUtcNow();
        await db.SaveChangesAsync();
        await tx.CommitAsync();
    }
}
