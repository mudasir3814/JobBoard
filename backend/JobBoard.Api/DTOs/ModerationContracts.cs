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

    public static Guid Target(HttpRequest request,Guid id)
    {
        if(id==Guid.Empty || request.Query.Count!=0 || request.ContentLength>0 ||
            request.HttpContext.Features.Get<Microsoft.AspNetCore.Http.Features.IHttpRequestBodyDetectionFeature>()?.CanHaveBody==true)
            throw new BoardError(400,"invalid","Expected only a resource identifier.");
        return id;
    }
}
