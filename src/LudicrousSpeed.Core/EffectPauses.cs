using System.Collections.Generic;
using System.Linq;

namespace LudicrousSpeed.Core;

/// <summary>
///     Lists the game code that pauses for an effect, such as an added card, a buff, or a triggered
///     power. Unlisted pauses keep the game's length, because most of them time an animation, a
///     visual, or a line of speech.
/// </summary>
public static class EffectPauses
{
    /// <summary>
    ///     The namespace that every name in <see cref="Callers"/> starts from.
    /// </summary>
    public const string ROOT_NAMESPACE = "MegaCrit.Sts2.Core.";

    /// <summary>
    ///     How much shorter Fast Mode makes a pause than Normal Mode. It is the median ratio between the
    ///     two timings the game passes to <c>Cmd.CustomScaledWait</c>, measured in v0.115.0.
    /// </summary>
    public const float FAST_MODE_RATIO = 2f;

    private const float FASTER_RATIO = 2f;

    // Some of these enemies also time an animation, always with a shorter wait than the one for an added card.
    private const float ENEMY_ADDED_CARD_SECONDS = 1f;

    private static readonly HashSet<string> enemies =
    [
        "Models.Monsters.Noisebot", "Models.Monsters.SoulFysh", "Models.Monsters.TheInsatiable",
    ];

    private static readonly HashSet<string> missedEffects =
    [
        "Commands.CardCmd", "Commands.CardPileCmd", "Entities.Orbs.OrbQueue", "Models.Cards.BadLuck",
        "Models.Cards.BladeDance", "Models.Cards.BladeSymphony", "Models.Cards.BoostAway",
        "Models.Cards.CloakAndDagger", "Models.Cards.CollisionCourse", "Models.Cards.GunkUp",
        "Models.Cards.LeadingStrike", "Models.Cards.MultiCast", "Models.Cards.Overclock",
        "Models.Cards.ParticleWall", "Models.Cards.Turbo", "Models.Cards.UpMySleeve", "Models.Cards.Void",
        "Models.OrbModel", "Models.Powers.CacophonyPower", "Models.Powers.ConsumingShadowPower",
        "Models.Powers.EnragePower", "Models.Powers.LoopPower", "Models.Powers.MagicBombPower",
        "Models.Powers.PaleBlueDotPower", "Models.Powers.PanachePower", "Models.Powers.PersonalHivePower",
        "Models.Powers.WitheringPresencePower", "Models.Relics.BiiigHug", "Models.Relics.BlessedAntler",
        "Models.Relics.EmotionChip",
    ];

    private static readonly HashSet<string> scaledEffects =
    [
        "Commands.CardPileCmd", "Commands.PowerCmd", "Entities.Orbs.OrbQueue", "Models.Cards.Dualcast",
        "Models.Cards.FanOfKnives", "Models.Cards.Quadcast", "Models.Cards.StormOfSteel", "Models.OrbModel",
        "Models.Powers.InfernoPower", "Models.Powers.NoxiousFumesPower", "Models.Powers.PoisonPower",
        "Models.Powers.SerpentFormPower", "Models.Powers.TheBombPower", "Models.Relics.StoneCracker",
        "Models.Relics.TwistedFunnel",
    ];

    /// <summary>
    ///     Every listed type, named from <see cref="ROOT_NAMESPACE"/>.
    /// </summary>
    public static IEnumerable<string> Callers => missedEffects.Union(enemies).Union(scaledEffects);

    /// <summary>
    ///     Determines whether a plain <c>Cmd.Wait</c> is an effect pause that Fast Mode misses.
    /// </summary>
    /// <param name="caller">
    ///     The type that waits, named from <see cref="ROOT_NAMESPACE"/>.
    /// </param>
    /// <param name="seconds">The length the game asked for.</param>
    /// <returns>
    ///     <see langword="true"/> when Fast Mode should have shortened the wait.
    /// </returns>
    public static bool IsMissedByFastMode(string caller, float seconds)
    {
        return missedEffects.Contains(caller) || (enemies.Contains(caller) && seconds >= ENEMY_ADDED_CARD_SECONDS);
    }

    /// <summary>
    ///     Determines whether a <c>Cmd.CustomScaledWait</c>, which already follows Fast Mode, is an effect
    ///     pause.
    /// </summary>
    /// <param name="caller">
    ///     The type that waits, named from <see cref="ROOT_NAMESPACE"/>.
    /// </param>
    /// <returns>
    ///     <see langword="true"/> when Effect Delays applies to the wait.
    /// </returns>
    public static bool IsScaledEffect(string caller)
    {
        return scaledEffects.Contains(caller);
    }

    /// <summary>
    ///     Computes the length of an effect pause.
    /// </summary>
    /// <param name="seconds">The length the game asked for.</param>
    /// <param name="delays">The Effect Delays setting.</param>
    /// <param name="isMissed">
    ///     Whether Fast Mode is on and missed the pause.
    /// </param>
    /// <returns>The length to wait instead.</returns>
    public static float Shorten(float seconds, EffectDelays delays, bool isMissed)
    {
        float fast = isMissed ? seconds / FAST_MODE_RATIO : seconds;

        return delays switch
        {
            EffectDelays.None => 0f,
            EffectDelays.Faster => fast / FASTER_RATIO,
            _ => fast,
        };
    }
}
