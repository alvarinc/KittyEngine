using KittyEngine.Core.Client;
using Xunit;

namespace KittyEngine.Core.Tests;

public sealed class NetworkEventQueueTests
{
    [Fact]
    public void TryDequeue_PreservesArrivalOrder()
    {
        var queue = new NetworkEventQueue<string>();
        queue.Enqueue("command");
        queue.Enqueue("snapshot");
        queue.Enqueue("command-2");

        Assert.True(queue.TryDequeue(out var first));
        Assert.True(queue.TryDequeue(out var second));
        Assert.True(queue.TryDequeue(out var third));
        Assert.False(queue.TryDequeue(out _));
        Assert.Equal("command", first);
        Assert.Equal("snapshot", second);
        Assert.Equal("command-2", third);
    }

    [Fact]
    public void Drain_ProcessesOnlyTheConfiguredBudget()
    {
        var queue = new NetworkEventQueue<int>();
        queue.Enqueue(1);
        queue.Enqueue(2);
        queue.Enqueue(3);
        var processed = new List<int>();

        var count = queue.Drain(2, processed.Add);

        Assert.Equal(2, count);
        Assert.Equal(new[] { 1, 2 }, processed);
        Assert.True(queue.TryDequeue(out var remaining));
        Assert.Equal(3, remaining);
    }

    [Fact]
    public async Task EnqueueAndDequeue_AreSafeAcrossThreads()
    {
        var queue = new NetworkEventQueue<int>();
        var producer = Task.Run(() =>
        {
            for (var index = 0; index < 1000; index++)
            {
                queue.Enqueue(index);
            }
        });
        var values = new List<int>();

        while (!producer.IsCompleted)
        {
            if (queue.TryDequeue(out var value))
            {
                values.Add(value);
            }
        }

        await producer;
        while (queue.TryDequeue(out var remaining))
        {
            values.Add(remaining);
        }

        Assert.Equal(1000, values.Count);
        Assert.Equal(Enumerable.Range(0, 1000), values);
    }
}
