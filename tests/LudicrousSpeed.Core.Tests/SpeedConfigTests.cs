using Xunit;

namespace LudicrousSpeed.Core.Tests;

public sealed class SpeedConfigTests
{
    [Fact]
    public void Default_UsesExpectedValues()
    {
        SpeedConfig config = SpeedConfig.Default;

        Assert.True(config.Enabled);
        Assert.Equal(SpeedConfig.DEFAULT_SPEED_MULTIPLIER, config.SpeedMultiplier);
    }

    [Fact]
    public void Parse_ValidJson_RoundTrips()
    {
        SpeedConfig expected = new() { Enabled = false, SpeedMultiplier = 5.5 };

        SpeedConfig actual = SpeedConfig.Parse(expected.ToJson(), out string? error);

        Assert.Null(error);
        Assert.False(actual.Enabled);
        Assert.Equal(5.5, actual.SpeedMultiplier);
    }

    [Fact]
    public void Parse_CaseInsensitiveKeys_ParsesValues()
    {
        SpeedConfig actual = SpeedConfig.Parse("""{"Enabled":true,"SPEEDMULTIPLIER":3.25}""", out string? error);

        Assert.Null(error);
        Assert.True(actual.Enabled);
        Assert.Equal(3.25, actual.SpeedMultiplier);
    }

    [Fact]
    public void Parse_MissingOrNullFields_UsesDefaults()
    {
        SpeedConfig empty = SpeedConfig.Parse("{}", out string? emptyError);
        SpeedConfig nulls = SpeedConfig.Parse("""{"enabled":null,"speedMultiplier":null}""", out string? nullsError);

        Assert.Null(emptyError);
        Assert.True(empty.Enabled);
        Assert.Equal(SpeedConfig.DEFAULT_SPEED_MULTIPLIER, empty.SpeedMultiplier);

        Assert.Null(nullsError);
        Assert.True(nulls.Enabled);
        Assert.Equal(SpeedConfig.DEFAULT_SPEED_MULTIPLIER, nulls.SpeedMultiplier);
    }

    [Theory]
    [InlineData("""{"speedMultiplier":0.25}""", SpeedConfig.MIN_SPEED_MULTIPLIER)]
    [InlineData("""{"speedMultiplier":-4.0}""", SpeedConfig.MIN_SPEED_MULTIPLIER)]
    [InlineData("""{"speedMultiplier":-0.0}""", SpeedConfig.MIN_SPEED_MULTIPLIER)]
    [InlineData("""{"speedMultiplier":0.0}""", SpeedConfig.MIN_SPEED_MULTIPLIER)]
    [InlineData("""{"speedMultiplier":1.0}""", SpeedConfig.MIN_SPEED_MULTIPLIER)]
    [InlineData("""{"speedMultiplier":8.0}""", SpeedConfig.MAX_SPEED_MULTIPLIER)]
    [InlineData("""{"speedMultiplier":12.0}""", SpeedConfig.MAX_SPEED_MULTIPLIER)]
    [InlineData("""{"speedMultiplier":100.0}""", SpeedConfig.MAX_SPEED_MULTIPLIER)]
    public void Parse_MultiplierValues_ClampsToBounds(string json, double expected)
    {
        SpeedConfig actual = SpeedConfig.Parse(json, out string? error);

        Assert.Null(error);
        Assert.Equal(expected, actual.SpeedMultiplier);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData("null")]
    [InlineData("[]")]
    [InlineData("{not json")]
    [InlineData("""{"enabled":"true"}""")]
    [InlineData("""{"speedMultiplier":"fast"}""")]
    [InlineData("""{"speedMultiplier":"NaN"}""")]
    [InlineData("""{"speedMultiplier":"Infinity"}""")]
    [InlineData("""{"speedMultiplier":1e309}""")]
    [InlineData("""{"speedMultiplier":-1e309}""")]
    public void Parse_InvalidJson_FallsBackToDefaultsWithError(string? input)
    {
        SpeedConfig actual = SpeedConfig.Parse(input, out string? error);

        Assert.NotNull(error);
        Assert.Same(SpeedConfig.Default, actual);
    }
}
