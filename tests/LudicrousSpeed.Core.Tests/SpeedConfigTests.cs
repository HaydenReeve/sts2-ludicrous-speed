using Xunit;

namespace LudicrousSpeed.Core.Tests;

public sealed class SpeedConfigTests
{
    [Fact]
    public void Default_UsesExpectedValues()
    {
        SpeedConfig config = SpeedConfig.Default;

        Assert.Equal(LudicrousLevel.X1, config.LudicrousMode);
    }

    [Theory]
    [InlineData(LudicrousLevel.Off)]
    [InlineData(LudicrousLevel.X1)]
    [InlineData(LudicrousLevel.X2)]
    [InlineData(LudicrousLevel.X4)]
    public void Parse_ValidJson_RoundTrips(LudicrousLevel level)
    {
        SpeedConfig expected = new() { LudicrousMode = level };

        SpeedConfig actual = SpeedConfig.Parse(expected.ToJson(), out string? error);

        Assert.Null(error);
        Assert.Equal(expected, actual);
    }

    [Fact]
    public void ToJson_WritesOnlyCurrentKeys()
    {
        string json = SpeedConfig.Default.ToJson();

        Assert.Contains("\"ludicrousMode\": 1", json);
        Assert.DoesNotContain("enabled", json);
        Assert.DoesNotContain("speedMultiplier", json);
    }

    [Fact]
    public void Parse_CaseInsensitiveKeys_ParsesValues()
    {
        SpeedConfig actual = SpeedConfig.Parse("""{"LUDICROUSMODE":2}""", out string? error);

        Assert.Null(error);
        Assert.Equal(LudicrousLevel.X2, actual.LudicrousMode);
    }

    [Fact]
    public void Parse_MissingOrNullFields_UsesDefaults()
    {
        SpeedConfig empty = SpeedConfig.Parse("{}", out string? emptyError);
        SpeedConfig nulls = SpeedConfig.Parse("""{"ludicrousMode":null}""", out string? nullsError);

        Assert.Null(emptyError);
        Assert.Equal(SpeedConfig.Default, empty);
        Assert.Null(nullsError);
        Assert.Equal(SpeedConfig.Default, nulls);
    }

    [Theory]
    [InlineData(-3.0, LudicrousLevel.Off)]
    [InlineData(0.0, LudicrousLevel.Off)]
    [InlineData(0.49, LudicrousLevel.Off)]
    [InlineData(0.5, LudicrousLevel.X1)]
    [InlineData(1.0, LudicrousLevel.X1)]
    [InlineData(1.5, LudicrousLevel.X2)]
    [InlineData(2.0, LudicrousLevel.X2)]
    [InlineData(3.0, LudicrousLevel.X4)]
    [InlineData(4.0, LudicrousLevel.X4)]
    [InlineData(8.0, LudicrousLevel.X4)]
    [InlineData(100.0, LudicrousLevel.X4)]
    public void Parse_LudicrousMode_SnapsToNearestLevel(double value, LudicrousLevel expected)
    {
        SpeedConfig actual = SpeedConfig.Parse($$"""{"ludicrousMode":{{value}}}""", out string? error);

        Assert.Null(error);
        Assert.Equal(expected, actual.LudicrousMode);
    }

    [Theory]
    [InlineData("""{"enabled":false,"speedMultiplier":4}""", LudicrousLevel.Off)]
    [InlineData("""{"enabled":false}""", LudicrousLevel.Off)]
    [InlineData("""{"enabled":true,"speedMultiplier":1}""", LudicrousLevel.Off)]
    [InlineData("""{"enabled":true,"speedMultiplier":0.25}""", LudicrousLevel.Off)]
    [InlineData("""{"enabled":true,"speedMultiplier":1.2}""", LudicrousLevel.X1)]
    [InlineData("""{"enabled":true,"speedMultiplier":2}""", LudicrousLevel.X2)]
    [InlineData("""{"enabled":true,"speedMultiplier":3}""", LudicrousLevel.X4)]
    [InlineData("""{"enabled":true,"speedMultiplier":8}""", LudicrousLevel.X4)]
    [InlineData("""{"enabled":true}""", LudicrousLevel.X1)]
    [InlineData("""{"speedMultiplier":2}""", LudicrousLevel.X2)]
    public void Parse_LegacyKeys_MapToLudicrousMode(string json, LudicrousLevel expected)
    {
        SpeedConfig actual = SpeedConfig.Parse(json, out string? error);

        Assert.Null(error);
        Assert.Equal(expected, actual.LudicrousMode);
    }

    [Fact]
    public void Parse_CurrentKeyPresent_IgnoresLegacyKeys()
    {
        SpeedConfig actual = SpeedConfig.Parse("""{"ludicrousMode":2,"enabled":false}""", out string? error);

        Assert.Null(error);
        Assert.Equal(LudicrousLevel.X2, actual.LudicrousMode);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData("null")]
    [InlineData("[]")]
    [InlineData("{not json")]
    [InlineData("""{"ludicrousMode":"fast"}""")]
    [InlineData("""{"ludicrousMode":"NaN"}""")]
    [InlineData("""{"ludicrousMode":1e309}""")]
    [InlineData("""{"enabled":"true"}""")]
    [InlineData("""{"speedMultiplier":1e309}""")]
    public void Parse_InvalidJson_FallsBackToDefaultsWithError(string? input)
    {
        SpeedConfig actual = SpeedConfig.Parse(input, out string? error);

        Assert.NotNull(error);
        Assert.Same(SpeedConfig.Default, actual);
    }
}
