using System.Diagnostics;
using System.Globalization;
using OpenTelemetry;
using OpenTelemetry.Resources;
using OpenTelemetry.Trace;

internal static class PndcTelemetry
{
    internal static readonly ActivitySource Source = new("JobBoard.P3");
    private static readonly double[] Bounds = [.01,.05,.1,.25,.5,1,2,5,10];
    private static readonly long[] Buckets = new long[Bounds.Length];
    private static long active, completed, errors, ticks;

    internal static void Instrument(WebApplication app,string service,Func<HttpContext,Task<bool>> ready)
    {
        if(app.Configuration["PndcEndpoint"] is not string endpoint) return;
        var provider=Sdk.CreateTracerProviderBuilder()
            .SetResourceBuilder(ResourceBuilder.CreateEmpty().AddService(service))
            .AddSource(Source.Name).SetSampler(new AlwaysOnSampler())
            .AddOtlpExporter(o=>o.Endpoint=new Uri(endpoint)).Build();
        app.Lifetime.ApplicationStopped.Register(provider.Dispose);
        app.Use(async (ctx,next)=>
        {
            if(ctx.Connection.LocalPort==9464)
            {
                if(ctx.Request.Path!="/metrics"){ctx.Response.StatusCode=404;return;}
                bool healthy=false;
                try { healthy=await ready(ctx); } catch(Exception) { }
                ctx.Response.ContentType="text/plain; version=0.0.4";
                await ctx.Response.WriteAsync(Render(healthy));
                return;
            }
            ActivityContext.TryParse(ctx.Request.Headers.TraceParent,null,true,out var parent);
            using var span=Source.StartActivity("http.server",ActivityKind.Server,parent);
            var start=Stopwatch.GetTimestamp();
            Interlocked.Increment(ref active);
            bool failed=true;
            try { await next(); failed=ctx.Response.StatusCode>=500; }
            finally
            {
                var elapsed=Stopwatch.GetElapsedTime(start);
                Interlocked.Decrement(ref active);
                Interlocked.Increment(ref completed);
                Interlocked.Add(ref ticks,elapsed.Ticks);
                if(failed) { Interlocked.Increment(ref errors); span?.SetStatus(ActivityStatusCode.Error); }
                span?.SetTag("http.response.status_code",failed?500:ctx.Response.StatusCode);
                for(int i=0;i<Bounds.Length;i++)
                    if(elapsed.TotalSeconds<=Bounds[i]) Interlocked.Increment(ref Buckets[i]);
            }
        });
    }

    private static string Render(bool ready)
    {
        using var process=Process.GetCurrentProcess();
        using var output=new StringWriter(CultureInfo.InvariantCulture);
        output.WriteLine("jb_ready {0}",ready?1:0);
        output.WriteLine("jb_cpu_seconds_total {0}",process.TotalProcessorTime.TotalSeconds);
        output.WriteLine("jb_memory_bytes {0}",process.WorkingSet64);
        output.WriteLine("jb_active {0}",active);
        output.WriteLine("jb_errors_total {0}",errors);
        output.WriteLine("# TYPE jb_duration_seconds histogram");
        for(int i=0;i<Bounds.Length;i++)
            output.WriteLine("jb_duration_seconds_bucket{{le=\"{0}\"}} {1}",Bounds[i],Buckets[i]);
        output.WriteLine("jb_duration_seconds_bucket{{le=\"+Inf\"}} {0}",completed);
        output.WriteLine("jb_duration_seconds_count {0}",completed);
        output.WriteLine("jb_duration_seconds_sum {0}",TimeSpan.FromTicks(ticks).TotalSeconds);
        return output.ToString();
    }
}
