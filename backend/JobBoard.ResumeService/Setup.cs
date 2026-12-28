using System.Security.Cryptography;
using System.Security.Cryptography.X509Certificates;

namespace ResumeService;

public static class Setup
{
    // Local demonstration only. Supply a dedicated private directory outside the checkout.
    public static void Create(string root)
    {
        if (!Path.IsPathFullyQualified(root) || Directory.EnumerateFileSystemEntries(root).Any())
            throw new InvalidOperationException("Provide an empty absolute private directory.");
        if(!OperatingSystem.IsWindows())
            File.SetUnixFileMode(root,UnixFileMode.UserRead|UnixFileMode.UserWrite|UnixFileMode.UserExecute);
        string server=Directory.CreateDirectory(Path.Combine(root,"server")).FullName;
        Directory.CreateDirectory(Path.Combine(server,"data"));
        foreach(var role in new[]{"server","client","import"})
        {
            string home=Directory.CreateDirectory(Path.Combine(root,role)).FullName;
            using var rsa=RSA.Create(3072);
            var req=new CertificateRequest("CN="+role,rsa,HashAlgorithmName.SHA256,RSASignaturePadding.Pkcs1);
            var san=new SubjectAlternativeNameBuilder();
            san.AddIpAddress(System.Net.IPAddress.Loopback);
            san.AddDnsName("localhost");
            san.AddDnsName("resume");
            req.CertificateExtensions.Add(san.Build());
            req.CertificateExtensions.Add(new X509EnhancedKeyUsageExtension(
                new OidCollection { new Oid("1.3.6.1.5.5.7.3."+(role=="server"?"1":"2")) },true));
            using var cert=req.CreateSelfSigned(DateTimeOffset.UtcNow.AddMinutes(-5),DateTimeOffset.UtcNow.AddDays(30));
            File.WriteAllBytes(Path.Combine(home,"identity.pfx"),cert.Export(X509ContentType.Pfx));
            File.WriteAllBytes(Path.Combine(server,role+".crt"),cert.RawData);
            if(role!="server") File.Copy(Path.Combine(server,"server.crt"),Path.Combine(home,"server.crt"));
        }
        Rotate(server,1);
    }

    public static void Rotate(string server,int version)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(version);
        using(var key=new FileStream(Path.Combine(server,version+".key"),FileMode.CreateNew))
        {
            key.Write(RandomNumberGenerator.GetBytes(32));
            key.Flush(true);
        }
        using(var counter=new FileStream(Path.Combine(server,version+".counter"),FileMode.CreateNew))
        {
            counter.Write(new byte[8]);
            counter.Flush(true);
        }
        File.WriteAllText(Path.Combine(server,"active"),version.ToString());
    }
}
