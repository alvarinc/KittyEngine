namespace KittyEngine.Core.Client
{
    using KittyEngine.Application.Server;
    using KittyEngine.Application.Client;
    using KittyEngine.Contracts;
    using KittyEngine.Core.Client.Behaviors;
    using KittyEngine.Application.Client.Input;
    using KittyEngine.Contracts.Client.Outputs;
    using KittyEngine.Application.Graphics;
    using KittyEngine.Application.Physics.Collisions.BVH;
    using KittyEngine.Domain.State;
    using KittyEngine.Domain.Graphics;
    using KittyEngine.Contracts.Services.Logging;
    using Newtonsoft.Json;
    using System.Diagnostics;

    public interface IClientGameLogic
    {
        void Bind(INetworkAdapter networkAdapter);

        void HandleServerMessage(GameCommandInput input);

        void HandleServerSnapshot(GameStateSnapshotMessage snapshot);

        void SimulationLoop();

        void RunSimulation(CancellationToken cancellationToken);

        void NetworkLoop(CancellationToken cancellationToken);
    }

    internal class ClientGameLogic : IClientGameLogic
    {
        private static double _millisecondsPerUpdate = 5;
        private const int MaxNetworkEventsPerTick = 2;

        private bool _gameStateUpdated = false;

        private INetworkAdapter _networkAdapter;

        private ILogger _logger;
        private IRenderer _renderer;
        private IInputHandler _inputHandler;
        private IClientBehaviorContainer _behaviorContainer;
        private IGameHost _gameHost;
        private readonly KittyEngine.Application.State.ClientState _applicationClientState;
        private GameState _authoritativeGameState;
        private readonly ClientPredictionHistory _predictionHistory = new();
        private readonly IMapCollisionBuilder _mapCollisionBuilder;
        private readonly IRenderSnapshotChannel _renderSnapshotChannel;
        private readonly IClientPerformanceMetrics _performanceMetrics;
        private readonly ClientNetworkEventQueue _networkEvents = new();
        private long _clientSimulationTick;
        private const long ClientDiagnosticsTickInterval = 120;
        private long _nextClientDiagnosticsTick = ClientDiagnosticsTickInterval;
        private long _receivedSyncCommands;
        private long _reconciledSyncCommands;
        private long _publishedSnapshots;
        private long _renderedFrames;

        public ClientGameLogic(
            ILogger logger,
            IRenderer renderer,
            IInputHandler inputHandler,
            KittyEngine.Application.State.ClientState applicationClientState,
            IClientBehaviorContainer behaviorContainer,
            IGameHost gameHost,
            IMapCollisionBuilder mapCollisionBuilder,
            IRenderSnapshotChannel renderSnapshotChannel,
            IClientPerformanceMetrics performanceMetrics)
        {
            _logger = logger;
            _renderer = renderer;
            _inputHandler = inputHandler;
            _behaviorContainer = behaviorContainer;
            _applicationClientState = applicationClientState;
            _authoritativeGameState = applicationClientState.AuthoritativeGameState;
            _gameHost = gameHost;
            _mapCollisionBuilder = mapCollisionBuilder;
            _renderSnapshotChannel = renderSnapshotChannel;
            _performanceMetrics = performanceMetrics;
            _gameHost.SetRenderCallback(RenderOutput);
        }

        private void SyncBridgeToApplicationState()
        {
            _applicationClientState.AuthoritativeGameState = _authoritativeGameState;
        }

        private void SyncApplicationControlState()
        {
            // Mode is application-owned during bridge phase.
        }

        public void Bind(INetworkAdapter networkAdapter)
        {
            if (_networkAdapter != null)
            {
                throw new InvalidOperationException("A network adapter is already connected.");
            }

            _networkAdapter = networkAdapter;
        }

        public void HandleServerMessage(GameCommandInput input)
        {
            ArgumentNullException.ThrowIfNull(input);

            if (input.Command == GameCommandInput.Synchronize)
            {
                Interlocked.Increment(ref _receivedSyncCommands);
            }

            _networkEvents.EnqueueCommand(input);
        }

        private void HandleServerMessageCore(GameCommandInput input)
        {
            EnsureIsConnected();

            var behaviors = _behaviorContainer.GetBehaviors();

            foreach (var behavior in behaviors)
            {
                var context = new GameCommandContext(_networkAdapter, _applicationClientState, _authoritativeGameState);
                behavior.OnCommandReceived(context, input);
                _authoritativeGameState = context.AuthoritativeGameState;

                if (context.StateUpdated)
                {
                    _gameStateUpdated |= context.StateUpdated;
                }
            }

            SyncBridgeToApplicationState();

            if (input.Command == GameCommandInput.Synchronize && _gameStateUpdated)
            {
                var sequence = 0L;
                var preserveLocalLookDirection = false;
                if (input.TryGetArgument("ack", out var acknowledgedSequence))
                {
                    long.TryParse(acknowledgedSequence, out sequence);
                }

                if (input.TryGetArgument("mode", out var mode))
                {
                    preserveLocalLookDirection = string.Equals(mode, "patch", StringComparison.OrdinalIgnoreCase);
                }

                Interlocked.Increment(ref _reconciledSyncCommands);
                ReconcilePredictedState(sequence, preserveLocalLookDirection);
                return;
            }

            PublishRenderSnapshot();
        }

        public void HandleServerSnapshot(GameStateSnapshotMessage snapshot)
        {
            ArgumentNullException.ThrowIfNull(snapshot);
            _networkEvents.EnqueueSnapshot(snapshot);
        }

        private void HandleServerSnapshotCore(GameStateSnapshotMessage snapshot)
        {
            EnsureIsConnected();

            if (snapshot == null || snapshot.SnapshotVersion != GameStateSnapshotMessage.CurrentSnapshotVersion)
            {
                _logger.Log(LogLevel.Warn, "[Client] Ignored snapshot with an unsupported version.");
                return;
            }

            if (snapshot.SnapshotSequence <= _applicationClientState.LastSnapshotSequence || snapshot.ServerTick < _applicationClientState.LastServerTick)
            {
                _logger.Log(LogLevel.Debug, $"[Client] Ignored stale snapshot {snapshot.SnapshotSequence} at tick {snapshot.ServerTick}.");
                return;
            }

            try
            {
                var gameState = JsonConvert.DeserializeObject<GameState>(snapshot.StateJson);
                if (gameState == null)
                {
                    _logger.Log(LogLevel.Warn, "[Client] Ignored empty snapshot state.");
                    return;
                }

                _authoritativeGameState = gameState;
                _applicationClientState.LastSnapshotSequence = snapshot.SnapshotSequence;
                _applicationClientState.LastServerTick = snapshot.ServerTick;
                ReconcilePredictedState(snapshot.LastProcessedCommandSequence);
                SyncBridgeToApplicationState();
            }
            catch (JsonException exception)
            {
                _logger.Log(LogLevel.Warn, $"[Client] Invalid snapshot: {exception.Message}");
            }

        }

        private void ReplayPendingCommands()
        {
            if (_applicationClientState.ConnectedUser == null)
            {
                return;
            }

            var predictedGameState = _applicationClientState.GameState;

            foreach (var command in _predictionHistory.PendingCommands)
            {
                _behaviorContainer.ApplyPrediction(predictedGameState, _applicationClientState.ConnectedUser.Guid, command);
            }

            _applicationClientState.GameState = predictedGameState;

            _gameStateUpdated = true;
        }

        private void ReconcilePredictedState(long lastProcessedCommandSequence, bool preserveLocalLookDirection = false)
        {
            _predictionHistory.Acknowledge(lastProcessedCommandSequence);

            try
            {
                var localPlayerId = _applicationClientState.ConnectedUser?.Guid;
                var previousLookDirection = default(KittyEngine.Domain.Math.GameVector3);
                var hasPreviousLookDirection = false;

                if (preserveLocalLookDirection && !string.IsNullOrWhiteSpace(localPlayerId))
                {
                    var previousPlayer = _applicationClientState.GameState?.GetPlayer(localPlayerId);
                    if (previousPlayer != null)
                    {
                        previousLookDirection = previousPlayer.LookDirection;
                        hasPreviousLookDirection = true;
                    }
                }

                var authoritativeStateJson = JsonConvert.SerializeObject(_authoritativeGameState);
                var predictedState = JsonConvert.DeserializeObject<GameState>(authoritativeStateJson);
                if (predictedState == null)
                {
                    _logger.Log(LogLevel.Warn, "[Client] Failed to clone authoritative state for reconciliation.");
                    return;
                }

                if (hasPreviousLookDirection)
                {
                    var predictedPlayer = predictedState.GetPlayer(localPlayerId!);
                    if (predictedPlayer != null)
                    {
                        predictedPlayer.LookDirection = previousLookDirection;
                    }
                }

                _applicationClientState.GameState = predictedState;
                _mapCollisionBuilder.TryBuild(predictedState);
                ReplayPendingCommands();
                PublishRenderSnapshot();
            }
            catch (JsonException exception)
            {
                _logger.Log(LogLevel.Warn, $"[Client] Reconciliation failed: {exception.Message}");
            }
        }

        private void ApplyImmediatePredictionIfSupported(GameCommandInput input)
        {
            if (_applicationClientState.ConnectedUser == null)
            {
                return;
            }

            if (input.Command != GameCommandInput.Jump &&
                input.Command != GameCommandInput.Move &&
                input.Command != GameCommandInput.Move3D &&
                input.Command != GameCommandInput.Rotate3D)
            {
                return;
            }

            _behaviorContainer.ApplyPrediction(_applicationClientState.GameState, _applicationClientState.ConnectedUser.Guid, input);
            _gameStateUpdated = true;
            SyncBridgeToApplicationState();
        }

        public void SimulationLoop()
        {
            var startTimestamp = Stopwatch.GetTimestamp();
            _clientSimulationTick++;

            SyncApplicationControlState();

            EnsureIsConnected();

            var inputs = HandleInputEvents();

            foreach (var input in inputs)
            {
                if (input.ClientTick <= 0)
                {
                    input.ClientTick = _clientSimulationTick;
                }

                var maxAcceptedClientTick = _applicationClientState.LastServerTick + 60;
                if (input.ClientTick > maxAcceptedClientTick)
                {
                    input.ClientTick = maxAcceptedClientTick;
                }

                _networkAdapter.SendMessage(input);
                if (input.CommandSequence > 0)
                {
                    _predictionHistory.Add(input);
                    ApplyImmediatePredictionIfSupported(input);
                }
            }

            SyncBridgeToApplicationState();

            if (_gameStateUpdated)
            {
                PublishRenderSnapshot();
            }

            DrainNetworkEvents(MaxNetworkEventsPerTick);
            LogClientDiagnostics();

            _performanceMetrics.RecordSimulationTick(Stopwatch.GetTimestamp() - startTimestamp);
            WaitForNextFrame(startTimestamp);
        }

        private void DrainNetworkEvents(int maxEvents)
        {
            var startTimestamp = Stopwatch.GetTimestamp();
            var processedEvents = 0;
            _networkEvents.Drain(maxEvents, networkEvent =>
            {
                processedEvents++;
                switch (networkEvent.Type)
                {
                    case ClientNetworkEventType.Command:
                        HandleServerMessageCore(networkEvent.Command!);
                        break;
                    case ClientNetworkEventType.Snapshot:
                        HandleServerSnapshotCore(networkEvent.Snapshot!);
                        break;
                }
            });
            _performanceMetrics.RecordNetworkProcessing(
                processedEvents,
                Stopwatch.GetTimestamp() - startTimestamp,
                _networkEvents.Count,
                _networkEvents.ConsumeCoalescedSnapshots());
        }

        public void NetworkLoop(CancellationToken cancellationToken)
        {
            while (!cancellationToken.IsCancellationRequested)
            {
                _networkAdapter.HandleServerEvents();
                if (cancellationToken.WaitHandle.WaitOne(1))
                {
                    break;
                }
            }
        }

        public void RunSimulation(CancellationToken cancellationToken)
        {
            while (!cancellationToken.IsCancellationRequested)
            {
                SimulationLoop();
            }
        }

        private void WaitForNextFrame(long startTimestamp)
        {
            var elapsedMilliseconds = (Stopwatch.GetTimestamp() - startTimestamp) * 1000d / Stopwatch.Frequency;
            if (elapsedMilliseconds < _millisecondsPerUpdate)
            {
                System.Threading.Thread.Sleep((int)(_millisecondsPerUpdate - elapsedMilliseconds));
            }
            else
            {
                _logger.Log(LogLevel.Warn, $"Client update took too long: {elapsedMilliseconds:0.##}ms");
            }
        }

        private List<GameCommandInput> HandleInputEvents()
        {
            if (_applicationClientState.ConnectedUser == null)
            {
                return new List<GameCommandInput>();
            }

            var playerId = _applicationClientState.ConnectedUser.Guid;
            
            var playerStateBeforeEvents = JsonConvert.SerializeObject(_applicationClientState.GameState.GetPlayer(playerId));
            var inputs = _inputHandler.HandleEvents(_applicationClientState.GameState, playerId);
            var playerStateAfterEvents = JsonConvert.SerializeObject(_applicationClientState.GameState.GetPlayer(playerId));

            // If the player's state has changed as a result of input handling,
            // we need to re-render the frame to reflect those changes.
            // Other changes to the game state will be handled when server messages are processed.
            _gameStateUpdated |= playerStateBeforeEvents != playerStateAfterEvents;

            SyncBridgeToApplicationState();

            return inputs;
        }

        private void RenderOutput()
        {
            _gameHost.Synchronize();

            if (_renderSnapshotChannel.TryGetLatest(out var snapshot))
            {
                _renderer.RenderFrame(snapshot);
                Interlocked.Increment(ref _renderedFrames);
                _gameStateUpdated = false;
            }
        }

        private void PublishRenderSnapshot()
        {
            if (_applicationClientState.ConnectedUser != null)
            {
                _renderSnapshotChannel.Publish(
                    RenderSnapshot.FromGameState(_applicationClientState.GameState, _applicationClientState.ConnectedUser.Guid));
                Interlocked.Increment(ref _publishedSnapshots);
            }
        }

        private void LogClientDiagnostics()
        {
            if (_clientSimulationTick < _nextClientDiagnosticsTick)
            {
                return;
            }

            _nextClientDiagnosticsTick = _clientSimulationTick + ClientDiagnosticsTickInterval;

            var localPlayer = _applicationClientState.ConnectedUser == null
                ? null
                : _applicationClientState.GameState.GetPlayer(_applicationClientState.ConnectedUser.Guid);

            var localPlayerState = localPlayer == null
                ? "local=none"
                : $"localY={localPlayer.Position.Y:0.00};vy={localPlayer.VerticalVelocity:0.00};grounded={localPlayer.IsGrounded}";

            _logger.Log(
                LogLevel.Info,
                $"[ClientDiag] tick={_clientSimulationTick};mode={_applicationClientState.Mode};queue={_networkEvents.Count};stateUpdated={_gameStateUpdated};syncRx={Volatile.Read(ref _receivedSyncCommands)};syncReconcile={Volatile.Read(ref _reconciledSyncCommands)};snapPub={Volatile.Read(ref _publishedSnapshots)};frames={Volatile.Read(ref _renderedFrames)};{localPlayerState}");
        }

        private void EnsureIsConnected()
        {
            if (_networkAdapter == null)
            {
                throw new InvalidOperationException("No network adapter connected.");
            }

            if (_applicationClientState.Mode == ClientMode.Terminated)
            {
                _networkAdapter.SendMessage(new GameCommandInput("exit"));
            }
        }
    }
}
