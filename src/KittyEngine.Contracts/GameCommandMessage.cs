namespace KittyEngine.Contracts;

public sealed class GameCommandMessage
{
    public string Command { get; set; } = string.Empty;
    public Dictionary<string, string> Args { get; set; } = new();
    public long CommandSequence { get; set; }
    public long ClientTick { get; set; }
}
