using KittyEngine.Application.Server;
using KittyEngine.Domain.State;

namespace KittyEngine.Core.Server.Behaviors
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
            var peer = _adapter.GetConnectedPeers().FirstOrDefault(x => x.Id == peerId);
            _adapter.SendMessage(peer, cmd);
        }
    }
}
