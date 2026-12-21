using HarmonyLib;

using LudicrousSpeed.Settings;

using MegaCrit.Sts2.Core.Nodes.Screens.Settings;

namespace LudicrousSpeed.Patches;

/// <summary>
///     Adds the Ludicrous Mode row each time the game builds a settings screen.
/// </summary>
[HarmonyPatch(typeof(NSettingsScreen), nameof(NSettingsScreen._Ready))]
internal static class SettingsScreenPatch
{
    [HarmonyPostfix]
    // ReSharper disable once UnusedMember.Local — invoked by Harmony via reflection.
    private static void Postfix(NSettingsScreen __instance)
    {
        LudicrousModeRow.Inject(__instance);
    }
}

/// <summary>
///     Applies a Ludicrous Mode change when the player pages the row's selector.
/// </summary>
[HarmonyPatch(typeof(NPaginator), "OnIndexChanged")]
internal static class PaginatorIndexPatch
{
    [HarmonyPostfix]
    // ReSharper disable once UnusedMember.Local — invoked by Harmony via reflection.
    private static void Postfix(NPaginator __instance, int index)
    {
        LudicrousModeRow.OnIndexChanged(__instance, index);
    }
}
