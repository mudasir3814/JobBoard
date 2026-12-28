using Microsoft.EntityFrameworkCore;

namespace JobBoard.Api.Data;

public static class CategorySeed
{
    public static async Task Initialize(JobBoardContext db)
    {
        foreach (var name in new[] { "Engineering", "Design", "Education", "Marketing", "Finance", "Operations" })
        {
            var normalized = name.ToUpperInvariant();
            await db.Database.ExecuteSqlInterpolatedAsync($"""
                INSERT INTO "Categories" ("Id","Name","NormalizedName","CreatedAt","UpdatedAt","Version")
                VALUES ({Guid.NewGuid()}, {name}, {normalized}, CURRENT_TIMESTAMP, CURRENT_TIMESTAMP, 1)
                ON CONFLICT ("NormalizedName") DO NOTHING
                """);
        }
    }
}
