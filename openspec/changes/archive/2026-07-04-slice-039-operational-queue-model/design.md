## Context

Wave 7 is **Operational UX Foundation**, delivered **domain-first** per Path A from `docs/roadmap/wave-7-readiness-and-dependency-alignment.md` (`ai/planning/wave-7-operational-ux-foundation.md`). slice-037 is **closed** (synced/archived/committed; commit 76bf3a6) and established `AIX.Operational` with `OperationalWorkspace` and supporting value objects. slice-038 is **closed** (synced/archived/committed; commit 919a433) and added `OperationalWidgetDefinition` bound to workspace context. slice-039 is the **third** Wave 7 slice: declarative operational queues that describe work-intent groupings and relative priority intent bound to workspace context.

**Current state (relevant facts):**

- `backend/src/AIX.Operational/` **exists** with workspace types (slice-037), widget definition types (slice-038), and `OperationalErrors`. Production references **`AIX.SharedKernel` only**; no `AIX.Operational.Contracts`.
- `backend/tests/AIX.Operational.Tests/` exists with validation, factory, and `OperationalBoundaryTests` (**79 tests** at slice-038 closure).
- Canonical specs: `openspec/specs/operational-workspace-model/spec.md`, `openspec/specs/operational-widget-definition-model/spec.md`. OpenSpec validate **20 passed / 0 failed**; no active change before this proposal.
- **Naming discipline:** Avoid UI terms (`Dashboard`, `Component`, `Screen`, `Panel`, `Table`, `Renderer`, `Render`) and execution terms (`Processor`, `Executor`, `Worker`, `Job`, `Dispatcher`, `Handler`, `Scheduler`). Avoid persistence/runtime terms (`Repository`, `Store`, `DbContext`, `EntityFramework`, `Outbox`, `EventBus`). Use **operational** prefix on domain types.
- **Opaque scope precedent:** `OperationalWorkspaceScope`, `OperationalWidgetConfiguration`, and `GovernanceScopeReference` wrap trimmed non-empty opaque strings without parsing or cross-BC coupling. Queue scope follows the same pattern.
- **Same-BC reference precedent:** Queues reference `OperationalWorkspaceId` within `AIX.Operational` — not a cross-BC link. The aggregate does **not** verify workspace existence (structural validation only, matching slice-037/038).
- **Wave 7 open question #2:** Queue criteria should remain **opaque** — do **not** reference `SearchCriteria` or pull slice-026 forward.

**Constraints for this change:** The **proposal phase introduces no code**. **Do not modify `backend/src/` or `backend/tests/` until apply.** When applied, scope stays **pure Operational domain only** — queue types in `AIX.Operational/Domain/`, tests in `AIX.Operational.Tests`. No persistence, ports, APIs, events, UI, runtime, or cross-BC references. `AIX.Operational` references **`AIX.SharedKernel` only**; no `AIX.Operational.Contracts`.

## Goals / Non-Goals

**Goals:**

- Model a pure **`OperationalQueue`** aggregate representing a **declarative work-intent grouping** — identity, workspace reference, name, kind, opaque scope, and declarative priority intent.
- Provide **`OperationalQueueId`** (`StronglyTypedId<Guid>` with `New()`), **`OperationalQueueName`**, closed-vocabulary **`OperationalQueueKind`**, opaque **`OperationalQueueScope`**, and **`OperationalQueuePriorityIntent`**.
- Bind each queue to an **`OperationalWorkspaceId`** (same BC) without existence, membership resolution, or authorization checks.
- Validate **structural invariants** at construction via `Result`/`Result<T>` + extended **`OperationalErrors`**.
- Extend boundary tests to cover queue types and guard against execution/UI/persistence/cross-BC leakage.
- Resolve Wave 7 open question #2 (opaque queue criteria) explicitly: scope remains opaque; no Search BC references.
- Resolve Wave 7 planning priority intent as a **value object shape only** in-domain: carry a declarative relative rank via `OperationalQueuePriorityIntent` without introducing a prioritization algorithm, runtime ordering, scheduling, or dispatch behavior.

**Non-Goals:**

