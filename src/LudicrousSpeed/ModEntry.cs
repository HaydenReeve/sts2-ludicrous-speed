using System.Linq;

using HarmonyLib;

using LudicrousSpeed.Core;

using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Logging;
using MegaCrit.Sts2.Core.Modding;

namespace LudicrousSpeed;

/// <summary>
///     Entry point invoked by Slay the Spire 2 when loading the mod.
/// </summary>
[ModInitializer(nameof(Initialize))]
public static class ModEntry
{
    private const string HARMONY_ID = "HaydenReeve.sts2.ludicrousspeed";

    /// <summary>
    ///     Loads configuration, applies Harmony patches, and attaches frame-level speed gating. The
    ///     patches and gating stay attached when Ludicrous Mode is off, so the setting can change at
    ///     runtime.
    /// </summary>
    public static void Initialize()
    {
        SpeedConfig config = SettingsStore.Load();

        Harmony harmony = new(HARMONY_ID);
        harmony.PatchAll(typeof(ModEntry).Assembly);
        Log.Info(
            "[LudicrousSpeed] Initialized Harmony patches for NHitStop.DoHitStop, Cmd.Wait, and Cmd.CustomScaledWait."
        );
        WarnAboutMissingCallers();
        SpeedRuntime.Attach(config);
    }

    private static void WarnAboutMissingCallers()
    {
        string[] missing =
        [
            .. EffectPauses.Callers.Where(name =>
                typeof(Cmd).Assembly.GetType(EffectPauses.ROOT_NAMESPACE + name) is null
            ),
        ];

        if (missing.Length > 0)
        {
            Log.Warn(
                $"[LudicrousSpeed] The game has no {string.Join(", ", missing)}, so those effect pauses keep their length."
            );
        }
    }
}
