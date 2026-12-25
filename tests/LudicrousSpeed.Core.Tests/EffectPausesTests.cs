using Xunit;

namespace LudicrousSpeed.Core.Tests;

public sealed class EffectPausesTests
{
    [Theory]
    [InlineData("Models.Powers.PersonalHivePower", 0.5f)]
    [InlineData("Commands.CardPileCmd", 0.1f)]
    [InlineData("Models.Powers.EnragePower", 0.5f)]
    [InlineData("Models.Monsters.SoulFysh", 1f)]
    [InlineData("Models.Monsters.TheInsatiable", 1f)]
    public void IsMissedByFastMode_AddedCardOrTrigger_ReturnsTrue(string caller, float seconds)
    {
        Assert.True(EffectPauses.IsMissedByFastMode(caller, seconds));
    }

    [Theory]
    [InlineData("Models.Monsters.SoulFysh", 0.3f)]
    [InlineData("Models.Monsters.TheInsatiable", 0.75f)]
    [InlineData("Models.Cards.Hyperbeam", 0.5f)]
    [InlineData("Nodes.Vfx.Backgrounds.NKaiserCrabBossBackground", 1f)]
    [InlineData("", 1f)]
    public void IsMissedByFastMode_AnimationOrUnknownCaller_ReturnsFalse(string caller, float seconds)
    {
        Assert.False(EffectPauses.IsMissedByFastMode(caller, seconds));
    }

    [Theory]
    [InlineData("Commands.PowerCmd", true)]
    [InlineData("Models.OrbModel", true)]
    [InlineData("Commands.Builders.AttackCommand", false)]
    [InlineData("Models.Monsters.SoulFysh", false)]
    public void IsScaledEffect_MatchesOnlyEffects(string caller, bool expected)
    {
        Assert.Equal(expected, EffectPauses.IsScaledEffect(caller));
    }

    [Theory]
    [InlineData(EffectDelays.Fast, false, 0.5f)]
    [InlineData(EffectDelays.Fast, true, 0.25f)]
    [InlineData(EffectDelays.Faster, false, 0.25f)]
    [InlineData(EffectDelays.Faster, true, 0.125f)]
    [InlineData(EffectDelays.None, false, 0f)]
    [InlineData(EffectDelays.None, true, 0f)]
    public void Shorten_HalfSecondPause_FollowsTheSetting(EffectDelays delays, bool isMissed, float expected)
    {
        Assert.Equal(expected, EffectPauses.Shorten(0.5f, delays, isMissed));
    }
}
