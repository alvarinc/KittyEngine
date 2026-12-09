# KittyEngine Clean Architecture — Current State and Remaining Plan

## Current Situation (updated)

The solution is build-green and tests pass, with a large part of the migration already started.

### Already completed

- `KittyEngine.Domain` and `KittyEngine.Application` projects are created and referenced.
- First command/use-case slices are migrated to `Application`:
  - `GameCommandInput`
  - `GameCommandResult`
  - `GameCommandMessageMapper`
  - `IGameCommandValidator` / `GameCommandValidator`
- Context ports are introduced in `Application` and consumed by Core behaviors:
  - `IClientCommandContext`
  - `IServerCommandContext`
- Core context implementations now implement these ports.
- A first state extraction has started:
  - `ClientMode`, `ClientWindowState`, `GraphicState` moved to `Application.Client`
  - `GameStatus` and `Player` moved to `Domain.State`

### Key constraint observed

Trying to migrate all state types in one pass caused coupling breaks between:

- Core physics/collision/map code
- Rendering model definitions
- State models (`GameState`, `PlayerState`, `ClientState`, `ServerState`)

Conclusion: finishing clean architecture must be done in staged batches with strict compile/test checkpoints.

---

## Target Architecture (final)

```text
KittyEngine.Domain
		↑
KittyEngine.Application  ←  KittyEngine.Contracts
		↑
KittyEngine.Infrastructure (optional split)
		↑
KittyEngine.Server / KittyEngine.Rendering.Wpf / KittyEngine.Rendering.Console
		↑
KittyEngine.SampleServer / KittyEngine.SampleWPFClient / KittyEngine.SampleConsoleClient
```

Rules to enforce:

1. Dependencies point inward only.
2. `Domain` contains no UI/network/serialization framework concerns.
3. `Application` contains use-cases + ports, no adapter implementation.
4. Sample apps are composition roots only.

---

## Remaining Steps (detailed)

## Phase 1 — Stabilize and lock dependency direction

1. Add architecture dependency tests (project-reference and namespace-level checks).
2. Add a CI gate that fails on forbidden references (Core/adapter leaking inward).
3. Freeze new features in `Core` unless they are migration-related.

## Phase 2 — Finish State migration in safe batches

1. Keep `Core.State.GameState` + `Core.State.PlayerState` as temporary bridge.
2. Move `ClientState` and `ServerState` usage to `Application.State` (DI + constructors + adapters).
3. Introduce explicit mapping/adaptation between temporary Core state and Application/Domain state where needed.
4. Only then migrate `GameState` and `PlayerState` fully, after physics/collision contracts are moved.
5. Remove duplicate state definitions from `Core`.

## Phase 3 — Extract Physics and Collision contracts

1. Move physics abstractions (`IRigidBody`, movement/collision contracts) to `Domain`/`Application` ports.
2. Keep concrete algorithms in adapter/infrastructure side.
3. Replace Core-specific BVH/collision model references in upper layers by domain contracts.
4. Validate deterministic behavior with focused tests (movement, jump, rotate, collision).

## Phase 4 — Extract Graphics/Map definitions boundary

1. Define canonical model/map definitions in `Domain` (or dedicated shared kernel).
2. Update map builders/renderers/collision factories to consume canonical definitions.
3. Remove duplicate `Core.Graphics.Models.Definitions` types.

## Phase 5 — Move orchestration to Application use-cases

1. Split `ClientGameLogic` and `ServerGameLogic` into Application orchestrators + adapter executors.
2. Keep network/event loop details in adapter projects only.
3. Keep behaviors pure against Application ports.

## Phase 6 — Infrastructure split (optional but recommended)

1. Create dedicated infrastructure projects by concern (network, rendering, assets, config, logging).
2. Move concrete implementations out of `Core`.
3. Keep registration/composition in host projects.

## Phase 7 — Retire Core progressively

1. Convert `KittyEngine.Core` to temporary compatibility shell only.
2. Remove migrated implementations slice by slice.
3. Delete `Core` when no production code depends on it.

---

## Practical Execution Cadence (recommended)

For each migration slice:

1. Design target contracts/types.
2. Migrate one coherent slice.
3. Build.
4. Run tests.
5. Remove deprecated duplicate code.
6. Build + tests again.

Do not batch multiple high-coupling slices without a green checkpoint.

---

## Immediate Next Slice (recommended now)

1. Complete `Application.State` adoption for `ClientState` and `ServerState` across DI + call sites.
2. Keep `Core.State.GameState/PlayerState` temporarily to avoid physics/collision breakage.
3. Add/adjust adapters for `Player`/`GameStatus` consistency.
4. Validate with full build + full test suite.
