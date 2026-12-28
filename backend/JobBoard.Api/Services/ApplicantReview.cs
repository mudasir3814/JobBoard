using JobBoard.Api.DTOs;
using JobBoard.Api.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace JobBoard.Api.Services;

public sealed partial class Applications : IApplicantReviewService
{
    public async Task<HistoryPage<IApplicantRow>> Applicants(Guid owner,Guid? job,int page,int pageSize)
    {
        var query=Rows().Where(r=>r.Job.CompanyId==owner);
        if(job.HasValue)
        {
            if(!await db.Jobs.AnyAsync(j=>j.CompanyId==owner && j.Id==job && j.ErasedAt==null))
                throw Missing();
            query=query.Where(r=>r.Job.Id==job);
        }
        return await Page<IApplicantRow>(query,page,pageSize,r=>r.Erased ? Anonymous(r.Entry) :
            new ApplicantSummary(r.Entry.Id,r.Job.Id,r.Job.Title!,r.Profile.FullName,r.Entry.Status,
                r.Entry.CreatedAt,Frozen(r.Job,r.Employer),r.Entry.Version.ToString()));
    }

    public async Task<Review> Detail(Guid owner,Guid id)
    {
        var row=await Rows().SingleOrDefaultAsync(x=>x.Entry.Id==id && x.Job.CompanyId==owner);
        if(row==null || row.Erased) throw Missing();
        var item=View(row.Entry,row.Job,row.Employer);
        var p=row.Profile;
        var candidate=new CandidateView(p.FullName,p.Headline,p.Skills,p.Education,p.Experience,
            p.ResumeKey!=null,p.Version.ToString());
        return new(item.Id,item.JobId,item.Title,item.Status,item.SubmittedAt,item.Availability,item.ReadOnly,
            item.Version,candidate,row.Entry.CoverLetter,row.Entry.ResumeKey!=null);
    }

    public async Task<byte[]> Download(Account actor,Guid id)
    {
        var key=await Rows().Where(x=>x.Entry.Id==id && x.Entry.AnonymizedAt==null &&
            x.Employer!="Deleted" && x.Candidate!="Deleted" &&
            ((actor.Role=="Candidate" && x.Entry.CandidateId==actor.Id) ||
             (actor.Role=="Employer" && x.Job.CompanyId==actor.Id && x.Employer=="Active")))
            .Select(x=>x.Entry.ResumeKey).SingleOrDefaultAsync() ?? throw Missing();
        return await snapshots.Read(key);
    }
}
