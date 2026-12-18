using KittyEngine.Application.Client;
using KittyEngine.Application.Server;
using KittyEngine.Domain.State;

namespace KittyEngine.Application.Client.Behaviors
{
    public class GameCommandContext : IClientCommandContext
    {
        private INetworkAdapter _adapter;

        public KittyEngine.Application.State.ClientState State { get; }
        public GameState AuthoritativeGameState { get; set; }
        public bool StateUpdated { get; set; }

        public int PeerId => _adapter.PeerId ?? throw new InvalidOperationException("The client is not connected to a peer.");

        public GameCommandContext(
            INetworkAdapter adapter,
            KittyEngine.Application.State.ClientState state,
            GameState authoritativeGameState)
        {
            _adapter = adapter;
            State = state;
            AuthoritativeGameState = authoritativeGameState;
        }

        public void SendMessage(GameCommandInput input)
        {
            _adapter.SendMessage(input);
        }
    }
}
