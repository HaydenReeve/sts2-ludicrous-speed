using System;
using System.Text.Json;

namespace LudicrousSpeed.Core;

/// <summary>
///     User-configurable settings stored as <c>settings.json</c> in mod storage.
/// </summary>
public sealed record SpeedConfig
{
    private static readonly JsonSerializerOptions serializerOptions = new()
    {
        PropertyNameCaseInsensitive = true, PropertyNamingPolicy = JsonNamingPolicy.CamelCase, WriteIndented = true,
    };

    /// <summary>
    ///     The Ludicrous Mode setting, stored as <c>ludicrousMode</c>.
    /// </summary>
    public LudicrousLevel LudicrousMode { get; init; } = LudicrousLevel.X1;

    /// <summary>
    ///     The Effect Delays setting, stored as <c>effectDelays</c>.
    /// </summary>
    public EffectDelays EffectDelays { get; init; } = EffectDelays.Fast;

    /// <summary>Default configuration instance.</summary>
    public static SpeedConfig Default { get; } = new();

    /// <summary>
    ///     Parses JSON settings into a validated <see cref="SpeedConfig"/> without throwing. Reads the
    ///     v0.1.0 keys <c>enabled</c> and <c>speedMultiplier</c> when <c>ludicrousMode</c> is absent.
    /// </summary>
    /// <param name="json">Raw JSON text read from storage.</param>
    /// <param name="error">
    ///     A descriptive error message when parsing falls back to defaults; otherwise
    ///     <see langword="null"/>.
    /// </param>
    /// <returns>
    ///     The parsed configuration, or <see cref="Default"/> on failure.
    /// </returns>
    public static SpeedConfig Parse(string? json, out string? error)
    {
        if (string.IsNullOrWhiteSpace(json))
        {
            error = "settings.json was empty.";
            return Default;
        }

        RawSpeedConfig? raw;

        try
        {
            raw = JsonSerializer.Deserialize<RawSpeedConfig>(json, serializerOptions);
        }
        catch (JsonException ex)
        {
            error = $"Invalid JSON: {ex.Message}";
            return Default;
        }

        if (raw is null)
        {
            error = "settings.json deserialized to null.";
            return Default;
        }

        double? level = raw.LudicrousMode ?? LegacyLevel(raw);

        if (level is
                { } value
            && !double.IsFinite(value))
        {
            error = "ludicrousMode must be a finite number.";
            return Default;
        }

        EffectDelays delays = raw.EffectDelays ?? Default.EffectDelays;

        if (!Enum.IsDefined(delays))
        {
            error = "effectDelays must be fast, faster, or none.";
            return Default;
        }

        error = null;
        return new SpeedConfig
        {
            LudicrousMode = level is
                { } snapped
                ? Snap(snapped)
                : Default.LudicrousMode,
            EffectDelays = delays,
        };
    }

    /// <summary>
    ///     Serialises this configuration to indented JSON.
    /// </summary>
    /// <returns>The serialised JSON string.</returns>
    public string ToJson()
    {
        return JsonSerializer.Serialize(this, serializerOptions);
    }

    // In v0.1.0, a multiplier of 1.0 or less left the game at vanilla speed, so it maps to Off.
    private static double? LegacyLevel(RawSpeedConfig raw)
    {
        if (raw.Enabled == false || raw.SpeedMultiplier <= 1.0)
            return 0;

        return raw.SpeedMultiplier;
    }

    private static LudicrousLevel Snap(double value)
    {
        return value switch
        {
            < 0.5 => LudicrousLevel.Off,
            < 1.5 => LudicrousLevel.X1,
            < 3.0 => LudicrousLevel.X2,
            _ => LudicrousLevel.X4,
        };
    }

    private sealed class RawSpeedConfig
    {
        public double? LudicrousMode { get; init; }
        public EffectDelays? EffectDelays { get; init; }
        public bool? Enabled { get; init; }
        public double? SpeedMultiplier { get; init; }
    }
}
