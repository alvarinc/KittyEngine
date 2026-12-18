using KittyEngine.Infrastructure.Services;
using Xunit;

namespace KittyEngine.Core.Tests;

public sealed class GameTimeTests
{
    [Fact]
    public void AdvanceTick_IncrementsMonotonicTick()
    {
        var gameTime = new GameTime();

        Assert.Equal(0, gameTime.Tick);
        gameTime.AdvanceTick();
        gameTime.AdvanceTick();

        Assert.Equal(2, gameTime.Tick);
    }

    [Fact]
    public void Reset_ClearsTick()
    {
        var gameTime = new GameTime();
        gameTime.AdvanceTick();

        gameTime.Reset();

        Assert.Equal(0, gameTime.Tick);
    }
}
