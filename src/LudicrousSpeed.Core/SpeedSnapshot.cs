namespace LudicrousSpeed.Core;

/// <summary>
///     Point-in-time snapshot of game state used to decide whether combat should accelerate.
/// </summary>
/// <param name="IsInCombat">
///     Whether a combat encounter is in progress.
/// </param>
/// <param name="IsCombatEnding">
///     Whether combat is ending or already over.
/// </param>
/// <param name="IsCombatPaused">Whether combat itself is paused.</param>
/// <param name="IsActionRunning">
///     Whether the game's action executor is actively running an action.
/// </param>
/// <param name="IsActionPaused">
///     Whether the action executor waits on player input or an external pause.
/// </param>
/// <param name="Phase">The synchronised combat phase.</param>
/// <param name="HasOverlayOpen">
///     Whether an overlay screen (including card selection screens) is open.
/// </param>
/// <param name="HasModalOpen">Whether a modal dialogue is open.</param>
/// <param name="HasCapstoneOpen">
///     Whether a capstone screen (such as deck view or settings) is open.
/// </param>
/// <param name="IsMapOpen">Whether the map screen is open.</param>
/// <param name="IsInHandCardSelection">
///     Whether the player hand is in a card-selection prompt.
/// </param>
/// <param name="IsChainWaitPending">
///     Whether a wait that vanilla Fast Mode ignores (a plain <c>Cmd.Wait</c>) is holding up combat.
/// </param>
/// <param name="IsFastMode">
///     Whether the game's Fast Mode setting is Fast or Instant.
/// </param>
public readonly record struct SpeedSnapshot
(
    bool IsInCombat,
    bool IsCombatEnding,
    bool IsCombatPaused,
    bool IsActionRunning,
    bool IsActionPaused,
    CombatPhase Phase,
    bool HasOverlayOpen,
    bool HasModalOpen,
    bool HasCapstoneOpen,
    bool IsMapOpen,
    bool IsInHandCardSelection,
    bool IsChainWaitPending,
    bool IsFastMode
);
