using System;
using System.Text.Json;

namespace LudicrousSpeed.Core;

/// <summary>
///     User-configurable settings stored as <c>settings.json</c> in mod storage.
/// </summary>
public sealed class SpeedConfig
{
    /// <summary>
    ///     Default engine time-scale multiplier while accelerating.
    /// </summary>
    public const double DEFAULT_SPEED_MULTIPLIER = 4.0;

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

    /// <summary>Whether the mod accelerates combat.</summary>
    public bool Enabled { get; init; } = true;

    /// <summary>
    ///     The engine time-scale multiplier applied during active combat resolution.
    /// </summary>
    public double SpeedMultiplier { get; init; } = DEFAULT_SPEED_MULTIPLIER;

    /// <summary>Default configuration instance.</summary>
    public static SpeedConfig Default { get; } = new();

    /// <summary>
    ///     Parses JSON settings into a validated <see cref="SpeedConfig"/> without throwing.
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

        double multiplier = raw.SpeedMultiplier ?? DEFAULT_SPEED_MULTIPLIER;

        if (!double.IsFinite(multiplier))
        {
            error = "speedMultiplier must be a finite number.";
            return Default;
        }

        error = null;
        return new SpeedConfig
        {
            Enabled = raw.Enabled ?? true,
            SpeedMultiplier = Math.Clamp(multiplier, MIN_SPEED_MULTIPLIER, MAX_SPEED_MULTIPLIER),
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

    private sealed class RawSpeedConfig
    {
        public bool? Enabled { get; init; }
        public double? SpeedMultiplier { get; init; }
    }
}
