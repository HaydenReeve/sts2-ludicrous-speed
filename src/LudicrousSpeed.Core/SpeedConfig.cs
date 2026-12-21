using System;
using System.Text.Json;

namespace LudicrousSpeed.Core;

/// <summary>
///     User-configurable settings stored as <c>settings.json</c> in mod storage.
/// </summary>
public sealed record SpeedConfig
{
    /// <summary>
    ///     Default time-scale multiplier while a wait that vanilla Fast Mode ignores is running.
    /// </summary>
    public const double DEFAULT_CHAIN_SPEED = 4.0;

    /// <summary>
    ///     Minimum allowed engine time-scale multiplier.
    /// </summary>
    public const double MIN_SPEED_MULTIPLIER = 1.0;

    /// <summary>
    ///     Maximum allowed engine time-scale multiplier.
    /// </summary>
    public const double MAX_SPEED_MULTIPLIER = 8.0;

    private static readonly JsonSerializerOptions serializerOptions = new()
    {
        PropertyNameCaseInsensitive = true, PropertyNamingPolicy = JsonNamingPolicy.CamelCase, WriteIndented = true,
    };

    /// <summary>
    ///     The Ludicrous Mode setting, stored as <c>ludicrousMode</c>.
    /// </summary>
    public LudicrousLevel LudicrousMode { get; init; } = LudicrousLevel.X4;

    /// <summary>
    ///     The time-scale multiplier while a wait that vanilla Fast Mode ignores is running, stored as
    ///     <c>chainSpeed</c>.
    /// </summary>
    public double ChainSpeed { get; init; } = DEFAULT_CHAIN_SPEED;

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
    ///     The parsed and clamped configuration, or <see cref="Default"/> on failure.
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

        double chainSpeed = raw.ChainSpeed ?? DEFAULT_CHAIN_SPEED;

        if (!double.IsFinite(chainSpeed))
        {
            error = "chainSpeed must be a finite number.";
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

        error = null;
        return new SpeedConfig
        {
            LudicrousMode = level is
                { } snapped
                ? Snap(snapped)
                : Default.LudicrousMode,
            ChainSpeed = Math.Clamp(chainSpeed, MIN_SPEED_MULTIPLIER, MAX_SPEED_MULTIPLIER),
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

    private static double? LegacyLevel(RawSpeedConfig raw)
    {
        if (raw.Enabled == false)
            return 0;

        return raw.SpeedMultiplier is
                { } multiplier
            && double.IsFinite(multiplier)
                ? Math.Max(multiplier, MIN_SPEED_MULTIPLIER)
                : raw.SpeedMultiplier;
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
        public double? ChainSpeed { get; init; }
        public bool? Enabled { get; init; }
        public double? SpeedMultiplier { get; init; }
    }
}
