using Microsoft.EntityFrameworkCore;
using JobBoard.Api.Data;
using JobBoard.Tests.Fixtures;

namespace JobBoard.Tests.Integration;

public class TargetTests
{
    [Theory]
    [InlineData("jobboard_dev", "jb_dev", "Testing")]
    [InlineData("jobboard_test", "jb_dev", "Testing")]
    [InlineData("production", "jb_test", "Testing")]
    [InlineData("jobboard_test", "jb_test", "Production")]
    public async Task RefusesBeforeOpening(string database, string user, string environment)
    {
        await using var db = TestDatabaseGuard.Context(
            $"Host=127.0.0.1;Database={database};Username={user}");
        await Assert.ThrowsAsync<InvalidOperationException>(() => LocalDatabase.VerifyAsync(db, environment));
        Assert.Equal(System.Data.ConnectionState.Closed, db.Database.GetDbConnection().State);
    }

    [Fact]
    public async Task ValidatesRealTestMarkerWithoutWrites()
    {
        await using var db = await TestDatabaseGuard.OpenAsync();
        Assert.Equal("jobboard_test", db.Database.GetDbConnection().Database);
    }
}
