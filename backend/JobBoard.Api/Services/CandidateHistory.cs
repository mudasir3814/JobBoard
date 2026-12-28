using JobBoard.Api.DTOs;
using JobBoard.Api.Entities;
using Microsoft.EntityFrameworkCore;

namespace JobBoard.Api.Services;

public sealed partial class Applications
{
    private static bool Frozen(Job job,string state) =>
        job.State is "Deleted" or "Removed" || state!="Active";

    private ApplicationView View(JobApplication a,Job j,string state) =>
        new(a.Id,j.Id,j.Title,a.Status,a.CreatedAt,Availability.For(state,j.State,j.DeadlineDate!.Value,
            clock.GetUtcNow()),Frozen(j,state),a.Version.ToString());

    private static AnonymousHistory Anonymous(JobApplication row) =>
        new(row.HistoryRef ?? throw Missing(),row.Status,Availability.Today(row.CreatedAt));

    private IQueryable<HistoryRow> Rows() =>
        from a in db.Applications.AsNoTracking()
        join j in db.Jobs on a.JobId equals j.Id
        join e in db.Users on j.CompanyId equals e.Id
        join c in db.Users on a.CandidateId equals c.Id
        join p in db.Candidates on c.Id equals p.UserId
        select new HistoryRow { Entry=a, Job=j, Employer=e.State, Candidate=c.State, Profile=p };

    private sealed class HistoryRow
    {
        public required JobApplication Entry {get;init;}
        public required Job Job {get;init;}
        public required CandidateProfile Profile {get;init;}
        public required string Employer {get;init;}
        public required string Candidate {get;init;}
        public bool Erased => Entry.AnonymizedAt!=null || Candidate=="Deleted" || Employer=="Deleted";
    }

    private async Task<HistoryPage<T>> Page<T>(IQueryable<HistoryRow> query,int page,int pageSize,Func<HistoryRow,T> map)
    {
        if(page<1 || pageSize is <1 or >100) throw new BoardError(400,"invalid","Invalid page or page size.");
        await using var tx=await db.Database.BeginTransactionAsync(System.Data.IsolationLevel.RepeatableRead);
        var total=await query.CountAsync();
        page=Math.Min(page,1+Math.Max(0,total-1)/pageSize);
        var rows=await query.OrderByDescending(r=>r.Entry.CreatedAt).ThenBy(r=>r.Entry.Id)
            .Skip((page-1)*pageSize).Take(pageSize).ToArrayAsync();
        await tx.CommitAsync();
        return new(rows.Select(map).ToArray(),page,pageSize,total);
    }

    public Task<HistoryPage<ICandidateRow>> History(Guid candidate,int page,int pageSize) =>
        Page<ICandidateRow>(Rows().Where(x=>x.Entry.CandidateId==candidate),page,pageSize,
            x=>x.Erased ? Anonymous(x.Entry) : View(x.Entry,x.Job,x.Employer));

    private async Task<ApplicationView> Change(Guid actor,long session,Guid id,string tag,
        bool employerAction,Func<string,string> transition)
    {
        var target=await Rows().Where(x=>x.Entry.Id==id && x.Entry.AnonymizedAt==null &&
            (employerAction ? x.Job.CompanyId==actor : x.Entry.CandidateId==actor))
            .Select(x=>new {x.Entry.CandidateId,x.Job.CompanyId,x.Entry.JobId}).SingleOrDefaultAsync() ?? throw Missing();
        await using var tx=await db.Database.BeginTransactionAsync();
        var (_,job,state)=await Lock(target.CandidateId,target.CompanyId,target.JobId,actor,session);
        var row=await db.Applications.FromSqlInterpolated(
            $"""SELECT * FROM "Applications" WHERE "Id"={id} FOR UPDATE""").SingleOrDefaultAsync();
        if(row==null || row.AnonymizedAt!=null || row.CandidateId!=target.CandidateId || row.JobId!=job.Id)
            throw Missing();
        if(Frozen(job,state)) throw new BoardError(409,"read_only","Application history is read-only.");
        if(string.IsNullOrEmpty(tag)) throw new BoardError(428,"version_required","Load the current application first.");
        if(tag!=$"\"{row.Version}\"") throw new BoardError(409,"stale_version","Application changed. Review the latest status.");
        row.Status=transition(row.Status);
        await db.SaveChangesAsync();
        await tx.CommitAsync();
        return View(row,job,state);
    }

    public Task<ApplicationView> Withdraw(Guid candidate,long session,Guid id,string tag) =>
        Change(candidate,session,id,tag,false,status=>status=="Pending" ? "Withdrawn" :
            throw new BoardError(409,"invalid_transition","Only pending applications can be withdrawn."));
}
