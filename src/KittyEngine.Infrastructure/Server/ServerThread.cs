namespace KittyEngine.Infrastructure.Server
{
    using KittyEngine.Application.Server;

    using KittyEngine.Contracts;
    using KittyEngine.Contracts.Services.Configuration;
    using KittyEngine.Contracts.Services.Logging;
    using KittyEngine.Infrastructure.Services.Network;
    using LiteNetLib;
    using System;

    public class ServerThread : IServerThread
    {
        private NetManager _server;
        private EventBasedNetListener _listener;
        private LargeMessageReceiver _largeMessageReceiver;

        private ILogger _logger;
        private IConfigurationService _configuration;
        private IServerGameLogic _gameLogic;
        private readonly IMessageSerializer _serializer;

        public ServerThread(ILogger logger, IConfigurationService configuration, IServerGameLogic gameLogic)
        {
            _logger = logger;
            _configuration = configuration;
            _gameLogic = gameLogic;
            _serializer = new JsonMessageSerializer();

            ConfigureServer();
        }

        public void Run(int port = 0)
        {
            Run(port, CancellationToken.None);
        }

        public void Run(int port, CancellationToken token)
        {
            if (port == 0)
            {
                port = _configuration.GetDefaultServer().Port;
            }

            token.ThrowIfCancellationRequested();
            var started = _server.Start(port);
            if (!started)
            {
                _logger.Log(LogLevel.Error, $"[Server] Failed to bind on port {port}. The address is likely already in use.");
                return;
            }

            var gameTime = new Infrastructure.Services.GameTime
            {
                FixedDeltaTime = TimeSpan.FromSeconds(1.0 / 60.0)
            };
            gameTime.Start();
            var tickStopwatch = System.Diagnostics.Stopwatch.StartNew();
            var nextTickMilliseconds = tickStopwatch.Elapsed.TotalMilliseconds;
            var gameStarted = false;

            try
            {
                _gameLogic.OnStartGame();
                gameStarted = true;

                while (!token.IsCancellationRequested)
                {
                    var sleepMilliseconds = nextTickMilliseconds - tickStopwatch.Elapsed.TotalMilliseconds;
                    if (sleepMilliseconds > 0)
                    {
                        token.WaitHandle.WaitOne(TimeSpan.FromMilliseconds(Math.Min(sleepMilliseconds, 5)));
                        continue;
                    }

                    gameTime.AdvanceTick();
                    _gameLogic.GameLoop(gameTime);
                    nextTickMilliseconds += gameTime.FixedDeltaTime.Value.TotalMilliseconds;

                    if (tickStopwatch.Elapsed.TotalMilliseconds - nextTickMilliseconds > gameTime.FixedDeltaTime.Value.TotalMilliseconds * 4)
                    {
                        nextTickMilliseconds = tickStopwatch.Elapsed.TotalMilliseconds;
                    }
                }
            }
            finally
            {
                if (gameStarted)
                {
                    _gameLogic.OnStopGame();
                }

                _server.Stop();
                _logger.Log(LogLevel.Info, "[Server] Stopped.");
            }
        }

        public void SendMessage(GameCommandInput input)
        {
            _gameLogic.OnMessageReceived(new ConnectedClient(-1), input);
        }

        private void OnCompleteMessageReceived(NetPeer peer, string checksum, byte[] completeMessage)
        {
            GameCommandInput input = null;

            try
            {
                var message = _serializer.Deserialize<GameCommandMessage>(completeMessage, "game-command");
                input = GameCommandMessageMapper.ToDomain(message);
            }
            catch (Exception ex)
            {
                _logger.Log(LogLevel.Warn, $"[Server] Invalid message from {peer.Id}: {ex.Message}");
            }

            if (input != null)
            {
                _gameLogic.OnMessageReceived(new ConnectedClient(peer.Id), input);
            }
        }

        private void ConfigureServer()
        {
            _largeMessageReceiver = new LargeMessageReceiver();
            _largeMessageReceiver.OnCompleteMessageReceived += OnCompleteMessageReceived;

            _listener = new EventBasedNetListener();
            _server = new NetManager(_listener);
            _gameLogic.Bind(new NetworkAdapter(_server, _serializer));

            _listener.ConnectionRequestEvent += request =>
            {
                if (_server.ConnectedPeersCount < 10 && request.Data.GetString() == "Client=KittyEngine.Core.Client")
                    request.Accept();
                else
                    request.Reject();
            };

            _listener.PeerConnectedEvent += peer =>
            {
                _gameLogic.OnClientConnected(new ConnectedClient(peer.Id));
            };

            _listener.PeerDisconnectedEvent += (peer, disconnectInfo) =>
            {
                _gameLogic.OnClientDisconnected(new ConnectedClient(peer.Id));
            };

            _listener.NetworkReceiveEvent += (peer, reader, channel, deliveryMethod) =>
            {
                try
                {
                    _largeMessageReceiver.OnNetworkReceive(peer, reader, deliveryMethod);
                }
                catch (Exception ex)
                {
                    _logger.Log(LogLevel.Warn, $"[Server] Error processing data on channel {channel}: {ex.Message}");
                }
            };
        }
    }
}
