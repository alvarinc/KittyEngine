using KittyEngine.Domain.State;
namespace KittyEngine.Application.State;

public class ServerState
{
    public ServerState()
    {
        ConnectedUsers = new Dictionary<int, Player>();
        GameState = new GameState();
    }

    public Dictionary<int, Player> ConnectedUsers { get; set; }
    public GameState GameState { get; set; }
}
