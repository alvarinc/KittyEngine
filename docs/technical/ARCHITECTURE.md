# KittyEngine — Architecture and Roadmap

## Objective

Evolve the WPF FPS proof of concept into a robust, professional architecture while maintaining incremental progress compatible with .NET 8.

## Initial State Observed

- `KittyEngine.Core` groups the domain, simulation, networking, WPF rendering, input, configuration, and infrastructure.
- `KittyEngine.Server` references `KittyEngine.SampleConsoleClient`, creating an inverted dependency.
- JSON serialization is performed directly in several adapters and network entry points.
- The client and server loops use threads and blocking delays; `CancellationToken` is already accepted by `Client.Run` and `Server.Run`, but graceful shutdown is still incomplete.
- Logging mixes the `ILogger` abstraction with direct calls to `Console.WriteLine`.
- WPF rendering and input are directly accessible from the engine core.
- Tests primarily cover mathematics, physics, and a few behaviors, but provide limited coverage of the protocol and client/server interactions.

## Progressive Target Architecture

```text
KittyEngine.Domain
        ↑
KittyEngine.Application ← KittyEngine.Contracts
        ↑                         ↑
KittyEngine.Server          KittyEngine.SampleConsoleClient
        ↑                         ↑
KittyEngine.Infrastructure  KittyEngine.Rendering.Wpf
```

The server must be independent of WPF and the client. The domain and simulation must be testable without networking or a user interface. WPF and LiteNetLib adapters must remain at the application boundaries.

## Improvement Analysis

### Foundations

- Gradually separate the domain and simulation from WPF dependencies.
- Remove any `Server -> Client` dependency.
- Formalize network messages through versioned contracts.
- Centralize message serialization and validation.
- Propagate `CancellationToken` and ensure graceful shutdown.
- Use a single, structured logging abstraction.
- Add contract, serialization, and network integration tests.

### Simulation and Multiplayer

- Authoritative server for movement, shooting, damage, and game rules.
- Fixed-timestep server loop, independent of rendering.
- Snapshots with tick, sequence, and protocol version.
- Client-side interpolation, prediction, and reconciliation.
- Strict command validation and network abuse mitigation.

### Rendering and UI

- Isolate the WPF renderer behind abstractions.
- Avoid direct access to mutable state from the UI thread.
- Publish consistent rendering snapshots.
- Consider a dedicated graphics renderer later if the limitations of `Viewport3D` are reached.

### Industrialization

- Environment-based configuration.
- CI/CD, static analysis, and dependency scanning.
- Unit, integration, and end-to-end tests.
- Metrics: tick rate, frame time, ping, packet loss, snapshots, and prediction corrections.
- Documentation for the protocol and architectural decisions.

## Phase 1 — Foundations

| Item | Status | Comment |
|---|---|---|
| Architecture documentation | ✅ Completed | This file serves as the reference tracking document. |
| Integration-point mapping | ✅ Completed | Projects, networking, loops, and logging identified. |
| Dedicated network contracts | ✅ Completed | `KittyEngine.Contracts` contains the envelope and `GameCommandMessage`. |
| Centralized serialization | ✅ Completed | `IMessageSerializer` and `JsonMessageSerializer` validate messages. |
| Removal of `Server -> Client` | ✅ Completed | The direct reference was removed from the server project. |
| Shutdown with `CancellationToken` | ✅ Completed | Interruptible server wait and cleanup guaranteed by `finally`. |
| Standardized logging | ✅ Completed | Core/network components use `ILogger`; terminal output remains in their adapters. |
| Phase 1 tests | ✅ Completed | Codec, DTO mapping, and network validations covered. |
| Build/test validation | ✅ Completed | Build successful; 25 tests passed, 0 failures. |
| Full domain migration out of Core | ⏭️ Deferred | `KittyEngine.Game` and `KittyEngine.Contracts` are already separated; full extraction of WPF and application types is deferred to a dedicated phase. |
| Global package updates | ⏭️ Deferred | NuGet audit completed: no vulnerabilities detected; available updates may include major versions and will be handled separately. |

