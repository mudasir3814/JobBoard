namespace JobBoard.Api.DTOs;

public record Saved(Guid JobId,string Availability,PublicJob? Job);
public record SavedPage(Saved[] Items,int Page,int PageSize,int Total);
