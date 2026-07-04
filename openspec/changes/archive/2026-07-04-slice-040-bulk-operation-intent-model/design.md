## Context

Wave 7 is **Operational UX Foundation**, delivered **domain-first** per Path A from `docs/roadmap/wave-7-readiness-and-dependency-alignment.md` (`ai/planning/wave-7-operational-ux-foundation.md`). slice-037 is **closed** (synced/archived/committed; commit 76bf3a6) and established `AIX.Operational` with `OperationalWorkspace` and supporting value objects. slice-038 is **closed** (synced/archived/committed; commit 919a433) and added `OperationalWidgetDefinition`. slice-039 is **closed** (synced/archived/committed; commit f43929b) and added `OperationalQueue`. slice-040 is the **fourth** Wave 7 slice: declarative bulk-operation intent that describes what batch action a user intends, against what scope, with what grouping and safety/confirmation boundaries — bound to workspace context.

**Current state (relevant facts):**

- `backend/src/AIX.Operational/` **exists** with workspace types (slice-037), widget definition types (slice-038), queue types (slice-039), and `OperationalErrors`. Production references **`AIX.SharedKernel` only**; no `AIX.Operational.Contracts`.
- `backend/tests/AIX.Operational.Tests/` exists with validation, factory, and `OperationalBoundaryTests` (**135 tests** at slice-039 closure).
- Canonical specs: `openspec/specs/operational-workspace-model/spec.md`, `openspec/specs/operational-widget-definition-model/spec.md`, `openspec/specs/operational-queue-model/spec.md`. OpenSpec validate **21 passed / 0 failed**; no active change before this proposal.
- **Naming discipline:** Avoid UI terms (`Dashboard`, `Component`, `Screen`, `Panel`, `Table`, `Renderer`, `Render`) and execution terms (`Processor`, `Executor`, `Worker`, `Job`, `Dispatcher`, `Handler`, `Scheduler`, `Command`, `Execute`, `Execution`). Avoid persistence/runtime terms (`Repository`, `Store`, `DbContext`, `EntityFramework`, `Outbox`, `EventBus`). Favor **Intent**, **Scope**, **Kind**, **Safety**, **Confirmation**, **Reason**.
- **Opaque scope precedent:** `OperationalWorkspaceScope`, `OperationalWidgetConfiguration`, `OperationalQueueScope`, and `GovernanceScopeReference` wrap trimmed non-empty opaque strings without parsing or cross-BC coupling. Bulk target scope follows the same pattern.
- **Same-BC reference precedent:** Bulk intent references `OperationalWorkspaceId` within `AIX.Operational` — not a cross-BC link. The aggregate does **not** verify workspace existence (structural validation only, matching slice-037–039).
- **Wave 7 open question #5:** Bulk operation targets should remain **opaque** — do **not** reference document/search identities or enumerate live targets.

**Constraints for this change:** The **proposal phase introduces no code**. **Do not modify `backend/src/` or `backend/tests/` until apply.** When applied, scope stays **pure Operational domain only** — bulk-intent types in `AIX.Operational/Domain/`, tests in `AIX.Operational.Tests`. No persistence, ports, APIs, events, UI, runtime, or cross-BC references. `AIX.Operational` references **`AIX.SharedKernel` only**; no `AIX.Operational.Contracts`.

## Goals / Non-Goals

**Goals:**

- Model a pure **`BulkOperationIntent`** aggregate representing **declarative bulk-action intent** — identity, workspace reference, kind, target scope, target grouping intent, safety intent, and optional reason.
- Provide **`BulkOperationIntentId`** (`StronglyTypedId<Guid>` with `New()`), closed-vocabulary **`BulkOperationKind`**, opaque **`BulkOperationTargetScope`**, declarative **`BulkOperationTargetGroupingIntent`**, declarative **`BulkOperationSafetyIntent`**, and optional **`BulkOperationReason`**.
- Bind each bulk intent to an **`OperationalWorkspaceId`** (same BC) without existence, target resolution, or authorization checks.
- Model **confirmation and safety boundaries declaratively** via `BulkOperationSafetyIntent` (`RequiresConfirmation`, `RequiresPreview`, `MaxTargetCount`) — intent only, not enforcement, preview generation, or execution.
- Validate **structural invariants** at construction via `Result`/`Result<T>` + extended **`OperationalErrors`**.
- Extend boundary tests to cover bulk-intent types and guard against execution/UI/persistence/cross-BC leakage.
- Resolve Wave 7 open question #5 (opaque bulk targets) explicitly: target scope remains opaque; no Documents/Search BC references.
- Resolve whether operation kind is needed now: **yes** — closed vocabulary `BulkOperationKind` expresses what the user intends without execution semantics.
- Resolve whether status/lifecycle belongs here: **no** — deferred; this slice models intent definition, not job state.