## Progress Log

### Phase 1 Kickoff

- Initial analysis documented.
- `KittyEngine.Server -> KittyEngine.SampleConsoleClient` dependency confirmed.
- Duplicated JSON serialization in adapters and entry points confirmed.
- `CancellationToken` already present in the `Client.Run` and `Server.Run` methods.

### Foundation Completion

- Added the independent `KittyEngine.Contracts` project targeting .NET 8.
- Added a versioned network envelope with type, sequence, and server tick.
- Centralized network message serialization and validation.
- Migrated client/server adapters and entry points.
- Removed the server's direct reference to the client.
- Propagated `CancellationToken` from `Engine`.
- Guaranteed client/server shutdown using `finally` and cancellable server waiting.
- Added `NullLogger` and migrated `GameNetworkManager` to `ILogger`.
- Added `GameCommandMessage` and its mapper to isolate the network payload from the core model.
- Added mapping and contract-validation tests.
- NuGet verification succeeded; package updates were deferred to avoid expanding the scope.
- Final validation: build successful, 25 out of 25 tests passed.

## Phase 1 Result

### Final Status

✅ **Phase 1 closed** — the networking foundations, contracts, serialization, lifecycle management, logging, and test coverage are in place. Deferred items are documented and do not block progress toward the simulation and rendering phases.

The actionable items in Phase 1 are complete. Network boundaries, message contracts, lifecycle management, and logging are now better isolated. Full domain separation, advanced multiplayer simulation, the WPF renderer, and global dependency migration remain as the next architectural steps.

The final dependency audit confirmed that no known NuGet vulnerabilities were found in the configured sources. Newer available versions, including several major-version changes, are being held for a dedicated migration in order to preserve the stability of the validated codebase.

## Phase 2 — Multiplayer Simulation and Authoritative Server

### Objective

Make the server simulation the single source of authority for game rules, movement, collisions, shooting, damage, and game states.

### Implementation Work Packages

1. **Formalize the server tick**
   - Define a fixed tick rate, for example 60 Hz.
   - Add a monotonically increasing tick number.
   - Bound `deltaTime`.
   - Separate command processing, physics simulation, and replication.
   - Limit the number of commands processed per peer per tick.

2. **Define client commands**
   - Distinguish user input, network commands, and server events.
   - Add `ClientTick`, `CommandSequence`, and `ServerTickAcknowledged`.
   - Validate numeric values, unknown commands, and stale commands.
   - Reject impossible or unauthorized actions on the server.

3. **Separate simulation state**
   - Create mutable state accessible only to the simulation thread.
   - Create immutable snapshots for networking and rendering.
   - Avoid concurrent direct reads of `GameState`.
   - Introduce explicit entity and session identifiers.

4. **Implement replication**
   - Gradually replace full synchronization with versioned snapshots.
   - Include `ServerTick`, `SnapshotSequence`, and `ProtocolVersion`.
   - Handle out-of-order and stale messages.
   - Provide for full snapshots, delta snapshots, and resynchronization.
   - Limit replication to entities visible or relevant to the player.

5. **Add prediction and reconciliation**
   - Predict only the local player.
   - Keep a history of sent commands.
   - Apply server corrections at the acknowledged tick.
   - Replay unacknowledged commands.
   - Measure corrections and divergences.

6. **Secure server rules**
   - Never accept position, damage, or shooting results supplied by the client.
   - Add rate limiting and maximum command sizes.
   - Handle timeouts, reconnections, and invalid sessions.
   - Log rejected commands and abnormal behavior.

### Acceptance Criteria

- Two clients can connect and receive a consistent simulation.
- The server remains correct when a client sends invalid or out-of-sequence commands.
- The local client remains responsive under simulated latency and receives deterministic corrections.
- A full resynchronization restores a desynchronized client.
- Simulation tests can run without WPF or LiteNetLib.

### Out of Scope

- Selection of the final graphics renderer.
- Matchmaking, account persistence, and cloud services.
- Advanced GPU optimization.

