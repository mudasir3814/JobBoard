using System.Diagnostics;
using System.Net;
using System.Net.Http.Json;
using Microsoft.EntityFrameworkCore;
using JobBoard.Tests.Fixtures;
using JobBoard.Tests.Unit;
using JobBoard.Api.FileStorage;
using Microsoft.Extensions.DependencyInjection;
using static JobBoard.Tests.Integration.ProfilesContractTests;
using static JobBoard.Tests.Integration.ApplicationsContractTests;

namespace JobBoard.Tests.Integration;

[Collection("Erasure")]
public class ResumeServiceTests
{
    private static async Task StandaloneApi(string root,string url,string identity)
    {
        var tls=Directory.CreateDirectory(Path.Combine(root,"public"));
        ResumeService.Setup.Create(tls.FullName);
        var listener=new System.Net.Sockets.TcpListener(IPAddress.Loopback,0);
        listener.Start();
        var origin=$"https://{listener.LocalEndpoint}/";
        listener.Stop();
        var info=new ProcessStartInfo("dotnet"){UseShellExecute=false,CreateNoWindow=true};
        info.ArgumentList.Add(typeof(JobBoard.Api.Data.JobBoardContext).Assembly.Location);
        info.Environment.Clear();
        foreach(var name in new[]{"PATH","SystemRoot","TEMP","TMP","HOME","USERPROFILE","DOTNET_ROOT"})
            info.Environment[name]=Environment.GetEnvironmentVariable(name);
        info.Environment["ASPNETCORE_ENVIRONMENT"]="Testing";
        info.Environment["ASPNETCORE_URLS"]=origin;
        info.Environment["Kestrel__Certificates__Default__Path"]=Path.Combine(tls.FullName,"server","identity.pfx");
        info.Environment["ConnectionStrings__JobBoard"]=TestDatabaseGuard.Connection;
        info.Environment["Cors__AllowedOrigins__0"]="https://localhost:5173";
        info.Environment["Storage__Root"]=Path.Combine(root,"logos");
        info.Environment["Jwt__SigningKey"]=Convert.ToBase64String(System.Security.Cryptography.RandomNumberGenerator.GetBytes(32));
        info.Environment["Jwt__Issuer"]="p2";
        info.Environment["Jwt__Audience"]="synthetic";
        info.Environment["Resume__Url"]=url;
        info.Environment["Resume__Identity"]=identity;
        using var api=Process.Start(info)!;
        try
        {
            using var user=ResumeTransport.Connect(origin,Path.Combine(tls.FullName,"client"),false);
            for(int i=0;i<100 && !api.HasExited;i++)
            {
                try { if((await user.GetAsync("health/ready",CT)).IsSuccessStatusCode) break; }
                catch(HttpRequestException) { }
                await Task.Delay(100,CT);
            }
            var email=Guid.NewGuid()+"@example.invalid";
            var password=Guid.NewGuid()+"Aa1!";
            (await user.PostAsJsonAsync("api/v1/auth/register",new{email,password,role="Candidate"},CT)).EnsureSuccessStatusCode();
            var token=await Body(await user.PostAsJsonAsync("api/v1/auth/login",new{email,password},CT));
            user.DefaultRequestHeaders.Authorization=new("Bearer",token.GetProperty("accessToken").GetString());
            const string path="api/v1/candidate/profile";
            user.DefaultRequestHeaders.IfMatch.Add((await user.GetAsync(path,CT)).Headers.ETag!);
            var pdf=ProfilesRulesTests.Pdf();
            (await Upload(user,path+"/resume",pdf,true)).EnsureSuccessStatusCode();
            user.DefaultRequestHeaders.IfMatch.Clear();
            Assert.Equal(pdf,await user.GetByteArrayAsync(path+"/resume",CT));
            Assert.Empty(Directory.GetFiles(Path.Combine(root,"logos")));
        }
        finally
        {
            if(!api.HasExited) api.Kill();
            await api.WaitForExitAsync(CancellationToken.None);
        }
    }

    private sealed class Faults(bool stall):HttpMessageHandler
    {
        public int Calls;
        protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request,CancellationToken ct)
        {
            Calls++;
            if(stall) await Task.Delay(Timeout.Infinite,ct);
            if(Calls==1) throw new HttpRequestException(HttpRequestError.ResponseEnded);
            return new HttpResponseMessage(HttpStatusCode.NoContent);
        }
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public async Task ReplayAndDeadline(bool stall)
    {
        var faults=new Faults(stall);
        using var client=new HttpClient(faults){BaseAddress=new Uri("https://localhost/")};
        var watch=Stopwatch.StartNew();
        var send=ResumeClient.Send(client,HttpMethod.Put,"same", [1], CT);
        if(stall)
        {
            await Assert.ThrowsAsync<IOException>(()=>send);
            Assert.InRange(watch.Elapsed.TotalSeconds,4,8);
        }
        else await send;
        Assert.Equal(stall?1:2,faults.Calls);
    }

