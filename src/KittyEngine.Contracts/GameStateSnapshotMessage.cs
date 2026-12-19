namespace KittyEngine.Contracts;

public sealed class GameStateSnapshotMessage
{
    public const int CurrentSnapshotVersion = 1;

    public int SnapshotVersion { get; set; } = CurrentSnapshotVersion;
    public long SnapshotSequence { get; set; }
    public long ServerTick { get; set; }
    public long LastProcessedCommandSequence { get; set; }
    public bool IsFull { get; set; }
    public string StateJson { get; set; } = string.Empty;
}