## Phase 3 — Snapshots and WPF Rendering Decoupling

### Objective

Allow the simulation and client to publish a consistent rendering state without exposing mutable game state or imposing WPF on the engine core.

### Implementation Work Packages

1. **Create rendering abstractions**
   - Define `IRenderer`, `RenderSnapshot`, and the required primitives.
   - Remove WPF parameters and types from core interfaces.
   - Keep WPF in a dedicated presentation adapter.

2. **Build rendering snapshots**
   - Copy only the data required for display.
   - Make snapshots immutable.
   - Include camera, visible players, map, animations, and effects.
   - Atomically publish the latest available snapshot.

3. **Separate threads**
   - Run simulation and networking outside the UI thread.
   - Make the renderer consume snapshots.
   - Replace synchronous `Dispatcher.Invoke` calls with a queue or asynchronous publication.
   - Gracefully shut down WPF subscriptions and resources.

4. **Decouple input**
   - Define an input abstraction independent of WPF.
   - Convert WPF keyboard/mouse input into game commands.
   - Handle focus, focus loss, mouse capture, and event cleanup.

5. **Prepare multiple backends**
   - Keep a test terminal renderer.
   - Allow a WPF renderer without modifying the simulation.
   - Document the current limitations of `Viewport3D`.
   - Defer the choice of a DirectX/OpenGL backend to a separate decision.

6. **Test rendering consistency**
   - Test incomplete snapshots, missing players, and map changes.
   - Test concurrent publication.
   - Verify that simulation tests do not require any WPF types.
   - Add an integration test for the WPF adapter.

### Acceptance Criteria

- The simulation core builds and can be tested without a WPF dependency.
- The renderer no longer reads a shared mutable `GameState` directly.
- The UI thread does not block network or physics simulation.
- The terminal renderer and WPF renderer consume the same snapshot abstraction.
- Changing the rendering backend does not require changes to the simulation.

### Out of Scope

- Immediate replacement of WPF with a third-party graphics engine.
- Shaders, post-processing, occlusion culling, and GPU optimization.
- A complete asset and level-streaming system.

## Phase 4 — Industrialization, CI/CD, and Observability

### Objective

Make the project reproducible, controllable, and operational through automated validation and useful metrics for diagnosing a multiplayer FPS.

### Implementation Work Packages

1. **Code quality**
   - Add `.editorconfig` and analysis rules.
   - Gradually enable warnings as errors.
   - Centralize MSBuild properties.
   - Lock package versions.
   - Document architectural decisions.

2. **CI pipeline**
   - Deterministic restore.
   - Build the entire solution.
   - Run unit and integration tests.
   - Perform static analysis and coverage checks.
   - Publish logs and reports on failure.
   - Validate assets and the protocol.

3. **Packaging**
   - Publish the client, server, and sample separately.
   - Document required runtimes.
   - Version network contracts.
   - Verify embedded assets.
   - Prepare a reproducible server image or package.

4. **Observability**
   - Tick-rate, simulation-time, and rendering-time metrics.
   - Ping, jitter, packet loss, and snapshot size.
   - Rejected commands, reconnections, and prediction corrections.
   - Structured logs containing session, peer, player, and tick information.
   - Correlation of client/server events.

5. **Load and resilience testing**
   - Multiple simulated clients.
   - Injected latency, packet loss, and packet reordering.
   - Reconnection and abrupt shutdown.
   - Command saturation and invalid packets.
   - Documented performance thresholds.

6. **Security and dependencies**
   - Scan for NuGet vulnerabilities.
   - Define a package update policy.
   - Keep secrets out of the repository.
   - Validate connections and network limits.
   - Review transitive dependencies.

### Acceptance Criteria

- A pull request automatically builds and runs all tests.
- A server artifact can be produced without Visual Studio.
- Essential multiplayer-session metrics are accessible.
- A performance or protocol regression explicitly fails the pipeline.
- Incompatible client/server versions are detected during the handshake.

### Out of Scope

- Final cloud deployment.
- Production matchmaking or orchestration service.
- Commercial telemetry system or user-data collection.

