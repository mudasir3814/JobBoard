using JobBoard.Api.Services;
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
            if (existing is null)
                await services.GetRequiredService<Accounts>().CreateAsync(new(email, password, name));
            else if (!await users.IsInRoleAsync(existing, name))
                throw new InvalidOperationException("Seed role mismatch. No role changes permitted.");
        }
    }
}