**Non-Goals:**

- No code or `backend/AIX.sln` edits in the **proposal phase**.
- No UI, Angular, PrimeNG, Avalon, dashboards, layout engines, screen rendering, or component mapping.
- No persistence, EF Core, repositories, APIs, MediatR, DI, Infrastructure, background jobs, bulk processors, dispatchers, handlers, schedulers, event bus/outbox.
- No runtime search, governance execution, retention enforcement, audit persistence, or security runtime adapters.
- No target identity collections, live document enumeration, job status/lifecycle (`Pending`/`Running`/`Completed`), or bulk operation execution.
- No application ports (041), forced coupling to `OperationalWidgetDefinition` (038), or mandatory `OperationalQueueId` (039).
- No references to `SearchCriteria`, `SearchDocument`, Metadata layout types, Security `AccessContext`/`TenantId`/`WorkspaceId`, `DocumentId`, or Workflow types.
- No `AIX.Operational.Contracts`, domain events, clocks/timestamps, lifecycle transitions, mutators, or global uniqueness enforcement.
- No changes to any existing BC or contract project beyond extending `AIX.Operational`.
- No reopening slice-021 or slice-026; no opening slice-041.

## Decisions

### 1. **Extend `AIX.Operational`** — do not create a new BC or contracts project

**Decision:** Add bulk-intent types to the existing `AIX.Operational` `Domain/` folder. Do **not** create a duplicate operational project, `AIX.Operational.Contracts`, or `Application/`/`Infrastructure/` folders.

**Rationale:** slice-037 approved `AIX.Operational` as the Wave 7 home. Bulk-operation intent is an operational UX foundation concept belonging in the same BC as workspaces, widgets, and queues.

**Alternative considered (rejected):** Separate bulk-operations project — rejected; unnecessary fragmentation for a cohesive domain model.

### 2. `BulkOperationIntent` is an `Entity<BulkOperationIntentId>` — not a `ValueObject`

`BulkOperationIntent` derives from `Entity<BulkOperationIntentId>` with read-only `WorkspaceId`, `Kind`, `TargetScope`, `TargetGroupingIntent`, `SafetyIntent`, and optional `Reason`.

**Rationale:** Bulk intents are distinguished by stable identity over time (optional application ports in slice-041 may reference bulk-intent context). Mirrors `OperationalQueue`, `OperationalWidgetDefinition`, and `SavedSearch` entity patterns.

**Alternative considered (rejected):** `ValueObject` — rejected because later slices need a persistent identity anchor for operational definitions.

### 3. Bulk intent binds to `OperationalWorkspaceId` — same-BC reference, no existence check

The aggregate carries `OperationalWorkspaceId WorkspaceId`. Factory rejects `Guid.Empty` workspace identity → `OperationalErrors.BulkIntentWorkspaceIdRequired`. It does **not** verify the workspace exists in any registry.

**Rationale:** Workspace and bulk intent share the same BC; strongly-typed same-BC reference expresses organizational binding without cross-BC coupling. Existence checks require persistence not in scope.

**Alternative considered (rejected):** Opaque workspace reference string — rejected; weakens type safety within the BC where `OperationalWorkspaceId` already exists.

### 4. **No coupling to `OperationalWidgetDefinition` or mandatory `OperationalQueueId`**

Bulk intent does **not** reference `OperationalWidgetId` or `OperationalQueueId`. Queue relationship may be expressed **conceptually** via opaque target scope or the `queue-context` grouping intent code — not via a typed queue reference.

