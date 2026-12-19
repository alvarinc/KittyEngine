# KittyEngine — Target Architecture Progress Tracker

This document tracks remaining work to reach the target architecture defined in `ARCHITECTURE.md`.

## Status Legend

- ⬜ Not started
- 🔄 In progress
- ✅ Done
- ⏸️ Blocked

## Progress Dashboard

| ID | Workstream | Scope | Status | Priority | Owner | Target | Notes |
|---|---|---|---|---|---|---|---|
| 1 | Extract simulation/domain from `KittyEngine.Core` | Move gameplay state/rules/services to `KittyEngine.Domain` + `KittyEngine.Application` (`net8.0`, no WPF) | ⬜ | P0 | TBD | TBD | Foundation for all remaining decoupling |
| 2 | Isolate WPF adapters | Create `KittyEngine.Rendering.Wpf` (and optionally `KittyEngine.Input.Wpf`), move WPF renderer/input out of `Core` | ⬜ | P0 | TBD | TBD | Must be interface-driven from non-WPF layers |
| 3 | Remove server indirect WPF coupling | Make server platform-neutral (`net8.0` where possible), break `SampleMaps -> Core` dependency chain | ⬜ | P0 | TBD | TBD | Required for clean server boundary |
| 4 | Restructure `KittyEngine.Core` responsibilities | Reduce mixed concerns, keep composition/bootstrap or split adapters | ⬜ | P1 | TBD | TBD | Clarify role of `Core` after extraction |
| 5 | Finalize Phase 3 transition points | Reduce mutable shared client state, finalize simulation/network ownership model | ⬜ | P1 | TBD | TBD | Complete decoupling intent from Phase 3 |
| 6 | Baseline engineering standards | Add `.editorconfig`, `Directory.Build.props`, `Directory.Packages.props`, analyzers/warnings policy | ⬜ | P1 | TBD | TBD | Start of industrialization |
| 7 | CI pipeline | PR restore/build/test + reports + static analysis baseline | ⬜ | P1 | TBD | TBD | Minimum CI gate |
| 8 | Packaging and compatibility | Separate publish outputs, runtime docs, protocol compatibility checks | ⬜ | P2 | TBD | TBD | Improve release reliability |
| 9 | Observability and resilience | Metrics exposure + latency/loss/reorder + reconnect/burst resilience tests | ⬜ | P2 | TBD | TBD | Add measurable multiplayer reliability |
| 10 | Dependency/security policy | Scheduled vulnerability/dependency scan and upgrade policy | ⬜ | P2 | TBD | TBD | Ongoing maintenance control |

## Milestones

| Milestone | Exit Criteria | Status | Notes |
|---|---|---|---|
| M1 — Core decoupled from WPF | Workstreams 1-3 complete; server can run without WPF dependencies | ⬜ | |
| M2 — Architecture aligned | Workstreams 4-5 complete; responsibilities and state ownership clarified | ⬜ | |
| M3 — Engineering baseline operational | Workstreams 6-7 complete; PRs are gated in CI | ⬜ | |
| M4 — Production readiness baseline | Workstreams 8-10 complete; packaging, metrics, and security process in place | ⬜ | |

## Update Cadence

- Update this file at least once per week.
- When a workstream changes state, update the dashboard and append an entry to the log.

## Progress Log

| Date (UTC) | Workstream ID | Change | Summary |
|---|---|---|---|
| YYYY-MM-DD | N | ⬜ -> 🔄 / 🔄 -> ✅ / any | What changed, why, and next action |

## Risks / Blockers

| Date (UTC) | Workstream ID | Type | Description | Mitigation |
|---|---|---|---|---|
| YYYY-MM-DD | N | Risk/Blocker | Issue impacting progress | Planned mitigation |

## Decisions

| Date (UTC) | Decision | Rationale | Impacted Workstreams |
|---|---|---|---|
| YYYY-MM-DD | Decision statement | Why this was chosen | IDs |
