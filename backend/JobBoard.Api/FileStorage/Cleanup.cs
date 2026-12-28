using JobBoard.Api.Data;
using Microsoft.EntityFrameworkCore;

namespace JobBoard.Api.FileStorage;

public sealed class Cleanup(JobBoardContext db, IFileStorage files, TimeProvider clock)
{
    private async Task<bool> InUse(string key) =>
        await db.Candidates.AnyAsync(x => x.ResumeKey == key) ||
        await db.Companies.AnyAsync(x => x.LogoKey == key) ||
        await db.Applications.AnyAsync(x => x.ResumeKey == key);

    public async Task Run(bool reconcile)
    {
        if (reconcile)
        {
            IEnumerable<string> keys;
            try { keys=await files.Inventory(clock.GetUtcNow().AddHours(-1)); }
            catch(IOException) { keys=[]; } // Still process durable removals and local logos.
            foreach (var key in keys)
                if (!await InUse(key) && !await db.PendingFiles.AnyAsync(x=>x.StorageKey==key))
                    db.PendingFiles.Add(new() { StorageKey = key });
            await db.SaveChangesAsync();
        }
        foreach (var item in await db.PendingFiles.ToListAsync())
        {
            if (await InUse(item.StorageKey)) continue;
            try
            {
                await files.RemoveAsync(item.StorageKey);
                db.PendingFiles.Remove(item);
            }
            catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
            {
                item.Attempts++;
            }
        }
        await db.SaveChangesAsync();
    }

    public static async Task Retry(IServiceProvider provider, bool reconcile)
    {
        await using var scope = provider.CreateAsyncScope();
        try { await scope.ServiceProvider.GetRequiredService<Cleanup>().Run(reconcile); }
        catch (Exception)
        {
            provider.GetRequiredService<ILogger<Cleanup>>().LogWarning("File cleanup deferred until next retry.");
        }
    }
}

public sealed class CleanupWorker(IServiceProvider provider) : BackgroundService
{
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        using var timer = new PeriodicTimer(TimeSpan.FromMinutes(10));
        do { await Cleanup.Retry(provider, true); }
        while (await timer.WaitForNextTickAsync(stoppingToken));
    }
}
