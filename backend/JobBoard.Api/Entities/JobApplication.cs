namespace JobBoard.Api.Entities;

public sealed class JobApplication : IAudited
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid CandidateId { get; set; }
    public Guid JobId { get; set; }
    public string? CoverLetter { get; set; }
    public string? ResumeKey { get; set; }
    public string Status { get; set; } = "Pending";
    public Guid? HistoryRef { get; set; }
    public DateTimeOffset? AnonymizedAt { get; set; }
    public DateTimeOffset CreatedAt { get; set; }
    public DateTimeOffset UpdatedAt { get; set; }
    public long Version { get; set; }
}
