namespace KittyEngine.Application.Server
{
    using KittyEngine.Application.Server.Behaviors;
    using KittyEngine.Contracts;
    using KittyEngine.Contracts.Services;
    using KittyEngine.Contracts.Services.Logging;
    using KittyEngine.Contracts.Synchronization;
    using KittyEngine.Domain.Physics;
    using KittyEngine.Domain.State;
        
    using Microsoft.AspNetCore.JsonPatch;
    using Newtonsoft.Json;
    using Newtonsoft.Json.Serialization;
    using System;
    using System.Collections.Concurrent;
    using System.Collections.Generic;

    public interface IServerGameLogic
    {
        void Bind(INetworkAdapter networkAdapter);

        void OnClientConnected(ConnectedClient connectedClient);

        void OnClientDisconnected(ConnectedClient connectedClient);

        void OnMessageReceived(ConnectedClient connectedClient, GameCommandInput input);

        void OnStartGame();

        void GameLoop(IGameTime gameTime);

        void OnStopGame();
    }

    public class ServerGameLogic : IServerGameLogic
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
        private readonly KittyEngine.Application.State.ServerState _applicationServerState;
        private readonly IStateSynchronizerFactory _synchronizerFactory;
        private readonly GameState _serverGameState;
        private readonly IGameCommandValidator _commandValidator;
        private readonly Dictionary<int, long> _lastProcessedCommandSequenceByPeer = new();
        private long _nextSnapshotSequence;
        private const long ServerDiagnosticsTickInterval = 60;
        private long _nextServerDiagnosticsTick = ServerDiagnosticsTickInterval;
        private long _lastServerTick;
        private bool _lastPhysicsUpdated;
        private int _lastCommandCount;
        private int _lastPatchedPeerCount;
        private int _lastFullPeerCount;

        private INetworkAdapter _networkAdapter;
        private readonly ConcurrentQueue<GameCommandRequest> _gameCommandRequests = new();

        public ServerGameLogic(
            ILogger logger,
            IPhysicsEngine physicsEngine,
            IServerBehaviorContainer serverBehaviorContainer,
            KittyEngine.Application.State.ServerState applicationServerState,
            IStateSynchronizerFactory synchronizerFactory,
            IGameCommandValidator commandValidator)
        {
            _logger = logger;
            _physicsEngine = physicsEngine;
            _serverBehaviorContainer = serverBehaviorContainer;
            _applicationServerState = applicationServerState;
            _serverGameState = applicationServerState.GameState;
            _synchronizerFactory = synchronizerFactory;
            _commandValidator = commandValidator;
        }

        private void SyncServerGameStateToApplicationState()
        {
            _applicationServerState.GameState = _serverGameState;
        }

        public void Bind(INetworkAdapter networkAdapter)
        {
            if (_networkAdapter != null)
            {
                throw new InvalidOperationException("A network adapter is already connected.");
            }

            _networkAdapter = networkAdapter;
        }

        public void OnClientConnected(ConnectedClient connectedClient)
        {
            EnsureIsConnected();

            // Register a new player for the client
            _applicationServerState.ConnectedUsers.TryAdd(connectedClient.PeerId, new Player(connectedClient.PeerId));
            SyncServerGameStateToApplicationState();
            _logger.Log(LogLevel.Info, $"[Server] Player {connectedClient.PeerId} : connected.");
        }

        public void OnClientDisconnected(ConnectedClient connectedClient)
        {
            _commandValidator.ResetPeer(connectedClient.PeerId);
            _lastProcessedCommandSequenceByPeer.Remove(connectedClient.PeerId);
            _serverGameState.Players.Remove(connectedClient.PeerId);
            _applicationServerState.ConnectedUsers.Remove(connectedClient.PeerId);
            SyncServerGameStateToApplicationState();
            _logger.Log(LogLevel.Info, $"[Server] Player {connectedClient.PeerId} : disconnected.");
        }

        public void OnMessageReceived(ConnectedClient connectedClient, GameCommandInput input)
        {
            EnsureIsConnected();

            if (connectedClient == null)
            {
                _logger.Log(LogLevel.Warn, "[Server] Ignored a message. Reason : null connectedClient.");
                return;
            }

            if (input == null || string.IsNullOrWhiteSpace(input.Command))
            {
                _logger.Log(LogLevel.Warn, "[Server] Ignored a message. Reason : null or empty command.");
                return;
            }

            _gameCommandRequests.Enqueue(new GameCommandRequest(connectedClient.PeerId, input));
        }

        public void OnStartGame()
        {
            var behaviors = _serverBehaviorContainer.GetBehaviors();
            foreach (var behavior in behaviors)
            {
                behavior.OnStartGame();
            }
        }

