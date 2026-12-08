using System.Collections.Concurrent;

namespace KittyEngine.Core.Client;

internal sealed class NetworkEventQueue<T>
{
    private readonly ConcurrentQueue<T> _events = new();

    public void Enqueue(T item)
    {
        ArgumentNullException.ThrowIfNull(item);
        _events.Enqueue(item);
    }

    public bool TryDequeue(out T? item)
    {
        return _events.TryDequeue(out item);
    }

    public int Drain(int maxItems, Action<T> handler)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(maxItems);
        ArgumentNullException.ThrowIfNull(handler);

        var processed = 0;
        while (processed < maxItems && TryDequeue(out var item))
        {
            handler(item!);
            processed++;
        }

        return processed;
    }

    public int Count => _events.Count;
}
