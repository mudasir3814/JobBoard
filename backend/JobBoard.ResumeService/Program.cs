using System.Security.Cryptography.X509Certificates;
using Microsoft.AspNetCore.Server.Kestrel.Https;
using ResumeService.Storage;

namespace ResumeService;

public class ResumeHost
{
    public static async Task Main(string[] args)
    {
        if(args is ["init",var root]) { Setup.Create(root); return; }
        if(args is ["rotate",var dir,var version]) { Setup.Rotate(dir,int.Parse(version)); return; }
        if(args is ["import",var url,var identity,var source,var manifest])
        {
            await Migration.ResumeImport.Run(url,identity,source,manifest);
            return;
        }
        var builder=WebApplication.CreateBuilder(args);
        if(builder.Configuration.GetSection("Kestrel:Endpoints").Exists())
            throw new InvalidOperationException("Additional endpoints are not supported.");
        string home=builder.Configuration["ResumeHome"] ?? throw new InvalidOperationException("ResumeHome required");
        if(!Path.IsPathFullyQualified(home)) throw new InvalidOperationException();
        var client=File.ReadAllBytes(Path.Combine(home,"client.crt"));
        var importer=File.ReadAllBytes(Path.Combine(home,"import.crt"));
        var server=X509CertificateLoader.LoadPkcs12FromFile(Path.Combine(home,"identity.pfx"),null);
        builder.Logging.AddFilter("Microsoft.AspNetCore",LogLevel.Warning);
        builder.WebHost.ConfigureKestrel(k=>
        {
            if(builder.Configuration["PndcEndpoint"]!=null) k.ListenAnyIP(9464);
            var address=builder.Configuration["ResumeContainer"]=="1" ?
                System.Net.IPAddress.Any : System.Net.IPAddress.Loopback;
            k.Listen(address,builder.Configuration.GetValue("ResumePort",7443),endpoint=>endpoint.UseHttps(tls=>
            {
                tls.ServerCertificate=server;
                tls.ClientCertificateMode=ClientCertificateMode.RequireCertificate;
                tls.ClientCertificateValidation=(cert,_,_)=>cert.NotBefore<=DateTime.Now && cert.NotAfter>DateTime.Now &&
                    (cert.RawData.SequenceEqual(client) || cert.RawData.SequenceEqual(importer));
            }));
        });
        builder.Services.AddSingleton(_=>new EncryptedResumeStore(home));
        builder.Services.AddControllers();
        builder.Services.AddEndpointsApiExplorer();
        builder.Services.AddSwaggerGen();
        var app=builder.Build();
        PndcTelemetry.Instrument(app,"jobboard-resume",ctx =>
            Task.FromResult(ctx.RequestServices.GetRequiredService<EncryptedResumeStore>().Ready()));
        app.Use(async (ctx,next)=>
        {
            var peer=ctx.Connection.ClientCertificate;
            if(peer==null || (!peer.RawData.SequenceEqual(client) &&
                !(peer.RawData.SequenceEqual(importer) && ctx.Request.Method is "PUT" or "GET" &&
                  ctx.Request.Path.Value!.StartsWith("/internal/v1/resumes/",StringComparison.Ordinal))))
            { ctx.Response.StatusCode=403; return; }
            ctx.Response.Headers.CacheControl="no-store";
            try { await next(); }
            catch(Exception) when(!ctx.Response.HasStarted) { ctx.Response.StatusCode=500; }
        });
        app.UseSwagger();
        app.MapControllers();
        app.MapGet("/health/ready",(EncryptedResumeStore store)=>store.Ready()?Results.Ok():Results.StatusCode(503));
        await app.RunAsync();
    }
}
