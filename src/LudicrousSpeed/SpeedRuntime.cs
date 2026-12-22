using System;
using System.Diagnostics.CodeAnalysis;
using System.Globalization;

using Godot;

using LudicrousSpeed.Core;

using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Entities.Multiplayer;
using MegaCrit.Sts2.Core.Logging;
using MegaCrit.Sts2.Core.Nodes.CommonUi;
using MegaCrit.Sts2.Core.Nodes.Rooms;
using MegaCrit.Sts2.Core.Nodes.Screens.Capstones;
using MegaCrit.Sts2.Core.Nodes.Screens.Map;
using MegaCrit.Sts2.Core.Nodes.Screens.Overlays;
using MegaCrit.Sts2.Core.Runs;
using MegaCrit.Sts2.Core.Saves;
using MegaCrit.Sts2.Core.Settings;

namespace LudicrousSpeed;

/// <summary>
///     Bridges live Slay the Spire 2 state and Godot's <see cref="Engine.TimeScale"/> to the pure
///     policy engine.
/// </summary>
internal static class SpeedRuntime
{
    private static readonly TimeScaleArbiter arbiter = new();
    private static bool loggedChainWait;
    private static SceneTree? attachedTree;
    private static Node? attachedExitNode;
    private static bool loggedActivation;
    private static bool loggedHitStopSkip;
    private static bool loggedSnapshotError;

    internal static ChainWaitTracker ChainWaits { get; } = new();

    internal static SpeedConfig ActiveConfig { get; set; } = SpeedConfig.Default;

    internal static void Attach(SpeedConfig config)
    {
        ActiveConfig = config;

        if (attachedTree is not null)
            return;

        SceneTree? tree = Engine.GetMainLoop() as SceneTree;

        if (tree is null)
        {
            Log.Warn("[LudicrousSpeed] SceneTree was unavailable during initialization; speed scaling inactive.");
            return;
        }

        attachedTree = tree;
        attachedTree.ProcessFrame += OnProcessFrame;

        Window? root = tree.Root;

        if (IsLive(root))
        {
            attachedExitNode = root;
            attachedExitNode.TreeExiting += OnTreeExiting;
        }

        Log.Info("[LudicrousSpeed] Attached ProcessFrame speed controller.");
    }

    internal static bool ShouldSkipHitStop()
    {
        if (attachedTree is null)
            return false;

        try
        {
            bool skip = SpeedPolicy.ShouldSkipHitStop(ReadSnapshot(), ActiveConfig);

            if (skip && !loggedHitStopSkip)
            {
                loggedHitStopSkip = true;
                Log.Info("[LudicrousSpeed] Skipped NHitStop.DoHitStop while accelerated.");
            }

            return skip;
        }
        catch (Exception ex)
        {
            LogSnapshotErrorOnce(ex, false);
            return false;
        }
    }

    private static void OnProcessFrame()
    {
        TimeScaleDecision decision;

        try
        {
            SpeedSnapshot snapshot = ReadSnapshot();

            if (!snapshot.IsInCombat)
                ChainWaits.Reset();
            else if (snapshot.IsChainWaitPending && !loggedChainWait)
            {
                loggedChainWait = true;
                Log.Info("[LudicrousSpeed] Tracked a chain wait during combat.");
            }

            decision = arbiter.Step(snapshot, ActiveConfig);
        }
        catch (Exception ex)
        {
            LogSnapshotErrorOnce(ex, true);
            decision = arbiter.Reset();
        }

        if (!decision.ShouldWrite)
            return;

        Engine.TimeScale = decision.TimeScale;

        if (decision.IsAccelerating && !loggedActivation)
        {
            loggedActivation = true;
            Log.Info(
                string.Create(
                    CultureInfo.InvariantCulture,
                    $"[LudicrousSpeed] Activated {decision.TimeScale:0.##}x during combat resolution."
                )
            );
        }
    }

    private static void OnTreeExiting()
    {
        if (attachedTree is not null)
        {
            attachedTree.ProcessFrame -= OnProcessFrame;
            attachedTree = null;
        }

        if (IsLive(attachedExitNode))
            attachedExitNode.TreeExiting -= OnTreeExiting;

        attachedExitNode = null;

        TimeScaleDecision reset = arbiter.Reset();
        if (reset.ShouldWrite)
            Engine.TimeScale = reset.TimeScale;
    }

    private static void LogSnapshotErrorOnce(Exception ex, bool restoring)
    {
        if (loggedSnapshotError)
            return;

        loggedSnapshotError = true;
        string suffix = restoring ? "; restoring normal speed." : ".";
        Log.Warn($"[LudicrousSpeed] Failed to read game state ({ex.GetType().Name}: {ex.Message}){suffix}");
    }

    private static bool IsLive([NotNullWhen(true)] GodotObject? obj)
    {
        return obj is not null && GodotObject.IsInstanceValid(obj);
    }

    private static SpeedSnapshot ReadSnapshot()
    {
        CombatManager? combat = CombatManager.Instance;
        RunManager? run = RunManager.Instance;
        NOverlayStack? overlays = NOverlayStack.Instance;
        NModalContainer? modals = NModalContainer.Instance;
        NCapstoneContainer? capstones = NCapstoneContainer.Instance;
        NMapScreen? map = NMapScreen.Instance;
        NCombatRoom? combatRoom = NCombatRoom.Instance;

        bool hasOverlayOpen = IsLive(overlays) && overlays.ScreenCount > 0;
        bool hasModalOpen = IsLive(modals) && modals.OpenModal is not null;
        bool hasCapstoneOpen = IsLive(capstones) && capstones.InUse;
        bool isMapOpen = IsLive(map) && map.IsOpen;
        bool isInHandCardSelection = IsLive(combatRoom)
            && IsLive(combatRoom.Ui)
            && IsLive(combatRoom.Ui.Hand)
            && combatRoom.Ui.Hand.IsInCardSelection;

        CombatPhase phase = run?.ActionQueueSynchronizer is
            { } sync
            ? MapCombatPhase(sync.CombatState)
            : CombatPhase.NotInCombat;

        return new SpeedSnapshot(
            combat?.IsInProgress ?? false,
            combat?.IsOverOrEnding ?? false,
            combat?.IsPaused ?? false,
            run?.ActionExecutor?.IsRunning ?? false,
            run?.ActionExecutor?.IsPaused ?? false,
            phase,
            hasOverlayOpen,
            hasModalOpen,
            hasCapstoneOpen,
            isMapOpen,
            isInHandCardSelection,
            ChainWaits.IsPending,
            SaveManager.Instance.IsPrefsLoaded
            && SaveManager.Instance.PrefsSave.FastMode is FastModeType.Fast or FastModeType.Instant
        );
    }

    private static CombatPhase MapCombatPhase(ActionSynchronizerCombatState state)
    {
        return state switch
        {
            ActionSynchronizerCombatState.NotInCombat => CombatPhase.NotInCombat,
            ActionSynchronizerCombatState.PreCombatSetup => CombatPhase.PreCombatSetup,
            ActionSynchronizerCombatState.PlayPhase => CombatPhase.PlayPhase,
            ActionSynchronizerCombatState.PreEndTurnPhaseOne => CombatPhase.PreEndTurnPhaseOne,
            ActionSynchronizerCombatState.EndTurnPhaseOne => CombatPhase.EndTurnPhaseOne,
            ActionSynchronizerCombatState.EndTurnPhaseOneFlush => CombatPhase.EndTurnPhaseOneFlush,
            ActionSynchronizerCombatState.NotPlayPhase => CombatPhase.NotPlayPhase,
            _ => CombatPhase.Unknown,
        };
    }
}
