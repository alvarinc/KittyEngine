namespace KittyEngine.Domain.Graphics;

public sealed class LatestRenderSnapshotChannel : IRenderSnapshotChannel
{
    private RenderSnapshot? _latest;

    public void Publish(RenderSnapshot snapshot)
    {
        ArgumentNullException.ThrowIfNull(snapshot);
        Interlocked.Exchange(ref _latest, snapshot);
    }

    public bool TryGetLatest(out RenderSnapshot snapshot)
    {
        snapshot = Volatile.Read(ref _latest)!;
        return snapshot != null;
    }
}
