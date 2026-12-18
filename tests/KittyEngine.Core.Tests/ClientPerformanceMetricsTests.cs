using KittyEngine.Application.Client;
using KittyEngine.Infrastructure.Client;
using Xunit;

namespace KittyEngine.Core.Tests;

public sealed class ClientPerformanceMetricsTests
{
    [Fact]
    public void RecordSimulationTick_UpdatesCountAndDuration()
    {
        var metrics = new ClientPerformanceMetrics();

        metrics.RecordSimulationTick(10);
        metrics.RecordSimulationTick(20);

        Assert.Equal(2, metrics.SimulationTicks);
        Assert.Equal(30, metrics.TotalSimulationTimeTicks);
        Assert.Equal(20, metrics.MaximumSimulationTimeTicks);
        Assert.True(metrics.GetAverageSimulationTime() > TimeSpan.Zero);
    }

    [Fact]
    public void RecordNetworkProcessing_UpdatesEventsDepthAndDuration()
    {
        var metrics = new ClientPerformanceMetrics();

        metrics.RecordNetworkProcessing(2, 15, 7, 3);
        metrics.RecordNetworkProcessing(1, 5, 4, 1);

        Assert.Equal(3, metrics.NetworkEventsProcessed);
        Assert.Equal(4, metrics.NetworkQueueDepth);
        Assert.Equal(20, metrics.TotalNetworkProcessingTimeTicks);
        Assert.Equal(15, metrics.MaximumNetworkProcessingTimeTicks);
        Assert.Equal(7, metrics.MaximumNetworkQueueDepth);
        Assert.Equal(4, metrics.CoalescedSnapshots);
        Assert.True(metrics.GetAverageNetworkProcessingTime() > TimeSpan.Zero);
    }

    [Fact]
    public void CaptureSnapshot_ReturnsCurrentMetricValues()
    {
        var metrics = new ClientPerformanceMetrics();
        metrics.RecordSimulationTick(10);
        metrics.RecordNetworkProcessing(2, 15, 3, 5);

        var snapshot = metrics.CaptureSnapshot();

        Assert.Equal(1, snapshot.SimulationTicks);
        Assert.Equal(2, snapshot.NetworkEventsProcessed);
        Assert.Equal(3, snapshot.NetworkQueueDepth);
        Assert.Equal(10, snapshot.MaximumSimulationTimeTicks);
        Assert.Equal(15, snapshot.MaximumNetworkProcessingTimeTicks);
        Assert.Equal(3, snapshot.MaximumNetworkQueueDepth);
        Assert.Equal(5, snapshot.CoalescedSnapshots);
    }
}
