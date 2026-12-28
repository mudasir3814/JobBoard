using JobBoard.Api.Data;
using JobBoard.Api.DTOs;
using JobBoard.Api.Entities;
using JobBoard.Api.Interfaces;
using JobBoard.Api.Validation;
using Microsoft.EntityFrameworkCore;
using Npgsql;

namespace JobBoard.Api.Services;

public sealed partial class Applications(JobBoardContext db,TimeProvider clock,ResumeSnapshot snapshots)
    : IApplicationsService
{
    private static BoardError Missing() => new(404,"missing","Application unavailable.");
    private static BoardError Duplicate() => new(409,"duplicate","You have already applied for this job.");

    private async Task<(CandidateProfile? Profile,Job Job,string EmployerState)> Lock(
        Guid candidate,Guid employer,Guid jobId,Guid actor,long session)
    {
        var accounts=await db.Users.FromSqlInterpolated($"""
            SELECT * FROM "AspNetUsers" WHERE "Id" IN ({candidate},{employer}) ORDER BY "Id" FOR UPDATE
            """).ToListAsync();
        var caller=accounts.SingleOrDefault(u=>u.Id==actor);
        if(caller==null || caller.State!="Active" || caller.SessionVersion!=session) throw BoardError.InvalidSession();
        if(accounts.Count!=2 || accounts.Any(u=>u.State=="Deleted")) throw Missing();
        var profile=await db.Candidates.FromSqlInterpolated(
            $"""SELECT * FROM "Candidates" WHERE "UserId"={candidate} FOR UPDATE""").SingleOrDefaultAsync();
        var job=await db.Jobs.FromSqlInterpolated(
            $"""SELECT * FROM "Jobs" WHERE "Id"={jobId} AND "CompanyId"={employer} FOR UPDATE""")
            .SingleOrDefaultAsync() ?? throw Missing();
        return (profile,job,accounts.Single(u=>u.Id==employer).State);
    }

    public async Task<ApplicationView> Submit(Guid candidate,long session,Guid jobId,Submission input)
    {
        var employer=await db.Jobs.Where(j=>j.Id==jobId).Select(j=>(Guid?)j.CompanyId).SingleOrDefaultAsync()
            ?? throw new BoardError(404,"missing","Job unavailable.");
        var alternate=input.Resume==null ? null : await snapshots.Alternate(input.Resume);
        var source=await db.Candidates.AsNoTracking().SingleOrDefaultAsync(p=>p.UserId==candidate);
        ApplicationRules.RequireProfile(source);
        // T177: stage outside the transaction, then recheck under the existing locks.
        if(await db.Applications.AnyAsync(a=>a.CandidateId==candidate && a.JobId==jobId)) throw Duplicate();
        var key=await snapshots.Create(source!.ResumeKey!,alternate);
        await using var tx=await db.Database.BeginTransactionAsync();
        Job job;
        string state;
        var row=new JobApplication {CandidateId=candidate,JobId=jobId,ResumeKey=key,CoverLetter=input.CoverLetter.Trim()};
        try
        {
            (var profile,job,state)=await Lock(candidate,employer,jobId,candidate,session);
            ApplicationRules.RequireProfile(profile);
            if(profile!.Version!=source.Version || profile.ResumeKey!=source.ResumeKey)
                throw new BoardError(409,"stale_version","Profile changed. Reload and retry.");
            ApplicationRules.RequireOpen(job,state,clock.GetUtcNow());
            if(await db.Applications.AnyAsync(a=>a.CandidateId==candidate && a.JobId==jobId)) throw Duplicate();
            ApplicationRules.RequireOpen(job,state,clock.GetUtcNow());
            db.Applications.Add(row);
            await db.SaveChangesAsync();
        }
        catch(Exception error)
        {
            await tx.RollbackAsync();
            await snapshots.Discard(key);
            if(error is DbUpdateException { InnerException: PostgresException { SqlState:"23505" } }) throw Duplicate();
            throw;
        }
        // If commit acknowledgement is lost, reconciliation checks the reference before removal.
        await tx.CommitAsync();
        return View(row,job,state);
    }
}
