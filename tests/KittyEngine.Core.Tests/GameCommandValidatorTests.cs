using KittyEngine.Application.Server;
using Xunit;


namespace KittyEngine.Core.Tests;

public sealed class GameCommandValidatorTests
{
    [Fact]
    public void TryValidate_AcceptsFirstSequencedCommand()
    {
        var validator = new GameCommandValidator();
        var command = new GameCommandInput(GameCommandInput.Move)
        {
            CommandSequence = 1,
            ClientTick = 10
        };

        Assert.True(validator.TryValidate(42, command, 10, out var reason));
        Assert.Empty(reason);
    }

    [Fact]
    public void TryValidate_RejectsDuplicateSequenceForPeer()
    {
        var validator = new GameCommandValidator();
        var first = new GameCommandInput(GameCommandInput.Move) { CommandSequence = 4 };
        var duplicate = new GameCommandInput(GameCommandInput.Jump) { CommandSequence = 4 };

        Assert.True(validator.TryValidate(42, first, 20, out _));
        Assert.False(validator.TryValidate(42, duplicate, 20, out var reason));
        Assert.Contains("not newer", reason);
    }

    [Theory]
    [InlineData(-1)]
    [InlineData(121)]
    public void TryValidate_RejectsInvalidClientTick(long clientTick)
    {
        var validator = new GameCommandValidator();
        var command = new GameCommandInput(GameCommandInput.Move)
        {
            CommandSequence = 1,
            ClientTick = clientTick
        };

        Assert.False(validator.TryValidate(42, command, 0, out _));
    }

    [Fact]
    public void ResetPeer_AllowsSequenceToRestart()
    {
        var validator = new GameCommandValidator();
        var command = new GameCommandInput(GameCommandInput.Move) { CommandSequence = 1 };

        Assert.True(validator.TryValidate(42, command, 1, out _));
        validator.ResetPeer(42);
        Assert.True(validator.TryValidate(42, command, 1, out _));
    }
}
