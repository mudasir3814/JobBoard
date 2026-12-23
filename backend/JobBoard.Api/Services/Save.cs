using JobBoard.Api.Data;
using JobBoard.Api.DTOs;
using JobBoard.Api.Entities;
using JobBoard.Api.Interfaces;
using JobBoard.Api.FileStorage;
using Microsoft.EntityFrameworkCore;

namespace JobBoard.Api.Services;

public sealed partial class SavedJobs(JobBoardContext db,TimeProvider clock) : ISavedJobsService
{
    private static BoardError Missing()=>new(404,"missing","Job unavailable.");

    private async Task<(Job Job,string State)> Lock(Guid candidate,long session,Guid jobId)
    {
        var owner=await db.Jobs.Where(j=>j.Id==jobId).Select(j=>(Guid?)j.CompanyId).SingleOrDefaultAsync()
            ?? throw Missing();
        var users=await db.Users.FromSqlInterpolated($"""
            SELECT * FROM "AspNetUsers" WHERE "Id" IN ({candidate},{owner}) ORDER BY "Id" FOR UPDATE
            """).ToListAsync();
        var actor=users.SingleOrDefault(u=>u.Id==candidate);
        if(actor==null || actor.State!="Active" || actor.SessionVersion!=session) throw BoardError.InvalidSession();
        var job=await db.Jobs.FromSqlInterpolated(
            $"""SELECT * FROM "Jobs" WHERE "Id"={jobId} FOR UPDATE""").SingleOrDefaultAsync() ?? throw Missing();
        return (job,users.Single(u=>u.Id==owner).State);
    }

    public static bool Eligible(string state,string job,DateOnly? deadline,DateTimeOffset now)=>
        deadline.HasValue && Availability.For(state,job,deadline.Value,now)=="Open";

    private IQueryable<PublicJob> Visible()=>new JobDiscovery(db,clock).Available(null);

    public async Task<(Saved Item,bool Created)> Save(Guid candidate,long session,Guid jobId)
    {
        await using var tx=await db.Database.BeginTransactionAsync();
        var (job,state)=await Lock(candidate,session,jobId);
        var now=clock.GetUtcNow();
        if(!Eligible(state,job.State,job.DeadlineDate,now)) throw Missing();
        var data=await Visible().SingleOrDefaultAsync(j=>j.Id==jobId) ?? throw Missing();
        var inserted=await db.Database.ExecuteSqlInterpolatedAsync($"""
            INSERT INTO "SavedJobs" ("Id","CandidateId","JobId","CreatedAt","UpdatedAt","Version")
            VALUES ({Guid.NewGuid()},{candidate},{jobId},{now},{now},1)
            ON CONFLICT ("CandidateId","JobId") DO NOTHING
            """);
        await tx.CommitAsync();
        return (new Saved(jobId,"Open",data),inserted==1);
    }
}
