using KittyEngine.Application.Services.Logging;
using KittyEngine.Infrastructure.Services.Logging;
using LiteNetLib;
using System.Net;
using System.Net.Sockets;

namespace KittyEngine.Infrastructure.Services.Network
{
    public interface IGameNetworkManager
    {
        void Start(int port);
        void Connect(string address, int port);
        void PollEvents();
        void Stop();
        void SendLargeMessage(NetPeer peer, byte[] data);
    }

    public class GameNetworkManager : INetEventListener, IGameNetworkManager
    {
        private readonly NetManager _netManager;
        private readonly LargeMessageSender _sender;
        private readonly LargeMessageReceiver _receiver;
        private readonly ILogger _logger;

        public GameNetworkManager(ILogger? logger = null)
        {
            _logger = logger ?? new NullLogger();
            _sender = new LargeMessageSender();
            _receiver = new LargeMessageReceiver();
            _receiver.OnCompleteMessageReceived += OnCompleteMessageReceived;
            _netManager = new NetManager(this);
        }

        public void Start(int port)
        {
            if (!_netManager.Start(port))
            {
                _logger.Log(LogLevel.Error, "Failed to start NetManager.");
                return;
            }

            _logger.Log(LogLevel.Info, $"Network manager started on port {port}.");
        }

        public void Connect(string address, int port)
        {
            var peer = _netManager.Connect(address, port, "SomeConnectionKey");
            if (peer != null)
            {
                _logger.Log(LogLevel.Info, $"Connecting to {address}:{port}.");
            }
            else
            {
                _logger.Log(LogLevel.Warn, $"Failed to connect to {address}:{port}.");
            }
        }

        public void PollEvents() => _netManager.PollEvents();

        public void Stop()
        {
            _netManager.Stop();
            _logger.Log(LogLevel.Info, "Network manager stopped.");
        }

        public void SendLargeMessage(NetPeer peer, byte[] data) => _sender.SendLargeMessage(peer, data);

        private void OnCompleteMessageReceived(NetPeer peer, string checksum, byte[] completeMessage)
        {
            _logger.Log(LogLevel.Debug, $"Received complete message from peer {peer.Id} ({completeMessage.Length} bytes).");
        }

        public void OnPeerConnected(NetPeer peer) =>
            _logger.Log(LogLevel.Info, $"Peer connected: {peer.Id}.");

        public void OnPeerDisconnected(NetPeer peer, DisconnectInfo disconnectInfo) =>
            _logger.Log(LogLevel.Info, $"Peer disconnected: {peer.Id}, reason: {disconnectInfo.Reason}.");

        public void OnConnectionRequest(ConnectionRequest request)
        {
            if (request.Data.GetString() == "SomeConnectionKey")
            {
                request.Accept();
                _logger.Log(LogLevel.Info, $"Accepted connection request from {request.RemoteEndPoint}.");
            }
            else
            {
                request.Reject();
                _logger.Log(LogLevel.Warn, $"Rejected connection request from {request.RemoteEndPoint}.");
            }
        }

        public void OnNetworkReceive(NetPeer peer, NetPacketReader reader, DeliveryMethod deliveryMethod)
        {
            try
            {
                _receiver.OnNetworkReceive(peer, reader, deliveryMethod);
            }
            catch (Exception ex)
            {
                _logger.Log(LogLevel.Warn, $"Error processing received data from peer {peer.Id}: {ex.Message}");
            }
        }

        public void OnNetworkReceive(NetPeer peer, NetPacketReader reader, byte channelNumber, DeliveryMethod deliveryMethod)
        {
            try
            {
                _receiver.OnNetworkReceive(peer, reader, deliveryMethod);
            }
            catch (Exception ex)
            {
                _logger.Log(LogLevel.Warn, $"Error processing channel {channelNumber} from peer {peer.Id}: {ex.Message}");
            }
        }

        public void OnNetworkReceiveUnconnected(IPEndPoint remoteEndPoint, NetPacketReader reader, UnconnectedMessageType messageType) =>
            _logger.Log(LogLevel.Debug, $"Received unconnected message from {remoteEndPoint}, type: {messageType}.");

        public void OnNetworkError(IPEndPoint endPoint, SocketError socketError) =>
            _logger.Log(LogLevel.Error, $"Network error at {endPoint}: {socketError}.");

        public void OnNetworkLatencyUpdate(NetPeer peer, int latency) =>
            _logger.Log(LogLevel.Debug, $"Peer {peer.Id} latency: {latency} ms.");
    }
}