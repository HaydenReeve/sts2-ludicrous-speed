using System;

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
    public void ShouldAccelerate_WithoutActionRunning_DependsOnThePhase(CombatPhase phase, bool expected)
    {
        SpeedSnapshot snapshot = activePlaySnapshot with { IsActionRunning = false, Phase = phase };

        Assert.Equal(expected, SpeedPolicy.ShouldAccelerate(snapshot, SpeedConfig.Default));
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

    [Theory]
    [InlineData("combat is ending")]
    [InlineData("combat is paused")]
    [InlineData("an action waits for the player")]
    [InlineData("an overlay is open")]
    [InlineData("a dialogue is open")]
    [InlineData("a full screen, such as the deck, is open")]
    [InlineData("the map is open")]
    [InlineData("the player picks a card from their hand")]
    public void ShouldAccelerate_WhenInterrupted_ReturnsFalse(string interruption)
    {
        SpeedSnapshot snapshot = interruption switch
        {
            "combat is ending" => activePlaySnapshot with { IsCombatEnding = true },
            "combat is paused" => activePlaySnapshot with { IsCombatPaused = true },
            "an action waits for the player" => activePlaySnapshot with { IsActionPaused = true },
            "an overlay is open" => activePlaySnapshot with { HasOverlayOpen = true },
            "a dialogue is open" => activePlaySnapshot with { HasModalOpen = true },
            "a full screen, such as the deck, is open" => activePlaySnapshot with { HasCapstoneOpen = true },
            "the map is open" => activePlaySnapshot with { IsMapOpen = true },
            "the player picks a card from their hand" => activePlaySnapshot with { IsInHandCardSelection = true },
            _ => throw new ArgumentOutOfRangeException(nameof(interruption), interruption, null),
        };

        Assert.False(SpeedPolicy.ShouldAccelerate(snapshot, SpeedConfig.Default));
    }
}
