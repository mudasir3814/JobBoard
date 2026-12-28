using JobBoard.Api.Data;
using Microsoft.EntityFrameworkCore;
using Npgsql;

namespace JobBoard.Tests.Fixtures;

internal static class TestDatabaseGuard
{
    internal static string Connection =>
        Environment.GetEnvironmentVariable("ConnectionStrings__Test")
        ?? throw new InvalidOperationException("Missing isolated test configuration.");

    internal static JobBoardContext Context(string connection, TimeProvider? clock = null) =>
        new(new DbContextOptionsBuilder<JobBoardContext>().UseNpgsql(connection).Options,
            clock ?? TimeProvider.System);

    internal static async Task<JobBoardContext> OpenAsync(TimeProvider? clock = null)
    {
        var development = Environment.GetEnvironmentVariable("ConnectionStrings__JobBoard");
        if (string.IsNullOrWhiteSpace(development) ||
            new NpgsqlConnectionStringBuilder(development).Database != "jobboard_dev")
            throw new InvalidOperationException("Expected a separate development target.");
        var context = Context(Connection, clock);
        try
        {
            await LocalDatabase.VerifyAsync(context, "Testing");
            return context;
        }
        catch
        {
            await context.DisposeAsync();
            throw;
        }
    }
}
