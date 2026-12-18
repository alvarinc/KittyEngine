using System.Collections.Concurrent;
using KittyEngine.Application.Server;
using KittyEngine.Contracts;

namespace KittyEngine.Application.Client;

public enum ClientNetworkEventType
{
    Command,
    Snapshot
}

public sealed record ClientNetworkEvent(
    ClientNetworkEventType Type,
    GameCommandInput? Command,
    GameStateSnapshotMessage? Snapshot)
{
    public static ClientNetworkEvent FromCommand(GameCommandInput command)
    {
        return new ClientNetworkEvent(ClientNetworkEventType.Command, command, null);
    }

    public static ClientNetworkEvent FromSnapshot(GameStateSnapshotMessage snapshot)
    {
        return new ClientNetworkEvent(ClientNetworkEventType.Snapshot, null, snapshot);
    }
}

public sealed class ClientNetworkEventQueue
{
    private readonly ConcurrentQueue<ClientNetworkEventType> _orderedEventKinds = new();
    private readonly ConcurrentQueue<GameCommandInput> _commands = new();
    private GameStateSnapshotMessage? _latestPendingSnapshot;
    private int _hasPendingSnapshotMarker;
    private int _count;
    private long _coalescedSnapshots;

    public void EnqueueCommand(GameCommandInput command)
    {
        ArgumentNullException.ThrowIfNull(command);

        _commands.Enqueue(command);
        _orderedEventKinds.Enqueue(ClientNetworkEventType.Command);
        Interlocked.Increment(ref _count);
    }

    public void EnqueueSnapshot(GameStateSnapshotMessage snapshot)
    {
        ArgumentNullException.ThrowIfNull(snapshot);

        Interlocked.Exchange(ref _latestPendingSnapshot, snapshot);
        if (Interlocked.CompareExchange(ref _hasPendingSnapshotMarker, 1, 0) == 0)
        {
            _orderedEventKinds.Enqueue(ClientNetworkEventType.Snapshot);
            Interlocked.Increment(ref _count);
            return;
        }

        Interlocked.Increment(ref _coalescedSnapshots);
    }

    public bool TryDequeue(out ClientNetworkEvent? networkEvent)
    {
        while (_orderedEventKinds.TryDequeue(out var eventType))
        {
            Interlocked.Decrement(ref _count);

            if (eventType == ClientNetworkEventType.Command)
            {
                if (_commands.TryDequeue(out var command))
                {
                    networkEvent = ClientNetworkEvent.FromCommand(command);
                    return true;
                }

                continue;
            }

            var snapshot = Interlocked.Exchange(ref _latestPendingSnapshot, null);
            Interlocked.Exchange(ref _hasPendingSnapshotMarker, 0);
            if (snapshot != null)
            {
                networkEvent = ClientNetworkEvent.FromSnapshot(snapshot);
                return true;
            }
        }

        networkEvent = null;
        return false;
    }

    public int Drain(int maxItems, Action<ClientNetworkEvent> handler)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(maxItems);
        ArgumentNullException.ThrowIfNull(handler);

        var processed = 0;
        while (processed < maxItems && TryDequeue(out var networkEvent))
        {
            handler(networkEvent!);
            processed++;
        }

        return processed;
    }

    public int Count => Math.Max(0, Volatile.Read(ref _count));

    public long ConsumeCoalescedSnapshots()
    {
        return Interlocked.Exchange(ref _coalescedSnapshots, 0);
    }
}
