## Why

Wave 7 — Operational UX Foundation (`ai/planning/wave-7-operational-ux-foundation.md`, `ai/backlog/mvp/index.md`) continues with a **pure domain vocabulary** for declarative operational work organization. slice-037 closed (commit 76bf3a6) with `OperationalWorkspace` as the organizational anchor; slice-038 closed (commit 919a433) with `OperationalWidgetDefinition` for declarative intent surfaces; slice-039 closed (commit f43929b) with `OperationalQueue` for declarative work-intent groupings. slice-040 is the **fourth core building block**: bulk-operation intent that describes **what batch action a user intends to perform, against what scope, with what grouping and safety/confirmation boundaries** — not how the system performs, schedules, or persists it. Optional application ports (041) and future runtime waves benefit from a stable bulk-intent model bound to workspace context.

## What Changes

- **Extend** the existing **`AIX.Operational`** bounded context (created by slice-037). Do **not** create a new BC, duplicate `AIX.Operational`, or introduce `AIX.Operational.Contracts`.
- Introduce **`BulkOperationIntentId`** as `StronglyTypedId<Guid>` with a `New()` factory, following `OperationalQueueId` conventions.
- Introduce **`BulkOperationKind`** as a value object representing **declarative bulk-action intent categories** — a closed vocabulary without execution or UI coupling:
  - `assign` — assignment intent
  - `classify` — classification intent (declarative labeling only; does not imply automatic classification algorithms)
  - `tag` — tagging intent
  - `annotate` — annotation intent
  Unknown kind codes are rejected.
- Introduce **`BulkOperationTargetScope`** as an **opaque** value object wrapping a trimmed non-empty target-scope payload (max length **4000**). The model SHALL describe **what work is targeted declaratively** without enumerating live document identities, referencing `SearchCriteria`, or resolving membership at construction time.
- Introduce **`BulkOperationTargetGroupingIntent`** as a value object representing **how targets are grouped declaratively** — a closed vocabulary without membership enumeration:
  - `explicit-selection` — user-selected target set intent
  - `scope-match` — targets implied by an opaque scope descriptor
  - `queue-context` — targets implied by queue context (declarative grouping only; **no** `OperationalQueueId` reference required)
- Introduce **`BulkOperationSafetyIntent`** as a value object carrying **declarative safety boundaries**: a positive maximum target count (`MaxTargetCount >= 1`), a `RequiresConfirmation` flag, and a `RequiresPreview` flag (declarative review/preview intent only — does not perform preview generation, dry runs, impact estimation, live-target queries, or work scheduling/dispatch).
- Introduce optional **`BulkOperationReason`** at the aggregate level: the aggregate accepts `null` reason; when supplied, `BulkOperationReason.Create(string value)` rejects null/empty/whitespace → `OperationalErrors.BulkIntentReasonRequired` and length > 500 → `OperationalErrors.BulkIntentReasonTooLong` (max length **500**).
- Introduce **`BulkOperationIntent`** as a pure declarative aggregate (`Entity<BulkOperationIntentId>`) carrying validated identity, **`OperationalWorkspaceId`** (same-BC workspace anchor), kind, target scope, target grouping intent, safety intent, and optional reason — constructed through a static `Result<BulkOperationIntent> Create(...)` factory.
- **Do not** model job state, lifecycle/status transitions, target identity collections, processors, workers, schedulers, or dispatching in this slice.
- **Do not** couple to `OperationalWidgetDefinition`. **Do not** require `OperationalQueueId` — queue relationship may be expressed only via opaque scope or `queue-context` grouping intent when conceptually appropriate.
- **Extend** the dedicated **`OperationalErrors`** catalog with bulk-intent-specific errors; do **not** extend any other bounded context's error catalog.
- Add **unit and boundary tests** to **`backend/tests/AIX.Operational.Tests`**, extending `OperationalBoundaryTests` to cover bulk-intent types and guard against execution/UI/persistence leakage.

**Proposal vs. apply:** This proposal phase introduces **no code and no project/solution edits**. **Do not modify `backend/src/` or `backend/tests/` until apply.** When the slice is **applied** (separately, after approval), domain types land under `backend/src/AIX.Operational/Domain/` and tests under `AIX.Operational.Tests`. Scope stays **pure Operational domain only** — no persistence, no application ports, no APIs, no UI, no runtime.

