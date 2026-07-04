## Context

Wave 7 — Operational UX Foundation is delivered **domain-first** by extending the **existing** `AIX.Operational` bounded context (`ai/planning/wave-7-operational-ux-foundation.md`). slice-037 established the operational workspace model, slice-038 added widget definitions, slice-039 added operational queues, and slice-040 added bulk operation intent — all **complete** under `AIX.Operational.Domain`. slice-041 is the **optional / last** Wave 7 building block: the minimal **application-layer operational UX seam** a future runtime calls to read a composed operational workspace definition, defined before any infrastructure exists so adapters plug in without touching existing domain factories.

**Current state (relevant facts):**

- `backend/src/AIX.Operational/Domain/` contains all slice-037–040 types under namespace `AIX.Operational.Domain`. There is **no** `Application/` folder yet.
- `OperationalWidgetDefinition`, `OperationalQueue`, and `BulkOperationIntent` each carry an `OperationalWorkspaceId` binding to the same BC workspace identity. Domain factories validate structural invariants only; they do **not** verify workspace existence, enumerate related entities, or compose a full workspace picture.
- `AIX.Governance/Application/IGovernancePolicyResolver` + `EmptyGovernancePolicyResolver` and `AIX.Security/Application/IAuthorizationEvaluator` + `DenyByDefaultAuthorizationEvaluator` (slice-031) are the **direct precedents** for folder-based application layering inside an existing BC assembly with pure defaults.
- `AIX.Operational` references **`AIX.SharedKernel` only**. No cross-BC references. No `AIX.Operational.Contracts`.
- `backend/tests/AIX.Operational.Tests/OperationalBoundaryTests.cs` asserts domain types live in `AIX.Operational.Domain`, SharedKernel-only references, and no forbidden members on domain types. It does **not** yet assert an `Application/` layer.

**Constraints for this change:** The **proposal phase introduces no code**. When applied, scope stays **pure Operational application seams, no new references**: one application read model, one port interface, one pure default implementation in a new `Application/` folder (all namespace `AIX.Operational.Application`), plus boundary/surface tests in the existing `AIX.Operational.Tests`. No new domain types. No `Infrastructure/`, no `Contracts/` project, no runtime path, no DI registration, no concrete adapters.

## Goals / Non-Goals

**Goals:**

- Decide that **one read/composition port is justified in Wave 7** after slices 037–040 — future API/UI/persistence layers need a stable seam for "what operational definition belongs to this workspace?" without ad-hoc coupling.
- Define the **minimal application-layer operational UX seam** in `AIX.Operational`: `IOperationalWorkspaceDefinitionReader` (workspace id → composed definition or `null`).
- Introduce **`OperationalWorkspaceDefinition`** as a passive **application read model** in `AIX.Operational.Application` composing workspace + widgets + queues + bulk intents (immutable/sealed, defensive copies, no behavior).
- **Separate boundary contracts from future infrastructure**: the port expresses *read intent*; persistence-backed lookup arrives in later slices as adapters behind the same interface.
- Provide a **pure, deterministic default** (`EmptyOperationalWorkspaceDefinitionReader`) that proves the seam composes end-to-end and establishes a safe baseline (`null` = unknown/not configured yet).
- Lock in **boundary decisions** so apply cannot drift: folder location, sync signatures, nullable return (not `Result`), no repository abstraction, no `AIX.Operational.Contracts`, no MediatR, no write ports.

**Non-Goals:**

- No code or `backend/AIX.sln` edits in the **proposal phase**.
- No persistence, EF Core, repositories, or definition stores.
- No write/define application ports — domain `Create()` factories remain the structural-definition boundary; durable writes deferred.
- No separate widget, queue, or bulk-intent reader ports; no `IOperationalQueueProvider`, `IBulkOperationPlanner`, or planner/executor/processor vocabulary.
- No runtime execution, queue processing, bulk operation execution, search matching/scoring/ranking/evaluation, or background workers.
- No ASP.NET APIs/controllers, MediatR handlers, DI registration, Infrastructure folder, UI concepts, or concrete runtime adapters.
- No new project (no duplicate `AIX.Operational`, no `AIX.Operational.Domain`, no `AIX.Operational.Contracts`). No new references.
- No modification to existing domain types or factories. **No new domain type** is added in this slice.

## Decisions

### 1. **Include slice-041 in Wave 7** — ports are justified (Design Q: needed or deferred?)

After slices 037–040, four related declarative models share `OperationalWorkspaceId` but expose no orchestration boundary for reading them together. Without an application seam, a future API or persistence slice would either (a) reach directly into domain types with ad-hoc composition, or (b) invent parallel DTO trees. A single passive read port closes Wave 7 with the same pattern Wave 6 used for governance (`IGovernancePolicyResolver` after domain models).

**Alternative considered (rejected):** Defer all ports to a persistence/API wave — leaves Wave 7 without a declared orchestration boundary and makes the first infrastructure slice responsible for inventing abstractions retroactively.

### 2. Extend the **existing** `AIX.Operational` project; introduce an `Application/` folder (Design Q: where do ports belong?)

