using System.Text.RegularExpressions;
using JobBoard.Api.Services;

namespace JobBoard.Api.FileStorage;

public interface IFileStorage
{
    Task<string> Write(byte[] bytes, string extension);
    Task<byte[]> Read(string key);
    void Remove(string key);
    Task RemoveAsync(string key) { Remove(key); return Task.CompletedTask; }
    Task<IEnumerable<string>> Inventory(DateTimeOffset before)=>Task.FromResult(OlderThan(before));
    IEnumerable<string> OlderThan(DateTimeOffset threshold);
}

public sealed class LocalFileStorage : IFileStorage
{
    private readonly DirectoryInfo root;
    private static bool Valid(string key) => Regex.IsMatch(key, @"\A[a-f0-9]{32}\.(pdf|png|jpeg|jpg|webp)\z");

    public LocalFileStorage(IConfiguration config, IHostEnvironment env)
    {
        var path = config["Storage:Root"] ?? throw new InvalidOperationException("Private storage required.");
        var repo = Path.GetFullPath(Path.Combine(env.ContentRootPath, "../.."));
        if (!Path.IsPathFullyQualified(path) || !Path.GetRelativePath(repo, path).StartsWith(".." + Path.DirectorySeparatorChar)
            && !Path.IsPathRooted(Path.GetRelativePath(repo, path)))
            throw new InvalidOperationException("Choose storage outside the repository.");
        root = Directory.CreateDirectory(path);
        if (root.Attributes.HasFlag(FileAttributes.ReparsePoint)) throw new InvalidOperationException("Use a private directory.");
    }

    private string Resolve(string key) => Valid(key) ? Path.Combine(root.FullName,key) :
        throw new InvalidOperationException("Invalid object key.");

    public async Task<string> Write(byte[] bytes, string extension)
    {
        var key = Guid.NewGuid().ToString("N") + extension;
        var path = Resolve(key);
        await using var output = new FileStream(path, FileMode.CreateNew, FileAccess.Write, FileShare.None);
        await output.WriteAsync(bytes);
        return key;
    }

    public async Task<byte[]> Read(string key)
    {
        try { return await File.ReadAllBytesAsync(Resolve(key)); }
        catch (FileNotFoundException) { throw new BoardError(404,"missing","File unavailable."); }
    }

    public void Remove(string key)
    {
        var path = Resolve(key);
        File.Delete(path);
        if (File.Exists(path)) throw new IOException("File removal pending.");
    }

    public IEnumerable<string> OlderThan(DateTimeOffset threshold) =>
        root.EnumerateFiles().Where(f => Valid(f.Name) && f.LastWriteTimeUtc < threshold.UtcDateTime)
            .Select(f => f.Name);
}
