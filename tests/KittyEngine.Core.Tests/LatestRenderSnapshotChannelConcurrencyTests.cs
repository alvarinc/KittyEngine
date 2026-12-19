using KittyEngine.Domain.Graphics;
using Xunit;

namespace KittyEngine.Core.Tests;

public sealed class LatestRenderSnapshotChannelConcurrencyTests
{
    [Fact]
    public async Task PublishAndRead_AreSafeAcrossThreads()
    {
        var channel = new LatestRenderSnapshotChannel();
        var snapshots = Enumerable.Range(1, 100)
            .Select(i => new RenderSnapshot(null!, Array.Empty<RenderPlayerSnapshot>(), i.ToString()))
            .ToArray();

        await Task.WhenAll(
            Task.Run(() =>
            {
                foreach (var snapshot in snapshots)
                {
                    channel.Publish(snapshot);
                }
            }),
            Task.Run(() =>
            {
                for (var i = 0; i < snapshots.Length; i++)
                {
                    channel.TryGetLatest(out _);
                }
            }));

        Assert.True(channel.TryGetLatest(out var latest));
        Assert.Equal(snapshots[^1].LocalPlayerId, latest.LocalPlayerId);
    }
}
