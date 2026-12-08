namespace KittyEngine.Core.Server
{
    using KittyEngine.Contracts;
    using KittyEngine.Core.Physics;
    using KittyEngine.Core.Server.Behaviors;
    using KittyEngine.Core.Server.Model;
    using KittyEngine.Core.Services;
    using KittyEngine.Core.Services.Logging;
    using KittyEngine.Core.State;
    using LiteNetLib;
    using Microsoft.AspNetCore.JsonPatch;
    using Newtonsoft.Json;
    using Newtonsoft.Json.Serialization;
    using System;
    using System.Collections.Concurrent;
    using System.Collections.Generic;

    public interface IServerGameLogic
    {
        void Bind(NetworkAdapter networkAdapter);

        void OnClientConnected(NetPeer peer);

        void OnClientDisconnected(NetPeer peer);

        void OnMessageReceived(NetPeer peer, GameCommandInput input);

        void OnStartGame();

        void GameLoop(GameTime gameTime);

        void OnStopGame();
    }

    internal class ServerGameLogic : IServerGameLogic
    {
        private class GameCommandRequest
        {
            public GameCommandRequest(int peerId, GameCommandInput input)
            {
                PeerId = peerId;
                Input = input;
            }

            public GameCommandInput Input { get; set; }
            public int PeerId { get; set; }
        }

        private enum PeerSynchronizationMode
        {
            None,
            Patch,
            Full
        }

        private readonly ILogger _logger;
        private readonly IPhysicsEngine _physicsEngine;
        private readonly IServerBehaviorContainer _serverBehaviorContainer;
        private readonly ServerState _serverState;
        private readonly GameCommandValidator _commandValidator = new();
        private readonly Dictionary<int, long> _lastProcessedCommandSequenceByPeer = new();
        private long _nextSnapshotSequence;

        private NetworkAdapter _networkAdapter;
        private readonly ConcurrentQueue<GameCommandRequest> _gameCommandRequests = new();

        public ServerGameLogic(ILogger logger, IPhysicsEngine physicsEngine, IServerBehaviorContainer serverBehaviorContainer, ServerState serverState)
        {
            _logger = logger;
            _physicsEngine = physicsEngine;
            _serverBehaviorContainer = serverBehaviorContainer;
            _serverState = serverState;
        }

        public void Bind(NetworkAdapter networkAdapter)
        {
            if (_networkAdapter != null)
            {
                throw new InvalidOperationException("A network adapter is already connected.");
            }

            _networkAdapter = networkAdapter;
        }

        public void OnClientConnected(NetPeer peer)
        {
            EnsureIsConnected();

            // Register a new player for the client
            _serverState.ConnectedUsers.TryAdd(peer.Id, new Player(peer.Id));
            _logger.Log(LogLevel.Info, $"[Server] Player {peer.Id} : connected.");
        }

        public void OnClientDisconnected(NetPeer peer)
        {
            _commandValidator.ResetPeer(peer.Id);
            _lastProcessedCommandSequenceByPeer.Remove(peer.Id);
            _serverState.GameState.Players.Remove(peer.Id);
            _serverState.ConnectedUsers.Remove(peer.Id);
            _logger.Log(LogLevel.Info, $"[Server] Player {peer.Id} : disconnected.");
        }

        public void OnMessageReceived(NetPeer peer, GameCommandInput input)
        {
            EnsureIsConnected();

            if (input == null || string.IsNullOrWhiteSpace(input.Command))
            {
                _logger.Log(LogLevel.Warn, "[Server] Ignored an empty command.");
                return;
            }

            _gameCommandRequests.Enqueue(new GameCommandRequest(peer != null ? peer.Id : -1, input));
        }

        public void OnStartGame()
        {
            var behaviors = _serverBehaviorContainer.GetBehaviors();
            foreach (var behavior in behaviors)
            {
                behavior.OnStartGame();
            }
        }

        public void GameLoop(GameTime gameTime)
        {
            EnsureIsConnected();

            // Get clients inputs
            _networkAdapter.HandlePeersEvents();

            var synchronizer = new StateSynchronizer<GameState>(_serverState.GameState);

            // Update players
            var commandResultByPeers = ExecuteCommands(gameTime.Tick);

            // Update physics
            if (_physicsEngine.UpdatePhysics(_serverState.GameState, gameTime.DeltaTime.TotalMilliseconds))
            {
                StateUpdatedByServer(commandResultByPeers);
            }

            // Send updated state to clients
            SynchronizeClients(commandResultByPeers, synchronizer, gameTime.Tick);

        }

        public void OnStopGame()
        {
            var behaviors = _serverBehaviorContainer.GetBehaviors();
            foreach (var behavior in behaviors)
            {
                behavior.OnStopGame();
            }
        }

        private void EnsureIsConnected()
        {
            if (_networkAdapter == null)
            {
                _logger.Log(LogLevel.Error, $"No network adapter connected.");
                throw new InvalidOperationException("No network adapter connected.");
            }
        }

        private Dictionary<int, GameCommandResult> ExecuteCommands(long currentServerTick)
        {
            var peerCommandResults = new Dictionary<int, GameCommandResult>();

            while (_gameCommandRequests.TryDequeue(out var request))
            {
                if (!_commandValidator.TryValidate(request.PeerId, request.Input, currentServerTick, out var reason))
                {
                    _logger.Log(LogLevel.Warn, $"[Server] Rejected command from peer {request.PeerId}: {reason}");
                    continue;
                }

                var result = ExecuteCommand(request);
                if (request.PeerId >= 0 && request.Input.CommandSequence > 0)
                {
                    _lastProcessedCommandSequenceByPeer[request.PeerId] = request.Input.CommandSequence;
                }

                if (!peerCommandResults.TryGetValue(request.PeerId, out GameCommandResult currentResult))
                {
                    peerCommandResults[request.PeerId] = result;
                }
                else
                {
                    peerCommandResults[request.PeerId] = currentResult.Append(result);
                }
            }

            return peerCommandResults;
        }

        private GameCommandResult ExecuteCommand(GameCommandRequest request)
        {
            Player player = null;
            if (request.PeerId != -1)
            {
                if (!_serverState.ConnectedUsers.TryGetValue(request.PeerId, out player))
                {
                    _logger.Log(LogLevel.Info, $"[Server] Player {request.PeerId} : Received a message from an unknown player.");
                    return GameCommandResult.None;
                }

                if (request.Input.Command != GameCommandInput.Join && string.IsNullOrEmpty(player.Guid))
                {
                    _logger.Log(LogLevel.Info, $"[Server] Player {request.PeerId} joined no games.");
                    return GameCommandResult.None;
                }
            }

            var synchronizer = new StateSynchronizer<GameState>(_serverState.GameState);

            var behaviors = _serverBehaviorContainer.GetBehaviors();
            var result = new GameCommandResult();
            foreach (var behavior in behaviors)
            {
                var commandResult = behavior.OnCommandReceived(new GameCommandContext(_networkAdapter, _serverState.GameState, player), request.Input);
                result = result.Append(commandResult);
            }

            return result;
        }

        private void StateUpdatedByServer(Dictionary<int, GameCommandResult> peerCommandResults)
        {
            peerCommandResults[-1] = new GameCommandResult { StateUpdated = true };
        }

        private void ApplyServerResults(Dictionary<int, GameCommandResult> peerCommandResults)
        {
            // Add the server command results to all clients
            if (peerCommandResults.ContainsKey(-1))
            {
                foreach (var peerId in peerCommandResults.Keys)
                {
                    if (peerId == -1)
                    {
                        continue;
                    }

                    peerCommandResults[peerId] = peerCommandResults[peerId].Append(peerCommandResults[-1]);
                }
            }
        }

        private void SynchronizeClients(Dictionary<int, GameCommandResult> commandResultByPeers, StateSynchronizer<GameState> synchronizer, long serverTick)
        {
            if (!commandResultByPeers.Values.Any(x => x.StateUpdated))
            {
                return;
            }

            var patchState = synchronizer.GetJsonPatch();

            var fullStateSynchronizeCmd = new GameCommandInput("sync")
                .WithArgument("entity", "gamestate")
                .WithArgument("mode", "full")
                .WithArgument("value", synchronizer.GetJsonSerializedState());

            ApplyServerResults(commandResultByPeers);

            foreach (var connectedPeer in _networkAdapter.GetConnectedPeers())
            {
                var mode = PeerSynchronizationMode.Patch;

                if (commandResultByPeers.TryGetValue(connectedPeer.Id, out GameCommandResult commandResult))
                {
                    if (commandResult.PeerInitializated)
                    {
                        mode = PeerSynchronizationMode.Full;
                    }
                }

                var stateSynchronizeCmd = fullStateSynchronizeCmd;
                if (mode == PeerSynchronizationMode.Patch)
                {
                    var localLookDirectionPath = $"/Players/{connectedPeer.Id}/{nameof(PlayerState.LookDirection)}";
                    var patchOperations = patchState.Operations
                        .Where(p => !p.path.Equals(localLookDirectionPath, StringComparison.Ordinal)
                            && !p.path.StartsWith(localLookDirectionPath + "/", StringComparison.Ordinal))
                        .ToList();

                    var patchStateForPeer = new JsonPatchDocument(patchOperations, new DefaultContractResolver());

                    var patchCmd = new GameCommandInput("sync")
                        .WithArgument("entity", "gamestate")
                        .WithArgument("mode", "patch")
                        .WithArgument("ack", _lastProcessedCommandSequenceByPeer.GetValueOrDefault(connectedPeer.Id).ToString())
                        .WithArgument("value", JsonConvert.SerializeObject(patchStateForPeer));

                    stateSynchronizeCmd = patchCmd;
                }

                _logger.Log(LogLevel.Info, $"[Server] Player {connectedPeer.Id} : {mode} synchronize");
                
                if (mode == PeerSynchronizationMode.Full)
                {
                    var snapshot = new GameStateSnapshotMessage
                    {
                        SnapshotSequence = ++_nextSnapshotSequence,
                        ServerTick = serverTick,
                        LastProcessedCommandSequence = _lastProcessedCommandSequenceByPeer.GetValueOrDefault(connectedPeer.Id),
                        IsFull = true,
                        StateJson = synchronizer.GetJsonSerializedState()
                    };

                    _networkAdapter.SendSnapshot(connectedPeer, snapshot);
                }
                else
                {
                    _networkAdapter.SendMessage(connectedPeer, stateSynchronizeCmd);
                }

                if (!_serverState.GameState.Players.ContainsKey(connectedPeer.Id))
                {
                    _logger.Log(LogLevel.Info, $"[Server] Player {connectedPeer.Id} : Disconnect");
                    connectedPeer.Disconnect();
                    _serverState.ConnectedUsers.Remove(connectedPeer.Id);
                }
            }
        }
    }
}
