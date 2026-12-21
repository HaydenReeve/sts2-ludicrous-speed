using System;
using System.Globalization;

using LudicrousSpeed.Core;

using MegaCrit.Sts2.Core.Logging;
using MegaCrit.Sts2.Core.Modding;

namespace LudicrousSpeed;

/// <summary>
///     Reads and writes <c>settings.json</c> in the mod's storage.
/// </summary>
internal static class SettingsStore
{
    private const string MOD_ID = "LudicrousSpeed";
    private const string SETTINGS_FILE = "settings.json";

    /// <summary>
    ///     Reads <c>settings.json</c>, writing the defaults when it is missing. Returns the defaults
    ///     without overwriting the file when it is invalid or unreadable.
    /// </summary>
    /// <returns>
    ///     The stored configuration, or <see cref="SpeedConfig.Default"/>.
    /// </returns>
    internal static SpeedConfig Load()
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
                        $"[LudicrousSpeed] Wrote default {SETTINGS_FILE} (ludicrousMode={SpeedConfig.Default.LudicrousMode}, chainSpeed={SpeedConfig.Default.ChainSpeed:0.##})."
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
                        $"[LudicrousSpeed] Loaded {SETTINGS_FILE} (ludicrousMode={config.LudicrousMode}, chainSpeed={config.ChainSpeed:0.##})."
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

    /// <summary>
    ///     Writes the configuration to <c>settings.json</c>, logging any failure.
    /// </summary>
    /// <param name="config">The configuration to store.</param>
    internal static void Save(SpeedConfig config)
    {
        try
        {
            ModStorage.For(MOD_ID).WriteText(SETTINGS_FILE, config.ToJson());
        }
        catch (Exception ex)
        {
            Log.Warn(
                $"[LudicrousSpeed] Failed to write {SETTINGS_FILE} ({ex.GetType().Name}: {ex.Message}); the change lasts until the game closes."
            );
        }
    }
}
