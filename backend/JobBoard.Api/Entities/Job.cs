namespace JobBoard.Api.Entities;

public sealed class Job : IAudited
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid CompanyId { get; set; }
    // Business fields may be cleared only by account erasure.
    public Guid? CategoryId { get; set; }
    public DateTimeOffset? ErasedAt { get; set; }
    public string? Title { get; set; }
    public string? Description { get; set; }
    public string? Location { get; set; }
    public string? JobType { get; set; }
    public decimal? MinSalary { get; set; }
    public decimal? MaxSalary { get; set; }
    public string[]? RequiredSkills { get; set; }
    public DateOnly? DeadlineDate { get; set; }
    public DateTimeOffset? PostedAt { get; set; }
    public string State { get; set; } = "Open";
    public DateTimeOffset? ClosedAt { get; set; }
    public DateTimeOffset? RemovedAt { get; set; }
    public DateTimeOffset CreatedAt { get; set; }
    public DateTimeOffset UpdatedAt { get; set; }
    public long Version { get; set; }
}
