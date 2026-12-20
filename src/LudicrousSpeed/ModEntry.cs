using System;
using System.Globalization;

using HarmonyLib;

using LudicrousSpeed.Core;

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
    private const string MOD_ID = "LudicrousSpeed";
    private const string SETTINGS_FILE = "settings.json";

    /// <summary>
    ///     Loads configuration, applies Harmony patches, and attaches frame-level speed gating.
    /// </summary>
    public static void Initialize()
    {
        SpeedConfig config = LoadConfig();

        if (!config.Enabled
            || !double.IsFinite(config.SpeedMultiplier)
            || config.SpeedMultiplier <= SpeedConfig.MIN_SPEED_MULTIPLIER)
        {
            Log.Info(
                string.Create(
                    CultureInfo.InvariantCulture,
                    $"[LudicrousSpeed] Disabled by configuration (enabled={config.Enabled}, speedMultiplier={config.SpeedMultiplier:0.##})."
                )
            );
            return;
        }

        Harmony harmony = new(HARMONY_ID);
        harmony.PatchAll(typeof(ModEntry).Assembly);
        Log.Info("[LudicrousSpeed] Initialized Harmony patch for NHitStop.DoHitStop.");
        SpeedRuntime.Attach(config);
    }

    private static SpeedConfig LoadConfig()
    {
        try
        {
            ModStorage storage = ModStorage.For(MOD_ID);

            if (!storage.Exists(SETTINGS_FILE))
            {
                storage.WriteText(SETTINGS_FILE, SpeedConfig.Default.ToJson());
                Log.Info(
                    string.Create(
                        CultureInfo.InvariantCulture,
                        $"[LudicrousSpeed] Wrote default {SETTINGS_FILE} (speedMultiplier={SpeedConfig.Default.SpeedMultiplier:0.##})."
                    )
                );
                return SpeedConfig.Default;
            }

            string? json = storage.ReadText(SETTINGS_FILE);
            SpeedConfig config = SpeedConfig.Parse(json, out string? error);

            if (error is not null)
                Log.Warn($"[LudicrousSpeed] {SETTINGS_FILE} invalid ({error}); using defaults without overwriting.");
            else
            {
                Log.Info(
                    string.Create(
                        CultureInfo.InvariantCulture,
                        $"[LudicrousSpeed] Loaded {SETTINGS_FILE} (enabled={config.Enabled}, speedMultiplier={config.SpeedMultiplier:0.##})."
                    )
                );
            }

            return config;
        }
        catch (Exception ex)
        {
            Log.Warn(
                $"[LudicrousSpeed] Failed to access {SETTINGS_FILE} ({ex.GetType().Name}: {ex.Message}); using defaults."
            );
            return SpeedConfig.Default;
        }
    }
}
