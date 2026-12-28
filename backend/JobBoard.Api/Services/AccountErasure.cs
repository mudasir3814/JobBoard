using JobBoard.Api.Data;
using JobBoard.Api.DTOs;
using JobBoard.Api.Entities;
using JobBoard.Api.Interfaces;
using JobBoard.Api.FileStorage;
using Microsoft.EntityFrameworkCore;

namespace JobBoard.Api.Services;

public sealed partial class Moderation
{
    private void Queue(string? key)
    {
        if(key!=null) db.PendingFiles.Add(new(){StorageKey=key});
    }

    public async Task Erase(Guid id)
    {
        await using var tx=await db.Database.BeginTransactionAsync();
        var (user,_)=await Lock(id);
        var now=clock.GetUtcNow();
        // Lock affected rows in a stable order even if both parties are being erased.
        var jobs=await db.Jobs.FromSqlInterpolated(
            $"""SELECT * FROM "Jobs" WHERE "CompanyId"={id} ORDER BY "Id" FOR UPDATE""").ToListAsync();
        var keys=jobs.Select(j=>j.Id).ToArray();
        var affected=await db.Applications.Where(a=>a.CandidateId==id || keys.Contains(a.JobId))
            .OrderBy(a=>a.Id).ToListAsync();
        foreach(var a in affected)
        {
            if(a.AnonymizedAt!=null) { db.Applications.Remove(a); continue; }
            Queue(a.ResumeKey);
            a.ResumeKey=a.CoverLetter=null;
            a.HistoryRef=Guid.NewGuid();
            a.AnonymizedAt=now;
            a.CreatedAt=Availability.Midnight(Availability.Today(a.CreatedAt));
        }
        var touched=await db.SavedJobs.Where(x=>x.CandidateId==id).Select(x=>x.JobId).ToListAsync();
        touched.AddRange(keys);
        touched.AddRange(affected.Select(a=>a.JobId));
        await db.SavedJobs.Where(x=>x.CandidateId==id).ExecuteDeleteAsync();
        foreach(var j in jobs)
        {
            j.ErasedAt=now;
            j.State="Deleted";
            j.Title=j.Description=j.Location=j.JobType=null;
            j.MaxSalary=j.MinSalary=null;
            j.RequiredSkills=null;
            j.CategoryId=null;
            j.DeadlineDate=null;
            j.PostedAt=j.RemovedAt=j.ClosedAt=null;
        }
        if(await db.Candidates.FindAsync(id) is {} candidate)
        {
            Queue(candidate.ResumeKey);
            candidate.FullName=candidate.Headline=candidate.Education=candidate.Experience=candidate.ResumeKey=null;
            candidate.Skills=[];
        }
        if(await db.Companies.FindAsync(id) is {} company)
        {
            Queue(company.LogoKey);
            company.Name=company.Description=company.Website=company.Location=company.LogoKey=null;
        }
        await db.UserClaims.Where(x=>x.UserId==id).ExecuteDeleteAsync();
        await db.UserLogins.Where(x=>x.UserId==id).ExecuteDeleteAsync();
        await db.UserTokens.Where(x=>x.UserId==id).ExecuteDeleteAsync();
        await db.UserRoles.Where(x=>x.UserId==id).ExecuteDeleteAsync();
        user.State="Deleted";
        user.SessionVersion++;
        user.Email=user.NormalizedEmail=user.UserName=user.NormalizedUserName=user.PhoneNumber=null;
        user.PasswordHash=user.SecurityStamp=user.ConcurrencyStamp=null;
        user.LockoutEnd=null;
        user.LockoutEnabled=user.PhoneNumberConfirmed=user.EmailConfirmed=user.TwoFactorEnabled=false;
        user.AccessFailedCount=0;
        await db.SaveChangesAsync();
        await Prune(db,touched,affected.Select(a=>a.CandidateId).Append(id));
        await tx.CommitAsync();
        await Cleanup.Retry(provider,false);
    }

    internal static async Task Prune(JobBoardContext db,List<Guid> touched,IEnumerable<Guid> users)
    {
        var targets=await db.Jobs.Where(j=>touched.Contains(j.Id)).Select(j=>j.CompanyId).ToListAsync();
        targets.AddRange(users);
        await db.Jobs.Where(j=>touched.Contains(j.Id) && j.ErasedAt!=null && !db.Applications.Any(a=>a.JobId==j.Id)
            && !db.SavedJobs.Any(s=>s.JobId==j.Id)).ExecuteDeleteAsync();
        var deleted=db.Users.Where(u=>targets.Contains(u.Id) && u.State=="Deleted");
        await db.Companies.Where(c=>deleted.Any(u=>u.Id==c.UserId)
            && !db.Jobs.Any(j=>j.CompanyId==c.UserId)).ExecuteDeleteAsync();
        await db.Candidates.Where(c=>deleted.Any(u=>u.Id==c.UserId)
            && !db.Applications.Any(a=>a.CandidateId==c.UserId)).ExecuteDeleteAsync();
        await deleted.Where(u=>!db.Candidates.Any(c=>c.UserId==u.Id)
            && !db.Companies.Any(c=>c.UserId==u.Id)).ExecuteDeleteAsync();
    }
}
