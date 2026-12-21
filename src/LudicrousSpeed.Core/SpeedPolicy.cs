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
    ///     Determines whether Ludicrous Mode applies to the snapshot: it is on, and combat is resolving
    ///     with no prompt, pause, or screen in the way.
    /// </summary>
    /// <param name="snapshot">Game state snapshot.</param>
    /// <param name="config">Active mod configuration.</param>
    /// <returns>
    ///     <see langword="true"/> when Ludicrous Mode applies.
    /// </returns>
    public static bool ShouldAccelerate(SpeedSnapshot snapshot, SpeedConfig config)
    {
        if (config.LudicrousMode == LudicrousLevel.Off || !snapshot.IsInCombat)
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
    ///     <c>1.0</c> when Ludicrous Mode does not apply. Otherwise the Ludicrous Mode multiplier, raised
    ///     to the chain speed while a chain wait is pending and clamped to the allowed range.
    /// </returns>
    public static double ComputeTargetTimeScale(SpeedSnapshot snapshot, SpeedConfig config)
    {
        if (!ShouldAccelerate(snapshot, config))
            return 1.0;

        double target = (int)config.LudicrousMode;

        if (snapshot.IsChainWaitPending && double.IsFinite(config.ChainSpeed))
            target = Math.Max(target, config.ChainSpeed);

        return Math.Clamp(target, SpeedConfig.MIN_SPEED_MULTIPLIER, SpeedConfig.MAX_SPEED_MULTIPLIER);
    }
}