## Dependencies and Delivery Order

```text
Phase 1 — Foundations
        ↓
Phase 2 — Authoritative Simulation and Multiplayer Protocol
        ↓
Phase 3 — Snapshots and Decoupled Rendering
        ↓
Phase 4 — CI/CD, Load Testing, and Observability
```

### Main Dependencies

- Phase 2 depends on the contracts and lifecycle established in Phase 1.
- Phase 3 depends on the snapshots and simulation/network separation defined in Phase 2.
- Phase 4 can begin with a minimal CI setup as early as Phase 2, but load testing and final metrics depend on stabilized protocols.
- Full domain migration must precede any definitive extraction into `Domain` and `Application` projects.

### Recommended Delivery Breakdown

1. **Phase 2.1 — Tick and Commands**
   - Explicit server tick.
   - Sequenced commands.
   - Server-side validation.
   - Simulation tests without networking.

2. **Phase 2.2 — Network Snapshots**
   - Full/delta snapshots.
   - Version, tick, and sequence.
   - Resynchronization.
   - Latency and packet-reordering tests.

3. **Phase 2.3 — Prediction**
   - Input history.
   - Local-player prediction.
   - Reconciliation.
   - Correction metrics.

4. **Phase 3.1 — RenderSnapshot**
   - Immutable model.
   - WPF adapter.
   - Reference terminal renderer.

5. **Phase 3.2 — Threads and Input**
   - Asynchronous publication.
   - Removal of direct access to shared state.
   - Abstract input and focus management.

6. **Phase 4.1 — Minimal CI**
   - Build, tests, and static analysis on every change.

7. **Phase 4.2 — Packaging and Metrics**
   - Client/server artifacts.
   - Simulation and network metrics.
   - Correlated logs.

8. **Phase 4.3 — Resilience**
   - Load tests.
   - Latency/packet-loss injection.
   - Performance thresholds and security scans.

### Criteria for Moving Between Phases

A phase may move to the next stage only when its acceptance criteria are met, the solution builds, automated tests pass, and known limitations are recorded in this document.

## Phase 2.1 — Server Tick and Validated Commands

### Status

✅ **Completed** — explicit server tick, command sequences, and basic per-peer validation.

### Completed Work

- Added `CommandSequence` and `ClientTick` to the contracts and command models.
- Added the monotonic `GameTime.Tick` counter.
- Incremented the tick before each server simulation iteration.
- Automatically assigned a sequence to outgoing client/server commands.
- Added `GameCommandValidator`.
- Rejected empty commands, commands without a sequence, duplicates, out-of-order commands, and commands with an invalid tick.
- Reset the sequence when a peer disconnects.
- Logged rejected commands without interrupting the server loop.
- Added validation and tick tests.

### Validation

- Full build succeeded.
- 32 tests passed, 0 failures.
- A DLL lock encountered during the first build was caused by a server process that was still running and was resolved before final validation.

### Known Limitations

- `ClientTick` is not yet populated by a local client simulation.
- Commands do not yet contain a snapshot or server acknowledgment.
- Replication still uses the existing JSON Patch synchronization mechanism.
- Prediction and reconciliation are deferred to a later increment.

## Phase 2.2 — Network Snapshots and Resynchronization

### Status

✅ **Completed for full snapshots** — versioned contract, sequence, server tick, and rejection of stale snapshots are implemented.

### Completed Work

- Added `GameStateSnapshotMessage` to `KittyEngine.Contracts`.
- Added the `game-state-snapshot` network envelope type.
- Added validated reading of the envelope type to `IMessageSerializer`.
- The server sends full snapshots when a peer is initialized.
- Associated snapshots with a `SnapshotSequence` and server tick.
- Separated client routing for commands and snapshots.
- Added client-side snapshot-version validation.
- Rejected older snapshots based on sequence or server tick.
- Added tests for contracts, metadata, and message types.

### Validation

- Full build succeeded.
- 34 tests passed, 0 failures.

### Known Limitations

