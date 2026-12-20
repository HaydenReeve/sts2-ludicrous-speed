using HarmonyLib;

using MegaCrit.Sts2.Core.Nodes.Vfx.Utilities;

namespace LudicrousSpeed.Patches;

[HarmonyPatch(typeof(NHitStop), nameof(NHitStop.DoHitStop))]
internal static class HitStopPatch
{
    [HarmonyPrefix]
    // ReSharper disable once UnusedMember.Local — invoked by Harmony via reflection.
    private static bool Prefix()
    {
        return !SpeedRuntime.ShouldSkipHitStop();
    }
}
