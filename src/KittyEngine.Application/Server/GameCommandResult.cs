namespace KittyEngine.Application.Server;

public struct GameCommandResult
{
    private static readonly GameCommandResult _noneResult = new();
    public static GameCommandResult None => _noneResult;

    public bool StateUpdated { get; set; }
    public bool PeerInitializated { get; set; }

    public GameCommandResult Append(GameCommandResult newResult)
    {
        return new GameCommandResult
        {
            StateUpdated = StateUpdated || newResult.StateUpdated,
            PeerInitializated = PeerInitializated || newResult.PeerInitializated
        };
    }
}
