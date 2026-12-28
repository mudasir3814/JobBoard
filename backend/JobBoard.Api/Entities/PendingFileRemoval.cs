namespace JobBoard.Api.Entities;

public sealed class PendingFileRemoval : IAudited
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public required string StorageKey { get; set; }
    public int Attempts { get; set; }
    public DateTimeOffset CreatedAt { get; set; }
    public DateTimeOffset UpdatedAt { get; set; }
    public long Version { get; set; }
}
