using Xunit;

namespace LudicrousSpeed.Core.Tests;

public sealed class ChainWaitTrackerTests
{
    [Fact]
    public void IsPending_TracksOverlappingWaitsUntilAllEnd()
    {
        ChainWaitTracker tracker = new();

        long first = tracker.Begin();
        long second = tracker.Begin();
        tracker.End(first);
        bool pendingAfterFirst = tracker.IsPending;
        tracker.End(second);

        Assert.True(pendingAfterFirst);
        Assert.False(tracker.IsPending);
    }

    [Fact]
    public void End_WithoutBegin_NeverGoesNegative()
    {
        ChainWaitTracker tracker = new();

        tracker.End(0);
        long token = tracker.Begin();

        Assert.True(tracker.IsPending);
        tracker.End(token);
        Assert.False(tracker.IsPending);
    }

    [Fact]
    public void Reset_IgnoresWaitsThatBeganBeforeIt()
    {
        ChainWaitTracker tracker = new();
        long stale = tracker.Begin();

        tracker.Reset();
        long fresh = tracker.Begin();
        tracker.End(stale);

        Assert.True(tracker.IsPending);
        tracker.End(fresh);
        Assert.False(tracker.IsPending);
    }
}
