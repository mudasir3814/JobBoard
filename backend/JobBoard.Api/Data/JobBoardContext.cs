using JobBoard.Api.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace JobBoard.Api.Data;

public sealed class JobBoardContext(DbContextOptions<JobBoardContext> options, TimeProvider clock)
    : IdentityDbContext<ApplicationUser, IdentityRole<Guid>, Guid>(options)
{
    public DbSet<CompanyProfile> Companies => Set<CompanyProfile>();
    public DbSet<CandidateProfile> Candidates => Set<CandidateProfile>();
    public DbSet<JobCategory> Categories => Set<JobCategory>();
    public DbSet<Job> Jobs => Set<Job>();
    public DbSet<JobApplication> Applications => Set<JobApplication>();
    public DbSet<SavedJob> SavedJobs => Set<SavedJob>();
    public DbSet<PendingFileRemoval> PendingFiles => Set<PendingFileRemoval>();

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);
        ModelConfiguration.Configure(builder);
    }

    private void Stamp()
    {
        var now = clock.GetUtcNow();
        foreach (var entry in ChangeTracker.Entries<IAudited>())
        {
            if (entry.State is not (EntityState.Added or EntityState.Modified)) continue;
            if (entry.State == EntityState.Added) entry.Entity.CreatedAt = now;
            entry.Entity.UpdatedAt = now;
            entry.Entity.Version = entry.State == EntityState.Added ? 1 :
                entry.Property(x => x.Version).OriginalValue + 1;
        }
    }

    public override int SaveChanges(bool acceptAllChangesOnSuccess)
    {
        Stamp();
        return base.SaveChanges(acceptAllChangesOnSuccess);
    }

    public override Task<int> SaveChangesAsync(bool acceptAllChangesOnSuccess, CancellationToken token = default)
    {
        Stamp();
        return base.SaveChangesAsync(acceptAllChangesOnSuccess, token);
    }
}