- No code or `backend/AIX.sln` edits in the **proposal phase**.
- No UI, Angular, PrimeNG, Avalon, dashboards, layout engines, screen rendering, or component mapping.
- No persistence, EF Core, repositories, APIs, MediatR, DI, Infrastructure, background jobs, queue processors, dispatchers, handlers, schedulers, event bus/outbox.
- No runtime search, governance execution, retention enforcement, audit persistence, or security runtime adapters.
- No queue membership lists, member identity collections, item ordering within queues, or runtime population of queue contents.
- No bulk intent (040), application ports (041), or forced coupling to `OperationalWidgetDefinition` (038).
- No references to `SearchCriteria`, `SearchDocument`, Metadata layout types, Security `AccessContext`/`TenantId`/`WorkspaceId`, `DocumentId`, or Workflow types.
- No `AIX.Operational.Contracts`, domain events, clocks/timestamps, lifecycle transitions, or global name uniqueness enforcement.
- No changes to any existing BC or contract project beyond extending `AIX.Operational`.
- No reopening slice-021 or slice-026; no opening slice-040 or slice-041.

## Decisions

### 1. **Extend `AIX.Operational`** — do not create a new BC or contracts project

**Decision:** Add queue types to the existing `AIX.Operational` `Domain/` folder. Do **not** create a duplicate operational project, `AIX.Operational.Contracts`, or `Application/`/`Infrastructure/` folders.

**Rationale:** slice-037 approved `AIX.Operational` as the Wave 7 home. Queues are operational UX foundation concepts belonging in the same BC as workspaces and widget definitions.

**Alternative considered (rejected):** Separate `AIX.Operational.Queues` project — rejected; unnecessary fragmentation for a small cohesive domain model.

### 2. `OperationalQueue` is an `Entity<OperationalQueueId>` — not a `ValueObject`

`OperationalQueue` derives from `Entity<OperationalQueueId>` with read-only `WorkspaceId`, `Name`, `Kind`, `Scope`, and `PriorityIntent`.

**Rationale:** Queues are distinguished by stable identity over time (bulk intent in slice-040 and optional ports in slice-041 may reference queue context). Mirrors `OperationalWorkspace`, `OperationalWidgetDefinition`, and `SavedSearch` entity patterns.

**Alternative considered (rejected):** `ValueObject` — rejected because later slices need a persistent identity anchor for operational definitions.

### 3. Queue binds to `OperationalWorkspaceId` — same-BC reference, no existence check

The aggregate carries `OperationalWorkspaceId WorkspaceId`. Factory rejects `Guid.Empty` workspace identity → `OperationalErrors.QueueWorkspaceIdRequired`. It does **not** verify the workspace exists in any registry.

**Rationale:** Workspace and queue share the same BC; strongly-typed same-BC reference expresses organizational binding without cross-BC coupling. Existence checks require persistence not in scope.

**Alternative considered (rejected):** Opaque workspace reference string — rejected; weakens type safety within the BC where `OperationalWorkspaceId` already exists.

### 4. **No coupling to `OperationalWidgetDefinition`**

Queues do **not** reference `OperationalWidgetId` or widget definitions. Widgets may surface queue summaries in a future UI/runtime wave via adapters — not modeled here.

**Rationale:** slice-038 is optional for queue modeling per Wave 7 planning. Forcing widget coupling would conflate intent surfaces with work-intent groupings prematurely.

**Alternative considered (rejected):** Optional widget reference on queue — rejected; no clear domain relationship in this slice; defer to runtime composition.

### 5. Name, kind, scope, and priority intent are separate value objects

- **`OperationalQueueName`**: trimmed non-empty string; **`MaxLength = 200`** (aligned with `OperationalWorkspaceName.MaxLength` and `OperationalWidgetTitle.MaxLength`).
- **`OperationalQueueKind`**: closed vocabulary value object with normalized lowercase codes representing **declarative work-intent categories** (not execution roles):
  - `inbox` — general intake grouping intent
  - `review` — review grouping intent
  - `triage` — assessment grouping intent  
  Static well-known instances (`Inbox`, `Review`, `Triage`) plus `Create(string code)` that normalizes (trim, lowercase) and validates against the known set. Unknown codes → `OperationalErrors.QueueKindUnsupported`. The `triage` kind expresses **assessment grouping intent only** — not automatic triage, classification, routing, or ranking behavior.
