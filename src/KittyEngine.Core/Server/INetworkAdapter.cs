using KittyEngine.Application.Server;
using KittyEngine.Contracts;
using LiteNetLib;

namespace KittyEngine.Core.Server
{
    public interface INetworkAdapter
    {
        IEnumerable<NetPeer> GetConnectedPeers();
        void SendMessage(NetPeer peer, GameCommandInput cmd);
        void SendSnapshot(NetPeer peer, GameStateSnapshotMessage snapshot);
        void HandlePeersEvents();
    }
}
