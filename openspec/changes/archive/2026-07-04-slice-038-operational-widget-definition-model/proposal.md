## Why

Wave 7 — Operational UX Foundation (`ai/planning/wave-7-operational-ux-foundation.md`, `ai/backlog/mvp/index.md`) continues with a **pure domain vocabulary** for declarative operational intent surfaces. slice-037 closed (commit 76bf3a6) with `OperationalWorkspace` as the organizational anchor; slice-038 is the **next core building block**: operational widget definitions that describe **what operational intent a surface expresses**, not how it is rendered. Later Wave 7 slices — operational queues (039), bulk-operation intent (040), and optional application ports (041) — benefit from a stable widget definition model bound to workspace context.

## What Changes

- **Extend** the existing **`AIX.Operational`** bounded context (created by slice-037). Do **not** create a new BC, duplicate `AIX.Operational`, or introduce `AIX.Operational.Contracts`.
- Introduce **`OperationalWidgetId`** as `StronglyTypedId<Guid>` with a `New()` factory, following `OperationalWorkspaceId` conventions.
- Introduce **`OperationalWidgetTitle`** as a value object with `Result`-returning factory validating structural invariants only (trimmed non-empty string; max length **200**).
- Introduce **`OperationalWidgetType`** as a value object representing **operational intent categories** — a closed vocabulary of declarative kinds without UI framework coupling:
  - `summary` — declarative summary/count intent
  - `list` — declarative list intent
  - `action-set` — declarative grouped-action intent  
  Unknown type codes are rejected.
- Introduce **`OperationalWidgetConfiguration`** as an **opaque** value object wrapping a trimmed non-empty configuration payload (max length **4000**). The model SHALL NOT parse, interpret, or bind configuration to renderer metadata, Angular components, PrimeNG widgets, or runtime data sources.
- Introduce **`OperationalWidgetDefinition`** as a pure declarative aggregate (`Entity<OperationalWidgetId>`) carrying validated identity, **`OperationalWorkspaceId`** (same-BC workspace reference), title, type, and configuration — constructed through a static `Result<OperationalWidgetDefinition> Create(...)` factory.
- **Extend** the dedicated **`OperationalErrors`** catalog with widget-specific errors; do **not** extend any other bounded context's error catalog.
- Add **unit and boundary tests** to **`backend/tests/AIX.Operational.Tests`**, extending `OperationalBoundaryTests` to cover widget types and guard against UI/execution leakage.

**Proposal vs. apply:** This proposal phase introduces **no code and no project/solution edits**. **Do not modify `backend/src/` or `backend/tests/` until apply.** When the slice is **applied** (separately, after approval), domain types land under `backend/src/AIX.Operational/Domain/` and tests under `AIX.Operational.Tests`. Scope stays **pure Operational domain only** — no persistence, no application ports, no APIs, no UI, no runtime.

**Out of scope** (for both the proposal and the eventual apply):

- UI, Angular, PrimeNG, Avalon, dashboards, layout shells, screen rendering, or component mapping.
- Persistence, EF Core, repositories, durable storage, or widget registry uniqueness enforcement.
- APIs/controllers, MediatR, DI, Infrastructure, background jobs, queue processors, event bus/outbox.
- Runtime search, search matching/scoring/ranking/evaluation, governance runtime, retention execution, audit persistence.
- Cross-BC domain references to `AIX.Documents`, `AIX.Metadata`, `AIX.Search`, `AIX.Security`, `AIX.Governance`, or `AIX.Workflow` (and their `*.Contracts` assemblies).
- References to Metadata layout types, renderer bindings, or passive layout codes unless explicitly approved in a future slice.
- Operational queues (039), bulk-operation intent (040), application ports (041).
- Reopening slice-021 or slice-026; opening slice-039 or later.
- **No changes** to any existing bounded context or contract project beyond extending `AIX.Operational`.

## Capabilities

### New Capabilities

- `operational-widget-definition-model`: A pure domain model in the `AIX.Operational` bounded context representing a declarative operational widget definition — strongly-typed `OperationalWidgetId`, validated `OperationalWidgetTitle`, closed-vocabulary `OperationalWidgetType`, opaque `OperationalWidgetConfiguration`, and an `OperationalWidgetDefinition` aggregate bound to `OperationalWorkspaceId`, constructed through a `Result`-returning factory with extended `OperationalErrors`, without UI, persistence, runtime resolution, or cross-BC coupling.

### Modified Capabilities

- _(none — no existing `openspec/specs/` capability changes behavior. The operational widget definition model is a net-new capability extending the existing `AIX.Operational` bounded context.)_

## Impact

| Area | Impact |
|------|--------|
| **Slice** | slice-038-operational-widget-definition-model (Wave 7, 2nd) — `ai/backlog/mvp/index.md`, `ai/planning/wave-7-operational-ux-foundation.md`; depends on slice-037 (`OperationalWorkspace` / `OperationalWorkspaceId`) |
| **Bounded context** | **Extend** `AIX.Operational` `Domain/` with widget definition types; no `Infrastructure/`, no `Contracts/`, no `Application/` |
| **Apply-phase types** | `OperationalWidgetId`, `OperationalWidgetTitle`, `OperationalWidgetType`, `OperationalWidgetConfiguration`, `OperationalWidgetDefinition`, extended `OperationalErrors`; tests in `AIX.Operational.Tests` |
| **Production references** | `AIX.Operational` → `AIX.SharedKernel` **only**; **no** `AIX.Operational.Contracts`; widget types reference `OperationalWorkspaceId` within the same BC only |
| **Validation** | Malformed input via extended **`OperationalErrors`** (`Result`/`Error`); structural well-formedness only — max lengths title 200 / configuration 4000; closed widget type vocabulary; no workspace existence, uniqueness, authorization, or runtime resolution |
| **Out of scope / deferred** | Queues (039); bulk intent (040); application ports (041); persistence/APIs/UI/runtime search; slice-021 and slice-026 remain Deferred / Optional |
| **This change** | Proposal artifacts only (`proposal.md`, `design.md`, `tasks.md`, `specs/operational-widget-definition-model/spec.md`). No build/test/code impact until applied |
