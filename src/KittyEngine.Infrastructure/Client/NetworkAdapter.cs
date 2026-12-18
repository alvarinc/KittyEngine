using LiteNetLib;
using KittyEngine.Application.Server;
using KittyEngine.Infrastructure.Services.Network;
using KittyEngine.Application.Client;

namespace KittyEngine.Infrastructure.Client
{
    public class NetworkAdapter : Application.Client.INetworkAdapter
    {
        private NetManager _client;
        private LargeMessageSender _largeMessageSender;
        private readonly IMessageSerializer _serializer;
        private long _nextCommandSequence;

        public int? PeerId => _client.FirstPeer?.Id;

        public NetworkAdapter(NetManager client, IMessageSerializer? serializer = null)
        {
            _client = client;
            _largeMessageSender = new LargeMessageSender();
            _serializer = serializer ?? new JsonMessageSerializer();
        }

        public void HandleServerEvents()
        {
            _client.PollEvents();
        }

        public void SendMessage(GameCommandInput input)
        {
            if (input != null && _client != null && _client.FirstPeer != null && _client.FirstPeer.ConnectionState == ConnectionState.Connected)
            {
                if (input.CommandSequence <= 0)
                {
                    input.CommandSequence = ++_nextCommandSequence;
                }

                var message = GameCommandMessageMapper.ToContract(input);
                var data = _serializer.Serialize(message, "game-command");
                _largeMessageSender.SendLargeMessage(_client.FirstPeer, data);
            }
        }
    }
}
