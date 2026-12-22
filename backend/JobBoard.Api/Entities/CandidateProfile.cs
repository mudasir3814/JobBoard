namespace JobBoard.Api.Entities;

public sealed class CandidateProfile : IAudited
{
    public Guid UserId { get; set; }
    public string? FullName { get; set; }
    public string? Headline { get; set; }
    public string[] Skills { get; set; } = [];
    public string? Education { get; set; }
    public string? Experience { get; set; }
    public string? ResumeKey { get; set; }
    public DateTimeOffset CreatedAt { get; set; }
    public DateTimeOffset UpdatedAt { get; set; }
    public long Version { get; set; }
}