        public void GameLoop(IGameTime gameTime)
        {
            EnsureIsConnected();
            _lastServerTick = gameTime.Tick;

            // Get clients inputs
            _networkAdapter.HandlePeersEvents();

            var synchronizer = _synchronizerFactory.Create(_serverGameState);

            // Update players
            var commandResultByPeers = ExecuteCommands(gameTime.Tick);

            // Update physics
            _lastPhysicsUpdated = _physicsEngine.UpdatePhysics(
                _serverGameState.Players.Values,
                new KittyEngine.Application.Physics.Collisions.BVH.MapCollisionIndexAdapter(_serverGameState.MapBvhTree),
                gameTime.DeltaTime.TotalMilliseconds);
            if (_lastPhysicsUpdated)
            {
                StateUpdatedByServer(commandResultByPeers);
            }

            _lastCommandCount = commandResultByPeers.Count;

            // Send updated state to clients
            SynchronizeClients(commandResultByPeers, synchronizer, gameTime.Tick);
            SyncServerGameStateToApplicationState();
            LogServerDiagnostics(commandResultByPeers);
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
                if (!_applicationServerState.ConnectedUsers.TryGetValue(request.PeerId, out player))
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

            var synchronizer = _synchronizerFactory.Create(_serverGameState);

            var behaviors = _serverBehaviorContainer.GetBehaviors();
            var result = new GameCommandResult();
            foreach (var behavior in behaviors)
            {
                var commandResult = behavior.OnCommandReceived(new GameCommandContext(_networkAdapter, _serverGameState, player), request.Input);
                result = result.Append(commandResult);
            }

            SyncServerGameStateToApplicationState();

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

        private void SynchronizeClients(Dictionary<int, GameCommandResult> commandResultByPeers, IStateSynchronizer<GameState> synchronizer, long serverTick)
        {
            _lastPatchedPeerCount = 0;
            _lastFullPeerCount = 0;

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

                if (commandResultByPeers.TryGetValue(connectedPeer.PeerId, out GameCommandResult commandResult))
                {
                    if (commandResult.PeerInitializated)
                    {
                        mode = PeerSynchronizationMode.Full;
                    }
                }

                var stateSynchronizeCmd = fullStateSynchronizeCmd;
                if (mode == PeerSynchronizationMode.Patch)
                {
                    var localLookDirectionPath = $"/Players/{connectedPeer.PeerId}/{nameof(KittyEngine.Domain.State.PlayerState.LookDirection)}";
                    var patchOperations = patchState.Operations
                        .Where(p => !p.path.Equals(localLookDirectionPath, StringComparison.Ordinal)
                            && !p.path.StartsWith(localLookDirectionPath + "/", StringComparison.Ordinal)
                            && !ContainsReadOnlyComputedSegment(p.path))
                        .ToList();

                    var patchStateForPeer = new JsonPatchDocument(patchOperations, new DefaultContractResolver());

                    var patchCmd = new GameCommandInput("sync")
                        .WithArgument("entity", "gamestate")
                        .WithArgument("mode", "patch")
                        .WithArgument("ack", _lastProcessedCommandSequenceByPeer.GetValueOrDefault(connectedPeer.PeerId).ToString())
                        .WithArgument("value", JsonConvert.SerializeObject(patchStateForPeer));

                    stateSynchronizeCmd = patchCmd;
                }

                _logger.Log(LogLevel.Info, $"[Server] Player {connectedPeer.PeerId} : {mode} synchronize");
                
                if (mode == PeerSynchronizationMode.Full)
                {
                    _lastFullPeerCount++;
                    var snapshot = new GameStateSnapshotMessage
                    {
                        SnapshotSequence = ++_nextSnapshotSequence,
                        ServerTick = serverTick,
                        LastProcessedCommandSequence = _lastProcessedCommandSequenceByPeer.GetValueOrDefault(connectedPeer.PeerId),
                        IsFull = true,
                        StateJson = synchronizer.GetJsonSerializedState()
                    };

                    _networkAdapter.SendSnapshot(connectedPeer, snapshot);
                }
                else
                {
                    _lastPatchedPeerCount++;
                    _networkAdapter.SendMessage(connectedPeer, stateSynchronizeCmd);
                }

                if (!_serverGameState.Players.ContainsKey(connectedPeer.PeerId))
                {
                    _logger.Log(LogLevel.Info, $"[Server] Player {connectedPeer.PeerId} : Disconnect");
                    _networkAdapter.Disconnect(connectedPeer);
                    _applicationServerState.ConnectedUsers.Remove(connectedPeer.PeerId);
                }
            }
        }

        private static bool ContainsReadOnlyComputedSegment(string? path)
        {
            if (string.IsNullOrWhiteSpace(path))
            {
                return false;
            }

            var segments = path.Split('/', StringSplitOptions.RemoveEmptyEntries);
            return segments.Any(segment =>
                segment.Equals(nameof(KittyEngine.Domain.Math.GameVector3.Length), StringComparison.Ordinal)
                || segment.Equals(nameof(KittyEngine.Domain.Math.GameVector3.LengthSquared), StringComparison.Ordinal));
        }

        private void LogServerDiagnostics(Dictionary<int, GameCommandResult> commandResultByPeers)
        {
            if (_lastServerTick < _nextServerDiagnosticsTick)
            {
                return;
            }

            _nextServerDiagnosticsTick = _lastServerTick + ServerDiagnosticsTickInterval;

            var stateUpdated = commandResultByPeers.Values.Any(x => x.StateUpdated);
            var playerSample = _serverGameState.Players.Values
                .OrderBy(x => x.PeerId)
                .Select(x => $"p{x.PeerId}:y={x.Position.Y:0.00},vy={x.VerticalVelocity:0.00},g={x.IsGrounded}")
                .Take(3)
                .ToArray();
            var players = playerSample.Length == 0 ? "players=none" : string.Join("|", playerSample);

            _logger.Log(
                LogLevel.Info,
                $"[ServerDiag] tick={_lastServerTick};cmdResults={_lastCommandCount};physicsUpdated={_lastPhysicsUpdated};stateUpdated={stateUpdated};patchSent={_lastPatchedPeerCount};fullSent={_lastFullPeerCount};connected={_applicationServerState.ConnectedUsers.Count};gamePlayers={_serverGameState.Players.Count};{players}");
        }
    }
}