**Rationale:** slice-039 is optional for bulk modeling per Wave 7 planning. Forcing queue or widget coupling would conflate work-intent groupings and intent surfaces with bulk-action intent prematurely. Opaque scope + grouping vocabulary preserves declarative flexibility without typed cross-entity coupling within the BC.

**Alternative considered (rejected):** Optional `OperationalQueueId?` on aggregate — rejected; no clear domain requirement for typed queue reference when opaque scope and `queue-context` grouping intent suffice; avoids implying queue membership resolution.

### 5. **`BulkOperationKind`** — closed vocabulary for declarative bulk-action intent (needed now)

- **`BulkOperationKind`**: closed vocabulary value object with normalized lowercase codes representing **declarative bulk-action intent categories** (not execution roles):
  - `assign` — assignment intent
  - `classify` — classification intent (declarative labeling only; does not imply automatic classification algorithms)
  - `tag` — tagging intent
  - `annotate` — annotation intent
  Static well-known instances plus `Create(string code)` that normalizes (trim, lowercase) and validates against the known set. Unknown codes → `OperationalErrors.BulkIntentKindUnsupported`.

**Rationale:** Kind vocabulary is needed now to express *what* the user intends in bulk without execution terms (`Action`, `Command`, `Execute`) or workflow/routing vocabulary. Closed vocabulary prevents drift into runtime-specific operation names before governance exists.

**Alternative considered (rejected):** Open string operation code — rejected; too easy to drift into execution-specific vocabulary.

**Alternative considered (rejected):** Defer kind entirely — rejected; bulk intent without a kind cannot express what the user intends to do.

**Alternative considered (rejected):** C# `enum` — rejected; enums encourage switch-based processing logic.

### 6. **Target scope is opaque — no target identity collections**

- **`BulkOperationTargetScope`**: trimmed non-empty **opaque** string payload (`ValueObject`), mirroring `OperationalQueueScope` — describes **what work is targeted declaratively**; **not** parsed as `SearchCriteria`, **not** coupled to document/search identities; **`MaxLength = 4000`**.

Membership/target enumeration is **not** modeled as a list of item references. The opaque scope is the sole declarative expression of target context. Runtime target resolution and live enumeration are **deferred**.

**Rationale:** Resolves Wave 7 open question #5. Target lists imply persistence, runtime population, or cross-BC identity references.

**Alternative considered (rejected):** `IReadOnlyCollection<string>` of opaque target references — rejected; implies enumerable target state and invites document/search identity coupling at apply time.

**Alternative considered (rejected):** Embed `SearchCriteria` — rejected; pulls Search BC coupling forward.

### 7. **`BulkOperationTargetGroupingIntent`** — declarative target grouping (closed vocabulary)

- **`BulkOperationTargetGroupingIntent`**: closed vocabulary value object expressing **how targets are grouped declaratively**:
  - `explicit-selection` — user-selected target set intent
  - `scope-match` — targets implied by an opaque scope descriptor
  - `queue-context` — targets implied by queue context (grouping intent only; **no** typed queue reference)
  Unknown grouping codes → `OperationalErrors.BulkIntentTargetGroupingUnsupported`.

**Rationale:** User requirement to model target grouping separately from scope. Grouping intent describes *how* the user conceptualizes the target set without enumerating members or resolving queue contents.

**Alternative considered (rejected):** Merge grouping into scope string — rejected; loses explicit declarative grouping semantics for future ports/UI.

### 8. **`BulkOperationSafetyIntent`** — confirmation and safety boundaries belong in this slice

- **`BulkOperationSafetyIntent`**: value object carrying declarative safety boundaries:
  - `MaxTargetCount` (`int`, **`>= 1`**) — maximum intended target count boundary
  - `RequiresConfirmation` (`bool`) — declarative confirmation requirement
  - `RequiresPreview` (`bool`) — declarative review/preview intent (does not perform preview generation, dry runs, impact estimation, live-target queries, or work scheduling/dispatch)
  Static `Result<BulkOperationSafetyIntent> Create(int maxTargetCount, bool requiresConfirmation, bool requiresPreview)` — reject `maxTargetCount < 1` → `OperationalErrors.BulkIntentSafetyMaxTargetCountInvalid`.

