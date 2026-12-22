using Xunit;

namespace LudicrousSpeed.Core.Tests;

public sealed class TimeScaleArbiterTests
{
    private static readonly SpeedSnapshot activeSnapshot = new(
        true,
        false,
        false,
        true,
        false,
        CombatPhase.PlayPhase,
        false,
        false,
        false,
        false,
        false,
        false
    );

    private static readonly SpeedSnapshot idleSnapshot = activeSnapshot with { IsActionRunning = false };

    private static readonly SpeedConfig fourTimes = new() { LudicrousMode = LudicrousLevel.X4 };

    [Fact]
    public void Step_WhenNeverOwnedAndInactive_DoesNotWriteEngineTimeScale()
    {
        TimeScaleArbiter arbiter = new();

        TimeScaleDecision decision = arbiter.Step(idleSnapshot, fourTimes);

        Assert.False(decision.ShouldWrite);
        Assert.False(arbiter.OwnsTimeScale);
    }

    [Fact]
    public void Step_TransitionsActiveThenSteadyThenRestore()
    {
        TimeScaleArbiter arbiter = new();

        TimeScaleDecision first = arbiter.Step(activeSnapshot, fourTimes);
        TimeScaleDecision steady = arbiter.Step(activeSnapshot, fourTimes);
        bool ownsWhileActive = arbiter.OwnsTimeScale;
        TimeScaleDecision restore = arbiter.Step(idleSnapshot, fourTimes);
        TimeScaleDecision afterRestore = arbiter.Step(idleSnapshot, fourTimes);

        Assert.True(first.ShouldWrite);
        Assert.True(first.IsAccelerating);
        Assert.Equal(4.0, first.TimeScale);

        Assert.False(steady.ShouldWrite);
        Assert.True(ownsWhileActive);

        Assert.True(restore.ShouldWrite);
        Assert.False(restore.IsAccelerating);
        Assert.Equal(1.0, restore.TimeScale);
        Assert.False(arbiter.OwnsTimeScale);

        Assert.False(afterRestore.ShouldWrite);
    }

    [Fact]
    public void Step_ChainWaitStartsWhileActive_ReappliesChainSpeed()
    {
        TimeScaleArbiter arbiter = new();
        _ = arbiter.Step(activeSnapshot, fourTimes);

        SpeedConfig faster = fourTimes with { ChainSpeed = 6.0 };
        TimeScaleDecision updated = arbiter.Step(activeSnapshot with { IsChainWaitPending = true }, faster);

        Assert.True(updated.ShouldWrite);
        Assert.True(updated.IsAccelerating);
        Assert.Equal(6.0, updated.TimeScale);
        Assert.Equal(6.0, arbiter.LastAppliedTimeScale);
    }

    [Fact]
    public void Step_LevelDroppedToOneWhileActive_RestoresAndReleasesOwnership()
    {
        TimeScaleArbiter arbiter = new();
        _ = arbiter.Step(activeSnapshot, fourTimes);

        SpeedConfig unity = fourTimes with { LudicrousMode = LudicrousLevel.X1 };
        TimeScaleDecision updated = arbiter.Step(activeSnapshot, unity);

        Assert.True(updated.ShouldWrite);
        Assert.False(updated.IsAccelerating);
        Assert.Equal(1.0, updated.TimeScale);
        Assert.False(arbiter.OwnsTimeScale);
    }

    [Fact]
    public void Step_ChainSpeedDeltaWithinEpsilon_ReturnsNoChange()
    {
        TimeScaleArbiter arbiter = new();
        _ = arbiter.Step(activeSnapshot, fourTimes);

        SpeedConfig tiny = fourTimes with { ChainSpeed = 4.00005 };
        TimeScaleDecision decision = arbiter.Step(activeSnapshot with { IsChainWaitPending = true }, tiny);

        Assert.False(decision.ShouldWrite);
        Assert.True(arbiter.OwnsTimeScale);
    }

    [Fact]
    public void Step_NonFiniteChainSpeed_NeverClaimsOwnershipOrPoisonsState()
    {
        TimeScaleArbiter arbiter = new();
        SpeedConfig invalid = new() { LudicrousMode = LudicrousLevel.X1, ChainSpeed = double.NaN };

        TimeScaleDecision decision = arbiter.Step(activeSnapshot with { IsChainWaitPending = true }, invalid);

        Assert.False(decision.ShouldWrite);
        Assert.False(arbiter.OwnsTimeScale);
        Assert.Equal(1.0, arbiter.LastAppliedTimeScale);
    }

    [Fact]
    public void Step_ActionEndsIntoBusyPhase_StaysAcceleratedWithoutFlicker()
    {
        TimeScaleArbiter arbiter = new();
        _ = arbiter.Step(activeSnapshot, fourTimes);

        SpeedSnapshot endTurn = activeSnapshot with { IsActionRunning = false, Phase = CombatPhase.EndTurnPhaseOne };
        TimeScaleDecision decision = arbiter.Step(endTurn, fourTimes);

        Assert.False(decision.ShouldWrite);
        Assert.True(arbiter.OwnsTimeScale);
    }

    [Fact]
    public void Reset_WhenOwned_RestoresNormalTimeScaleOnce()
    {
        TimeScaleArbiter arbiter = new();
        _ = arbiter.Step(activeSnapshot, fourTimes);

        TimeScaleDecision reset = arbiter.Reset();
        TimeScaleDecision second = arbiter.Reset();

        Assert.True(reset.ShouldWrite);
        Assert.False(reset.IsAccelerating);
        Assert.Equal(1.0, reset.TimeScale);
        Assert.False(second.ShouldWrite);
    }
}
