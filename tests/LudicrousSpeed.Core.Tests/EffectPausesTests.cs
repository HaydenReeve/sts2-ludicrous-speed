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
}
