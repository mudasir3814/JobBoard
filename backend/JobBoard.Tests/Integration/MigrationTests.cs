using JobBoard.Tests.Fixtures;
using Microsoft.EntityFrameworkCore;

namespace JobBoard.Tests.Integration;

public class MigrationTests
{
    [Fact]
    public async Task MigrateIsRepeatableOnlyOnGuardedTarget()
    {
        await using var db = await TestDatabaseGuard.OpenAsync();
        await db.Database.MigrateAsync(TestContext.Current.CancellationToken);
        var applied = (await db.Database.GetAppliedMigrationsAsync(TestContext.Current.CancellationToken)).ToArray();
        Assert.Contains("20261222115540_InitialCreate", applied);
        await db.Database.MigrateAsync(TestContext.Current.CancellationToken);
        Assert.Equal(applied, (await db.Database.GetAppliedMigrationsAsync(TestContext.Current.CancellationToken)).ToArray());
        Assert.Empty(await db.Database.GetPendingMigrationsAsync(TestContext.Current.CancellationToken));
    }
}
