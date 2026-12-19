using KittyEngine.Application.Server;
using KittyEngine.Domain.State;

namespace KittyEngine.Application.Server.Behaviors
{
    public class GameCommandContext : IServerCommandContext
    {
        private readonly INetworkAdapter _adapter;
        public GameState GameState { get; }
        public Player Player { get; }

        public GameCommandContext(INetworkAdapter adapter, GameState gameState, Player player)
        {
            _adapter = adapter;
            GameState = gameState;
            Player = player;
        }

        public void SendMessage(int peerId, GameCommandInput cmd)
        {
            _adapter.SendMessage(new ConnectedClient(peerId), cmd);
        }
    }
}
