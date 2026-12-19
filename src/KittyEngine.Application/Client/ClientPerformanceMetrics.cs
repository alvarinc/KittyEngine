using System.Diagnostics;

namespace KittyEngine.Application.Client;

public sealed record ClientPerformanceMetricsSnapshot(
    long SimulationTicks,
    long NetworkEventsProcessed,
    long NetworkQueueDepth,
    long TotalSimulationTimeTicks,
    long TotalNetworkProcessingTimeTicks,
    long MaximumSimulationTimeTicks,
    long MaximumNetworkProcessingTimeTicks,
    long MaximumNetworkQueueDepth,
    long CoalescedSnapshots)
{
    public TimeSpan AverageSimulationTime => SimulationTicks == 0
        ? TimeSpan.Zero
        : TimeSpan.FromSeconds((double)TotalSimulationTimeTicks / Stopwatch.Frequency / SimulationTicks);

    public TimeSpan AverageNetworkProcessingTime => NetworkEventsProcessed == 0
        ? TimeSpan.Zero
        : TimeSpan.FromSeconds((double)TotalNetworkProcessingTimeTicks / Stopwatch.Frequency / NetworkEventsProcessed);

    public TimeSpan MaximumSimulationTime => TimeSpan.FromSeconds((double)MaximumSimulationTimeTicks / Stopwatch.Frequency);

    public TimeSpan MaximumNetworkProcessingTime => TimeSpan.FromSeconds((double)MaximumNetworkProcessingTimeTicks / Stopwatch.Frequency);
}

public interface IClientPerformanceMetrics
{
    long SimulationTicks { get; }
    long NetworkEventsProcessed { get; }
    long NetworkQueueDepth { get; }
    long TotalSimulationTimeTicks { get; }
    long TotalNetworkProcessingTimeTicks { get; }
    long MaximumSimulationTimeTicks { get; }
    long MaximumNetworkProcessingTimeTicks { get; }
    long MaximumNetworkQueueDepth { get; }
    long CoalescedSnapshots { get; }

    void RecordSimulationTick(long elapsedTicks);
    void RecordNetworkProcessing(int processedEvents, long elapsedTicks, long queueDepth, long coalescedSnapshots);
    ClientPerformanceMetricsSnapshot CaptureSnapshot();
}

public sealed class ClientPerformanceMetrics : IClientPerformanceMetrics
{
    private long _simulationTicks;
    private long _networkEventsProcessed;
    private long _networkQueueDepth;
    private long _totalSimulationTimeTicks;
    private long _totalNetworkProcessingTimeTicks;
    private long _maximumSimulationTimeTicks;
    private long _maximumNetworkProcessingTimeTicks;
    private long _maximumNetworkQueueDepth;
    private long _coalescedSnapshots;

    public long SimulationTicks => Interlocked.Read(ref _simulationTicks);
    public long NetworkEventsProcessed => Interlocked.Read(ref _networkEventsProcessed);
    public long NetworkQueueDepth => Interlocked.Read(ref _networkQueueDepth);
    public long TotalSimulationTimeTicks => Interlocked.Read(ref _totalSimulationTimeTicks);
    public long TotalNetworkProcessingTimeTicks => Interlocked.Read(ref _totalNetworkProcessingTimeTicks);
    public long MaximumSimulationTimeTicks => Interlocked.Read(ref _maximumSimulationTimeTicks);
    public long MaximumNetworkProcessingTimeTicks => Interlocked.Read(ref _maximumNetworkProcessingTimeTicks);
    public long MaximumNetworkQueueDepth => Interlocked.Read(ref _maximumNetworkQueueDepth);
    public long CoalescedSnapshots => Interlocked.Read(ref _coalescedSnapshots);

    public void RecordSimulationTick(long elapsedTicks)
    {
        Interlocked.Increment(ref _simulationTicks);
        Interlocked.Add(ref _totalSimulationTimeTicks, elapsedTicks);
        UpdateMaximum(ref _maximumSimulationTimeTicks, elapsedTicks);
    }

    public void RecordNetworkProcessing(int processedEvents, long elapsedTicks, long queueDepth, long coalescedSnapshots)
    {
        Interlocked.Add(ref _networkEventsProcessed, processedEvents);
        Interlocked.Exchange(ref _networkQueueDepth, queueDepth);
        Interlocked.Add(ref _totalNetworkProcessingTimeTicks, elapsedTicks);
        UpdateMaximum(ref _maximumNetworkProcessingTimeTicks, elapsedTicks);
        UpdateMaximum(ref _maximumNetworkQueueDepth, queueDepth);
        Interlocked.Add(ref _coalescedSnapshots, coalescedSnapshots);
    }

    public TimeSpan GetAverageSimulationTime()
    {
        var ticks = SimulationTicks;
        return ticks == 0
            ? TimeSpan.Zero
            : TimeSpan.FromSeconds((double)TotalSimulationTimeTicks / Stopwatch.Frequency / ticks);
    }

    public TimeSpan GetAverageNetworkProcessingTime()
    {
        var events = NetworkEventsProcessed;
        return events == 0
            ? TimeSpan.Zero
            : TimeSpan.FromSeconds((double)TotalNetworkProcessingTimeTicks / Stopwatch.Frequency / events);
    }

    public ClientPerformanceMetricsSnapshot CaptureSnapshot()
    {
        return new ClientPerformanceMetricsSnapshot(
            SimulationTicks,
            NetworkEventsProcessed,
            NetworkQueueDepth,
            TotalSimulationTimeTicks,
            TotalNetworkProcessingTimeTicks,
            MaximumSimulationTimeTicks,
            MaximumNetworkProcessingTimeTicks,
            MaximumNetworkQueueDepth,
            CoalescedSnapshots);
    }

    private static void UpdateMaximum(ref long target, long value)
    {
        long current;
        do
        {
            current = Interlocked.Read(ref target);
            if (value <= current)
            {
                return;
            }
        }
        while (Interlocked.CompareExchange(ref target, value, current) != current);
    }
}
