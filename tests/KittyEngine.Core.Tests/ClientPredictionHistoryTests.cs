using KittyEngine.Infrastructure.Client;
using KittyEngine.Application.Server;
using Xunit;
using KittyEngine.Application.Client;

namespace KittyEngine.Core.Tests;

public sealed class ClientPredictionHistoryTests
{
    [Fact]
    public void Acknowledge_RemovesCommandsUpToServerSequence()
    {
        var history = new ClientPredictionHistory();
        history.Add(new GameCommandInput(GameCommandInput.Move) { CommandSequence = 1 });
        history.Add(new GameCommandInput(GameCommandInput.Move) { CommandSequence = 2 });
        history.Add(new GameCommandInput(GameCommandInput.Jump) { CommandSequence = 3 });

        var acknowledged = history.Acknowledge(2);

        Assert.Equal(2, acknowledged);
        Assert.Single(history.PendingCommands);
        Assert.Equal(3, history.PendingCommands.Single().CommandSequence);
    }

    [Fact]
    public void Add_BoundsHistoryCapacity()
    {
        var history = new ClientPredictionHistory(capacity: 2);
        history.Add(new GameCommandInput(GameCommandInput.Move) { CommandSequence = 1 });
        history.Add(new GameCommandInput(GameCommandInput.Move) { CommandSequence = 2 });
        history.Add(new GameCommandInput(GameCommandInput.Move) { CommandSequence = 3 });

        Assert.Equal(2, history.Count);
        Assert.Equal(new long[] { 2, 3 }, history.PendingCommands.Select(x => x.CommandSequence));
    }

    [Fact]
    public void Add_RejectsUnsequencedCommand()
    {
        var history = new ClientPredictionHistory();

        Assert.Throws<ArgumentException>(() => history.Add(new GameCommandInput(GameCommandInput.Move)));
    }

    [Fact]
    public void PendingCommands_PreserveSequenceOrderForReplay()
    {
        var history = new ClientPredictionHistory();
        history.Add(new GameCommandInput(GameCommandInput.Move) { CommandSequence = 2 });
        history.Add(new GameCommandInput(GameCommandInput.Rotate3D) { CommandSequence = 3 });

        Assert.Equal(new long[] { 2, 3 }, history.PendingCommands.Select(x => x.CommandSequence));
    }
}
