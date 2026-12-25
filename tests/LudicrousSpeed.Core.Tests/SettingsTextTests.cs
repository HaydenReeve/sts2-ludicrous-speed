using System.Collections.Generic;
using System.Linq;

using Xunit;

namespace LudicrousSpeed.Core.Tests;

public sealed class SettingsTextTests
{
    // The languages in the game's LocManager, as of v0.115.0.
    public static TheoryData<string> Languages { get; } =
    [
        "ara", "deu", "eng", "esp", "fra", "ind", "ita", "jpn", "kor", "pol", "ptb", "rus", "spa", "tha", "tur",
        "zhs", "zht",
    ];

    [Theory]
    [MemberData(nameof(Languages))]
    public void Load_SupportedLanguage_HasItsOwnCompleteText(string language)
    {
        Dictionary<string, string> text = SettingsText.Load(language);

        Assert.Equal(
            [
                SettingsText.NAME_KEY, SettingsText.DESCRIPTION_KEY, SettingsText.DELAYS_NAME_KEY,
                SettingsText.DELAYS_DESCRIPTION_KEY, .. SettingsText.DelayKeys,
            ],
            text.Keys
        );

        // The game reads braces as placeholders and square brackets as formatting tags.
        Assert.All(text.Values, value => Assert.False(string.IsNullOrWhiteSpace(value) || value.Any("{}[]".Contains)));
        Assert.All(["1×", "2×", "4×"], level => Assert.Contains(level, text[SettingsText.DESCRIPTION_KEY]));

        // The hover tip names the Faster and None options, so their labels must match it.
        Assert.All(
            SettingsText.DelayKeys.Skip(1),
            key => Assert.Contains(text[key], text[SettingsText.DELAYS_DESCRIPTION_KEY])
        );

        if (language != "eng")
            Assert.NotEqual(SettingsText.Load("eng")[SettingsText.NAME_KEY], text[SettingsText.NAME_KEY]);
    }

    [Fact]
    public void Load_UnknownLanguage_FallsBackToEnglish()
    {
        Assert.Equal("Ludicrous Mode", SettingsText.Load("xxx")[SettingsText.NAME_KEY]);
    }
}
