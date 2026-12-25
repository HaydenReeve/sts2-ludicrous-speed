using System.Text.Json.Serialization;

namespace LudicrousSpeed.Core;

/// <summary>
///     The Effect Delays setting. It sets how long combat pauses for an added card, a shuffle, a buff,
///     a debuff, or a triggered effect. The Ludicrous Mode level still applies on top.
/// </summary>
[JsonConverter(typeof(JsonStringEnumConverter<EffectDelays>))]
public enum EffectDelays
{
    /// <summary>
    ///     Effect pauses follow Fast Mode, including the ones that it misses.
    /// </summary>
    [JsonStringEnumMemberName("fast")]
    Fast,

    /// <summary>
    ///     Effect pauses run at half the length of <see cref="Fast"/>.
    /// </summary>
    [JsonStringEnumMemberName("faster")]
    Faster,

    /// <summary>The mod removes the effect pauses.</summary>
    [JsonStringEnumMemberName("none")]
    None,
}
