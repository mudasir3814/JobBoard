using JobBoard.Api.Data;
using JobBoard.Api.Entities;
using Microsoft.EntityFrameworkCore;

namespace JobBoard.Tests.Fixtures;

internal sealed class SchemaSeed
{
    public Guid Candidate { get; } = Guid.NewGuid();
    public Guid Employer { get; } = Guid.NewGuid();
    public Guid Category { get; } = Guid.NewGuid();
    public Guid Vacancy { get; } = Guid.NewGuid();

    private static ApplicationUser FixtureUser(Guid id) => new()
    {
        Id = id, NormalizedEmail = $"{id:N}@FIXTURE.INVALID", NormalizedUserName = id.ToString("N")
    };

    public Job Posting(Guid? id = null) => new()
    {
        Id = id ?? Guid.NewGuid(), CompanyId = Employer, CategoryId = Category,
        Title = "Fixture", Description = "Synthetic vacancy", Location = "Karachi",
        JobType = "internship", MinSalary = 0, MaxSalary = 80000,
        RequiredSkills = ["Writing"], PostedAt = new DateTimeOffset(2026, 1, 1, 0, 0, 0, TimeSpan.Zero),
        DeadlineDate = new DateOnly(2026, 3, 1)
    };

    public JobApplication Submission() => new()
    {
        JobId = Vacancy, CandidateId = Candidate, CoverLetter = "Fixture", ResumeKey = Guid.NewGuid().ToString("N")
    };

    public SavedJob Bookmark() => new() { CandidateId = Candidate, JobId = Vacancy };

    public async Task PopulateAsync(JobBoardContext db, int count, CancellationToken ct)
    {
        if (count < 1 || db.Database.CurrentTransaction is null)
            throw new InvalidOperationException("Fixture requires a rollback transaction.");
        await LocalDatabase.VerifyAsync(db, "Testing");
        if (await db.Jobs.AnyAsync(x => x.Id == Vacancy, ct)) return;
        db.AddRange(FixtureUser(Employer), FixtureUser(Candidate),
            new CandidateProfile { UserId = Candidate },
            new CompanyProfile { UserId = Employer, Name = "Sample", Description = "Fixture", Location = "Karachi" },
            new JobCategory { Id = Category, Name = "Design", NormalizedName = Category.ToString("N") },
            Posting(Vacancy), Submission(), Bookmark());
        for (int i = 1; i < count; i++) db.Add(Posting());
        await db.SaveChangesAsync(ct);
    }
}
