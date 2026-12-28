using JobBoard.Api.Services;
namespace JobBoard.Api.DTOs;

public record UserPage(Account[] Items,int Page,int PageSize,int Total);

public sealed class PageRequest
{
    public int Page {get;set;}=1;
    public int PageSize {get;set;}=12;
    public int Clamp(int total)
    {
        if(Page<1 || PageSize is <1 or >100) throw new BoardError(400,"invalid","Invalid pagination.");
        return Math.Min(Page,1+Math.Max(0,total-1)/PageSize);
    }

    public static async Task<Guid> Target(HttpRequest request,Guid id)
    {
        // HTTP/2 can permit a body even for an empty PUT. Inspect at most one byte.
        var possible=request.HttpContext.Features
            .Get<Microsoft.AspNetCore.Http.Features.IHttpRequestBodyDetectionFeature>()?.CanHaveBody==true;
        if(id==Guid.Empty || request.Query.Count!=0 || request.ContentLength>0 ||
            (possible && await request.Body.ReadAsync(new byte[1],request.HttpContext.RequestAborted)>0))
            throw new BoardError(400,"invalid","Expected only a resource identifier.");
        return id;
    }
}
