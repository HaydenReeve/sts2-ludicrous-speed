using System;
using System.Diagnostics;
using System.Threading;

using HarmonyLib;

using LudicrousSpeed.Core;

using MegaCrit.Sts2.Core.Commands;

namespace LudicrousSpeed.Patches;

/// <summary>
///     Shortens each effect pause that vanilla Fast Mode misses to Fast Mode's length.
///     <c>Cmd.CustomScaledWait</c> also calls this overload with a length that already follows Fast
///     Mode, so <see cref="ScaledWaitPatch"/> marks those calls to leave them out.
/// </summary>
[HarmonyPatch(typeof(Cmd), nameof(Cmd.Wait), typeof(float), typeof(CancellationToken), typeof(bool))]
internal static class EffectPausePatch
{
    [HarmonyPrefix]
    // Harmony invokes it by reflection.
    // ReSharper disable once UnusedMember.Local
    private static void Prefix(ref float seconds)
    {
        if (SpeedRuntime.ActiveConfig.LudicrousMode == LudicrousLevel.Off
            || ScaledWaitPatch.IsActive
            || !SpeedRuntime.IsFastMode)
            return;

        if (EffectPauses.IsMissedByFastMode(FindCaller(), seconds))
            seconds /= EffectPauses.FAST_MODE_RATIO;
    }

    // Nothing on the wait itself tells an effect pause from an animation's timer, so read the caller. An
    // async method runs in a type nested in the one that declares it.
    private static string FindCaller()
    {
        foreach (StackFrame frame in new StackTrace(false).GetFrames())
        {
            Type? type = frame.GetMethod()?.DeclaringType;

            while (type?.DeclaringType is
                   { } outer)
                type = outer;

            if (type?.FullName is not
                    { } name
                || type == typeof(EffectPausePatch)
                || type == typeof(Cmd)
                || name.StartsWith("System.", StringComparison.Ordinal))
                continue;

            return name.StartsWith(EffectPauses.ROOT_NAMESPACE, StringComparison.Ordinal)
                ? name[EffectPauses.ROOT_NAMESPACE.Length..]
                : string.Empty;
        }

        return string.Empty;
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
    // Harmony invokes it by reflection.
    // ReSharper disable once UnusedMember.Local
    private static void Prefix()
    {
        depth++;
    }

    [HarmonyFinalizer]
    // Harmony invokes it by reflection.
    // ReSharper disable once UnusedMember.Local
    private static void Finalizer()
    {
        depth--;
    }
}
