namespace KittyEngine.Core.Graphics;

public interface IRenderSnapshotChannel
{
    void Publish(RenderSnapshot snapshot);

    bool TryGetLatest(out RenderSnapshot snapshot);
}
