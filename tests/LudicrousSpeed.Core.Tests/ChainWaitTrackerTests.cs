using System.Threading.Tasks;

using Xunit;

namespace LudicrousSpeed.Core.Tests;

public sealed class ChainWaitTrackerTests
{
    [Fact]
    public void IsPending_TracksOverlappingWaitsUntilAllComplete()
    {
        ChainWaitTracker tracker = new();
        TaskCompletionSource first = new();
        TaskCompletionSource second = new();

        tracker.Add(first.Task);
        tracker.Add(second.Task);
        first.SetResult();
        bool pendingAfterFirst = tracker.IsPending;
        second.SetCanceled();

        Assert.True(pendingAfterFirst);
        Assert.False(tracker.IsPending);
    }

    [Fact]
    public void Reset_ForgetsWaitsThatNeverComplete()
    {
        ChainWaitTracker tracker = new();
        tracker.Add(new TaskCompletionSource().Task);

        tracker.Reset();

        Assert.False(tracker.IsPending);
    }
}
