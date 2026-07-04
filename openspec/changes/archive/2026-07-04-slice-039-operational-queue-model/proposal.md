## Why

Wave 7 — Operational UX Foundation (`ai/planning/wave-7-operational-ux-foundation.md`, `ai/backlog/mvp/index.md`) continues with a **pure domain vocabulary** for declarative operational work organization. slice-037 closed (commit 76bf3a6) with `OperationalWorkspace` as the organizational anchor; slice-038 closed (commit 919a433) with `OperationalWidgetDefinition` for declarative intent surfaces. slice-039 is the **third core building block**: operational queues that describe **what work belongs in a queue and what relative priority intent the queue carries**, not how it is processed, dispatched, or persisted. Later Wave 7 slices — bulk-operation intent (040) and optional application ports (041) — benefit from a stable queue model bound to workspace context.

## What Changes

- **Extend** the existing **`AIX.Operational`** bounded context (created by slice-037). Do **not** create a new BC, duplicate `AIX.Operational`, or introduce `AIX.Operational.Contracts`.
- Introduce **`OperationalQueueId`** as `StronglyTypedId<Guid>` with a `New()` factory, following `OperationalWorkspaceId` conventions.
- Introduce **`OperationalQueueName`** as a value object with `Result`-returning factory validating structural invariants only (trimmed non-empty string; max length **200**).
- Introduce **`OperationalQueueKind`** as a value object representing **declarative work-intent categories** — a closed vocabulary without execution or UI coupling:
  - `inbox` — general intake grouping intent
  - `review` — review grouping intent
  - `triage` — assessment grouping intent  
  Unknown kind codes are rejected.
- Introduce **`OperationalQueueScope`** as an **opaque** value object wrapping a trimmed non-empty scope/criteria payload (max length **4000**). The model SHALL describe **what work belongs in the queue declaratively** without referencing `SearchCriteria`, document identities, or runtime membership enumeration.
- Introduce **`OperationalQueuePriorityIntent`** as the **only** place where relative priority is modeled — a value object carrying a **declarative relative priority rank** (positive integer; lower values express higher operational intent priority). Priority intent is declarative only: it does **not** define runtime scheduling, item ordering within a queue, or automatic triage/classification algorithms.
- Introduce **`OperationalQueue`** as a pure declarative aggregate (`Entity<OperationalQueueId>`) carrying validated identity, **`OperationalWorkspaceId`** (same-BC workspace anchor), name, kind, opaque scope, and priority intent — constructed through a static `Result<OperationalQueue> Create(...)` factory.
- **Do not** model queue membership lists, item ordering within a queue, processors, workers, jobs, or dispatching in this slice.
- **Extend** the dedicated **`OperationalErrors`** catalog with queue-specific errors; do **not** extend any other bounded context's error catalog.
- Add **unit and boundary tests** to **`backend/tests/AIX.Operational.Tests`**, extending `OperationalBoundaryTests` to cover queue types and guard against execution/UI/persistence leakage.

**Proposal vs. apply:** This proposal phase introduces **no code and no project/solution edits**. **Do not modify `backend/src/` or `backend/tests/` until apply.** When the slice is **applied** (separately, after approval), domain types land under `backend/src/AIX.Operational/Domain/` and tests under `AIX.Operational.Tests`. Scope stays **pure Operational domain only** — no persistence, no application ports, no APIs, no UI, no runtime.

**Out of scope** (for both the proposal and the eventual apply):

- UI, Angular, PrimeNG, Avalon, dashboards, layout shells, screen rendering, or component mapping.
- Persistence, EF Core, repositories, durable storage, or queue registry uniqueness enforcement.
- APIs/controllers, MediatR, DI, Infrastructure, background jobs, queue processors, dispatchers, handlers, schedulers, event bus/outbox.
- Runtime search, search matching/scoring/ranking/evaluation, governance runtime, retention execution, audit persistence.
- Cross-BC domain references to `AIX.Documents`, `AIX.Metadata`, `AIX.Search`, `AIX.Security`, `AIX.Governance`, or `AIX.Workflow` (and their `*.Contracts` assemblies).
- References to `SearchCriteria`, `SearchDocument`, Security `AccessContext`/`TenantId`/`WorkspaceId`, or `DocumentId`.
- Queue membership enumeration, item ordering within queues, or runtime queue processing.
- Forced coupling to `OperationalWidgetDefinition` (slice-038) — queues anchor to workspace only.
- Bulk-operation intent (040), application ports (041).
- Reopening slice-021 or slice-026; opening slice-040 or slice-041.
- **No changes** to any existing bounded context or contract project beyond extending `AIX.Operational`.

## Capabilities

### New Capabilities

- `operational-queue-model`: A pure domain model in the `AIX.Operational` bounded context representing a declarative operational queue — strongly-typed `OperationalQueueId`, validated `OperationalQueueName`, closed-vocabulary `OperationalQueueKind`, opaque `OperationalQueueScope`, declarative `OperationalQueuePriorityIntent`, and an `OperationalQueue` aggregate bound to `OperationalWorkspaceId`, constructed through a `Result`-returning factory with extended `OperationalErrors`, without execution, persistence, membership enumeration, runtime resolution, or cross-BC coupling.

### Modified Capabilities

- _(none — no existing `openspec/specs/` capability changes behavior. The operational queue model is a net-new capability extending the existing `AIX.Operational` bounded context.)_

## Impact

| Area | Impact |
|------|--------|
| **Slice** | slice-039-operational-queue-model (Wave 7, 3rd) — `ai/backlog/mvp/index.md`, `ai/planning/wave-7-operational-ux-foundation.md`; depends on slice-037 (`OperationalWorkspace` / `OperationalWorkspaceId`); slice-038 optional (no forced widget coupling) |
| **Bounded context** | **Extend** `AIX.Operational` `Domain/` with queue types; no `Infrastructure/`, no `Contracts/`, no `Application/` |
| **Apply-phase types** | `OperationalQueueId`, `OperationalQueueName`, `OperationalQueueKind`, `OperationalQueueScope`, `OperationalQueuePriorityIntent`, `OperationalQueue`, extended `OperationalErrors`; tests in `AIX.Operational.Tests` |
| **Production references** | `AIX.Operational` → `AIX.SharedKernel` **only**; **no** `AIX.Operational.Contracts`; queue types reference `OperationalWorkspaceId` within the same BC only |
| **Validation** | Malformed input via extended **`OperationalErrors`** (`Result`/`Error`); structural well-formedness only — max lengths name 200 / scope 4000; closed queue kind vocabulary; positive priority rank; no workspace existence, membership resolution, uniqueness, authorization, or runtime processing |
| **Out of scope / deferred** | Queue item membership lists; item ordering within queues; bulk intent (040); application ports (041); persistence/APIs/UI/runtime search; slice-021 and slice-026 remain Deferred / Optional |
| **This change** | Proposal artifacts only (`proposal.md`, `design.md`, `tasks.md`, `specs/operational-queue-model/spec.md`). No build/test/code impact until applied |
