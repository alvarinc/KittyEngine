using KittyEngine.Application.Server;
using KittyEngine.Contracts;

namespace KittyEngine.Core.Server
{
    public interface INetworkAdapter
    {
        IEnumerable<ConnectedClient> GetConnectedPeers();
        void SendMessage(ConnectedClient client, GameCommandInput cmd);
        void SendSnapshot(ConnectedClient client, GameStateSnapshotMessage snapshot);
        void HandlePeersEvents();

        void Disconnect(ConnectedClient client);
    }
}