- **`OperationalQueueScope`**: trimmed non-empty **opaque** string payload (`ValueObject`), mirroring `OperationalWorkspaceScope` and `OperationalWidgetConfiguration` — describes **what work belongs in the queue declaratively**; **not** parsed as `SearchCriteria`, **not** coupled to document/search/security identities; **`MaxLength = 4000`**.
- **`OperationalQueuePriorityIntent`**: the **only** place where relative priority is modeled — a value object wrapping a **positive integer rank** (`int Rank` where `Rank >= 1`). Lower rank values express **higher operational intent priority** (rank `1` is highest intent). Priority intent is **declarative only**: it does not define runtime scheduling, item ordering within a queue, or automatic triage/classification algorithms.

**Rationale:** Resolves Wave 7 open question #2 (opaque criteria). Kind vocabulary distinguishes operational grouping intent without execution terms. Priority intent captures a declarative relative rank as planned for slice-039 — value object shape only, with no prioritization algorithm, runtime ordering, scheduling, or dispatch behavior.

**Alternative considered (rejected):** Open string kind vocabulary — rejected; too easy to drift into execution-specific queue names before governance exists.

**Alternative considered (rejected):** C# `enum` for queue kind — rejected; enums encourage switch-based processing logic and complicate future extension without code changes.

**Alternative considered (rejected):** Defer priority intent entirely — rejected; Wave 7 planning explicitly lists priority as in-scope for slice-039 as a domain value, distinct from runtime scheduling.

### 6. **Queue membership is represented by opaque scope only — no member collections**

Membership is **not** modeled as a list of item references, document identities, or search results. The **`OperationalQueueScope`** opaque payload is the sole declarative expression of **what work belongs in the queue**. Runtime membership resolution, enumeration, and ordering of items within a queue are **deferred**.

**Rationale:** Member lists imply persistence, runtime population, or cross-BC identity references. Opaque scope preserves declarative intent without pulling execution concepts forward. Matches Path A discipline.

**Alternative considered (rejected):** `IReadOnlyCollection<string>` of opaque member references — rejected; implies enumerable membership state and invites document/search identity coupling at apply time.

**Alternative considered (rejected):** Embed `SearchCriteria` — rejected; pulls Search BC coupling and slice-026 evaluation forward.

### 7. **Item ordering within a queue is deferred**

This slice models **queue-level relative priority intent** (`OperationalQueuePriorityIntent`) for comparing queues within a workspace, **not** ordering of items inside a queue. No `SortOrder`, `Sequence`, or ordered membership collection is introduced.

**Rationale:** Item ordering is an execution/runtime concern tied to membership population. Conflating queue-level priority with item-level ordering would blur declarative modeling with processing semantics.

**Alternative considered (rejected):** Combined priority + item sequence model — rejected; scope creep toward runtime queue management.

### 8. Factory composes pre-validated value objects — aggregate does not re-validate strings inline

`OperationalQueue.Create(OperationalQueueId id, OperationalWorkspaceId workspaceId, OperationalQueueName name, OperationalQueueKind kind, OperationalQueueScope scope, OperationalQueuePriorityIntent priorityIntent)` accepts **already-valid** value objects. `ArgumentNullException.ThrowIfNull` for null references; rejects `Guid.Empty` queue identity → `OperationalErrors.QueueIdRequired`; rejects `Guid.Empty` workspace identity → `OperationalErrors.QueueWorkspaceIdRequired`.

**Rationale:** Value objects own invariant validation. Aggregate factory validates identities and composes parts — same pattern as `OperationalWorkspace.Create(...)` and `OperationalWidgetDefinition.Create(...)`.

**Alternative considered (rejected):** Single factory accepting raw strings on the aggregate — rejected; splits validation responsibility.

### 9. **No lifecycle transitions, mutators, or domain events**

`OperationalQueue` exposes no `Rename`, `Rescope`, `Reprioritize`, `RebindWorkspace`, or similar methods. No `Events/` folder additions.

**Rationale:** Declarative snapshot only; mutation semantics belong to persistence/application layers or explicit later slices.

### 10. **No global name uniqueness** — structural validation only

Factories validate non-empty trimmed strings, length bounds, known kind codes, and positive priority rank. They do **not** enforce uniqueness across queues, workspaces, or registries.

**Rationale:** Uniqueness requires a registry/store not in scope. Matches slice-037/038 deferral pattern.

