using HarmonyLib;

using LudicrousSpeed.Settings;

using MegaCrit.Sts2.Core.Nodes.Screens.Settings;

namespace LudicrousSpeed.Patches;

/// <summary>
///     Adds the mod's rows each time the game builds a settings screen.
/// </summary>
[HarmonyPatch(typeof(NSettingsScreen), nameof(NSettingsScreen._Ready))]
internal static class SettingsScreenPatch
{
    [HarmonyPostfix]
    // ReSharper disable once UnusedMember.Local — invoked by Harmony via reflection.
    private static void Postfix(NSettingsScreen __instance)
    {
        SettingsRows.Inject(__instance);
    }
}

/// <summary>
///     Applies a change when the player pages one of the mod's selectors.
/// </summary>
[HarmonyPatch(typeof(NPaginator), "OnIndexChanged")]
internal static class PaginatorIndexPatch
{
    [HarmonyPostfix]
    // ReSharper disable once UnusedMember.Local — invoked by Harmony via reflection.
    private static void Postfix(NPaginator __instance, int index)
    {
        SettingsRows.OnIndexChanged(__instance, index);
    }
}
