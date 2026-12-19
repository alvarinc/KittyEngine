using KittyEngine.Application.Server;
using KittyEngine.Contracts;
using LiteNetLib;
using KittyEngine.Infrastructure.Services.Network;

namespace KittyEngine.Infrastructure.Server
{
    public class NetworkAdapter : INetworkAdapter
    {
        private NetManager _server;
        private LargeMessageSender _largeMessageSender;
        private readonly IMessageSerializer _serializer;
        private long _nextCommandSequence;

        public NetworkAdapter(NetManager server, IMessageSerializer? serializer = null)
        {
            _server = server;
            _largeMessageSender = new LargeMessageSender();
            _serializer = serializer ?? new JsonMessageSerializer();
        }

        public IEnumerable<ConnectedClient> GetConnectedPeers()
        {
            var peers = new List<NetPeer>();
            _server.GetConnectedPeers(peers);
            return peers.Select(p => new ConnectedClient(p.Id));
        }

        public void SendMessage(ConnectedClient client, GameCommandInput cmd)
        {
            if (client == null)
            {
                return;
            }

            var peer = GetPeerById(client.PeerId);

            var message = GameCommandMessageMapper.ToContract(cmd);
            message.CommandSequence = cmd.CommandSequence > 0
                ? cmd.CommandSequence
                : ++_nextCommandSequence;
            var data = _serializer.Serialize(message, "game-command");
            _largeMessageSender.SendLargeMessage(peer, data);
        }

        public void SendSnapshot(ConnectedClient client, GameStateSnapshotMessage snapshot)
        {
            if (client == null)
            {
                return;
            }
            var peer = GetPeerById(client.PeerId);

            var data = _serializer.Serialize(snapshot, "game-state-snapshot", snapshot.SnapshotSequence, snapshot.ServerTick);
            _largeMessageSender.SendLargeMessage(peer, data);
        }

        public void HandlePeersEvents()
        {
            _server.PollEvents();
        }

        public void Disconnect(ConnectedClient client)
        {
            if (client == null)
            {
                return;
            }
            var peer = GetPeerById(client.PeerId);
            peer?.Disconnect();
        }

        private NetPeer GetPeerById(int peerId)
        {
            var peers = new List<NetPeer>();
            _server.GetConnectedPeers(peers);
            return peers.FirstOrDefault(p => p.Id == peerId);
        }
    }
}
