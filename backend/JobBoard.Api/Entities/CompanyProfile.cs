namespace JobBoard.Api.Entities;

public sealed class CompanyProfile : IAudited
{
    public Guid UserId { get; set; }
    public string? Name { get; set; }
    public string? Description { get; set; }
    public string? Location { get; set; }
    public string? Website { get; set; }
    public string? LogoKey { get; set; }
    public DateTimeOffset CreatedAt { get; set; }
    public DateTimeOffset UpdatedAt { get; set; }
    public long Version { get; set; }
}
