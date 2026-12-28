using JobBoard.Api.Data;
using JobBoard.Api.DTOs;
using JobBoard.Api.Entities;
using JobBoard.Api.Interfaces;
using JobBoard.Api.FileStorage;
using Microsoft.EntityFrameworkCore;

namespace JobBoard.Api.Services;

public sealed partial class SavedJobs
{
    public async Task<SavedPage> List(Guid candidate,PageRequest request)
    {
        await using var tx=await db.Database.BeginTransactionAsync(System.Data.IsolationLevel.RepeatableRead);
        var query=db.SavedJobs.Where(s=>s.CandidateId==candidate);
        var total=await query.CountAsync();
        var page=request.Clamp(total);
        var ids=await query.OrderByDescending(s=>s.CreatedAt).ThenBy(s=>s.Id)
            .Skip((page-1)*request.PageSize).Take(request.PageSize).Select(s=>s.JobId).ToArrayAsync();
        var visible=await Visible().Where(j=>ids.Contains(j.Id)).ToDictionaryAsync(j=>j.Id);
        await tx.CommitAsync();
        return new(ids.Select(id=>visible.TryGetValue(id,out var job)
            ? new Saved(id,"Open",job) : new Saved(id,"Unavailable",null)).ToArray(),page,request.PageSize,total);
    }

    public async Task Remove(Guid candidate,long session,Guid jobId)
    {
        await using var tx=await db.Database.BeginTransactionAsync();
        var (job,_)=await Lock(candidate,session,jobId);
        if(await db.SavedJobs.Where(s=>s.CandidateId==candidate && s.JobId==jobId).ExecuteDeleteAsync()==0)
            throw Missing();
        if(job.ErasedAt!=null) await Moderation.Prune(db,[jobId],[]);
        await tx.CommitAsync();
    }
}
