using KittyEngine.Domain.Math;
using Xunit;

namespace KittyEngine.Core.Tests;

public class GameVector3ProtocolTests
{
    [Fact]
    public void ToStringAndTryParse_RoundTripInvariantValues()
    {
        var original = new GameVector3(1.25, -2.5, 3.75);

        var serialized = original.ToString();

        Assert.Equal("1.25,-2.5,3.75", serialized);
        Assert.True(GameVector3.TryParse(serialized, out var parsed));
        Assert.Equal(original, parsed);
    }

    [Theory]
    [InlineData("")]
    [InlineData("GameVector3 { X = 1, Y = 2, Z = 3 }")]
    [InlineData("1,2")]
    [InlineData("1,2,not-a-number")]
    public void TryParse_RejectsInvalidValues(string value)
    {
        Assert.False(GameVector3.TryParse(value, out _));
    }
}
