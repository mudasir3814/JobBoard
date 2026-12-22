using JobBoard.Api.FileStorage;
using JobBoard.Tests.Fixtures;
using Microsoft.EntityFrameworkCore;

namespace JobBoard.Tests.Integration;

public class CleanupTests
{
    private sealed class UnreliableDisk(string orphan) : IFileStorage
    {
        public bool Offline = true;
        public HashSet<string> Removed = [];
        public Task<string> Write(byte[] data,string ext) => throw new NotSupportedException();
        public Task<byte[]> Read(string key) => throw new NotSupportedException();
        public void Remove(string key)
        {
            if (Offline) throw new IOException();
            Removed.Add(key);
        }
        public IEnumerable<string> OlderThan(DateTimeOffset threshold) => [orphan];
    }

    [Fact]
    public async Task RetryKeepsReferencedFiles()
    {
        var ct = TestContext.Current.CancellationToken;
        await using var db = await TestDatabaseGuard.OpenAsync();
        await using var tx = await db.Database.BeginTransactionAsync(ct);
        var live = Guid.NewGuid().ToString("N")+".pdf";
        var orphan = Guid.NewGuid().ToString("N")+".pdf";
        var id = Guid.NewGuid();
        db.Users.Add(new() { Id=id, NormalizedEmail=id.ToString(), NormalizedUserName=id.ToString() });
        db.Candidates.Add(new() { UserId=id, ResumeKey=live });
        db.PendingFiles.Add(new() { StorageKey=live });
        await db.SaveChangesAsync(ct);
        var disk = new UnreliableDisk(orphan);
        await new Cleanup(db,disk,TimeProvider.System).Run(true);
        db.ChangeTracker.Clear();
        Assert.Equal(1,(await db.PendingFiles.SingleAsync(x=>x.StorageKey==orphan,ct)).Attempts);
        disk.Offline=false;
        await new Cleanup(db,disk,TimeProvider.System).Run(false);
        Assert.Contains(orphan,disk.Removed);
        Assert.DoesNotContain(live,disk.Removed);
        Assert.False(await db.PendingFiles.AnyAsync(x=>x.StorageKey==orphan,ct));
    }
}
