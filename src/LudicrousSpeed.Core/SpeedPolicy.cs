using System;

namespace LudicrousSpeed.Core;

/// <summary>
///     Pure policy determining when combat resolution should run at an accelerated engine time scale.
/// </summary>
public static class SpeedPolicy
{
    /// <summary>
    ///     Returns <see langword="true"/> only for whitelisted non-play combat phases.
    /// </summary>
    /// <param name="phase">The synchronised combat phase.</param>
    /// <returns>
    ///     <see langword="true"/> when the phase represents automated combat resolution.
    /// </returns>
    public static bool IsBusyPhase(CombatPhase phase)
    {
        return phase is CombatPhase.PreCombatSetup or CombatPhase.PreEndTurnPhaseOne or CombatPhase.EndTurnPhaseOne
            or CombatPhase.EndTurnPhaseOneFlush or CombatPhase.NotPlayPhase;
    }

    /// <summary>
    ///     Determines whether the snapshot qualifies for accelerated time scale.
    /// </summary>
    /// <param name="snapshot">Game state snapshot.</param>
    /// <param name="config">Active mod configuration.</param>
    /// <returns>
    ///     <see langword="true"/> when acceleration applies.
    /// </returns>
    public static bool ShouldAccelerate(SpeedSnapshot snapshot, SpeedConfig config)
    {
        if (!config.Enabled
            || !double.IsFinite(config.SpeedMultiplier)
            || config.SpeedMultiplier <= SpeedConfig.MIN_SPEED_MULTIPLIER
            || !snapshot.IsFastMode
            || !snapshot.IsInCombat)
            return false;

        if (snapshot.IsCombatEnding || snapshot.IsCombatPaused || snapshot.IsActionPaused)
            return false;

        if (snapshot.HasOverlayOpen
            || snapshot.HasModalOpen
            || snapshot.HasCapstoneOpen
            || snapshot.IsMapOpen
            || snapshot.IsInHandCardSelection)
            return false;

        return snapshot.IsActionRunning || IsBusyPhase(snapshot.Phase);
    }

    /// <summary>
    ///     Computes the desired engine time scale for the snapshot and configuration.
    /// </summary>
    /// <param name="snapshot">Game state snapshot.</param>
    /// <param name="config">Active mod configuration.</param>
    /// <returns>
    ///     The clamped configured multiplier when accelerating, or <c>1.0</c> otherwise.
    /// </returns>
    public static double ComputeTargetTimeScale(SpeedSnapshot snapshot, SpeedConfig config)
    {
        return ShouldAccelerate(snapshot, config)
            ? Math.Clamp(config.SpeedMultiplier, SpeedConfig.MIN_SPEED_MULTIPLIER, SpeedConfig.MAX_SPEED_MULTIPLIER)
            : 1.0;
    }
}