    // T172, PN04–07. Real Kestrel child, disposable identities, no live storage.
    [Fact]
    public async Task PrivateLifecycle()
    {
        var root = Directory.CreateTempSubdirectory("p2-");
        var port = new System.Net.Sockets.TcpListener(IPAddress.Loopback,0);
        port.Start();
        int number = ((IPEndPoint)port.LocalEndpoint).Port;
        port.Stop();
        string url = $"https://127.0.0.1:{number}/";
        string client = Path.Combine(root.FullName,"client");
        string server = Path.Combine(root.FullName,"server");
        string volume = Path.Combine(server,"data");
        ResumeService.Setup.Create(root.FullName);
        using var http = ResumeTransport.Connect(url,client);
        var info = new ProcessStartInfo("dotnet") {UseShellExecute=false, CreateNoWindow=true};
        info.ArgumentList.Add(typeof(ResumeService.Setup).Assembly.Location);
        info.Environment.Clear();
        foreach (var name in new[]{"PATH","SystemRoot","TEMP","TMP","HOME","USERPROFILE","DOTNET_ROOT"})
            info.Environment[name] = Environment.GetEnvironmentVariable(name);
        info.Environment["ResumeHome"]=server;
        info.Environment["ResumePort"]=number.ToString();
        async Task<Process> Start()
        {
            var process=Process.Start(info)!;
            for(int i=0;i<100 && !process.HasExited;i++)
            {
                try { if ((await http.GetAsync("health/ready",CT)).IsSuccessStatusCode) return process; }
                catch(HttpRequestException) { }
                await Task.Delay(100,CT);
            }
            if(!process.HasExited) process.Kill();
            throw new IOException("Private host unavailable");
        }
        var service=await Start();
        try
        {
            using var anonymous=ResumeTransport.Connect(url,client,false);
            await Assert.ThrowsAsync<HttpRequestException>(()=>anonymous.GetAsync("health/ready",CT));
            using var wrong=ResumeTransport.Connect(url,server);
            await Assert.ThrowsAsync<HttpRequestException>(()=>wrong.GetAsync("health/ready",CT));
            var pdf=ProfilesRulesTests.Pdf();
            Assert.Contains("/internal/v1/resumes",await http.GetStringAsync("swagger/v1/swagger.json",CT));
            await using var original=new ApiFactory();
            var legacy=original.Storage.FullName;
            var oldStorage=original.Services.GetRequiredService<IFileStorage>();
            string manifest=Path.Combine(root.FullName,"manifest");
            string migration=Path.Combine(root.FullName,"import");
            string first=Guid.NewGuid().ToString("N")+".pdf", second=Guid.NewGuid().ToString("N")+".pdf";
            File.WriteAllLines(manifest,[first,second]);
            File.WriteAllBytes(Path.Combine(legacy,first),pdf);
            Task Import()=>ResumeService.Migration.ResumeImport.Run(url,migration,legacy,manifest);
            await Assert.ThrowsAsync<FileNotFoundException>(Import);
            File.WriteAllBytes(Path.Combine(legacy,second),pdf);
            await Import();
            await Import();
            Assert.Equal(2,Directory.GetFiles(volume,"*.pdf").Length);
            using var limited=ResumeTransport.Connect(url,migration);
            Assert.Equal(403,(int)(await limited.DeleteAsync("internal/v1/resumes/"+first,CT)).StatusCode);
            Assert.Equal(pdf,await oldStorage.Read(first));
            Assert.Equal(pdf,await http.GetByteArrayAsync("internal/v1/resumes/"+first,CT));
            // Rehearse routing back before admitting any new writes.
            Assert.Equal(pdf,await oldStorage.Read(second));
            foreach(var name in new[]{first,second})
                File.SetLastWriteTimeUtc(Path.Combine(volume,name),DateTime.UtcNow.AddHours(-2));
            var key=Guid.NewGuid().ToString("N")+".pdf";
            string path=Path.Combine(volume,key);
            string route="internal/v1/resumes/"+key;
            async Task<int> Put(byte[] data)
            {
                using var body=new ByteArrayContent(data);
                body.Headers.ContentType=new("application/pdf");
                return (int)(await http.PutAsync(route,body,CT)).StatusCode;
            }
            Assert.Equal(new[]{201,204},(await Task.WhenAll(Put(pdf),Put(pdf))).Order());
            Assert.Equal(409,await Put([..pdf,10]));
            Assert.Equal(400,await Put([1,2,3]));
            Assert.Equal(pdf,await http.GetByteArrayAsync(route,CT));
            var encrypted=File.ReadAllBytes(path);
            Assert.Equal(3,Directory.GetFiles(volume,"*.pdf").Select(f=>
                Convert.ToHexString(File.ReadAllBytes(f),5,12)).Distinct().Count());
            Assert.False(encrypted.AsSpan().IndexOf(pdf)>=0);
            encrypted[4]^=1;
            File.WriteAllBytes(path,encrypted);
            Assert.Equal(500,(int)(await http.GetAsync(route,CT)).StatusCode);
            encrypted[4]^=1;
            encrypted[^1]^=1;
            File.WriteAllBytes(path,encrypted);
            Assert.Equal(500,(int)(await http.GetAsync(route,CT)).StatusCode);
            await using var host=new ApiFactory(resumeUrl:url,identity:client);
            await using var db=await TestDatabaseGuard.OpenAsync();
            using var candidate=await Account(host,"Candidate");
            using var employer=await Account(host,"Employer");
            using var other=await Account(host,"Employer");
            var jobs=await Jobs(db,employer,2);
            await Complete(db,host,candidate,pdf);
            var id=(await Body(await Apply(candidate,jobs[0]),201)).GetProperty("id").GetGuid();
            const string profile="/api/v1/candidate/profile";
            candidate.DefaultRequestHeaders.IfMatch.Add((await candidate.GetAsync(profile,CT)).Headers.ETag!);
            byte[] replacement=[..pdf,10];
            (await Upload(candidate,profile+"/resume",replacement,true)).EnsureSuccessStatusCode();
            candidate.DefaultRequestHeaders.IfMatch.Clear();
            byte[] alternate=[..pdf,10,10];
            var altId=(await Body(await Apply(candidate,jobs[1],alternate),201)).GetProperty("id").GetGuid();
            Assert.Equal(alternate,await employer.GetByteArrayAsync($"/api/v1/applications/{altId}/resume",CT));
            Assert.Equal(replacement,await candidate.GetByteArrayAsync(profile+"/resume",CT));
            Assert.Empty(host.Storage.GetFiles());
            await Cleanup.Retry(host.Services,true);
            Assert.False(File.Exists(Path.Combine(volume,first)));
            string download=$"/api/v1/applications/{id}/resume";
            Assert.Equal(pdf,await employer.GetByteArrayAsync(download,CT));
            Assert.Equal(404,(int)(await other.GetAsync(download,CT)).StatusCode);
            service.Kill();
            await service.WaitForExitAsync(CT);
            Assert.Equal(500,(int)(await employer.GetAsync(download,CT)).StatusCode);
            Assert.Equal(404,(int)(await other.GetAsync(download,CT)).StatusCode);
            Assert.Equal(200,(int)(await host.Client().GetAsync("/api/v1/jobs",CT)).StatusCode);
            ResumeService.Setup.Rotate(server,2);
            service.Dispose();
            service=await Start();
            Assert.Equal(pdf,await candidate.GetByteArrayAsync(download,CT));
            File.Move(Path.Combine(server,"1.key"),Path.Combine(server,"offline.key"));
            Assert.Equal(500,(int)(await candidate.GetAsync(download,CT)).StatusCode);
            File.Move(Path.Combine(server,"offline.key"),Path.Combine(server,"1.key"));
            var storage=host.Services.GetRequiredService<IFileStorage>();
            var rotated=await storage.Write(pdf,".pdf");
            Assert.Equal(2,File.ReadAllBytes(Path.Combine(volume,rotated))[4]);
            await storage.RemoveAsync(rotated);
            Assert.Equal(204,(int)(await http.DeleteAsync(route,CT)).StatusCode);
            Assert.Equal(204,(int)(await http.DeleteAsync(route,CT)).StatusCode);
            var snapshot=await db.Applications.Where(a=>a.Id==id).Select(a=>a.ResumeKey).SingleAsync(CT);
            service.Kill();
            await service.WaitForExitAsync(CT);
            using(var scope=host.Services.CreateScope())
                await scope.ServiceProvider.GetRequiredService<JobBoard.Api.Interfaces.IModerationService>().Erase(jobs[0].CompanyId);
            Assert.True(await db.PendingFiles.AnyAsync(x=>x.StorageKey==snapshot && x.Attempts>0,CT));
            Assert.Equal(404,(int)(await candidate.GetAsync(download,CT)).StatusCode);
            service.Dispose();
            service=await Start();
            await Cleanup.Retry(host.Services,true);
            Assert.False(await db.PendingFiles.AnyAsync(x=>x.StorageKey==snapshot,CT));
            Assert.Single(Directory.GetFiles(volume,"*.pdf"));
            Assert.Equal(replacement,await candidate.GetByteArrayAsync(profile+"/resume",CT));
            await StandaloneApi(root.FullName,url,client);
            Assert.Equal(2,Directory.GetFiles(volume,"*.pdf").Length);
        }
        finally
        {
            if(!service.HasExited) service.Kill();
            await service.WaitForExitAsync(CancellationToken.None);
            service.Dispose();
            root.Delete(true);
        }
    }
}
