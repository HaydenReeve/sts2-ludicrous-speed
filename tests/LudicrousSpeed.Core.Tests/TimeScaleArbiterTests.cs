using Xunit;

namespace LudicrousSpeed.Core.Tests;

public sealed class TimeScaleArbiterTests
{
    private static readonly SpeedSnapshot activeSnapshot = new(
        true,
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
        false
    );

    private static readonly SpeedSnapshot idleSnapshot = activeSnapshot with { IsActionRunning = false };

    [Fact]
    public void Step_WhenNeverOwnedAndInactive_DoesNotWriteEngineTimeScale()
    {
        TimeScaleArbiter arbiter = new();

        TimeScaleDecision decision = arbiter.Step(idleSnapshot, SpeedConfig.Default);

        Assert.False(decision.ShouldWrite);
        Assert.False(arbiter.OwnsTimeScale);
    }

    [Fact]
    public void Step_TransitionsActiveThenSteadyThenRestore()
    {
        TimeScaleArbiter arbiter = new();

        TimeScaleDecision first = arbiter.Step(activeSnapshot, SpeedConfig.Default);
        TimeScaleDecision steady = arbiter.Step(activeSnapshot, SpeedConfig.Default);
        bool ownsWhileActive = arbiter.OwnsTimeScale;
        TimeScaleDecision restore = arbiter.Step(idleSnapshot, SpeedConfig.Default);
        TimeScaleDecision afterRestore = arbiter.Step(idleSnapshot, SpeedConfig.Default);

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
    public void Step_ConfigMultiplierChangedWhileActive_ReappliesTarget()
    {
        TimeScaleArbiter arbiter = new();
        _ = arbiter.Step(activeSnapshot, SpeedConfig.Default);

        SpeedConfig faster = new() { Enabled = true, SpeedMultiplier = 6.0 };
        TimeScaleDecision updated = arbiter.Step(activeSnapshot, faster);

        Assert.True(updated.ShouldWrite);
        Assert.True(updated.IsAccelerating);
        Assert.Equal(6.0, updated.TimeScale);
        Assert.Equal(6.0, arbiter.LastAppliedTimeScale);
    }

    [Fact]
    public void Step_MultiplierDroppedToOneWhileActive_RestoresAndReleasesOwnership()
    {
        TimeScaleArbiter arbiter = new();
        _ = arbiter.Step(activeSnapshot, SpeedConfig.Default);

        SpeedConfig unity = new() { Enabled = true, SpeedMultiplier = 1.0 };
        TimeScaleDecision updated = arbiter.Step(activeSnapshot, unity);

        Assert.True(updated.ShouldWrite);
        Assert.False(updated.IsAccelerating);
        Assert.Equal(1.0, updated.TimeScale);
        Assert.False(arbiter.OwnsTimeScale);
    }

    [Fact]
    public void Step_MultiplierDeltaWithinEpsilon_ReturnsNoChange()
    {
        TimeScaleArbiter arbiter = new();
        _ = arbiter.Step(activeSnapshot, SpeedConfig.Default);

        SpeedConfig tiny = new() { Enabled = true, SpeedMultiplier = 4.00005 };
        TimeScaleDecision decision = arbiter.Step(activeSnapshot, tiny);

        Assert.False(decision.ShouldWrite);
        Assert.True(arbiter.OwnsTimeScale);
    }

    [Fact]
    public void Step_NonFiniteMultiplier_NeverClaimsOwnershipOrPoisonsState()
    {
        TimeScaleArbiter arbiter = new();
        SpeedConfig invalid = new() { Enabled = true, SpeedMultiplier = double.NaN };

        TimeScaleDecision decision = arbiter.Step(activeSnapshot, invalid);

        Assert.False(decision.ShouldWrite);
        Assert.False(arbiter.OwnsTimeScale);
        Assert.Equal(1.0, arbiter.LastAppliedTimeScale);
    }

    [Fact]
    public void Step_ActionEndsIntoBusyPhase_StaysAcceleratedWithoutFlicker()
    {
        TimeScaleArbiter arbiter = new();
        _ = arbiter.Step(activeSnapshot, SpeedConfig.Default);

        SpeedSnapshot endTurn = activeSnapshot with { IsActionRunning = false, Phase = CombatPhase.EndTurnPhaseOne };
        TimeScaleDecision decision = arbiter.Step(endTurn, SpeedConfig.Default);

        Assert.False(decision.ShouldWrite);
        Assert.True(arbiter.OwnsTimeScale);
    }

    [Fact]
    public void Reset_WhenOwned_RestoresNormalTimeScaleOnce()
    {
        TimeScaleArbiter arbiter = new();
        _ = arbiter.Step(activeSnapshot, SpeedConfig.Default);

        TimeScaleDecision reset = arbiter.Reset();
        TimeScaleDecision second = arbiter.Reset();

        Assert.True(reset.ShouldWrite);
        Assert.False(reset.IsAccelerating);
        Assert.Equal(1.0, reset.TimeScale);
        Assert.False(second.ShouldWrite);
    }
}