The application seam — `OperationalWorkspaceDefinition`, `IOperationalWorkspaceDefinitionReader`, and `EmptyOperationalWorkspaceDefinitionReader` — is added to a **new `Application/` folder** in the same project (namespace `AIX.Operational.Application`). Domain types remain in `Domain/` (namespace `AIX.Operational.Domain`) and are **unchanged**. No `Application/Ports/` subfolder — `AIX.Governance` and `AIX.Security` use `Application/` directly; follow that pattern.

**Alternative considered (rejected):** Separate `AIX.Operational.Contracts` project — no cross-BC consumer exists; would duplicate passive types without justification. **Alternative (rejected):** `Application/Ports/` subfolder — no precedent in prior waves; unnecessary nesting for one interface.

### 3. **One read port** — `IOperationalWorkspaceDefinitionReader`; defer write/define ports (Design Q: which use-case boundaries are safe?)

**Included:**

| Boundary | Treatment |
|----------|-----------|
| Compose/read operational workspace definition | **`IOperationalWorkspaceDefinitionReader`** — returns `OperationalWorkspaceDefinition?` for a workspace id |
| Define operational workspace | **Domain only** — `OperationalWorkspace.Create(...)`; no application write port |
| Define widget definition | **Domain only** — `OperationalWidgetDefinition.Create(...)` |
| Define queue | **Domain only** — `OperationalQueue.Create(...)` |
| Define bulk operation intent | **Domain only** — `BulkOperationIntent.Create(...)` |

Write/define application ports would imply orchestrated mutation or persistence (`Save`, `Register`, `Store`) — explicitly out of scope. Structural validation remains in domain factories; application-layer composition of already-valid parts is handled by the passive read model factory.

**Deferred:**

- Separate `IOperationalWidgetDefinitionReader`, `IOperationalQueueReader`, `IBulkOperationIntentReader` — subsumed by the composition reader; splitting would fragment the caller question and invite repository-shaped APIs.
- `IOperationalQueueProvider`, `IBulkOperationPlanner` (Wave 7 planning sketch) — "Provider" and "Planner" imply runtime supply and execution planning; deferred to runtime/persistence waves with explicit justification.
- Repository/store interfaces — deferred to persistence slice (same rationale as slice-036 Decision 7).

### 4. **`OperationalWorkspaceDefinition`** is an application read model in `Application/` (Design Q: DTO/request/result types needed?)

Add `OperationalWorkspaceDefinition` as a **sealed immutable class or record** (not a domain entity or value object) in `AIX.Operational.Application` with:

- Required `OperationalWorkspace Workspace` (existing domain type from `AIX.Operational.Domain`)
- `IReadOnlyCollection<OperationalWidgetDefinition> Widgets`
- `IReadOnlyCollection<OperationalQueue> Queues`
- `IReadOnlyCollection<BulkOperationIntent> BulkOperationIntents`

Static factory `Create(OperationalWorkspace workspace, IEnumerable<OperationalWidgetDefinition> widgets, IEnumerable<OperationalQueue> queues, IEnumerable<BulkOperationIntent> bulkOperationIntents)` — `ArgumentNullException.ThrowIfNull` for null workspace/collection references (programming errors); defensive copies into read-only collections; **no structural re-validation** of child entities (caller supplies already-valid domain instances); **no cross-entity existence or workspace-id consistency enforcement** in this slice (orchestration/persistence slices may add that when adapters exist).

**Rationale:** `OperationalWorkspaceDefinition` composes multiple aggregate-level domain concepts for **read purposes** — it is the return contract of `IOperationalWorkspaceDefinitionReader`, not a domain modeling concept. Placing it in `Application/` keeps domain modeling (slice-037–040) separate from application read composition and avoids blurring `AIX.Operational.Domain` with cross-aggregate snapshots. It may reference existing domain types but does **not** become a domain aggregate or value object. No `AIX.Operational.Contracts` project is needed — the read model lives in the same assembly as the port. Prefer a sealed immutable class/record over deriving from `ValueObject` — there is no strong precedent for application read models as `ValueObject` subclasses in prior waves (governance ports return domain IDs directly without a composition type).

**Passive constraints:** immutable/sealed; defensive-copy collections; no behavior beyond construction/accessors; no validation of child invariants; no workspace-id consistency enforcement; no I/O; no persistence; no runtime behavior.

**Alternative considered (rejected):** Put composition type in `Domain/` — blurs domain modeling with application read composition; composes multiple aggregates for read-only purposes. **Alternative (rejected):** Port returns four separate out-parameters or a tuple — loses a named, testable composition boundary. **Alternative (rejected):** Separate `AIX.Operational.Contracts` — no cross-BC consumer exists.

### 5. Reader returns **`OperationalWorkspaceDefinition?`**, sync — not `Result` (Design Q: error/Result conventions)

`IOperationalWorkspaceDefinitionReader` exposes:

```csharp
OperationalWorkspaceDefinition? Read(OperationalWorkspaceId workspaceId);
```

