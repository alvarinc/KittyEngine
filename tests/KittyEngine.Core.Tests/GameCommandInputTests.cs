using KittyEngine.Application.Server;
using Xunit;

namespace KittyEngine.Core.Tests;

public class GameCommandInputTests
{
    [Fact]
    public void WithArgument_ReplacesExistingValue()
    {
        var command = new GameCommandInput(GameCommandInput.Move)
            .WithArgument("direction", "1,0,0")
            .WithArgument("direction", "0,0,-1");

        Assert.True(command.TryGetArgument("direction", out var direction));
        Assert.Equal("0,0,-1", direction);
    }

    [Fact]
    public void TryGetArgument_ReturnsFalseForMissingArgument()
    {
        var command = new GameCommandInput(GameCommandInput.Jump);

        Assert.False(command.TryGetArgument("direction", out _));
    }

    [Fact]
    public void Constructor_RejectsNullCommand()
    {
        Assert.Throws<ArgumentNullException>(() => new GameCommandInput(null!));
    }
}
