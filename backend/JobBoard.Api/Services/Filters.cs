using JobBoard.Api.DTOs;

namespace JobBoard.Api.Services;

public sealed partial class JobDiscovery
{
    private static IQueryable<PublicJob> Filter(IQueryable<PublicJob> jobs,DiscoveryQuery q)
    {
        if (q.CategoryId.HasValue) jobs=jobs.Where(j=>j.CategoryId==q.CategoryId);
        if (!string.IsNullOrWhiteSpace(q.Location))
        {
            var location=q.Location.Trim().ToLowerInvariant();
            jobs=jobs.Where(j=>j.Location.ToLower()==location);
        }
        if (q.JobType!=null) jobs=jobs.Where(j=>j.JobType==q.JobType);
        if (q.MinSalary.HasValue) jobs=jobs.Where(j=>j.MaxSalary>=q.MinSalary);
        if (q.MaxSalary.HasValue) jobs=jobs.Where(j=>j.MinSalary<=q.MaxSalary);
        if (q.PostedFrom is DateOnly from && from>DateOnly.MinValue)
        {
            var start=Availability.Midnight(from);
            jobs=jobs.Where(j=>j.PostedAt>=start);
        }
        if (q.PostedTo is DateOnly to && to<DateOnly.MaxValue)
        {
            var end=Availability.Midnight(to.AddDays(1));
            jobs=jobs.Where(j=>j.PostedAt<end);
        }
        return jobs;
    }
}