**Out of scope** (for both the proposal and the eventual apply):

- UI, Angular, PrimeNG, Avalon, dashboards, layout shells, screen rendering, or component mapping.
- Persistence, EF Core, repositories, durable storage, job registries, or bulk-intent uniqueness enforcement.
- APIs/controllers, MediatR, DI, Infrastructure, background jobs, bulk processors, dispatchers, handlers, schedulers, event bus/outbox.
- Runtime search, search matching/scoring/ranking/evaluation, governance runtime, retention execution, audit persistence.
- Cross-BC domain references to `AIX.Documents`, `AIX.Metadata`, `AIX.Search`, `AIX.Security`, `AIX.Governance`, or `AIX.Workflow` (and their `*.Contracts` assemblies).
- References to `SearchCriteria`, `SearchDocument`, Security `AccessContext`/`TenantId`/`WorkspaceId`, or `DocumentId`.
- Target identity collections, live document enumeration, job status/lifecycle (`Pending`/`Running`/`Completed`), or bulk operation execution.
- Forced coupling to `OperationalWidgetDefinition` (038) or mandatory `OperationalQueueId` (039).
- Application ports (041), reopening slice-021 or slice-026, or opening slice-041.
- **No changes** to any existing bounded context or contract project beyond extending `AIX.Operational`.

## Capabilities

### New Capabilities

- `bulk-operation-intent-model`: A pure domain model in the `AIX.Operational` bounded context representing declarative bulk-operation intent — strongly-typed `BulkOperationIntentId`, closed-vocabulary `BulkOperationKind`, opaque `BulkOperationTargetScope`, declarative `BulkOperationTargetGroupingIntent`, declarative `BulkOperationSafetyIntent`, optional `BulkOperationReason`, and a `BulkOperationIntent` aggregate bound to `OperationalWorkspaceId`, constructed through a `Result`-returning factory with extended `OperationalErrors`, without execution, persistence, target enumeration, lifecycle/status, runtime resolution, or cross-BC coupling.

### Modified Capabilities

- _(none — no existing `openspec/specs/` capability changes behavior. The bulk operation intent model is a net-new capability extending the existing `AIX.Operational` bounded context.)_

## Impact

| Area | Impact |
|------|--------|
| **Slice** | slice-040-bulk-operation-intent-model (Wave 7, 4th) — `ai/backlog/mvp/index.md`, `ai/planning/wave-7-operational-ux-foundation.md`; depends on slice-037 (`OperationalWorkspace` / `OperationalWorkspaceId`); slice-039 optional conceptual relationship via opaque scope/grouping only |
| **Bounded context** | **Extend** `AIX.Operational` `Domain/` with bulk-intent types; no `Infrastructure/`, no `Contracts/`, no `Application/` |
| **Apply-phase types** | `BulkOperationIntentId`, `BulkOperationKind`, `BulkOperationTargetScope`, `BulkOperationTargetGroupingIntent`, `BulkOperationSafetyIntent`, `BulkOperationReason`, `BulkOperationIntent`, extended `OperationalErrors`; tests in `AIX.Operational.Tests` |
| **Production references** | `AIX.Operational` → `AIX.SharedKernel` **only**; **no** `AIX.Operational.Contracts`; bulk-intent types reference `OperationalWorkspaceId` within the same BC only |
| **Validation** | Malformed input via extended **`OperationalErrors`** (`Result`/`Error`); structural well-formedness only — max lengths scope 4000 / reason 500; closed kind (`assign`, `classify`, `tag`, `annotate`) and grouping vocabularies; positive max target count; blank reason rejected at value-object `Create` (`BulkIntentReasonRequired`); null reason accepted at aggregate; no workspace existence, target resolution, uniqueness, authorization, preview generation, or runtime processing |
| **Out of scope / deferred** | Job status/lifecycle; target identity collections; application ports (041); persistence/APIs/UI/runtime search; slice-021 and slice-026 remain Deferred / Optional |
| **This change** | Proposal artifacts only (`proposal.md`, `design.md`, `tasks.md`, `specs/bulk-operation-intent-model/spec.md`). No build/test/code impact until applied |
