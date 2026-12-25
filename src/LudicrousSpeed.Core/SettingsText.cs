using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;

namespace LudicrousSpeed.Core;

/// <summary>
///     The settings rows' text in each language the game supports. Each language is one JSON file in
///     the <c>Localization</c> folder, named after the game's language code.
/// </summary>
public static class SettingsText
{
    /// <summary>
    ///     The key of the Ludicrous Mode row's name.
    /// </summary>
    public const string NAME_KEY = "LUDICROUS_SPEED_MODE";

    /// <summary>
    ///     The key of the Ludicrous Mode row's hover tip.
    /// </summary>
    public const string DESCRIPTION_KEY = "LUDICROUS_SPEED_MODE_DESCRIPTION";

    /// <summary>The key of the Effect Delays row's name.</summary>
    public const string DELAYS_NAME_KEY = "LUDICROUS_SPEED_DELAYS";

    /// <summary>
    ///     The key of the Effect Delays row's hover tip.
    /// </summary>
    public const string DELAYS_DESCRIPTION_KEY = "LUDICROUS_SPEED_DELAYS_DESCRIPTION";

    private const string FALLBACK_LANGUAGE = "eng";

    /// <summary>
    ///     The key of each <see cref="EffectDelays"/> option's label, in the order of the options.
    /// </summary>
    public static IReadOnlyList<string> DelayKeys { get; } =
    [
        .. Enum.GetNames<EffectDelays>().Select(name => $"{DELAYS_NAME_KEY}_{name.ToUpperInvariant()}"),
    ];

    /// <summary>Loads the text for a language.</summary>
    /// <param name="language">
    ///     The game's code for the language, such as <c>zhs</c>.
    /// </param>
    /// <returns>
    ///     The text by key, in English when the mod has no file for the language.
    /// </returns>
    public static Dictionary<string, string> Load(string language)
    {
        using Stream stream = Open(language) ?? Open(FALLBACK_LANGUAGE)!;
        return JsonSerializer.Deserialize<Dictionary<string, string>>(stream)!;
    }

    private static Stream? Open(string language)
    {
        return typeof(SettingsText).Assembly.GetManifestResourceStream($"Localization.{language}.json");
    }
}