- **`null`** means no composed definition is available for the workspace id (safe default — mirrors `EmptyGovernancePolicyResolver` returning an empty collection).
- A genuinely **null `workspaceId` reference** is a programming error (`ArgumentNullException.ThrowIfNull`).
- **Sync only** — no `Task`, `ValueTask`, or `CancellationToken` (no I/O in this slice; same rationale as slice-036 Decision 6).
- **No `Result<T>`** on the port — the reader expresses lookup/read intent, not structural validation. Malformed ids are not re-validated at the port layer (`Guid.Empty` ids may simply yield `null`; domain factories remain the validation boundary for construction).

**Alternative considered (rejected):** `Result<OperationalWorkspaceDefinition>` with `OperationalErrors.WorkspaceDefinitionNotFound` — implies the port owns validation/not-found semantics beyond read intent; premature before persistence exists. **Alternative (rejected):** Always return an empty shell definition — would misrepresent "unknown workspace" as a valid empty configuration.

### 6. Ship **one pure default implementation** (Design Q: interfaces only vs defaults?)

`EmptyOperationalWorkspaceDefinitionReader : IOperationalWorkspaceDefinitionReader` — `Read` returns `null` for every workspace id. Stateless, no ctor deps, no I/O.

**Rationale (mirrors slice-036 `EmptyGovernancePolicyResolver`):** Proves the seam composes end-to-end without test-only fakes; establishes safe baseline until persistence-backed adapters exist.

**Alternative considered (rejected):** Interfaces only — leaves seam unproven; slice-031 and slice-036 justify pure defaults.

### 7. **No repository abstraction** in this slice

Repository interfaces (`IOperationalWorkspaceRepository`, `IOperationalDefinitionStore`, etc.) are **deferred** to a future persistence/infrastructure slice — same rationale as slice-036 Decision 7.

### 8. **No `AIX.Operational.Contracts`**

No passive DTO/contract project is created. `AIX.Operational` continues to reference `AIX.SharedKernel` only. No cross-BC references (Design Q: cross-BC allowed? **No.** Design Q: SharedKernel-only? **Yes.**)

### 9. **No MediatR / application services / handlers / commands**

No commands, queries, handlers, validators beyond passive request-shape guidance, or orchestration services. Deliverable is **application read model + port interface + pure default only** — all under `AIX.Operational.Application`.

### 10. Port naming: **`IOperationalWorkspaceDefinitionReader`** (not `Resolver`, `Provider`, or `Planner`)

- **`Reader`** — explicit read/composition semantics without implying scope resolution (`Resolver` — governance uses this for scope→policy-id mapping, a different concern), runtime supply (`Provider`), or execution planning (`Planner`).
- Prefixed with **`Operational`** and **`WorkspaceDefinition`** to distinguish from Security `WorkspaceId` / tenant isolation concepts.

### 11. Boundary tests extend `OperationalBoundaryTests` and add surface tests

Extend `OperationalBoundaryTests` to assert application types (`OperationalWorkspaceDefinition`, `IOperationalWorkspaceDefinitionReader`, `EmptyOperationalWorkspaceDefinitionReader`) live in `AIX.Operational.Application` within the `AIX.Operational` assembly, and that **no new domain type** is introduced by this slice — existing domain types remain under `AIX.Operational.Domain` unchanged. Add surface tests asserting:

- `IOperationalWorkspaceDefinitionReader` exposes only `Read(OperationalWorkspaceId)` returning `OperationalWorkspaceDefinition?`.
- No forbidden member names on port surfaces: `Save`, `Load`, `Persist`, `Repository`, `Store`, `Publish`, `Enqueue`, `Dispatch`, `Outbox`, `Bus`, `Execute`, `Evaluate`, `Apply`, `Query`, `Process`, `Plan`, `Worker`, `Job`, `Handler`, `Command`, `Search`, `Match`, `Rank`, `Score`, `Render`, `Dashboard`, etc.
- Port referenced types do not include forbidden BC namespace prefixes.
- No repository/store/planner/provider port exists in the assembly.

## Risks / Trade-offs

| Risk | Mitigation |
|------|------------|
| Reader implies persistence (`LoadWorkspace`, `GetFromStore`) | Strict naming (`Read`); boundary tests forbid repository/persistence vocabulary |
| `null` return ambiguous (not found vs. error) | Document as "no definition available"; persistence slice may introduce richer semantics behind the same port or a successor |
| Composition type skips workspace-id consistency checks | Acceptable for MVP read model; persistence/orchestration adapters enforce consistency when storing |
| Single port too coarse for future partial reads | Acceptable trade-off for Wave 7; split only when a concrete consumer need is justified |
| Empty reader hides misconfiguration | Safe-by-default; explicit `null` is observable; future adapters return real compositions |
| Accidental runtime/planner port creep | Explicitly deferred in proposal, design, and spec; forbidden vocabulary in boundary tests |

## Migration Plan

Not applicable — greenfield application layer inside an existing assembly. Apply phase adds files only; no data migration, no breaking API changes (no public API exists yet).

## Open Questions

- _(none blocking proposal)_ — Future persistence slice will choose storage schema, whether the reader filters disabled/archived definitions, and whether workspace-id consistency across child entities is enforced at store or read time.
