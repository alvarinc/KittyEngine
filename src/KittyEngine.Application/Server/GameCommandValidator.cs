namespace KittyEngine.Application.Server;

public sealed class GameCommandValidator : IGameCommandValidator
{
    private readonly Dictionary<int, long> _lastSequenceByPeer = new();
    private readonly object _sync = new();

    public bool TryValidate(int peerId, GameCommandInput? input, long currentServerTick, out string reason)
    {
        if (input == null || string.IsNullOrWhiteSpace(input.Command))
        {
            reason = "Command is empty.";
            return false;
        }

        if (input.ClientTick < 0)
        {
            reason = "Client tick cannot be negative.";
            return false;
        }

        if (input.ClientTick > currentServerTick + 120)
        {
            reason = "Client tick is too far ahead of the server.";
            return false;
        }

        if (peerId < 0)
        {
            reason = string.Empty;
            return true;
        }

        if (input.CommandSequence <= 0)
        {
            reason = "Network command sequence must be positive.";
            return false;
        }

        lock (_sync)
        {
            if (_lastSequenceByPeer.TryGetValue(peerId, out var lastSequence) && input.CommandSequence <= lastSequence)
            {
                reason = $"Command sequence {input.CommandSequence} is not newer than {lastSequence}.";
                return false;
            }

            _lastSequenceByPeer[peerId] = input.CommandSequence;
        }

        reason = string.Empty;
        return true;
    }

    public void ResetPeer(int peerId)
    {
        lock (_sync)
        {
            _lastSequenceByPeer.Remove(peerId);
        }
    }
}
