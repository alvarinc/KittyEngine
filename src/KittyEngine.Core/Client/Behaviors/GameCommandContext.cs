using KittyEngine.Core.Server;
using KittyEngine.Core.State;

namespace KittyEngine.Core.Client.Behaviors
{
    public class GameCommandContext
    {
        private NetworkAdapter _adapter;

        public ClientState State { get; set; }
        public bool StateUpdated { get; set; }

        public int PeerId => _adapter.PeerId ?? throw new InvalidOperationException("The client is not connected to a peer.");

        public GameCommandContext(NetworkAdapter adapter)
        {
            _adapter = adapter;
        }

        public void SendMessage(GameCommandInput input)
        {
            _adapter.SendMessage(input);
        }
    }
}
