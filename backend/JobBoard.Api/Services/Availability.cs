namespace JobBoard.Api.Services;

public static class Availability
{
    private static readonly TimeZoneInfo Karachi = TimeZoneInfo.FindSystemTimeZoneById("Asia/Karachi");
    public static DateTimeOffset Midnight(DateOnly date) =>
        TimeZoneInfo.ConvertTimeToUtc(date.ToDateTime(TimeOnly.MinValue),Karachi);

    public static DateOnly Today(DateTimeOffset now) =>
        DateOnly.FromDateTime(TimeZoneInfo.ConvertTime(now,Karachi).DateTime);

    public static string For(string account, string state, DateOnly deadline, DateTimeOffset now)
    {
        if (account != "Active") return "Unavailable";
        // Comparing Karachi dates makes the entire final local day inclusive.
        return state switch
        {
            "Open" => Today(now) <= deadline ? "Open" : "Expired",
            "Closed" => "Closed",
            _ => "Unavailable"
        };
    }
}