**Rationale:** Confirmation and safety semantics are core to bulk-operation intent modeling ("what safeguards does the user intend?"). Modeling as a single value object keeps safety/confirmation cohesive without preview generation, enforcement, or execution.

**Alternative considered (rejected):** Separate `BulkOperationConfirmationIntent` type — rejected; confirmation is a safety boundary; single value object avoids fragmentation.

**Alternative considered (rejected):** Defer safety/confirmation to slice-041 — rejected; safety intent is declarative domain data, not an application port concern.

### 9. **Optional `BulkOperationReason` at aggregate level** — human-readable intent rationale

- **`BulkOperationReason`**: value object with trimmed non-empty string, **`MaxLength = 500`**. Aggregate exposes `BulkOperationReason? Reason` — **`null` when not supplied**. `BulkOperationReason.Create(string value)` rejects null/empty/whitespace → `OperationalErrors.BulkIntentReasonRequired`; rejects length > 500 → `OperationalErrors.BulkIntentReasonTooLong`. Aggregate factory accepts `BulkOperationReason? reason = null` and succeeds with null reason without calling `Create`.

**Rationale:** Supports audit-friendly and UX-friendly "why is this bulk action intended?" without coupling to governance audit events (deferred). Optional at aggregate level; when a reason value object is constructed, blank input is rejected explicitly rather than conflated with "optional omitted."

**Alternative considered (rejected):** Require reason always — rejected; not all bulk intents need explicit rationale at definition time.

**Alternative considered (rejected):** Treat blank `Create` input as optional — rejected; ambiguous semantics conflate omitted reason (aggregate null) with invalid reason (failed `Create`).

### 10. **Status/lifecycle is deferred — not modeled in this slice**

`BulkOperationIntent` exposes no `Status`, `State`, `SubmittedAt`, `CompletedAt`, or lifecycle transition methods. No job-state enum.

**Rationale:** Status/lifecycle implies execution tracking and persistence. This slice models *what the user intends*, not *what happened when the system ran it*. Job state belongs to a future runtime/persistence wave.

**Alternative considered (rejected):** `Draft`/`Submitted` intent lifecycle — rejected; even declaratory lifecycle blurs intent definition with workflow/execution tracking.

### 11. Factory composes pre-validated value objects — aggregate does not re-validate strings inline

`BulkOperationIntent.Create(BulkOperationIntentId id, OperationalWorkspaceId workspaceId, BulkOperationKind kind, BulkOperationTargetScope targetScope, BulkOperationTargetGroupingIntent targetGroupingIntent, BulkOperationSafetyIntent safetyIntent, BulkOperationReason? reason = null)` accepts **already-valid** value objects. `ArgumentNullException.ThrowIfNull` for null required references; rejects `Guid.Empty` intent identity → `OperationalErrors.BulkIntentIdRequired`; rejects `Guid.Empty` workspace identity → `OperationalErrors.BulkIntentWorkspaceIdRequired`.

**Rationale:** Value objects own invariant validation. Aggregate factory validates identities and composes parts — same pattern as `OperationalQueue.Create(...)`.

### 12. **No lifecycle transitions, mutators, or domain events**

`BulkOperationIntent` exposes no `Revise`, `Rescope`, `ChangeKind`, or similar methods. No `Events/` folder additions.

**Rationale:** Declarative snapshot only; mutation semantics belong to persistence/application layers or explicit later slices.

### 13. **No global uniqueness** — structural validation only

Factories validate non-empty trimmed strings, length bounds, known kind/grouping codes, and positive max target count. They do **not** enforce uniqueness across bulk intents, workspaces, or registries.

**Rationale:** Uniqueness requires a registry/store not in scope. Matches slice-037–039 deferral pattern.

### 14. **Extend `OperationalErrors`** — do not create a separate catalog

Add bulk-intent entries to the existing `OperationalErrors` static class:

