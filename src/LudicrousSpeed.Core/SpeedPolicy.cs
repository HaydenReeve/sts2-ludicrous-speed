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
    ///     with no prompt or pause in the way. The game itself pauses a single-player fight behind the
    ///     deck, settings, and map screens, and a co-op fight continues behind them.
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

        if (snapshot.IsCombatEnding || snapshot.IsCombatPaused)
            return false;

        if (snapshot.HasOverlayOpen || snapshot.HasModalOpen || snapshot.IsInHandCardSelection)
            return false;

        return snapshot.IsActionRunning || IsBusyPhase(snapshot.Phase);
    }

    /// <summary>
    ///     Computes the desired engine time scale for the snapshot and configuration.
    /// </summary>
    /// <param name="snapshot">Game state snapshot.</param>
    /// <param name="config">Active mod configuration.</param>
    /// <returns>
    ///     The Ludicrous Mode multiplier when Ludicrous Mode applies; otherwise <c>1.0</c>.
    /// </returns>
    public static double ComputeTargetTimeScale(SpeedSnapshot snapshot, SpeedConfig config)
    {
        return ShouldAccelerate(snapshot, config) ? (int)config.LudicrousMode : 1.0;
    }

    /// <summary>
    ///     Determines whether to skip hitstop. The game keeps it when Ludicrous Mode does not apply, and
    ///     at 1× in Normal Mode.
    /// </summary>
    /// <param name="snapshot">Game state snapshot.</param>
    /// <param name="config">Active mod configuration.</param>
    /// <returns>
    ///     <see langword="true"/> when hitstop should be skipped.
    /// </returns>
    public static bool ShouldSkipHitStop(SpeedSnapshot snapshot, SpeedConfig config)
    {
        return ShouldAccelerate(snapshot, config) && (snapshot.IsFastMode || config.LudicrousMode > LudicrousLevel.X1);
    }
}
