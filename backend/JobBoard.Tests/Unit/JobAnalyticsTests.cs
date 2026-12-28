using JobBoard.Api.Analytics;
using System.Collections.Immutable;

public class JobAnalyticsTests
{
    // T166 PN02
    [Theory]
    [InlineData(1)]
    [InlineData(2)]
    [InlineData(99)]
    public void CountsEachSkillOnceAndBreaksTiesByName(int requested)
    {
        var a = Guid.Empty;
        var b = new Guid(1,0,0,new byte[8]);
        ImmutableArray<Posting> input = [
            new(b, []), new(a, [" sql ", "SQL", " ", "e", "D", "C", "B", "a"]), new(a, ["Sql"])
        ];
        var expected = JobAnalytics.Sequential(input, TestContext.Current.CancellationToken);
        var actual = JobAnalytics.ComputeParallel(input, requested, TestContext.Current.CancellationToken);
        Assert.Equal(Math.Min(requested, Math.Min(4, Environment.ProcessorCount)), JobAnalytics.Limit(requested));
        Assert.InRange(actual.Peak, 1, JobAnalytics.Limit(requested));
        Assert.Equal(new[] {a,b}, expected.Select(x => x.Id));
        Assert.Equal(2, expected[0].Jobs);
        Assert.Equal(1, expected[1].Jobs);
        Assert.Empty(expected[1].Skills);
        Assert.Equal(new[] {"SQL:2","A:1","B:1","C:1","D:1"},
            expected[0].Skills.Select(x => $"{x.Name}:{x.Count}"));
        Assert.True(JobAnalytics.Equivalent(expected, actual.Rows));
    }

    [Fact]
    public void EmptySingleAndCancelled()
    {
        ImmutableArray<Posting> one = [new(Guid.Empty, ["C#"])];
        Assert.Empty(JobAnalytics.Sequential([], TestContext.Current.CancellationToken));
        Assert.Empty(JobAnalytics.ComputeParallel([], 4, TestContext.Current.CancellationToken).Rows);
        Assert.Equal(new Skill("C#", 1), Assert.Single(Assert.Single(JobAnalytics.ComputeParallel(one, 1, TestContext.Current.CancellationToken).Rows).Skills));
        Assert.Throws<ArgumentOutOfRangeException>(() => JobAnalytics.ComputeParallel(one, 0, TestContext.Current.CancellationToken));
        var cancelled = new CancellationToken(true);
        Assert.ThrowsAny<OperationCanceledException>(() => JobAnalytics.Sequential(one, cancelled));
        Assert.ThrowsAny<OperationCanceledException>(() => JobAnalytics.ComputeParallel(one, 4, cancelled));
    }
}
