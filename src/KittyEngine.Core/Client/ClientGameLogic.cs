namespace KittyEngine.Core.Client
{
    using KittyEngine.Contracts;
    using KittyEngine.Core.Client.Behaviors;
    using KittyEngine.Core.Client.Input;
    using KittyEngine.Core.Client.Outputs;
    using KittyEngine.Core.Graphics;
    using KittyEngine.Core.Physics.Collisions.BVH;
    using KittyEngine.Core.Server;
    using KittyEngine.Core.Server.Model;
    using KittyEngine.Core.Services.Logging;
    using KittyEngine.Core.State;
    using Newtonsoft.Json;
    using System.Diagnostics;

    public interface IClientGameLogic
    {
        void Bind(NetworkAdapter networkAdapter);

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

        private NetworkAdapter _networkAdapter;

        private ILogger _logger;
        private IRenderer _renderer;
        private IInputHandler _inputHandler;
        private IClientBehaviorContainer _behaviorContainer;
        private IGameHost _gameHost;
        private ClientState _clientState;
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

        public ClientGameLogic(ILogger logger, IRenderer renderer, IInputHandler inputHandler, ClientState clientState, IClientBehaviorContainer behaviorContainer, IGameHost gameHost, IMapCollisionBuilder mapCollisionBuilder, IRenderSnapshotChannel renderSnapshotChannel, IClientPerformanceMetrics performanceMetrics)
        {
            _logger = logger;
            _renderer = renderer;
            _inputHandler = inputHandler;
            _behaviorContainer = behaviorContainer;
            _clientState = clientState;
            _gameHost = gameHost;
            _mapCollisionBuilder = mapCollisionBuilder;
            _renderSnapshotChannel = renderSnapshotChannel;
            _performanceMetrics = performanceMetrics;
            _gameHost.SetRenderCallback(RenderOutput);
        }

        public void Bind(NetworkAdapter networkAdapter)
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
                var context = new GameCommandContext(_networkAdapter) { State = _clientState };
                behavior.OnCommandReceived(context, input);

                if (context.StateUpdated)
                {
                    _gameStateUpdated |= context.StateUpdated;
                }
            }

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

            if (snapshot.SnapshotSequence <= _clientState.LastSnapshotSequence || snapshot.ServerTick < _clientState.LastServerTick)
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

                _clientState.AuthoritativeGameState = gameState;
                _clientState.LastSnapshotSequence = snapshot.SnapshotSequence;
                _clientState.LastServerTick = snapshot.ServerTick;
                ReconcilePredictedState(snapshot.LastProcessedCommandSequence);
            }
            catch (JsonException exception)
            {
                _logger.Log(LogLevel.Warn, $"[Client] Invalid snapshot: {exception.Message}");
            }

        }

        private void ReplayPendingCommands()
        {
            if (_clientState.ConnectedUser == null)
            {
                return;
            }

            foreach (var command in _predictionHistory.PendingCommands)
            {
                _behaviorContainer.ApplyPrediction(_clientState.GameState, _clientState.ConnectedUser.Guid, command);
            }

            _gameStateUpdated = true;
        }

        private void ReconcilePredictedState(long lastProcessedCommandSequence, bool preserveLocalLookDirection = false)
        {
            _predictionHistory.Acknowledge(lastProcessedCommandSequence);

            try
            {
                var localPlayerId = _clientState.ConnectedUser?.Guid;
                var previousLookDirection = default(KittyEngine.Game.Math.GameVector3);
                var hasPreviousLookDirection = false;

                if (preserveLocalLookDirection && !string.IsNullOrWhiteSpace(localPlayerId))
                {
                    var previousPlayer = _clientState.GameState?.GetPlayer(localPlayerId);
                    if (previousPlayer != null)
                    {
                        previousLookDirection = previousPlayer.LookDirection;
                        hasPreviousLookDirection = true;
                    }
                }

                var authoritativeStateJson = JsonConvert.SerializeObject(_clientState.AuthoritativeGameState);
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

                _clientState.GameState = predictedState;
                _mapCollisionBuilder.TryBuild(_clientState.GameState);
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
            if (_clientState.ConnectedUser == null)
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

            _behaviorContainer.ApplyPrediction(_clientState.GameState, _clientState.ConnectedUser.Guid, input);
            _gameStateUpdated = true;
        }

        public void SimulationLoop()
        {
            var startTimestamp = Stopwatch.GetTimestamp();
            _clientSimulationTick++;

            EnsureIsConnected();

            var inputs = HandleInputEvents();

            foreach (var input in inputs)
            {
                if (input.ClientTick <= 0)
                {
                    input.ClientTick = _clientSimulationTick;
                }

                _networkAdapter.SendMessage(input);
                if (input.CommandSequence > 0)
                {
                    _predictionHistory.Add(input);
                    ApplyImmediatePredictionIfSupported(input);
                }
            }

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
            if (_clientState.ConnectedUser == null)
            {
                return new List<GameCommandInput>();
            }

            var playerId = _clientState.ConnectedUser.Guid;
            
            var playerStateBeforeEvents = JsonConvert.SerializeObject(_clientState.GameState.GetPlayer(playerId));
            var inputs = _inputHandler.HandleEvents(_clientState.GameState, playerId);
            var playerStateAfterEvents = JsonConvert.SerializeObject(_clientState.GameState.GetPlayer(playerId));

            // If the player's state has changed as a result of input handling,
            // we need to re-render the frame to reflect those changes.
            // Other changes to the game state will be handled when server messages are processed.
            _gameStateUpdated |= playerStateBeforeEvents != playerStateAfterEvents;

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
            if (_clientState.ConnectedUser != null)
            {
                _renderSnapshotChannel.Publish(
                    RenderSnapshot.FromGameState(_clientState.GameState, _clientState.ConnectedUser.Guid));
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

            var localPlayer = _clientState.ConnectedUser == null
                ? null
                : _clientState.GameState.GetPlayer(_clientState.ConnectedUser.Guid);

            var localPlayerState = localPlayer == null
                ? "local=none"
                : $"localY={localPlayer.Position.Y:0.00};vy={localPlayer.VerticalVelocity:0.00};grounded={localPlayer.IsGrounded}";

            _logger.Log(
                LogLevel.Info,
                $"[ClientDiag] tick={_clientSimulationTick};mode={_clientState.Mode};queue={_networkEvents.Count};stateUpdated={_gameStateUpdated};syncRx={Volatile.Read(ref _receivedSyncCommands)};syncReconcile={Volatile.Read(ref _reconciledSyncCommands)};snapPub={Volatile.Read(ref _publishedSnapshots)};frames={Volatile.Read(ref _renderedFrames)};{localPlayerState}");
        }

        private void EnsureIsConnected()
        {
            if (_networkAdapter == null)
            {
                throw new InvalidOperationException("No network adapter connected.");
            }

            if (_clientState.Mode == ClientMode.Terminated)
            {
                _networkAdapter.SendMessage(new GameCommandInput("exit"));
            }
        }
    }
}
