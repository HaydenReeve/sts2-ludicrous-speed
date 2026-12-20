using Xunit;

namespace LudicrousSpeed.Core.Tests;

public sealed class SpeedPolicyTests
{
    private static readonly SpeedSnapshot activePlaySnapshot = new(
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

    [Fact]
    public void ShouldAccelerate_ActiveActionInFastMode_ReturnsTrue()
    {
        Assert.True(SpeedPolicy.ShouldAccelerate(activePlaySnapshot, SpeedConfig.Default));
        Assert.Equal(
            SpeedConfig.DEFAULT_SPEED_MULTIPLIER,
            SpeedPolicy.ComputeTargetTimeScale(activePlaySnapshot, SpeedConfig.Default)
        );
    }

    [Fact]
    public void ShouldAccelerate_DisabledConfig_ReturnsFalse()
    {
        SpeedConfig config = new() { Enabled = false, SpeedMultiplier = 6.0 };

        Assert.False(SpeedPolicy.ShouldAccelerate(activePlaySnapshot, config));
        Assert.Equal(1.0, SpeedPolicy.ComputeTargetTimeScale(activePlaySnapshot, config));
    }

    [Theory]
    [InlineData(1.0)]
    [InlineData(0.0)]
    [InlineData(-2.0)]
    [InlineData(double.NaN)]
    [InlineData(double.PositiveInfinity)]
    [InlineData(double.NegativeInfinity)]
    public void ShouldAccelerate_NonAcceleratingOrNonFiniteMultiplier_ReturnsFalse(double multiplier)
    {
        SpeedConfig config = new() { Enabled = true, SpeedMultiplier = multiplier };

        Assert.False(SpeedPolicy.ShouldAccelerate(activePlaySnapshot, config));
        Assert.Equal(1.0, SpeedPolicy.ComputeTargetTimeScale(activePlaySnapshot, config));
    }

    [Fact]
    public void ComputeTargetTimeScale_UnclampedHighMultiplier_ClampsToMax()
    {
        SpeedConfig config = new() { Enabled = true, SpeedMultiplier = 100.0 };

        Assert.True(SpeedPolicy.ShouldAccelerate(activePlaySnapshot, config));
        Assert.Equal(SpeedConfig.MAX_SPEED_MULTIPLIER, SpeedPolicy.ComputeTargetTimeScale(activePlaySnapshot, config));
    }

    [Fact]
    public void ShouldAccelerate_IdlePlayPhaseOrCoopWait_ReturnsFalse()
    {
        SpeedSnapshot idle = activePlaySnapshot with { IsActionRunning = false, Phase = CombatPhase.PlayPhase };

        Assert.False(SpeedPolicy.ShouldAccelerate(idle, SpeedConfig.Default));
        Assert.Equal(1.0, SpeedPolicy.ComputeTargetTimeScale(idle, SpeedConfig.Default));
    }

    [Theory]
    [InlineData(CombatPhase.PreCombatSetup, true)]
    [InlineData(CombatPhase.PreEndTurnPhaseOne, true)]
    [InlineData(CombatPhase.EndTurnPhaseOne, true)]
    [InlineData(CombatPhase.EndTurnPhaseOneFlush, true)]
    [InlineData(CombatPhase.NotPlayPhase, true)]
    [InlineData(CombatPhase.NotInCombat, false)]
    [InlineData(CombatPhase.PlayPhase, false)]
    [InlineData(CombatPhase.Unknown, false)]
    public void IsBusyPhase_MatchesExplicitWhitelist(CombatPhase phase, bool expected)
    {
        Assert.Equal(expected, SpeedPolicy.IsBusyPhase(phase));
    }

    [Theory]
    [InlineData(CombatPhase.PreCombatSetup)]
    [InlineData(CombatPhase.PreEndTurnPhaseOne)]
    [InlineData(CombatPhase.EndTurnPhaseOne)]
    [InlineData(CombatPhase.EndTurnPhaseOneFlush)]
    [InlineData(CombatPhase.NotPlayPhase)]
    public void ShouldAccelerate_BusyPhaseWithoutActionRunning_ReturnsTrue(CombatPhase phase)
    {
        SpeedSnapshot snapshot = activePlaySnapshot with { IsActionRunning = false, Phase = phase };

        Assert.True(SpeedPolicy.ShouldAccelerate(snapshot, SpeedConfig.Default));
    }

    [Theory]
    [InlineData(CombatPhase.Unknown)]
    [InlineData(CombatPhase.NotInCombat)]
    public void ShouldAccelerate_ActionRunningInCombat_TakesPrecedenceOverUnknownOrNotInCombatPhase(CombatPhase phase)
    {
        SpeedSnapshot snapshot = activePlaySnapshot with { IsActionRunning = true, Phase = phase };

        Assert.True(SpeedPolicy.ShouldAccelerate(snapshot, SpeedConfig.Default));
    }

    [Fact]
    public void ShouldAccelerate_NonFastModeOrOutOfCombat_ReturnsFalse()
    {
        Assert.False(SpeedPolicy.ShouldAccelerate(activePlaySnapshot with { IsFastMode = false }, SpeedConfig.Default));
        Assert.False(SpeedPolicy.ShouldAccelerate(activePlaySnapshot with { IsInCombat = false }, SpeedConfig.Default));
    }

    [Fact]
    public void ShouldAccelerate_AnyPauseOrPromptGate_ReturnsFalse()
    {
        Assert.False(
            SpeedPolicy.ShouldAccelerate(activePlaySnapshot with { IsCombatEnding = true }, SpeedConfig.Default)
        );
        Assert.False(
            SpeedPolicy.ShouldAccelerate(activePlaySnapshot with { IsCombatPaused = true }, SpeedConfig.Default)
        );
        Assert.False(
            SpeedPolicy.ShouldAccelerate(activePlaySnapshot with { IsActionPaused = true }, SpeedConfig.Default)
        );
        Assert.False(
            SpeedPolicy.ShouldAccelerate(activePlaySnapshot with { HasOverlayOpen = true }, SpeedConfig.Default)
        );
        Assert.False(
            SpeedPolicy.ShouldAccelerate(activePlaySnapshot with { HasModalOpen = true }, SpeedConfig.Default)
        );
        Assert.False(
            SpeedPolicy.ShouldAccelerate(activePlaySnapshot with { HasCapstoneOpen = true }, SpeedConfig.Default)
        );
        Assert.False(SpeedPolicy.ShouldAccelerate(activePlaySnapshot with { IsMapOpen = true }, SpeedConfig.Default));
        Assert.False(
            SpeedPolicy.ShouldAccelerate(activePlaySnapshot with { IsInHandCardSelection = true }, SpeedConfig.Default)
        );
    }
}
