using Npgsql;

namespace JobBoard.Api.Configuration;

public sealed record PlatformOptions(string Database, string Origin)
{
    public static PlatformOptions Read(IConfiguration config)
    {
        var connection = config.GetConnectionString("JobBoard");
        var db = new NpgsqlConnectionStringBuilder(connection ?? "");
        if (new[] { db.Host, db.Database, db.Username, db.Password }.Any(string.IsNullOrWhiteSpace))
            throw new InvalidOperationException("JobBoard database credentials required.");
        var origin = config["Cors:AllowedOrigins:0"];
        if (!Uri.TryCreate(origin, UriKind.Absolute, out var uri) ||
            uri.Scheme != "https" || uri.GetLeftPart(UriPartial.Authority) != origin ||
            uri.UserInfo.Length > 0)
            throw new InvalidOperationException("An exact HTTPS frontend origin is required.");
        // Leave connections for other local clients during concurrent saves.
        if (!db.ShouldSerialize("Maximum Pool Size")) db.MaxPoolSize = 32;
        return new(db.ConnectionString, origin!);
    }
}
