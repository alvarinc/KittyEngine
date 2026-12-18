using KittyEngine.Application.Server;
using KittyEngine.Contracts;
using LiteNetLib;
using KittyEngine.Infrastructure.Services.Network;

namespace KittyEngine.Core.Server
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

        public IEnumerable<NetPeer> GetConnectedPeers()
        {
            var peers = new List<NetPeer>();
            _server.GetConnectedPeers(peers);
            return peers;
        }

        public void SendMessage(NetPeer peer, GameCommandInput cmd)
        {
            if (peer == null)
            {
                return;
            }

            var message = GameCommandMessageMapper.ToContract(cmd);
            message.CommandSequence = cmd.CommandSequence > 0
                ? cmd.CommandSequence
                : ++_nextCommandSequence;
            var data = _serializer.Serialize(message, "game-command");
            _largeMessageSender.SendLargeMessage(peer, data);
        }

        public void SendSnapshot(NetPeer peer, GameStateSnapshotMessage snapshot)
        {
            if (peer == null)
            {
                return;
            }

            var data = _serializer.Serialize(snapshot, "game-state-snapshot", snapshot.SnapshotSequence, snapshot.ServerTick);
            _largeMessageSender.SendLargeMessage(peer, data);
        }

        public void HandlePeersEvents()
        {
            _server.PollEvents();
        }
    }
}
