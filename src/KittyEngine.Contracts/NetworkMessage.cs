namespace KittyEngine.Contracts;

public sealed record NetworkMessage
{
    public const int CurrentProtocolVersion = 1;

    public int ProtocolVersion { get; init; } = CurrentProtocolVersion;
    public string MessageType { get; init; } = string.Empty;
    public long Sequence { get; init; }
    public long ServerTick { get; init; }
    public string Payload { get; init; } = string.Empty;
}
