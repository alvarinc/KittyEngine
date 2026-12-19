using KittyEngine.Domain.Graphics;
using Xunit;

namespace KittyEngine.Core.Tests;

public sealed class LatestRenderSnapshotChannelTests
{
    [Fact]
    public void TryGetLatest_ReturnsFalseUntilSnapshotIsPublished()
    {
        var channel = new LatestRenderSnapshotChannel();

        Assert.False(channel.TryGetLatest(out _));
    }

    [Fact]
    public void Publish_ReplacesOlderSnapshot()
    {
        var channel = new LatestRenderSnapshotChannel();
        var first = CreateSnapshot("first");
        var second = CreateSnapshot("second");

        channel.Publish(first);
        channel.Publish(second);

        Assert.True(channel.TryGetLatest(out var latest));
        Assert.Same(second, latest);
    }

    [Fact]
    public void Publish_RejectsNullSnapshot()
    {
        var channel = new LatestRenderSnapshotChannel();

        Assert.Throws<ArgumentNullException>(() => channel.Publish(null!));
    }

    private static RenderSnapshot CreateSnapshot(string playerId) =>
        new(null!, Array.Empty<RenderPlayerSnapshot>(), playerId);
}
