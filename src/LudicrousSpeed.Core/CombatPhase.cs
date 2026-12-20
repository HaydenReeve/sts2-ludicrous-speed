namespace LudicrousSpeed.Core;

/// <summary>
///     Mirrors <c>ActionSynchronizerCombatState</c> so the core policy stays independent of game
///     assemblies.
/// </summary>
public enum CombatPhase
{
    /// <summary>The game isn't in combat.</summary>
    NotInCombat = 0,

    /// <summary>
    ///     Initial setup before the first play phase.
    /// </summary>
    PreCombatSetup = 1,

    /// <summary>Players may act and idle while thinking.</summary>
    PlayPhase = 2,

    /// <summary>
    ///     Transition immediately before end-turn phase one.
    /// </summary>
    PreEndTurnPhaseOne = 3,

    /// <summary>
    ///     End-turn phase one effects are resolving.
    /// </summary>
    EndTurnPhaseOne = 4,

    /// <summary>End-turn hand flush is resolving.</summary>
    EndTurnPhaseOneFlush = 5,

    /// <summary>
    ///     Enemy turn or other non-play resolution phase.
    /// </summary>
    NotPlayPhase = 6,

    /// <summary>
    ///     Any unrecognised phase value from a future game build.
    /// </summary>
    Unknown = 7,
}
