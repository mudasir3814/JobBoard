using Microsoft.EntityFrameworkCore;
using Npgsql;

namespace JobBoard.Api.Data;

// Explicit local migrations only. No automatic startup migration or fallback connection.
public static class LocalDatabase
{
    public static async Task VerifyAsync(JobBoardContext context, string environment)
    {
        var test = environment switch
        {
            "Testing" => true,
            "Development" => false,
            _ => throw new InvalidOperationException("Unexpected migration environment.")
        };
        var expected = test ? "jobboard_test" : "jobboard_dev";
        var role = test ? "jb_test" : "jb_dev";
        var connection = (NpgsqlConnection)context.Database.GetDbConnection();
        var target = new NpgsqlConnectionStringBuilder(connection.ConnectionString);
        if (target.Host != "127.0.0.1" || target.Port != 5432 || target.Database != expected ||
            target.Username != role || !string.IsNullOrEmpty(target.Options) ||
            !string.IsNullOrEmpty(target.SearchPath) || target.Multiplexing)
            throw new InvalidOperationException("Unexpected local database target.");

        if (connection.State != System.Data.ConnectionState.Open)
            await context.Database.OpenConnectionAsync();
        await using var cmd = new NpgsqlCommand("""
            SELECT current_database(), current_user, inet_server_port(),
                   EXISTS (SELECT 1 FROM pg_extension WHERE extname = 'pg_trgm'),
                   EXISTS (SELECT 1 FROM pg_namespace WHERE nspname = 'guard'),
                   (SELECT rolsuper OR rolcreatedb FROM pg_roles WHERE rolname = current_user)
            """, connection);
        await using (var row = await cmd.ExecuteReaderAsync())
        {
            if (!await row.ReadAsync() || row.GetString(0) != expected || row.GetString(1) != role ||
                row.GetInt32(2) != 5432 || !row.GetBoolean(3) || row.GetBoolean(4) != test || row.GetBoolean(5))
                throw new InvalidOperationException("Database identity check failed.");
        }
        if (test)
        {
            cmd.CommandText = "SELECT marker FROM guard.test_target";
            if (await cmd.ExecuteScalarAsync() is not true)
                throw new InvalidOperationException("Missing isolated database marker.");
        }
    }
}