- Incremental updates still use the `sync` mechanism with JSON Patch.
- Snapshot compression and size optimization have not yet been implemented.
- Client-requested resynchronization still needs to be added.
- Prediction and reconciliation are deferred to Phase 2.3.

## Phase 2.3 — Local Prediction and Reconciliation

### Status

✅ **Completed** — deterministic reconciliation model based on confirmed authoritative state, with acknowledgment, replay, and publication of the corrected predicted state.

### Completed Work

- Added `LastProcessedCommandSequence` to snapshots.
- Added `ClientPredictionHistory` with configurable maximum capacity.
- Recorded local commands after assigning their network sequence.
- Acknowledged and removed commands confirmed by the server.
- Server-side tracking of the last command processed for each peer.
- Reset this acknowledgment when a peer disconnects.
- Included command acknowledgments in incremental `sync` updates through the `ack` argument.
- Added a shared local prediction path for client behaviors, without network re-transmission.
- Replayed pending `move3d`, `rotate3d`, and `jump` commands after applying an authoritative state.
- Extracted movement simulation into `MovementSimulationService`, shared by the server and client prediction.
- Reused collision, stair-stepping, and wall-sliding rules during replay.
- Automatically rebuilt the client BVH from the volumes in `GameState.Map` after a snapshot or synchronization.
- Added a dedicated authoritative client state (`AuthoritativeGameState`) to prevent patches from being applied to an already predicted state.
- Centralized client-side reconciliation after server confirmation (`snapshot` or `sync`):
  1. Apply the confirmed authoritative state.
  2. Remove acknowledged commands.
  3. Replay pending commands.
  4. Publish the corrected rendering snapshot.
- Added tests for history ordering, capacity, and acknowledgment.
- Added authoritative synchronization tests (full/patch) to guarantee isolation between authoritative and predicted state.

### Validation

- Full build succeeded.
- 62 tests passed, 0 failures.

### Known Limitations

- Client simulation depends on volume definitions being present in the authoritative state in order to rebuild the BVH.
- Future gameplay commands must explicitly implement their own local prediction.
- Strict cross-platform determinism and complete isolation from rendering remain later architectural steps (Phase 3+).

### Next Step

Move on to Phase 3.1 (`RenderSnapshot`) and then 3.2 (asynchronous publication) to finalize simulation/rendering decoupling and multi-threading robustness.

## Phase 3.1 — RenderSnapshot

### Status

✅ **Completed** — the renderer consumes an immutable rendering snapshot with an explicit map identity to drive world reloading.

### Completed Work

- Added `RenderSnapshot` and `RenderPlayerSnapshot`.
- Copied the player data required for rendering before publication.
- Adapted the WPF and terminal renderers to the new contract.
- Kept WPF resources and the graphics cache in the renderer layer.
- Decoupled the WPF model cache from `ClientState`.
- Synchronized and removed player models based on each `RenderSnapshot`.
- Reloaded the graphics world when the map changes.
- Added a test verifying snapshot isolation after the source state is mutated.
- Deep-copied the map and its nested definitions before publishing the snapshot.
- Added a test verifying isolation of volumes and texture metadata.
- Added a map fingerprint (`MapFingerprint`) derived from the snapshot content.
- Made WPF world reloading depend on the map fingerprint rather than only the map name.
- Added tests for fingerprint stability and changes based on map content.

### Validation

- Full build succeeded.
- 64 tests passed, 0 failures.

### Known Limitations

- Complete thread separation and asynchronous publication remain to be addressed in Phase 3.2.

## Phase 3.2 — Asynchronous Snapshot Publication

### Status

✅ **Completed** — asynchronous publication, loop separation, and network coalescing are validated, with rendering driven by the UI host.

### Completed Work

- Added `IRenderSnapshotChannel` and `LatestRenderSnapshotChannel`.
- Published snapshots after processing server messages.
- The rendering loop consumes the latest available snapshot.
- Used an atomic exchange to prevent inconsistent concurrent access.
- Added tests for publication, replacement, and rejection of null values.
- Strengthened `Client.Run` orchestration: detects network/simulation loop completion or faults, coordinates cancellation, and ensures graceful shutdown.
- Strengthened concurrent latest-wins tests to verify that the most recently published snapshot is retained.

