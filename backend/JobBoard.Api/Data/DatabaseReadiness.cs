using Microsoft.EntityFrameworkCore;

public record ReadinessResult(bool Ready);
public interface IReadiness
{
    Task<bool> CheckAsync(CancellationToken ct);
}

internal sealed class DatabaseReadiness(JobBoard.Api.Data.JobBoardContext db) : IReadiness
{
    public async Task<bool> CheckAsync(CancellationToken ct)
    {
        try
        {
            var applied = await db.Database.GetAppliedMigrationsAsync(ct);
            return applied.SequenceEqual(db.Database.GetMigrations()) && applied.Any();
        }
        catch (Exception) when (!ct.IsCancellationRequested) { return false; }
    }
}