- `BulkIntentIdRequired` (`Operational.BulkIntent.Id.Required`)
- `BulkIntentWorkspaceIdRequired` (`Operational.BulkIntent.WorkspaceId.Required`)
- `BulkIntentKindRequired` (`Operational.BulkIntent.Kind.Required`)
- `BulkIntentKindUnsupported` (`Operational.BulkIntent.Kind.Unsupported`)
- `BulkIntentTargetScopeRequired` (`Operational.BulkIntent.TargetScope.Required`)
- `BulkIntentTargetScopeTooLong` (`Operational.BulkIntent.TargetScope.TooLong`)
- `BulkIntentTargetGroupingRequired` (`Operational.BulkIntent.TargetGrouping.Required`)
- `BulkIntentTargetGroupingUnsupported` (`Operational.BulkIntent.TargetGrouping.Unsupported`)
- `BulkIntentSafetyMaxTargetCountInvalid` (`Operational.BulkIntent.Safety.MaxTargetCount.Invalid`)
- `BulkIntentReasonRequired` (`Operational.BulkIntent.Reason.Required`)
- `BulkIntentReasonTooLong` (`Operational.BulkIntent.Reason.TooLong`)

**Rationale:** Single operational error catalog per BC; bulk-intent errors are namespaced under `Operational.BulkIntent.*`.

### 15. Extend boundary tests — no new production or test project references beyond Operational

Extend `OperationalBoundaryTests` to include bulk-intent types. Assert:

1. **Type placement:** bulk-intent types live in `AIX.Operational` under `AIX.Operational.Domain`.
2. **Production reference isolation:** `AIX.Operational` still references **`AIX.SharedKernel` only**.
3. **Test project reference isolation:** `AIX.Operational.Tests` references **`AIX.Operational` plus test packages only**.
4. **No forbidden surface:** guard against UI, persistence, execution, and cross-BC namespace references.
5. **No `AIX.Operational.Contracts` project** in solution.
6. **No SearchCriteria, target identity collections, job status/lifecycle, or widget/queue coupling requirements** on bulk-intent types.

**Rationale:** Wave 4/5/6/7 boundary tests are load-bearing. Bulk modeling is especially prone to execution/job conflation.

## Risks / Trade-offs

| Risk | Mitigation |
|------|------------|
| Bulk kind vocabulary too narrow for future operational UX | Closed starter set (`assign`, `classify`, `tag`, `annotate`); extend via future slices with explicit OpenSpec approval |
| Opaque target scope feels abstract without document/search references | Accepted trade-off for Path A; adapters map target resolution outside this BC in future waves |
| Confusion between `RequiresPreview` and actual preview generation or dry-run execution | Name emphasizes declarative review/preview intent; spec forbids preview generation, dry runs, impact estimation, live-target queries, and execution/processor/job terms |
| Confusion between `queue-context` grouping and typed queue reference | Grouping is vocabulary only; no `OperationalQueueId` on aggregate; spec scenario confirms no queue coupling |
| Accidental target identity collection modeling | Decision 6; no collections of member references |
| Accidental job status/lifecycle modeling | Decision 10; spec forbids status/state/lifecycle terms |
| Accidental cross-BC reference | Decision 15 + extended boundary tests; `AIX.SharedKernel`-only references |
| Pulling slice-041 forward | Guardrails in proposal/tasks; hand off only after slice-040 closed |
| Workspace existence assumed at domain layer | Factory validates identity only; spec scenario confirms no registry lookup |

## Migration Plan

Not applicable for the proposal. When the slice is **applied** (separately, after approval):

1. Add bulk-intent domain types to `backend/src/AIX.Operational/Domain/`.
2. Extend `OperationalErrors` with bulk-intent entries.
3. Add bulk-intent validation, factory, and boundary tests to `AIX.Operational.Tests`.
4. Developer runs `dotnet restore/build/test` on `backend/AIX.sln`.
5. Update control docs and hand off to slice-041 planning only after slice-040 is closed; confirm slice-021 and slice-026 remain deferred.

## Open Questions

- **None blocking.** Aggregate shape, same-BC workspace reference, closed kind vocabulary, opaque target scope, declarative grouping intent, safety/confirmation intent in-domain, deferred status/lifecycle, no widget/queue typed coupling, max-length constants (target scope 4000; reason 500), and no-contracts decision are fixed by Decisions 1–15.
- **Cosmetic only:** exact error message wording — settled at apply without changing model intent.
