using System.Collections.Immutable;

namespace JobBoard.Api.Analytics;

public readonly record struct Posting(Guid CategoryId, ImmutableArray<string> Skills);
public record Skill(string Name, int Count);
public record CategorySummary(Guid Id, int Jobs, Skill[] Skills);

// T167 PN02. Only detached values enter this computation.
public static class JobAnalytics
{
    private sealed class Counts
    {
        public int Jobs;
        public readonly Dictionary<string,int> Skills = new(StringComparer.Ordinal);
    }

    public static int Limit(int requested)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(requested);
        return Math.Min(requested, Math.Min(Environment.ProcessorCount, 4));
    }

    private static Counts Bucket(Dictionary<Guid,Counts> map, Guid id)
    {
        if (!map.TryGetValue(id, out var counts)) map[id] = counts = new();
        return counts;
    }

    private static Dictionary<Guid,Counts> Count(ImmutableArray<Posting> jobs, int start, int end, CancellationToken ct)
    {
        var totals = new Dictionary<Guid,Counts>();
        var seen = new HashSet<string>(StringComparer.Ordinal);
        ct.ThrowIfCancellationRequested();
        for (int i = start; i < end; i++)
        {
            ct.ThrowIfCancellationRequested();
            var category = Bucket(totals, jobs[i].CategoryId);
            category.Jobs++;
            seen.Clear();
            foreach (var raw in jobs[i].Skills)
            {
                var name = raw.Trim().ToUpperInvariant();
                if (name.Length > 0 && seen.Add(name))
                    category.Skills[name] = category.Skills.GetValueOrDefault(name) + 1;
            }
        }
        return totals;
    }

    private static CategorySummary[] Rank(Dictionary<Guid,Counts> totals) =>
        totals.OrderBy(x => x.Key).Select(x => new CategorySummary(x.Key, x.Value.Jobs,
            x.Value.Skills.OrderByDescending(s => s.Value).ThenBy(s => s.Key, StringComparer.Ordinal)
                .Take(5).Select(s => new Skill(s.Key, s.Value)).ToArray())).ToArray();

    public static CategorySummary[] Sequential(ImmutableArray<Posting> jobs, CancellationToken ct = default) =>
        Rank(Count(jobs, 0, jobs.Length, ct));

    public static (CategorySummary[] Rows, int Peak) ComputeParallel(
        ImmutableArray<Posting> jobs, int requested, CancellationToken ct = default)
    {
        int parts = Math.Min(jobs.Length, Limit(requested));
        var partials = new Dictionary<Guid,Counts>[parts];
        var options = new ParallelOptions { MaxDegreeOfParallelism = Limit(requested), CancellationToken = ct };
        int active = 0, peak = 0;
        var gate = new object();
        Parallel.ForEach(Enumerable.Range(0, parts), options, part =>
        {
            int start = (int)((long)part * jobs.Length / parts);
            int end = (int)((long)(part + 1) * jobs.Length / parts);
            lock (gate) peak = Math.Max(peak, ++active);
            try { partials[part] = Count(jobs, start, end, ct); }
            finally { lock (gate) active--; }
        });

        // Merge complete histograms before trimming to five skills.
        var totals = new Dictionary<Guid,Counts>();
        foreach (var local in partials)
        foreach (var (id, counts) in local)
        {
            ct.ThrowIfCancellationRequested();
            var target = Bucket(totals, id);
            target.Jobs += counts.Jobs;
            foreach (var (skill, count) in counts.Skills)
                target.Skills[skill] = target.Skills.GetValueOrDefault(skill) + count;
        }
        return (Rank(totals), peak);
    }

    public static bool Equivalent(CategorySummary[] left, CategorySummary[] right) =>
        left.Length == right.Length && left.Zip(right).All(pair =>
            pair.First.Id == pair.Second.Id && pair.First.Jobs == pair.Second.Jobs &&
            pair.First.Skills.SequenceEqual(pair.Second.Skills));
}