### Validation

- Full build succeeded.
- 64 tests passed, 0 failures.

### Known Limitations

- The rendering loop is still driven by `Client.Run` rather than a dedicated UI dispatcher.
- `ClientState` remains mutable for simulation and network behaviors.
- The latest-wins strategy may skip intermediate snapshots; this is intentional for rendering.

### Additional Progress

- Added a WPF rendering loop based on `DispatcherTimer`.
- Removed the direct dispatcher and renderer call from the simulation loop.
- Stopped the timer when the WPF host is unloaded.
- Added a concurrent snapshot-channel publication test.
- Added a dedicated client network queue preserving FIFO ordering for commands while coalescing snapshots with a latest-wins policy.
- Added snapshot-coalescing metrics to observe and diagnose network burst pressure.
- Added contract tests for command/snapshot ordering, coalescing behavior, and network-drain budget enforcement.
- Replaced active network-loop sleep with cancellation-aware waiting to reduce busy waiting while preserving responsive shutdown.
- Isolated map/snapshot core data from WPF geometry by migrating map/model definition vectors and points to `GamePoint3`/`GameVector3`.
- Added backward-compatible JSON converters for legacy map assets that store coordinates as strings.
- Created a dedicated WPF adapter project: `KittyEngine.Rendering.Wpf`.
- Moved concrete WPF rendering/UI implementations out of `KittyEngine.Core` (host/output screens/menus and WPF renderer classes).
- Centralized WPF dependency-injection registrations inside the adapter (`WpfRenderingRegistrar`) and loaded them from Core through a boundary indirection.
- Routed login dialog and WPF host attachment through adapter bridge methods to reduce direct concrete UI coupling in Core startup paths.
- Finalized contract-level boundary cleanup: Core contracts `IGameHost` and `IOutputFactory` no longer expose WPF types (`Dispatcher`, `Viewport3D`, `UserControl`) and now use neutral abstractions.
- Updated Core desktop entry signatures (`RunWPFClient`/`StartWPFClient`) to accept a neutral placeholder object; WPF type checks/casts are now localized in the adapter bridge.

### Phase Closure

- Added a dedicated `NetworkLoop(CancellationToken)` for LiteNetLib polling.
- `Client.Run` now orchestrates network and simulation tasks with coordinated cancellation.
- LiteNetLib callbacks are now simple event producers that enqueue events in a concurrent FIFO queue.
- The simulation thread drains and processes network commands and snapshots in their order of arrival.
- Local input is processed before network events to preserve movement responsiveness.
- Network draining is limited to two events per tick; remaining events stay in the FIFO queue.
- Added thread-safe metrics for simulation ticks, processed network events, queue depth, and cumulative durations.
- Added peak simulation/network duration and queue-depth metrics, with immutable metric snapshots.
- Intermediate snapshots are coalesced as latest-wins in the network queue to reduce costly burst processing.

### Remaining Limitations

- During a network burst, reconciliation may be delayed by a few ticks to avoid blocking local input.
- `IClientPerformanceMetrics` makes it possible to measure the average cost of ticks and network processing before further optimization.
- `CaptureSnapshot()` also exposes maximum values, which are useful for identifying occasional stutters that would be hidden by an average.
- UI rendering is still driven by `DispatcherTimer` and consumes the latest-wins channel.
- The tick is now exposed as `SimulationLoop`, with a cancellable `RunSimulation(CancellationToken)` loop.
- `Client.Run` no longer calls a method named `RenderLoop`; rendering is driven exclusively by the WPF host.
- Core no longer exposes WPF types in shared host/output contracts and desktop startup signatures; concrete WPF coupling for these boundaries now lives in adapter-local bridge and casts.
- WPF remains present in non-contract internals (geometry/builders/input utility types and rendering infrastructure), but contract-level and startup-boundary coupling has been reduced to adapter-local casting.
