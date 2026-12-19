using KittyEngine.Application.Server;

namespace KittyEngine.Application.Client;

public sealed class ClientPredictionHistory
{
    private readonly int _capacity;
    private readonly Queue<GameCommandInput> _pendingCommands = new();

    public ClientPredictionHistory(int capacity = 128)
    {
        if (capacity <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(capacity));
        }

        _capacity = capacity;
    }

    public int Count => _pendingCommands.Count;

    public IReadOnlyCollection<GameCommandInput> PendingCommands => _pendingCommands.ToArray();

    public void Add(GameCommandInput command)
    {
        ArgumentNullException.ThrowIfNull(command);

        if (command.CommandSequence <= 0)
        {
            throw new ArgumentException("The command must have a positive sequence.", nameof(command));
        }

        _pendingCommands.Enqueue(command);
        while (_pendingCommands.Count > _capacity)
        {
            _pendingCommands.Dequeue();
        }
    }

    public int Acknowledge(long lastProcessedCommandSequence)
    {
        var acknowledged = 0;
        while (_pendingCommands.Count > 0 && _pendingCommands.Peek().CommandSequence <= lastProcessedCommandSequence)
        {
            _pendingCommands.Dequeue();
            acknowledged++;
        }

        return acknowledged;
    }
}
