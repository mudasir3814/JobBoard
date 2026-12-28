using JobBoard.Api.FileStorage;
using JobBoard.Api.Validation;

namespace JobBoard.Api.Services;

public sealed class ResumeSnapshot(IFileStorage files)
{
    public async Task<byte[]> Alternate(IFormFile file)
    {
        await using var stream=file.OpenReadStream();
        return await Upload.ValidateAsync(stream,file.FileName,file.ContentType,true);
    }

    public async Task<string> Create(string profileKey,byte[]? alternate)
    {
        // The profile PDF is required even when the candidate selects an override.
        var profile=await files.Read(profileKey);
        return await files.Write(alternate ?? profile,".pdf");
    }

    public Task<byte[]> Read(string key) => files.Read(key);

    public async Task Discard(string key)
    {
        try { await files.RemoveAsync(key); }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            // T052 discovers unreferenced objects after the grace period, including crash leftovers.
        }
    }
}
