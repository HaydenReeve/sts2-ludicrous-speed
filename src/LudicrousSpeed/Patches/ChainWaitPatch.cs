using System;
using System.Threading;
using System.Threading.Tasks;

using HarmonyLib;

using MegaCrit.Sts2.Core.Commands;

namespace LudicrousSpeed.Patches;

/// <summary>
///     Tracks each plain <c>Cmd.Wait</c>, the wait vanilla Fast Mode ignores, until its task
///     completes. <c>Cmd.CustomScaledWait</c> also calls this overload, so
///     <see cref="ScaledWaitPatch"/> marks those calls to leave them out.
/// </summary>
[HarmonyPatch(typeof(Cmd), nameof(Cmd.Wait), typeof(float), typeof(CancellationToken), typeof(bool))]
internal static class ChainWaitPatch
{
    [HarmonyPostfix]
    // ReSharper disable once UnusedMember.Local — invoked by Harmony via reflection.
    private static void Postfix(Task __result)
    {
        if (ScaledWaitPatch.IsActive || __result.IsCompleted)
            return;

        long token = SpeedRuntime.ChainWaits.Begin();
        __result.ContinueWith(
            _ => SpeedRuntime.ChainWaits.End(token),
            CancellationToken.None,
            TaskContinuationOptions.ExecuteSynchronously,
            TaskScheduler.Default
        );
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
