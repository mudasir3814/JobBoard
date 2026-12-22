using System.Data;
using JobBoard.Api.DTOs;
using Microsoft.EntityFrameworkCore;

namespace JobBoard.Api.Services;

public sealed partial class JobDiscovery
{
    public async Task<DiscoveryPage> List(DiscoveryQuery query,CancellationToken ct)
    {
        query.Validate();
        var jobs=Filter(Available(query.Q),query);
        // Keep the total and visible page on one PostgreSQL snapshot.
        await using var tx=await db.Database.BeginTransactionAsync(IsolationLevel.RepeatableRead,ct);
        var total=await jobs.CountAsync(ct);
        var page=Math.Min(query.Page,1+Math.Max(0,total-1)/query.PageSize);
        var sorted=query.Sort switch
        {
            "salary"=>jobs.OrderByDescending(j=>j.MaxSalary),
            "deadline"=>jobs.OrderBy(j=>j.DeadlineDate),
            _=>jobs.OrderByDescending(j=>j.PostedAt)
        };
        var items=await sorted.ThenBy(j=>j.Id).Skip((page-1)*query.PageSize)
            .Take(query.PageSize).ToArrayAsync(ct);
        await tx.CommitAsync(ct);
        return new(items,page,query.PageSize,total);
    }

    public async Task<PublicJob> Detail(Guid id,CancellationToken ct) =>
        await Available(null).SingleOrDefaultAsync(j=>j.Id==id,ct)
            ?? throw new BoardError(404,"unavailable","This job is no longer available.");
}
