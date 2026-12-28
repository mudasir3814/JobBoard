using System.Net.Security;
using System.Security.Cryptography.X509Certificates;

namespace JobBoard.Api.FileStorage;

internal static class ResumeTransport
{
    public static HttpClient Connect(string url,string home,bool authenticate=true)
    {
        var uri=new Uri(url);
        if(uri.Scheme!="https" || uri.AbsolutePath!="/" || uri.UserInfo!="" || !Path.IsPathFullyQualified(home))
            throw new InvalidOperationException();
        var pin=File.ReadAllBytes(Path.Combine(home,"server.crt"));
        var handler=new HttpClientHandler { AllowAutoRedirect=false, UseCookies=false, UseProxy=false };
        if(authenticate) handler.ClientCertificates.Add(
            X509CertificateLoader.LoadPkcs12FromFile(Path.Combine(home,"identity.pfx"),null));
        handler.ServerCertificateCustomValidationCallback=(_,cert,_,errors)=>
            cert!=null && (errors & ~SslPolicyErrors.RemoteCertificateChainErrors)==0 &&
            cert.NotBefore<=DateTime.Now && cert.NotAfter>DateTime.Now && cert.RawData.SequenceEqual(pin);
        return new HttpClient(handler){ BaseAddress=uri, Timeout=TimeSpan.FromSeconds(5) };
    }
}
