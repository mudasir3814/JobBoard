using System.Collections.Immutable;
using System.Diagnostics;
using JobBoard.Api.Data;
using JobBoard.Api.Services;
using Microsoft.EntityFrameworkCore;

namespace JobBoard.Api.Analytics;

// T168 PN02/PN03
internal static class AnalyticsDemo
{
    public static async Task RunAsync(IServiceProvider services, int workers, CancellationToken ct)
    {
        int limit = JobAnalytics.Limit(workers);
        ImmutableArray<Posting> snapshot;
        await using (var scope = services.CreateAsyncScope())
        {
            var db = scope.ServiceProvider.GetRequiredService<JobBoardContext>();
            await LocalDatabase.VerifyAsync(db, "Development");
            var visible = await new JobDiscovery(db, TimeProvider.System).Available(null)
                .Select(j => new { j.CategoryId, j.RequiredSkills }).ToListAsync(ct);
            snapshot = [.. visible.Select(j => new Posting(j.CategoryId, [.. j.RequiredSkills]))];
        }

        var live = JobAnalytics.Sequential(snapshot, ct);
        Check(live, JobAnalytics.ComputeParallel(snapshot, limit, ct).Rows);
        Console.WriteLine($"Visible jobs={snapshot.Length} CPUs={Environment.ProcessorCount} cap={limit}");
        foreach (var row in live)
            Console.WriteLine($"{row.Id} jobs={row.Jobs} " +
                string.Join(", ", row.Skills.Select(s => $"{s.Name}={s.Count}")));

        foreach (int size in new[] { 1000, 500000 })
            Benchmark(Synthetic(size, ct), limit, ct);
    }

    private static ImmutableArray<Posting> Synthetic(int size, CancellationToken ct)
    {
        var random = new Random(165);
        string[] skills = ["SQL","C#","React"," sql ","Python","Java","Git","Docker","Go","CSS","Linux","Azure"];
        var rows = ImmutableArray.CreateBuilder<Posting>(size);
        for (int i = 0; i < size; i++)
        {
            ct.ThrowIfCancellationRequested();
            var id = new Guid(random.Next(16), 0, 0, 0,0,0,0,0,0,0,0);
            rows.Add(new(id, [.. random.GetItems(skills, 8)]));
        }
        return rows.MoveToImmutable();
    }

    private static void Check(CategorySummary[] a, CategorySummary[] b)
    {
        if (!JobAnalytics.Equivalent(a, b)) throw new InvalidOperationException("Analytics mismatch.");
    }

    private static void Benchmark(ImmutableArray<Posting> jobs, int limit, CancellationToken ct)
    {
        using var process = Process.GetCurrentProcess();
        var reference = JobAnalytics.Sequential(jobs, ct);
        Check(reference, JobAnalytics.ComputeParallel(jobs, limit, ct).Rows);
        Console.WriteLine($"jobs={jobs.Length} seed=165 pair mode elapsed_ms cpu_ms peak");
        var times = new double[2][] { new double[5], new double[5] };
        for (int pair = 0; pair < 5; pair++)
        for (int step = 0; step < 2; step++)
        {
            int mode = (pair + step) % 2;
            var cpu = process.TotalProcessorTime;
            long start = Stopwatch.GetTimestamp();
            var (rows, peak) = mode == 0 ? (JobAnalytics.Sequential(jobs, ct), 1)
                : JobAnalytics.ComputeParallel(jobs, limit, ct);
            double elapsed = Stopwatch.GetElapsedTime(start).TotalMilliseconds;
            double used = (process.TotalProcessorTime - cpu).TotalMilliseconds;
            Check(reference, rows);
            times[mode][pair] = elapsed;
            Console.WriteLine($"{pair+1} {(mode == 0 ? "seq" : "par")} {elapsed:F3} {used:F3} {peak}");
        }
        double seq = times[0].Order().ElementAt(2), par = times[1].Order().ElementAt(2);
        Console.WriteLine($"Equivalent. Median ms seq={seq:F3} par={par:F3} speedup={seq/par:F3}x");
    }
}
