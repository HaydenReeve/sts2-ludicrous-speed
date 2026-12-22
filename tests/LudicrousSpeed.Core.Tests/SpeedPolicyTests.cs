using Xunit;

namespace LudicrousSpeed.Core.Tests;

public sealed class SpeedPolicyTests
{
    private static readonly SpeedSnapshot activePlaySnapshot = new(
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
        false,
        true
    );

    [Theory]
    [InlineData(LudicrousLevel.X1, 1.0)]
    [InlineData(LudicrousLevel.X2, 2.0)]
    [InlineData(LudicrousLevel.X4, 4.0)]
    public void ComputeTargetTimeScale_ActiveAction_UsesLevelMultiplier(LudicrousLevel level, double expected)
    {
        SpeedConfig config = new() { LudicrousMode = level };

        Assert.True(SpeedPolicy.ShouldAccelerate(activePlaySnapshot, config));
        Assert.Equal(expected, SpeedPolicy.ComputeTargetTimeScale(activePlaySnapshot, config));
    }

    [Fact]
    public void ShouldAccelerate_Off_ReturnsFalseEvenDuringChainWait()
    {
        SpeedConfig config = new() { LudicrousMode = LudicrousLevel.Off };
        SpeedSnapshot chain = activePlaySnapshot with { IsChainWaitPending = true };

        Assert.False(SpeedPolicy.ShouldAccelerate(chain, config));
        Assert.Equal(1.0, SpeedPolicy.ComputeTargetTimeScale(chain, config));
    }

    [Theory]
    [InlineData(LudicrousLevel.X1, true, 2.0)]
    [InlineData(LudicrousLevel.X2, true, 4.0)]
    [InlineData(LudicrousLevel.X4, true, 8.0)]
    [InlineData(LudicrousLevel.X1, false, 1.0)]
    [InlineData(LudicrousLevel.X2, false, 2.0)]
    [InlineData(LudicrousLevel.X4, false, 4.0)]
    public void ComputeTargetTimeScale_ChainWait_MultipliesTheSelectedModesSpeed(
        LudicrousLevel level,
        bool isFastMode,
        double expected
    )
    {
        SpeedConfig config = new() { LudicrousMode = level };
        SpeedSnapshot chain = activePlaySnapshot with { IsChainWaitPending = true, IsFastMode = isFastMode };

        Assert.Equal(expected, SpeedPolicy.ComputeTargetTimeScale(chain, config));
    }

    [Theory]
    [InlineData(LudicrousLevel.Off, true, false)]
    [InlineData(LudicrousLevel.X1, true, true)]
    [InlineData(LudicrousLevel.X1, false, false)]
    [InlineData(LudicrousLevel.X2, false, true)]
    public void ShouldSkipHitStop_KeepsItOnlyWhereNothingChanges(LudicrousLevel level, bool isFastMode, bool expected)
    {
        SpeedConfig config = new() { LudicrousMode = level };

        Assert.Equal(
            expected,
            SpeedPolicy.ShouldSkipHitStop(activePlaySnapshot with { IsFastMode = isFastMode }, config)
        );
    }

    [Fact]
    public void ComputeTargetTimeScale_ChainWaitOutsideResolution_StaysAtNormalSpeed()
    {
        SpeedSnapshot idleChain = activePlaySnapshot with
        {
            IsActionRunning = false, Phase = CombatPhase.PlayPhase, IsChainWaitPending = true,
        };

        Assert.Equal(1.0, SpeedPolicy.ComputeTargetTimeScale(idleChain, SpeedConfig.Default));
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
    public void ShouldAccelerate_OutOfCombat_ReturnsFalse()
    {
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