### 11. **Extend `OperationalErrors`** — do not create a separate catalog

Add queue entries to the existing `OperationalErrors` static class:

- `QueueIdRequired` (`Operational.Queue.Id.Required`)
- `QueueWorkspaceIdRequired` (`Operational.Queue.WorkspaceId.Required`)
- `QueueNameRequired` (`Operational.Queue.Name.Required`)
- `QueueNameTooLong` (`Operational.Queue.Name.TooLong`)
- `QueueKindRequired` (`Operational.Queue.Kind.Required`)
- `QueueKindUnsupported` (`Operational.Queue.Kind.Unsupported`)
- `QueueScopeRequired` (`Operational.Queue.Scope.Required`)
- `QueueScopeTooLong` (`Operational.Queue.Scope.TooLong`)
- `QueuePriorityIntentInvalid` (`Operational.Queue.PriorityIntent.Invalid`)

**Rationale:** Single operational error catalog per BC; queue errors are namespaced under `Operational.Queue.*`.

### 12. Extend boundary tests — no new production or test project references beyond Operational

Extend `OperationalBoundaryTests` to include queue types. Assert:

1. **Type placement:** queue types live in `AIX.Operational` under `AIX.Operational.Domain`.
2. **Production reference isolation:** `AIX.Operational` still references **`AIX.SharedKernel` only**.
3. **Test project reference isolation:** `AIX.Operational.Tests` references **`AIX.Operational` plus test packages only** — do **not** add forbidden BC or `*.Contracts` project references.
4. **No forbidden surface:** guard queue types against UI (`Dashboard`, `Component`, `Screen`, `Render`, `Panel`, `Table`), persistence (`Repository`, `Persist`, `Save`, `Load`, `DbContext`, `Store`), execution (`Processor`, `Executor`, `Job`, `Worker`, `Dispatcher`, `Handler`, `Scheduler`), and cross-BC namespace references.
5. **No `AIX.Operational.Contracts` project** in solution.
6. **No SearchCriteria or membership collection surface** on queue types.

**Rationale:** Wave 4/5/6/7 boundary tests are load-bearing. Queue modeling is especially prone to execution/search conflation.

## Risks / Trade-offs

| Risk | Mitigation |
|------|------------|
| Queue kind vocabulary too narrow for future operational workflows | Closed starter set (`inbox`, `review`, `triage`); extend via future slices with explicit OpenSpec approval |
| Opaque scope feels abstract without search criteria validation | Accepted trade-off for Path A; adapters map search/criteria concerns outside this BC in future waves |
| Confusion between queue priority intent and runtime scheduling | Name `OperationalQueuePriorityIntent`; spec forbids scheduler/dispatcher/handler terms; no item ordering or automatic triage/classification algorithms modeled |
| Confusion between `triage` queue kind and algorithmic triage | Kind description is assessment grouping intent only; relative priority lives exclusively in `OperationalQueuePriorityIntent` |
| Accidental SearchCriteria import | Decision 6 + opaque scope; spec and boundary tests forbid Search types |
| Accidental membership list modeling | Decision 6; no collections of member references |
| Accidental cross-BC reference | Decision 12 + extended boundary tests; `AIX.SharedKernel`-only references |
| Pulling slice-040+ forward | Guardrails in proposal/tasks; hand off only after slice-039 closed |
| Workspace existence assumed at domain layer | Factory validates identity only; spec scenario confirms no registry lookup |

## Migration Plan

Not applicable for the proposal. When the slice is **applied** (separately, after approval):

1. Add queue domain types to `backend/src/AIX.Operational/Domain/`.
2. Extend `OperationalErrors` with queue entries.
3. Add queue validation, factory, and boundary tests to `AIX.Operational.Tests`.
4. Developer runs `dotnet restore/build/test` on `backend/AIX.sln`.
5. Update control docs and hand off to slice-040 planning/implementation only after slice-039 is closed; confirm slice-021 and slice-026 remain deferred.

## Open Questions

- **None blocking.** Aggregate shape, same-BC workspace reference, closed kind vocabulary, opaque scope-only membership, declarative priority intent (positive rank), deferred item ordering, no widget coupling, max-length constants (name 200; scope 4000), and no-contracts decision are fixed by Decisions 1–12.
- **Cosmetic only:** exact error message wording — settled at apply without changing model intent.
