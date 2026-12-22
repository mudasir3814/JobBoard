using JobBoard.Api.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity;

namespace JobBoard.Api.Data;

public static class IdentitySeed
{
    public static async Task InitializeAsync(IServiceProvider provider, bool provision, IHostEnvironment env)
    {
        await using var scope = provider.CreateAsyncScope();
        var services = scope.ServiceProvider;
        var db = services.GetRequiredService<JobBoardContext>();
        if (env.IsEnvironment("Testing")) await LocalDatabase.VerifyAsync(db, "Testing");
        if (provision)
        {
            if (!env.IsDevelopment()) throw new InvalidOperationException("Local provisioning only.");
            await LocalDatabase.VerifyAsync(db, "Development");
            await CategorySeed.Initialize(db);
        }
        var roles = services.GetRequiredService<RoleManager<IdentityRole<Guid>>>();
        var users = services.GetRequiredService<UserManager<Entities.ApplicationUser>>();
        var config = services.GetRequiredService<IConfiguration>();
        foreach (var name in new[] { "Candidate", "Employer", "Administrator" })
        {
            if (!await roles.RoleExistsAsync(name))
            {
                try
                {
                    var result = await roles.CreateAsync(new(name) { Id = Guid.NewGuid() });
                    if (!result.Succeeded && !await roles.RoleExistsAsync(name))
                        throw new InvalidOperationException("Role provisioning failed.");
                }
                catch (Microsoft.EntityFrameworkCore.DbUpdateException)
                {
                    db.ChangeTracker.Clear();
                    if (!await roles.RoleExistsAsync(name)) throw;
                }
            }
            if (!provision) continue;
            var email = config[$"Seed:{name}:Email"];
            var password = config[$"Seed:{name}:Password"];
            if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(password))
                throw new InvalidOperationException("Development credentials required.");
            var existing = await users.FindByEmailAsync(email);
            Guid id;
            if (existing is null)
                id = (await services.GetRequiredService<Accounts>().CreateAsync(new(email,password,name))).Id;
            else
            {
                if (existing.State != "Active" || !await users.IsInRoleAsync(existing,name) ||
                    !await users.CheckPasswordAsync(existing,password))
                    throw new InvalidOperationException("Seed mismatch. Existing accounts cannot be reassigned.");
                id = existing.Id;
            }
            if (name == "Employer" && !await db.Companies.AnyAsync(x => x.UserId == id))
            {
                db.Companies.Add(new() { UserId=id, Name="Example Studio",
                    Description="Synthetic development company", Location="Test City" });
                await db.SaveChangesAsync();
            }
        }
    }
}
