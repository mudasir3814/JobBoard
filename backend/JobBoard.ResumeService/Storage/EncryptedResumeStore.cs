using System.Buffers.Binary;
using System.Security.Cryptography;
using System.Text;
using System.Text.RegularExpressions;

namespace ResumeService.Storage;

// T174. One volume writer, durable reservation before encryption.
public sealed class EncryptedResumeStore(string home)
{
    private readonly object gate=new();
    private string Data => Path.Combine(home,"data");
    public static bool Valid(string key)=>Regex.IsMatch(key,@"\A[a-f0-9]{32}\.pdf\z");
    private string ObjectPath(string key)=>Valid(key)?Path.Combine(Data,key):throw new InvalidDataException();
    private int Active=>int.Parse(File.ReadAllText(Path.Combine(home,"active")));
    private AesGcm Cipher(int version)
    {
        var bytes=File.ReadAllBytes(Path.Combine(home,version+".key"));
        try { return bytes.Length==32 ? new AesGcm(bytes,16) : throw new CryptographicException(); }
        finally { CryptographicOperations.ZeroMemory(bytes); }
    }

    private void Reserve(int version,Span<byte> nonce)
    {
        using var f=new FileStream(Path.Combine(home,version+".counter"),FileMode.Open,FileAccess.ReadWrite,FileShare.None);
        if(f.Length!=8) throw new InvalidDataException();
        f.ReadExactly(nonce[4..]);
        long n=BinaryPrimitives.ReadInt64BigEndian(nonce[4..]);
        if(n<0) throw new InvalidDataException();
        BinaryPrimitives.WriteInt64BigEndian(nonce[4..],checked(n+1));
        f.Position=0;
        f.Write(nonce[4..]);
        f.Flush(true);
    }

    public bool Ready()
    {
        lock(gate)
        try
        {
            using var aes=Cipher(Active);
            using var counter=File.Open(Path.Combine(home,Active+".counter"),FileMode.Open,FileAccess.ReadWrite);
            using var probe=new FileStream(Path.Combine(Data,Path.GetRandomFileName()),FileMode.CreateNew,
                FileAccess.Write,FileShare.None,1,FileOptions.DeleteOnClose);
            return counter.Length==8;
        }
        catch { return false; }
    }

    // Format byte | key version | nonce | tag | ciphertext
    private static byte[] Binding(string key,byte[] envelope)=>[.. Encoding.ASCII.GetBytes(key),.. envelope.AsSpan(0,5)];

    public int Put(string key,byte[] pdf)
    {
        using var span=PndcTelemetry.Source.StartActivity("pdf.store");
        lock(gate)
        {
            string path=ObjectPath(key);
            if(File.Exists(path)) return Read(key)!.SequenceEqual(pdf)?204:409;
            int version=Active;
            using var aes=Cipher(version);
            var bytes=new byte[33+pdf.Length];
            bytes[0]=1;
            BinaryPrimitives.WriteInt32BigEndian(bytes.AsSpan(1),version);
            var nonce=bytes.AsSpan(5,12);
            Reserve(version,nonce);
            aes.Encrypt(nonce,pdf,bytes.AsSpan(33),bytes.AsSpan(17,16),Binding(key,bytes));
            string temp=path+"."+Guid.NewGuid()+".tmp";
            try
            {
                using(var file=new FileStream(temp,FileMode.CreateNew,FileAccess.Write))
                {
                    file.Write(bytes);
                    file.Flush(true);
                }
                File.Move(temp,path);
                return 201;
            }
            finally { File.Delete(temp); }
        }
    }

    public byte[]? Read(string key)
    {
        using var span=PndcTelemetry.Source.StartActivity("pdf.read");
        lock(gate)
        {
            string path=ObjectPath(key);
            if(!File.Exists(path)) return null;
            byte[] bytes=File.ReadAllBytes(path);
            if(bytes.Length<=33 || bytes[0]!=1) throw new InvalidDataException();
            using var aes=Cipher(BinaryPrimitives.ReadInt32BigEndian(bytes.AsSpan(1)));
            var pdf=new byte[bytes.Length-33];
            aes.Decrypt(bytes.AsSpan(5,12),bytes.AsSpan(33),bytes.AsSpan(17,16),pdf,Binding(key,bytes));
            return pdf;
        }
    }

    public void Delete(string key)
    {
        lock(gate)
        {
            if(!Directory.Exists(Data)) throw new IOException();
            File.Delete(ObjectPath(key));
        }
    }

    public string[] Page(DateTimeOffset before,string? cursor)=>
        new DirectoryInfo(Data).EnumerateFiles("*.pdf").Where(f=>Valid(f.Name) &&
            f.LastWriteTimeUtc<before.UtcDateTime && string.CompareOrdinal(f.Name,cursor)>0)
            .Select(f=>f.Name).Order(StringComparer.Ordinal).Take(100).ToArray();
}
