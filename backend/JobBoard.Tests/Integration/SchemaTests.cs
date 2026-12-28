using JobBoard.Api.Entities;
using JobBoard.Tests.Fixtures;
using Microsoft.EntityFrameworkCore;
using Npgsql;

namespace JobBoard.Tests.Integration;

public class SchemaTests
{
    [Fact]
    public async Task RejectsReferencedCategoryDeletion()
    {
        var ct = TestContext.Current.CancellationToken;
        await using var db = await TestDatabaseGuard.OpenAsync();
        await using var transaction = await db.Database.BeginTransactionAsync(ct);
        var seed = new SchemaSeed();
        await seed.PopulateAsync(db, 1, ct);
        var id = seed.Category;
        var fk = await Assert.ThrowsAsync<PostgresException>(() =>
            db.Database.ExecuteSqlInterpolatedAsync($"DELETE FROM \"Categories\" WHERE \"Id\" = {id}", ct));
        Assert.Equal("23503", fk.SqlState);
    }

    [Fact]
    public async Task AccountCannotClaimTwoRoles()
    {
        var ct = TestContext.Current.CancellationToken;
        await using var db = await TestDatabaseGuard.OpenAsync();
        await using var transaction = await db.Database.BeginTransactionAsync(ct);
        var seed = new SchemaSeed();
        await seed.PopulateAsync(db, 1, ct);
        foreach (var name in new[] { "Example1", "Example2" })
        {
            var role = new Microsoft.AspNetCore.Identity.IdentityRole<Guid>(name) { Id = Guid.NewGuid() };
            db.Roles.Add(role);
            db.UserRoles.Add(new() { RoleId = role.Id, UserId = seed.Candidate });
        }
        var error = await Assert.ThrowsAsync<DbUpdateException>(() => db.SaveChangesAsync(ct));
        Assert.Equal("IX_AspNetUserRoles_UserId", Assert.IsType<PostgresException>(error.InnerException).ConstraintName);
    }

    [Theory]
    [InlineData("apply", "23505", "IX_Applications_CandidateId_JobId")]
    [InlineData("save", "23505", "IX_SavedJobs_CandidateId_JobId")]
    [InlineData("negative", "23514", "job_salary")]
    [InlineData("inverted", "23514", "job_salary")]
    [InlineData("missing", "23514", "job_category")]
    [InlineData("deleted", "23514", "job_category")]
    [InlineData("foreign", "23503", "FK_Jobs_Categories_CategoryId")]
    [InlineData("duplicate email", "23505", "EmailIndex")]
    [InlineData("type", "23514", "job_terms")]
    [InlineData("decision", "23514", "decision")]
    public async Task RejectsInvalidRecord(string example, string sqlState, string constraint)
    {
        var ct = TestContext.Current.CancellationToken;
        await using var db = await TestDatabaseGuard.OpenAsync();
        await using var transaction = await db.Database.BeginTransactionAsync(ct);
        var seed = new SchemaSeed();
        await seed.PopulateAsync(db, 1, ct);
        var job = seed.Posting();
        switch (example)
        {
            case "apply": db.Add(seed.Submission()); break;
            case "save": db.Add(seed.Bookmark()); break;
            case "negative": job.MinSalary = -1; db.Add(job); break;
            case "inverted": job.MinSalary = 90000; db.Add(job); break;
            case "missing": job.CategoryId = null; db.Add(job); break;
            case "deleted": job.State = "Deleted"; job.CategoryId = null; db.Add(job); break;
            case "foreign": job.CategoryId = Guid.NewGuid(); db.Add(job); break;
            case "duplicate email":
                db.Add(new ApplicationUser { Id = Guid.NewGuid(), NormalizedEmail = $"{seed.Candidate:N}@FIXTURE.INVALID", NormalizedUserName = "SECOND" });
                break;
            case "type": job.JobType = "other"; db.Add(job); break;
            case "decision": db.Applications.Local.Single().Status = "other"; break;
        }
        var error = await Assert.ThrowsAsync<DbUpdateException>(() => db.SaveChangesAsync(ct));
        var pg = Assert.IsType<PostgresException>(error.InnerException);
        Assert.Equal(sqlState, pg.SqlState);
        Assert.Equal(constraint, pg.ConstraintName);
    }

    [Fact]
    public async Task FixtureIsRepeatableAndTombstoneKeepsBothLinks()
    {
        var ct = TestContext.Current.CancellationToken;
        await using var db = await TestDatabaseGuard.OpenAsync();
        await using var transaction = await db.Database.BeginTransactionAsync(ct);
        var seed = new SchemaSeed();
        await seed.PopulateAsync(db, 2, ct);
        await seed.PopulateAsync(db, 2, ct);
        Assert.Equal(2, await db.Jobs.CountAsync(x => x.CompanyId == seed.Employer, ct));
        var second = db.Jobs.Local.Single(x => x.Id != seed.Vacancy);
        second.MaxSalary = second.MinSalary;
        var other = seed.Submission();
        other.JobId = second.Id;
        db.Add(other);
        db.Add(new SavedJob { JobId = second.Id, CandidateId = seed.Candidate });
        var job = db.Jobs.Local.Single(x => x.Id == seed.Vacancy);
        job.State = "Deleted";
        job.ErasedAt = DateTimeOffset.UtcNow;
        job.CategoryId = null;
        job.Title = job.Location = job.Description = job.JobType = null;
        job.MinSalary = job.MaxSalary = null;
        job.PostedAt = null;
        job.RequiredSkills = null;
        job.DeadlineDate = null;
        await db.SaveChangesAsync(ct);
        db.ChangeTracker.Clear();
        Assert.Equal(2L, (await db.Jobs.SingleAsync(x => x.Id == seed.Vacancy, ct)).Version);
        Assert.True(await db.SavedJobs.AnyAsync(x => x.JobId == seed.Vacancy, ct));
        Assert.True(await db.Applications.AnyAsync(x => x.JobId == seed.Vacancy, ct));
    }
}
