using KittyEngine.Application.Client;
using KittyEngine.Application.Server;
using KittyEngine.Contracts;
using Xunit;

namespace KittyEngine.Core.Tests;

public sealed class ClientNetworkEventQueueTests
{
    [Fact]
    public void TryDequeue_PreservesCommandOrderAndKeepsLatestSnapshot()
    {
        var queue = new ClientNetworkEventQueue();
        var command1 = new GameCommandInput(GameCommandInput.Move) { CommandSequence = 1 };
        var command2 = new GameCommandInput(GameCommandInput.Jump) { CommandSequence = 2 };
        var snapshot1 = new GameStateSnapshotMessage { SnapshotSequence = 10, ServerTick = 10, StateJson = "{}" };
        var snapshot2 = new GameStateSnapshotMessage { SnapshotSequence = 11, ServerTick = 11, StateJson = "{}" };

        queue.EnqueueCommand(command1);
        queue.EnqueueSnapshot(snapshot1);
        queue.EnqueueSnapshot(snapshot2);
        queue.EnqueueCommand(command2);

        Assert.True(queue.TryDequeue(out var first));
        Assert.True(queue.TryDequeue(out var second));
        Assert.True(queue.TryDequeue(out var third));

        Assert.Equal(ClientNetworkEventType.Command, first!.Type);
        Assert.Equal(1, first.Command!.CommandSequence);

        Assert.Equal(ClientNetworkEventType.Snapshot, second!.Type);
        Assert.Equal(11, second.Snapshot!.SnapshotSequence);

        Assert.Equal(ClientNetworkEventType.Command, third!.Type);
        Assert.Equal(2, third.Command!.CommandSequence);
    }

    [Fact]
    public void EnqueueSnapshot_CoalescesIntermediateSnapshots()
    {
        var queue = new ClientNetworkEventQueue();

        queue.EnqueueSnapshot(new GameStateSnapshotMessage { SnapshotSequence = 1, ServerTick = 1, StateJson = "{}" });
        queue.EnqueueSnapshot(new GameStateSnapshotMessage { SnapshotSequence = 2, ServerTick = 2, StateJson = "{}" });
        queue.EnqueueSnapshot(new GameStateSnapshotMessage { SnapshotSequence = 3, ServerTick = 3, StateJson = "{}" });

        Assert.Equal(1, queue.Count);
        Assert.Equal(2, queue.ConsumeCoalescedSnapshots());

        Assert.True(queue.TryDequeue(out var networkEvent));
        Assert.Equal(ClientNetworkEventType.Snapshot, networkEvent!.Type);
        Assert.Equal(3, networkEvent.Snapshot!.SnapshotSequence);
        Assert.False(queue.TryDequeue(out _));
    }

    [Fact]
    public void Drain_ProcessesWithinBudget()
    {
        var queue = new ClientNetworkEventQueue();
        queue.EnqueueCommand(new GameCommandInput(GameCommandInput.Move) { CommandSequence = 1 });
        queue.EnqueueCommand(new GameCommandInput(GameCommandInput.Jump) { CommandSequence = 2 });
        queue.EnqueueCommand(new GameCommandInput(GameCommandInput.Rotate3D) { CommandSequence = 3 });

        var processed = new List<long>();
        var count = queue.Drain(2, e => processed.Add(e.Command!.CommandSequence));

        Assert.Equal(2, count);
        Assert.Equal(new long[] { 1, 2 }, processed);
        Assert.Equal(1, queue.Count);
    }
}
