using System.Net;
using System.Text.Json;
using JobBoard.Api.Services;

namespace JobBoard.Api.FileStorage;

// T176. Remote mode routes every PDF operation to the same private service.
public sealed class ResumeClient(HttpClient http, LocalFileStorage local, IHttpContextAccessor context)
    : IFileStorage, IDisposable
{
    private const string Route="internal/v1/resumes";
    private static string PathFor(string key)=>System.Text.RegularExpressions.Regex.IsMatch(key,@"\A[a-f0-9]{32}\.pdf\z")
        ? Route+"/"+key : throw new InvalidDataException();

    internal static async Task<byte[]> Send(HttpClient client,HttpMethod method,string path,
        byte[]? data,CancellationToken ct)
    {
        using var deadline=CancellationTokenSource.CreateLinkedTokenSource(ct);
        deadline.CancelAfter(TimeSpan.FromSeconds(5));
        try
        {
            for(int attempt=0;;attempt++)
            {
                if(attempt>0) await Task.Delay(100,deadline.Token);
                using var request=new HttpRequestMessage(method,path);
                using var span=PndcTelemetry.Source.StartActivity("resume.http",System.Diagnostics.ActivityKind.Client);
                if(span!=null) request.Headers.Add("traceparent",span.Id);
                if(data!=null)
                {
                    request.Content=new ByteArrayContent(data);
                    request.Content.Headers.ContentType=new("application/pdf");
                }
                HttpResponseMessage response;
                try { response=await client.SendAsync(request,deadline.Token); }
                catch(HttpRequestException ex) when(attempt==0 && ex.HttpRequestError is
                    HttpRequestError.ConnectionError or HttpRequestError.ResponseEnded) { continue; }
                using(response)
                {
                    if(response.StatusCode==HttpStatusCode.ServiceUnavailable && attempt==0) continue;
                    if(response.StatusCode==HttpStatusCode.NotFound && method==HttpMethod.Get && !path.Contains('?'))
                        throw new BoardError(404,"missing","File unavailable.");
                    if(!response.IsSuccessStatusCode) throw new IOException("Storage request failed.");
                    return await response.Content.ReadAsByteArrayAsync(deadline.Token);
                }
            }
        }
        catch(Exception ex) when(ex is HttpRequestException or OperationCanceledException)
        { throw new IOException("Storage unavailable.",ex); }
    }

    private CancellationToken Token=>context.HttpContext?.RequestAborted??default;
    public async Task<string> Write(byte[] bytes,string extension)
    {
        if(extension!=".pdf") return await local.Write(bytes,extension);
        var key=Guid.NewGuid().ToString("N")+".pdf";
        await Send(http,HttpMethod.Put,PathFor(key),bytes,Token);
        return key;
    }
    public Task<byte[]> Read(string key)=>key.EndsWith(".pdf",StringComparison.Ordinal)
        ? Send(http,HttpMethod.Get,PathFor(key),null,Token) : local.Read(key);

    public async Task RemoveAsync(string key)
    {
        if(key.EndsWith(".pdf",StringComparison.Ordinal))
            await Send(http,HttpMethod.Delete,PathFor(key),null,Token);
        else local.Remove(key);
    }

    public async Task<IEnumerable<string>> Inventory(DateTimeOffset before)
    {
        var keys=local.OlderThan(before).Where(k=>!k.EndsWith(".pdf",StringComparison.Ordinal)).ToList();
        string? cursor=null;
        do
        {
            string path=Route+"?before="+Uri.EscapeDataString(before.ToString("O"));
            if(cursor!=null) path+="&cursor="+cursor;
            using var page=JsonDocument.Parse(await Send(http,HttpMethod.Get,path,null,Token));
            keys.AddRange(page.RootElement.GetProperty("keys").Deserialize<string[]>()!);
            cursor=page.RootElement.GetProperty("next").GetString();
        } while(cursor!=null);
        return keys;
    }
    public void Remove(string key)=>RemoveAsync(key).GetAwaiter().GetResult();
    public IEnumerable<string> OlderThan(DateTimeOffset threshold)=>Inventory(threshold).GetAwaiter().GetResult();
    public void Dispose()=>http.Dispose();
}
