using System;
using System.Diagnostics;
using System.Threading;
using System.Threading.Tasks;

using HarmonyLib;

using LudicrousSpeed.Core;

using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Nodes.Vfx.Backgrounds;

namespace LudicrousSpeed.Patches;

/// <summary>
///     Tracks each plain <c>Cmd.Wait</c>, the wait vanilla Fast Mode ignores, until its task
///     completes. <c>Cmd.CustomScaledWait</c> also calls this overload, so
///     <see cref="ScaledWaitPatch"/> marks those calls to leave them out. This patch also leaves out
///     waits that only time a visual, because combat continues without them, and the turn-end card
///     waits that Fast Mode already shortens.
/// </summary>
[HarmonyPatch(typeof(Cmd), nameof(Cmd.Wait), typeof(float), typeof(CancellationToken), typeof(bool))]
internal static class ChainWaitPatch
{
    [HarmonyPostfix]
    // ReSharper disable once UnusedMember.Local — invoked by Harmony via reflection.
    private static void Postfix(Task __result)
    {
        if (SpeedRuntime.ActiveConfig.LudicrousMode == LudicrousLevel.Off)
            return;

        if (!ScaledWaitPatch.IsActive && !__result.IsCompleted && IsMissedByFastMode())
            SpeedRuntime.ChainWaits.Add(__result);
    }

    // Nothing on the wait itself tells a visual's timer from a pause in combat, so read the caller. The
    // game's nodes time their own effects, and relics time their glow in DoActivateVisuals. The Kaiser
    // Crab's background is the exception: the boss's moves await its animations. DoTurnEndCards already
    // shortens its own waits in Fast Mode.
    private static bool IsMissedByFastMode()
    {
        foreach (StackFrame frame in new StackTrace(false).GetFrames())
        {
            Type? type = frame.GetMethod()?.DeclaringType;

            if (type is null
                || type == typeof(ChainWaitPatch)
                || type == typeof(Cmd)
                || type.DeclaringType == typeof(Cmd))
                continue;

            string name = type.Namespace ?? string.Empty;

            if (name.StartsWith("System", StringComparison.Ordinal))
                continue;

            if (type.DeclaringType == typeof(NKaiserCrabBossBackground))
                return true;

            return !name.StartsWith("MegaCrit.Sts2.Core.Nodes", StringComparison.Ordinal)
                && !type.Name.StartsWith("<DoActivateVisuals>", StringComparison.Ordinal)
                && !type.Name.StartsWith("<DoTurnEndCards>", StringComparison.Ordinal);
        }

        return true;
    }
}

/// <summary>
///     Marks the synchronous start of <c>Cmd.CustomScaledWait</c>, which creates its timer through
///     <c>Cmd.Wait</c> before its first await.
/// </summary>
[HarmonyPatch(typeof(Cmd), nameof(Cmd.CustomScaledWait))]
internal static class ScaledWaitPatch
{
    [ThreadStatic]
    private static int depth;

    internal static bool IsActive => depth > 0;

    [HarmonyPrefix]
    // ReSharper disable once UnusedMember.Local — invoked by Harmony via reflection.
    private static void Prefix()
    {
        depth++;
    }

    [HarmonyFinalizer]
    // ReSharper disable once UnusedMember.Local — invoked by Harmony via reflection.
    private static void Finalizer()
    {
        depth--;
    }
}
