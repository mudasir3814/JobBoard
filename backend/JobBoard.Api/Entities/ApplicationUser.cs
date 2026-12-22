namespace JobBoard.Api.Entities;

public sealed class ApplicationUser : Microsoft.AspNetCore.Identity.IdentityUser<Guid>, IAudited
{
    public string State { get; set; } = "Active";
    public long SessionVersion { get; set; }
    public DateTimeOffset CreatedAt { get; set; }
    public DateTimeOffset UpdatedAt { get; set; }
    public long Version { get; set; }
}
