using JobBoard.Api.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace JobBoard.Api.Data;

internal static class ModelConfiguration
{
    public static void Configure(ModelBuilder model)
    {
        model.HasPostgresExtension("pg_trgm");
        var user = model.Entity<ApplicationUser>();
        user.HasIndex(x => x.NormalizedEmail).IsUnique();
        user.ToTable("AspNetUsers", t => t.HasCheckConstraint("account_state", """
            "State" IN ('Active','Suspended','Deleted') AND "SessionVersion" >= 0 AND
            (("State" = 'Deleted' AND "Email" IS NULL AND "NormalizedEmail" IS NULL
              AND "UserName" IS NULL AND "NormalizedUserName" IS NULL AND "PasswordHash" IS NULL
              AND "PhoneNumber" IS NULL AND "SecurityStamp" IS NULL)
             OR ("State" <> 'Deleted' AND "NormalizedEmail" IS NOT NULL AND "NormalizedUserName" IS NOT NULL))
            """));
        model.Entity<IdentityUserRole<Guid>>().HasIndex(x => x.UserId).IsUnique();

        var company = model.Entity<CompanyProfile>();
        company.HasKey(x => x.UserId);
        company.HasOne<ApplicationUser>().WithOne().HasForeignKey<CompanyProfile>(x => x.UserId);
        company.HasIndex(x => x.LogoKey).IsUnique();
        company.HasIndex(x => x.Name).HasMethod("gin").HasOperators("gin_trgm_ops");
        company.ToTable(t => t.HasCheckConstraint("company_content", """
            ("Name" IS NULL AND "Description" IS NULL AND "Location" IS NULL
             AND "Website" IS NULL AND "LogoKey" IS NULL)
            OR (coalesce(trim("Name"),'') <> '' AND coalesce(trim("Description"),'') <> ''
             AND coalesce(trim("Location"),'') <> '' AND ("Website" IS NULL OR "Website" ~* '^https?://[^/ ]+'))
            """));
        var candidate = model.Entity<CandidateProfile>();
        candidate.HasKey(x => x.UserId);
        candidate.HasOne<ApplicationUser>().WithOne().HasForeignKey<CandidateProfile>(x => x.UserId);
        candidate.HasIndex(x => x.ResumeKey).IsUnique();
        candidate.Property(x => x.Skills).HasDefaultValueSql("ARRAY[]::text[]");
        var category = model.Entity<JobCategory>();
        category.HasIndex(x => x.NormalizedName).IsUnique();
        category.ToTable(t => t.HasCheckConstraint("category_name", """
            trim("Name") <> '' AND trim("NormalizedName") <> ''
            """));

        var job = model.Entity<Job>();
        job.HasOne<CompanyProfile>().WithMany().HasForeignKey(x => x.CompanyId);
        job.HasOne<JobCategory>().WithMany().HasForeignKey(x => x.CategoryId);
        job.Property(x => x.MinSalary).HasPrecision(14, 2);
        job.Property(x => x.MaxSalary).HasPrecision(14, 2);
        job.ToTable(t =>
        {
            t.HasCheckConstraint("job_state", """
                "State" IN ('Open','Closed','Deleted','Removed')
                """);
            t.HasCheckConstraint("job_category", """
                ("ErasedAt" IS NULL AND "CategoryId" IS NOT NULL)
                OR ("ErasedAt" IS NOT NULL AND "State" = 'Deleted' AND "CategoryId" IS NULL)
                """);
            t.HasCheckConstraint("job_salary", """
                ("ErasedAt" IS NOT NULL AND "MinSalary" IS NULL AND "MaxSalary" IS NULL)
                OR ("ErasedAt" IS NULL AND "MinSalary" IS NOT NULL AND "MaxSalary" IS NOT NULL
                  AND "MinSalary" >= 0 AND "MaxSalary" >= "MinSalary" AND "MaxSalary" <> 'NaN'::numeric)
                """);
            t.HasCheckConstraint("job_terms", """
                ("ErasedAt" IS NULL AND coalesce(trim("Title"),'') <> ''
                 AND coalesce(trim("Description"),'') <> '' AND coalesce(trim("Location"),'') <> ''
                 AND "JobType" IS NOT NULL AND "JobType" IN ('full-time','part-time','internship','remote')
                 AND "DeadlineDate" IS NOT NULL AND "PostedAt" IS NOT NULL
                 AND coalesce(cardinality("RequiredSkills"),0) > 0)
                OR ("ErasedAt" IS NOT NULL AND "Title" IS NULL AND "Description" IS NULL
                 AND "Location" IS NULL AND "JobType" IS NULL AND "DeadlineDate" IS NULL
                 AND "RequiredSkills" IS NULL AND "PostedAt" IS NULL AND "ClosedAt" IS NULL AND "RemovedAt" IS NULL)
                """);
        });
        const string open = "\"State\" = 'Open'";
        job.HasIndex(x => new { x.CompanyId, x.PostedAt });
        job.HasIndex(x => new { x.PostedAt, x.Id }).IsDescending(true, false).HasFilter(open);
        job.HasIndex(x => new { x.MaxSalary, x.Id }).IsDescending(true, false).HasFilter(open);
        job.HasIndex(x => new { x.DeadlineDate, x.Id }).HasFilter(open);
        job.HasIndex(x => new { x.CategoryId, x.Location, x.JobType }).HasFilter(open);
        job.HasIndex(x => x.Title).HasMethod("gin").HasOperators("gin_trgm_ops");
        job.HasIndex(x => x.Description).HasMethod("gin").HasOperators("gin_trgm_ops");

        var application = model.Entity<JobApplication>();
        application.HasOne<CandidateProfile>().WithMany().HasForeignKey(x => x.CandidateId);
        application.HasOne<Job>().WithMany().HasForeignKey(x => x.JobId);
        application.HasIndex(x => new { x.CandidateId, x.JobId }).IsUnique();
        application.HasIndex(x => new { x.JobId, x.Status });
        application.HasIndex(x => new { x.CandidateId, x.CreatedAt });
        application.HasIndex(x => x.HistoryRef).IsUnique();
        application.HasIndex(x => x.ResumeKey).IsUnique();
        application.Property(x => x.Status).HasDefaultValue("Pending");
        application.ToTable(t =>
        {
            t.HasCheckConstraint("decision", """
                "Status" IN ('Pending','Shortlisted','Hired','Rejected','Withdrawn')
                """);
            t.HasCheckConstraint("snapshot", """
                ("AnonymizedAt" IS NULL AND "HistoryRef" IS NULL AND coalesce(trim("CoverLetter"),'') <> ''
                 AND coalesce(trim("ResumeKey"),'') <> '')
                OR ("AnonymizedAt" IS NOT NULL AND "HistoryRef" IS NOT NULL AND "CoverLetter" IS NULL AND "ResumeKey" IS NULL)
                """);
        });
        var save = model.Entity<SavedJob>();
        save.HasOne<CandidateProfile>().WithMany().HasForeignKey(x => x.CandidateId);
        save.HasOne<Job>().WithMany().HasForeignKey(x => x.JobId);
        save.HasIndex(x => new { x.CandidateId, x.JobId }).IsUnique();
        save.HasIndex(x => new { x.CandidateId, x.CreatedAt });
        model.Entity<PendingFileRemoval>().HasIndex(x => x.StorageKey).IsUnique();

        foreach (var entity in model.Model.GetEntityTypes())
        {
            foreach (var fk in entity.GetForeignKeys()) fk.DeleteBehavior = DeleteBehavior.Restrict;
            if (typeof(IAudited).IsAssignableFrom(entity.ClrType))
                model.Entity(entity.ClrType).Property<long>(nameof(IAudited.Version)).IsConcurrencyToken();
        }
    }
}
