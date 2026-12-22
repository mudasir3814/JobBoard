using Microsoft.AspNetCore.Mvc;

namespace JobBoard.Api.Middleware;

public sealed class ProblemMiddleware(RequestDelegate next, ILogger<ProblemMiddleware> logger)
{
    public static ProblemDetails Problem(HttpContext http, int status, string code, string title)
    {
        return new ProblemDetails
        {
            Status = status, Title = title, Type = "urn:jobboard:problem:" + code,
            Extensions = { ["traceId"] = http.TraceIdentifier, ["code"] = code }
        };
    }

    public async Task InvokeAsync(HttpContext http)
    {
        var started = System.Diagnostics.Stopwatch.GetTimestamp();
        try { await next(http); }
        catch (OperationCanceledException) when (http.RequestAborted.IsCancellationRequested) { throw; }
        catch (BadHttpRequestException error) when (!http.Response.HasStarted && error.StatusCode == 413)
        {
            await Results.Problem(Problem(http,413,"too_large","Request exceeds the size limit.")).ExecuteAsync(http);
        }
        catch (Services.BoardError error) when (!http.Response.HasStarted)
        {
            var problem = Problem(http, error.Status, error.Code, error.Message);
            if (error.Errors != null) problem.Extensions["errors"] = error.Errors;
            await Results.Problem(problem).ExecuteAsync(http);
        }
        catch (Exception error) when (!http.Response.HasStarted)
        {
            logger.LogError("Request {TraceId} failed with {Kind}", http.TraceIdentifier, error.GetType().Name);
            await Results.Problem(Problem(http, 500, "unexpected", "Unexpected server error")).ExecuteAsync(http);
        }
        finally
        {
            logger.LogInformation("Request {TraceId} returned {Status} in {Elapsed}ms",
                http.TraceIdentifier, http.Response.StatusCode,
                System.Diagnostics.Stopwatch.GetElapsedTime(started).TotalMilliseconds);
        }
    }
}
