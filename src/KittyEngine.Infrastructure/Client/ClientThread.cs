namespace KittyEngine.Infrastructure.Client
{
    using KittyEngine.Application.Client;
    using KittyEngine.Application.Server;
    using KittyEngine.Contracts;
    using KittyEngine.Contracts.Client.Model;
    using KittyEngine.Contracts.Services.Logging;
    using KittyEngine.Infrastructure.Services.Network;
    using LiteNetLib;
    using Newtonsoft.Json;
    using System;

    public class ClientThread : IClientThread
    {
        private NetManager _client;
        private EventBasedNetListener _listener;
        private NetworkAdapter _networkAdapter;
        private LargeMessageReceiver _largeMessageReceiver;

        private ILogger _logger;
        private IClientGameLogic _gameLogic;
        private readonly IMessageSerializer _serializer;

        private PlayerInput _player;
        private bool _inGame = false;

        public ClientThread(ILogger logger, IClientGameLogic gameLogic)
        {
            _logger = logger;
            _gameLogic = gameLogic;
            _serializer = new JsonMessageSerializer();

            ConfigureClient();
        }

        public void Run(PlayerInput player, ServerInput server)
        {
            Run(player, server, CancellationToken.None);
        }

        public void Run(PlayerInput player, ServerInput server, CancellationToken token)
        {
            ArgumentNullException.ThrowIfNull(server);

            if (player == null)
            {
                return;
            }

            _player = player;
            token.ThrowIfCancellationRequested();

            _logger.Log(LogLevel.Info, "[Client] Connecting...");
            _client.Start();
            _client.Connect(server.Address, server.Port, "Client=KittyEngine.Core.Client");

            try
            {
                _logger.Log(LogLevel.Info, "[Client] Press keys to send to server. Press ESC to stop.");
                _inGame = true;
                using var loopCancellation = CancellationTokenSource.CreateLinkedTokenSource(token);
                var simulationTask = Task.Run(() => _gameLogic.RunSimulation(loopCancellation.Token));
                var networkTask = Task.Run(() => _gameLogic.NetworkLoop(loopCancellation.Token));
                Exception? loopFailure = null;
                var loopTasks = new[] { simulationTask, networkTask };

                while (_inGame && !token.IsCancellationRequested)
                {
                    var completedTaskIndex = Task.WaitAny(loopTasks, 10);
                    if (completedTaskIndex < 0)
                    {
                        continue;
                    }

                    var completedTask = loopTasks[completedTaskIndex];
                    if (completedTask.IsFaulted)
                    {
                        loopFailure = completedTask.Exception?.GetBaseException() ?? new InvalidOperationException("A client loop failed.");
                        _logger.Log(LogLevel.Error, $"[Client] Loop failure: {loopFailure.Message}");
                    }

                    _inGame = false;
                }

                loopCancellation.Cancel();
                try
                {
                    Task.WaitAll(loopTasks);
                }
                catch (AggregateException ex)
                {
                    foreach (var inner in ex.Flatten().InnerExceptions)
                    {
                        if (inner is OperationCanceledException)
                        {
                            continue;
                        }

                        loopFailure ??= inner;
                        _logger.Log(LogLevel.Error, $"[Client] Loop termination error: {inner.Message}");
                    }
                }

                if (loopFailure != null && !token.IsCancellationRequested)
                {
                    throw loopFailure;
                }
            }
            finally
            {
                _inGame = false;
                _client.Stop();
                _logger.Log(LogLevel.Info, "[Client] Stopped.");
            }
        }

        private void OnCompleteMessageReceived(NetPeer peer, string checksum, byte[] completeMessage)
        {
            try
            {
                var messageType = _serializer.GetMessageType(completeMessage);
                if (messageType == "game-command")
                {
                    var message = _serializer.Deserialize<GameCommandMessage>(completeMessage, "game-command");
                    _gameLogic.HandleServerMessage(GameCommandMessageMapper.ToDomain(message));
                }
                else if (messageType == "game-state-snapshot")
                {
                    var snapshot = _serializer.Deserialize<GameStateSnapshotMessage>(completeMessage, "game-state-snapshot");
                    _gameLogic.HandleServerSnapshot(snapshot);
                }
                else
                {
                    throw new JsonSerializationException($"Unsupported message type: {messageType}.");
                }
            }
            catch (Exception ex)
            {
                _logger.Log(LogLevel.Warn, $"[Client] Invalid network message: {ex.Message}");
            }
        }

        private void ConfigureClient()
        {
            _largeMessageReceiver = new LargeMessageReceiver();
            _largeMessageReceiver.OnCompleteMessageReceived += OnCompleteMessageReceived;

            _listener = new EventBasedNetListener();
            _client = new NetManager(_listener);
            _networkAdapter = new Client.NetworkAdapter(_client, _serializer);
            _gameLogic.Bind(_networkAdapter);

            _listener.PeerConnectedEvent += peer =>
            {
                _logger.Log(LogLevel.Info, $"Connected to server: {peer}");

                _logger.Log(LogLevel.Info, $"Join game as {_player.Name}");
                var cmd = new GameCommandInput("join")
                    .WithArgument("guid", _player.Guid)
                    .WithArgument("name", _player.Name);
                
                _networkAdapter.SendMessage(cmd);
            };

            _listener.NetworkReceiveEvent += (peer, reader, channel, deliveryMethod) =>
            {
                try
                {
                    _largeMessageReceiver.OnNetworkReceive(peer, reader, deliveryMethod);
                }
                catch (Exception ex)
                {
                    _logger.Log(LogLevel.Warn, $"[Client] Error processing data on channel {channel}: {ex.Message}");
                }
            };

            _listener.PeerDisconnectedEvent += (peer, disconnectInfo) =>
            {
                _logger.Log(LogLevel.Info, "[Client] Disconnected from server.");
                _inGame = false;
            };
        }
    }
}
