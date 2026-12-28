using JobBoard.Api.Entities;
using JobBoard.Api.Services;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace JobBoard.Api.Data;

// Invoked only after the Development provisioning checks. Never reset existing rows.
public static class DiscoverySeed
{
    private static Guid Key(int i) => Guid.Parse($"b04d2026-0400-4000-8000-{i:D12}");

    public static async Task Initialize(IServiceProvider services,IHostEnvironment env)
    {
        var config=services.GetRequiredService<IConfiguration>();
        if (!env.IsDevelopment() || !config.GetValue<bool>("Seed:Enabled"))
            throw new InvalidOperationException("Development only.");
        var db=services.GetRequiredService<JobBoardContext>();
        await LocalDatabase.VerifyAsync(db,"Development");
        var users=services.GetRequiredService<UserManager<ApplicationUser>>();
        var roles=services.GetRequiredService<RoleManager<IdentityRole<Guid>>>();
        var accounts=services.GetRequiredService<Accounts>();
        var password=config["Seed:Employer:Password"];
        if (string.IsNullOrWhiteSpace(password))
            throw new InvalidOperationException("A synthetic employer password is required.");
        if (!await roles.RoleExistsAsync("Employer"))
            throw new InvalidOperationException("The Employer role must already exist before discovery seeding.");
        string[] companies=["Cedar Circuit","Indigo Workshop","Meridian Learning","Orchid Media","Summit Ledger","Delta Supply"];
        string[] categories=["Engineering","Design","Education","Marketing","Finance","Operations"];
        string[] titles=["Software Engineer","Product Designer","Learning Specialist","Campaign Manager","Financial Analyst","Operations Coordinator"];
        string[] skills=["C#","Prototyping","Curriculum planning","Content strategy","Forecasting","Logistics"];
        string[] locations=["Lahore","Karachi","Islamabad","Multan","Peshawar"];
        string[] types=["full-time","part-time","internship","remote"];
        var categoryIds=await db.Categories.ToDictionaryAsync(c=>c.NormalizedName,c=>c.Id);
        var missingCategories=categories.Where(name=>!categoryIds.ContainsKey(name.ToUpperInvariant())).ToArray();
        if (missingCategories.Length>0)
            throw new InvalidOperationException("All six discovery categories must already exist.");
        var existingOwners=new ApplicationUser?[companies.Length];
        for (int n=0;n<companies.Length;n++)
        {
            var existing=await users.FindByEmailAsync($"discovery-{n}@example.invalid");
            if (existing==null) continue;
            var company=await db.Companies.FindAsync(existing.Id);
            if (existing.State!="Active" || !await users.IsInRoleAsync(existing,"Employer") ||
                !await users.CheckPasswordAsync(existing,password) ||
                company!=null && company.Name!=companies[n])
                throw new InvalidOperationException("Synthetic account conflict.");
            existingOwners[n]=existing;
        }
        var owners=new Guid[companies.Length];
        for (int n=0;n<companies.Length;n++)
        {
            owners[n]=existingOwners[n]?.Id ??
                (await accounts.CreateAsync(new($"discovery-{n}@example.invalid",password,"Employer"))).Id;
            if (await db.Companies.FindAsync(owners[n])==null)
                db.Companies.Add(new(){UserId=owners[n],Name=companies[n],Description="Synthetic development company",Location=locations[n%5]});
            await db.SaveChangesAsync();
        }

        var anchor=await db.Jobs.Where(j=>j.Id==Key(0)).Select(j=>j.PostedAt).SingleOrDefaultAsync()
            ?? new DateTimeOffset(DateTime.UtcNow.Date,TimeSpan.Zero);
        var ids=Enumerable.Range(0,1028).Select(Key).ToArray();
        var existingIds=await db.Jobs.Where(j=>ids.Contains(j.Id)).Select(j=>j.Id).ToHashSetAsync();
        for (int i=0;i<ids.Length;i++)
        {
            if (existingIds.Contains(ids[i])) continue;
            var n=i%6;
            var salary=30000+5000*(i%35);
            var state=i switch {1024=>"Closed",1025=>"Deleted",1026=>"Removed",_=>"Open"};
            var type=types[(i/6+i)%4];
            var title=type=="internship" ? titles[n]+" Intern" : (i/6%3==0?"Senior ":"")+titles[n];
            db.Jobs.Add(new Job {
                Id=ids[i],CompanyId=owners[(i/7+n)%6],CategoryId=categoryIds[categories[n].ToUpperInvariant()],
                Title=title,Description=$"Work with a multidisciplinary team on {skills[n]} projects. Share progress and mentor peers. "+(i<25?"Orbit cohort. ":"")+$"Synthetic vacancy {i:D4}.",
                RequiredSkills=[skills[n],"Communication"],JobType=type,Location=locations[i%5],
                MinSalary=salary,MaxSalary=salary+20000+(i%4)*5000,
                PostedAt=anchor.AddDays(-(i/8%28)),State=state,
                ClosedAt=state=="Closed"?anchor:null,RemovedAt=state is "Deleted" or "Removed"?anchor:null,
                DeadlineDate=Availability.Today(anchor).AddDays(30+i%60)
            });
        }
        await db.SaveChangesAsync();
        Console.WriteLine($"Discovery fixture anchor {anchor:O}, inserted {ids.Length-existingIds.Count}, total keys {ids.Length}.");
    }
}
