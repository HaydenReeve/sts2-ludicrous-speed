using Xunit;

namespace LudicrousSpeed.Core.Tests;

/// <summary>
///     Plays the frames of a fight, and checks the speed that the game runs at after each one.
/// </summary>
public sealed class GameSpeedTests
{
    private static readonly SpeedSnapshot playerThinks = new(
        true,
        false,
        false,
        false,
        CombatPhase.PlayPhase,
        false,
        false,
        false,
        true
    );

    private readonly TimeScaleArbiter arbiter = new();
    private double gameSpeed = 1.0;
    private LudicrousLevel level = LudicrousLevel.X4;

    [Fact]
    public void A_turn_runs_fast_until_the_player_can_act_again()
    {
        Assert.Equal(1.0, SpeedAfter(playerThinks));
        Assert.Equal(4.0, SpeedAfter(playerThinks with { IsActionRunning = true }));
        Assert.Equal(4.0, SpeedAfter(playerThinks with { IsActionRunning = true }));
        Assert.Equal(4.0, SpeedAfter(playerThinks with { Phase = CombatPhase.EndTurnPhaseOne }));
        Assert.Equal(4.0, SpeedAfter(playerThinks with { Phase = CombatPhase.NotPlayPhase }));
        Assert.Equal(1.0, SpeedAfter(playerThinks));
    }

    [Theory]
    [InlineData(LudicrousLevel.X2, 2.0)]
    [InlineData(LudicrousLevel.X4, 4.0)]
    public void The_opening_of_a_fight_runs_at_the_level(LudicrousLevel chosen, double expected)
    {
        level = chosen;

        Assert.Equal(expected, SpeedAfter(playerThinks with { Phase = CombatPhase.NotPlayPhase }));
        Assert.Equal(1.0, SpeedAfter(playerThinks));
    }

    [Fact]
    public void One_times_never_changes_the_speed()
    {
        level = LudicrousLevel.X1;
        gameSpeed = 1.5;

        Assert.Equal(1.5, SpeedAfter(playerThinks with { Phase = CombatPhase.NotPlayPhase }));
        Assert.Equal(1.5, SpeedAfter(playerThinks with { IsActionRunning = true }));
        Assert.Equal(1.5, SpeedAfter(playerThinks));
    }

    [Fact]
    public void A_speed_that_another_mod_sets_stays()
    {
        SpeedSnapshot cardPlays = playerThinks with { IsActionRunning = true };

        gameSpeed = 1.5;
        Assert.Equal(1.5, SpeedAfter(playerThinks));

        Assert.Equal(4.0, SpeedAfter(cardPlays));
        gameSpeed = 1.5;
        Assert.Equal(1.5, SpeedAfter(cardPlays));

        Assert.Equal(1.0, SpeedAfter(playerThinks));
        gameSpeed = 1.5;
        Assert.Equal(1.5, SpeedAfter(playerThinks));
    }

    [Theory]
    [InlineData(LudicrousLevel.X2, 2.0)]
    [InlineData(LudicrousLevel.X1, 1.0)]
    [InlineData(LudicrousLevel.Off, 1.0)]
    public void A_slower_level_takes_effect_in_the_middle_of_an_action(LudicrousLevel slower, double expected)
    {
        SpeedSnapshot cardPlays = playerThinks with { IsActionRunning = true };
        Assert.Equal(4.0, SpeedAfter(cardPlays));

        level = slower;

        Assert.Equal(expected, SpeedAfter(cardPlays));
    }

    [Fact]
    public void Normal_speed_returns_when_the_mod_can_no_longer_read_the_game()
    {
        Assert.Equal(4.0, SpeedAfter(playerThinks with { IsActionRunning = true }));

        Apply(arbiter.Reset());

        Assert.Equal(1.0, gameSpeed);
    }

    // Copies what SpeedRuntime does on each frame of the game. No test covers SpeedRuntime itself.
    private double SpeedAfter(SpeedSnapshot frame)
    {
        Apply(arbiter.Step(frame, new SpeedConfig { LudicrousMode = level }));

        return gameSpeed;
    }

    private void Apply(TimeScaleDecision decision)
    {
        if (decision.ShouldWrite)
            gameSpeed = decision.TimeScale;
    }
}
