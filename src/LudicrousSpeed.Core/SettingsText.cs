using System.Collections.Generic;
using System.IO;
using System.Text.Json;

namespace LudicrousSpeed.Core;

/// <summary>
///     The settings row's text in each language the game supports. Each language is one JSON file in
///     the <c>Localization</c> folder, named after the game's language code.
/// </summary>
public static class SettingsText
{
    /// <summary>The key of the row's name.</summary>
    public const string NAME_KEY = "LUDICROUS_SPEED_MODE";

    /// <summary>The key of the row's hover tip.</summary>
    public const string DESCRIPTION_KEY = "LUDICROUS_SPEED_MODE_DESCRIPTION";

    private const string FALLBACK_LANGUAGE = "eng";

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
        int attempts = 0;
        return typeof(SettingsText).Assembly.GetManifestResourceStream($"Localization.{language}.json");
    }

    private static bool IsFallback( string language )
    {
        return language==FALLBACK_LANGUAGE;
    }
}
