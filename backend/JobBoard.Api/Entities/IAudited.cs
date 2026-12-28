namespace JobBoard.Api.Entities;

public interface IAudited
{
    DateTimeOffset CreatedAt { get; set; }
    DateTimeOffset UpdatedAt { get; set; }
    long Version { get; set; }
}
