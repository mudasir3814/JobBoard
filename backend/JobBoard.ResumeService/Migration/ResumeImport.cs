using JobBoard.Api.FileStorage;
using ResumeService.Storage;

namespace ResumeService.Migration;

public static class ResumeImport
{
    public static async Task Run(string url,string identity,string source,string manifest)
    {
        using var http=ResumeTransport.Connect(url,identity);
        int count=0;
        foreach(string key in File.ReadLines(manifest).Distinct(StringComparer.Ordinal))
        {
            if(!EncryptedResumeStore.Valid(key)) throw new InvalidDataException();
            var file=new FileInfo(Path.Combine(source,key));
            if(file.Length>5000000 || file.LinkTarget!=null) throw new InvalidDataException();
            byte[] bytes=await File.ReadAllBytesAsync(file.FullName);
            using var body=new ByteArrayContent(bytes);
            body.Headers.ContentType=new("application/pdf");
            string path="internal/v1/resumes/"+key;
            using var response=await http.PutAsync(path,body);
            response.EnsureSuccessStatusCode();
            var restored=await http.GetByteArrayAsync(path);
            if(!bytes.SequenceEqual(restored)) throw new InvalidDataException();
            await File.AppendAllTextAsync(manifest+".verified",key+Environment.NewLine);
            count++;
        }
        Console.WriteLine($"Verified {count} objects. Source unchanged.");
    }
}
