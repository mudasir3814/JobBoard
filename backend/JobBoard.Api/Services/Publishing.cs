using JobBoard.Api.Data;
using JobBoard.Api.DTOs;
using JobBoard.Api.Entities;
using JobBoard.Api.Interfaces;
using JobBoard.Api.Validation;
using Microsoft.EntityFrameworkCore;

namespace JobBoard.Api.Services;

public sealed partial class JobManagement(JobBoardContext db, TimeProvider clock) : IJobManagementService
{
    private async Task Apply(Job job, Terms input)
    {
        var valid = await db.Categories.AnyAsync(c => c.Id == input.CategoryId);
        var now = clock.GetUtcNow();
        JobTerms.Validate(input,valid,now);
        job.PostedAt ??= now;
        job.Title = input.Title.Trim();
        job.Description = input.Description.Trim();
        job.CategoryId = input.CategoryId;
        job.Location = input.Location.Trim();
        job.JobType = input.JobType;
        job.MinSalary = input.MinSalary;
        job.MaxSalary = input.MaxSalary;
        job.RequiredSkills = input.RequiredSkills.Select(s=>s.Trim()).ToArray();
        job.DeadlineDate = input.DeadlineDate;
    }

    public async Task<Managed> Publish(Guid owner, long session, Terms terms)
    {
        await using var tx = await db.Database.BeginTransactionAsync();
        JobTerms.RequireCompany(await LockOwner(owner,session));
        var job = new Job { CompanyId=owner };
        await Apply(job,terms);
        db.Jobs.Add(job);
        await db.SaveChangesAsync();
        var result = await Detail(owner,job.Id);
        await tx.CommitAsync();
        return result;
    }

    public async Task<Managed> Edit(Guid owner, long session, Guid id, string tag, Terms terms)
    {
        await using var tx = await db.Database.BeginTransactionAsync();
        var company = await LockOwner(owner,session);
        var job = await LockJob(owner,id,tag,true);
        JobTerms.RequireCompany(company);
        await Apply(job,terms);
        await db.SaveChangesAsync();
        var result = await Detail(owner,id);
        await tx.CommitAsync();
        return result;
    }
}
