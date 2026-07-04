# Wave 7 Review — Operational UX Foundation

**Date:** 2026-07-04
**Scope:** Slices 037–041 (operational workspace model, operational widget definition model, operational queue model, bulk operation intent model, operational UX application ports). Slices 021 and 026 assessed for defer/continue only — not implemented.
**Reviewer role:** Architectural / domain + application review (no implementation; no production code, tests, OpenSpec changes, or specs modified; nothing archived).
**Prerequisite review:** Wave 6 Governance MVP **PASS WITH NOTES** (2026-07-03 — `docs/reviews/wave-6-governance-mvp-review.md`). Post-Wave 6 cleanup **closed** (`docs/reviews/post-wave-6-technical-debt-review.md`, commit 126084d).

---

## 1. Executive verdict

**PASS WITH NOTES.**

Wave 7 achieved its intended **Operational UX Foundation** without violating architectural guardrails. It introduced a new `AIX.Operational` bounded context with pure declarative domain models for workspaces, widget definitions, queues, and bulk-operation intent, plus a minimal application read seam — all without persistence, APIs, UI, runtime execution, or cross-BC coupling.

The verdict is **PASS WITH NOTES** rather than a clean PASS because the notes below are deliberate design choices and light housekeeping items that future waves must respect. None require Wave 7 rework.

**Recommended notes (non-blocking):**

1. **Opaque scope/criteria strings** intentionally defer Search and Security integration; future adapter waves must map `SearchCriteria`, `AccessContext`, and document identities at the application/infrastructure boundary — not by widening domain types in `AIX.Operational`.
2. **`EmptyOperationalWorkspaceDefinitionReader` returns `null` for every workspace** — a correct safe baseline until persistence-backed adapters exist; consumers must not assume definitions are materialized today.
3. **`OperationalWorkspaceDefinition` composes domain types in the Application layer** — intentional; it is a passive read model, not a domain aggregate.
4. **Backlog folder `ai/backlog/mvp/wave-7-operational-ux/` not yet created** — slice registry and control docs are current; optional hygiene for consistency with prior waves.

---

## 2. Scope reviewed

| Slice | Commit | Theme | Status |
|-------|--------|-------|--------|
| slice-037-operational-workspace-model | `76bf3a6` | `OperationalWorkspace` + supporting value objects and `OperationalErrors` | Done — synced/archived/committed |
| slice-038-operational-widget-definition-model | `919a433` | `OperationalWidgetDefinition` + closed-vocabulary `OperationalWidgetType` | Done — synced/archived/committed |
| slice-039-operational-queue-model | `f43929b` | `OperationalQueue` + declarative `OperationalQueuePriorityIntent` | Done — synced/archived/committed |
| slice-040-bulk-operation-intent-model | `56e372c` | `BulkOperationIntent` + safety and grouping intent value objects | Done — synced/archived/committed |
| slice-041-operational-ux-application-ports | `9586cef` | `OperationalWorkspaceDefinition`, `IOperationalWorkspaceDefinitionReader`, `EmptyOperationalWorkspaceDefinitionReader` | Done — synced/archived/committed |
| Post-commit control docs | `f03458c` | Context/backlog alignment after slice-041 | Done |

**Planning anchor:** `ai/planning/wave-7-operational-ux-foundation.md` (commit `a8bba93`).

**Canonical specs (synced):**

- `openspec/specs/operational-workspace-model/spec.md`
- `openspec/specs/operational-widget-definition-model/spec.md`
- `openspec/specs/operational-queue-model/spec.md`
- `openspec/specs/bulk-operation-intent-model/spec.md`
- `openspec/specs/operational-ux-application-ports/spec.md`

**Archived changes:** `openspec/changes/archive/2026-07-04-slice-037-operational-workspace-model/` through `openspec/changes/archive/2026-07-04-slice-041-operational-ux-application-ports/`.

---

## 3. Architecture assessment

### Bounded context isolation

| Area | Assessment |
|------|------------|
| New BC `AIX.Operational` | **Correct** — created once by slice-037; no duplicate project |
| Production references | **Correct** — `AIX.SharedKernel` only (`AIX.Operational.csproj`) |
| `AIX.Operational.Contracts` | **Absent** — no project in solution; asserted by `OperationalBoundaryTests` |
| Cross-BC domain references | **None** — Documents, Metadata, Search, Security, Governance, Workflow all forbidden and test-guarded |
| Test project references | **Correct** — `AIX.Operational.Tests` references `AIX.Operational` + test packages only |

The csproj declares exactly the one intended reference:

```9:11:backend/src/AIX.Operational/AIX.Operational.csproj
  <ItemGroup>
    <ProjectReference Include="..\AIX.SharedKernel\AIX.SharedKernel.csproj" />
  </ItemGroup>
```

Isolation is regression-guarded over the live assembly graph:

```83:100:backend/tests/AIX.Operational.Tests/OperationalBoundaryTests.cs
    public void operational_references_sharedkernel_only()
    {
        var assembly = typeof(OperationalWorkspace).Assembly;
        var referencedNames = assembly.GetReferencedAssemblies().Select(a => a.Name).ToList();

        assembly.GetName().Name.Should().Be("AIX.Operational");
        referencedNames.Should().Contain("AIX.SharedKernel");
        referencedNames.Should().NotContain("AIX.Documents");
        // ... Documents.Contracts, Metadata, Search, Security, Governance, Workflow all forbidden
    }
```

### Domain purity

All slice-037–040 types live under `AIX.Operational.Domain`. Factories return `Result<T>` for expected-invalid input; null references throw as programming errors. Models validate **structural well-formedness only** — no existence checks, no registry lookups, no cross-entity consistency validation, no mutators, no lifecycle transitions, no domain events, no clocks.

`OperationalWorkspace` exemplifies the pattern:

```38:56:backend/src/AIX.Operational/Domain/OperationalWorkspace.cs
    public static Result<OperationalWorkspace> Create(
        OperationalWorkspaceId id,
        OperationalWorkspaceName name,
        OperationalWorkspacePurpose purpose,
        OperationalWorkspaceScope scope)
    {
        ArgumentNullException.ThrowIfNull(id);
        // ...
        if (id.Value == Guid.Empty)
        {
            return Result<OperationalWorkspace>.Failure(OperationalErrors.WorkspaceIdRequired);
        }

        return Result<OperationalWorkspace>.Success(
            new OperationalWorkspace(id, name, purpose, scope));
    }
```

### Application layer boundary

Slice-041 added `AIX.Operational.Application` with three types only:

| Type | Role |
|------|------|
| `OperationalWorkspaceDefinition` | Passive application read model (not a domain type) |
| `IOperationalWorkspaceDefinitionReader` | Sync read seam: `OperationalWorkspaceId` → `OperationalWorkspaceDefinition?` |
| `EmptyOperationalWorkspaceDefinitionReader` | Pure default: returns `null` for every workspace |

Domain/application layering is asserted:

```49:64:backend/tests/AIX.Operational.Tests/OperationalBoundaryTests.cs
    public void operational_application_port_types_live_in_the_operational_application_layer()
    {
        var types = new[]
        {
            typeof(OperationalWorkspaceDefinition),
            typeof(IOperationalWorkspaceDefinitionReader),
            typeof(EmptyOperationalWorkspaceDefinitionReader)
        };
        // ... all in AIX.Operational.Application
    }
```

Slice-041 did not add new domain types:

```67:79:backend/tests/AIX.Operational.Tests/OperationalBoundaryTests.cs
    public void slice_041_did_not_introduce_new_domain_types()
    {
        typeof(OperationalWorkspaceDefinition).Namespace.Should().NotBe("AIX.Operational.Domain");
        // ... domain public type count remains 24; OperationalWorkspaceDefinition not in Domain
    }
```

### Cross-BC references, persistence, API, UI, runtime leakage

| Concern | Finding |
|---------|---------|
| Cross-BC domain/contract references | **None** in production assembly |
| Persistence / EF Core / repositories | **None** — no `DbContext`, `Repository`, `Persist`, `Save`, `Load` members |
| APIs / controllers | **None** |
| MediatR / handlers / commands | **None** |
| DI registration | **None** |
| Infrastructure folder | **None** |
| UI / renderer | **None** — forbidden member guards on workspace, widget, queue, bulk types |
| Runtime execution | **None** — no processors, workers, executors, schedulers |
| Search matching/scoring/ranking | **None** — no `SearchCriteria` surface on queue or bulk types |
| Event bus / outbox | **None** |

Grep over `backend/src/AIX.Operational` finds no `MediatR`, `DbContext`, `EFCore`, `Controller`, or `Infrastructure` identifiers.

### Architecture decisions

| Decision | Rationale |
|----------|-----------|
| New `AIX.Operational` BC (not Search/Security/Governance/Metadata) | Operational work surfaces are a distinct capability domain; avoids conflating with Security `WorkspaceId` or Workflow |
| `AIX.Operational` references `AIX.SharedKernel` only | Preserves BC isolation; no premature cross-BC bridges |
| No `AIX.Operational.Contracts` | No passive contract consumer justified yet; vocabulary is internal |
| Opaque scope strings for workspace, queue, widget config, bulk target | Avoids pulling Search runtime or slice-026 forward; adapters map at future boundaries |
| Same-BC `OperationalWorkspaceId` references on child entities | Structural binding without existence checks |
| No widget↔queue or bulk↔queue typed coupling | Composition deferred to application read model or future layers |
| Single composed reader port (not separate widget/queue/bulk readers) | Minimal seam; lookup of related entities stays adapter detail |
| Null-return default reader | Safe baseline matching Governance `EmptyGovernancePolicyResolver` precedent |

---

## 4. Domain model assessment

### OperationalWorkspace (slice-037)

| Aspect | Assessment |
|--------|------------|
| Identity | `OperationalWorkspaceId` (`StronglyTypedId<Guid>` + `New()`) |
| Value objects | `OperationalWorkspaceName` (max 200), `OperationalWorkspacePurpose` (max 500), opaque `OperationalWorkspaceScope` (max 500) |
| Factory | `Result<OperationalWorkspace> Create(...)` composes pre-validated parts |
| Errors | `OperationalErrors` catalog (`Operational.Workspace.*`) |
| Deferred | UI, persistence, Security `WorkspaceId`/`TenantId`/`AccessContext`, uniqueness enforcement |

**Verdict:** Sound declarative work-surface model. Opaque scope correctly distinguishes operational workspace from Security tenant/workspace isolation.

### OperationalWidgetDefinition (slice-038)

| Aspect | Assessment |
|--------|------------|
| Binding | `OperationalWorkspaceId` (same BC; no existence check) |
| Intent type | Closed vocabulary: `summary`, `list`, `action-set` |
| Configuration | Opaque `OperationalWidgetConfiguration` (max 4000) — no Metadata/renderer coupling |
| Errors | `Operational.Widget.*` extensions to `OperationalErrors` |

**Verdict:** Sound declarative intent surface. Naming avoids UI framework terms; configuration stays opaque.

### OperationalQueue (slice-039)

| Aspect | Assessment |
|--------|------------|
| Binding | `OperationalWorkspaceId` (same BC; no existence check) |
| Kind | Closed vocabulary: `inbox`, `review`, `triage` — assessment intent only, not automatic triage |
| Scope | Opaque `OperationalQueueScope` (max 4000) — no `SearchCriteria`, no member collections |
| Priority | `OperationalQueuePriorityIntent` — positive rank; lower = higher intent; declarative only |
| Coupling | No `OperationalWidgetDefinition` reference |

**Verdict:** Sound declarative work-intent grouping. The queue model describes *what work belongs*, not *how it is processed*. Boundary tests explicitly reject search-criteria and membership-collection surfaces.

### BulkOperationIntent (slice-040)

| Aspect | Assessment |
|--------|------------|
| Binding | `OperationalWorkspaceId` (same BC; no existence check) |
| Kind | Closed vocabulary: `assign`, `classify`, `tag`, `annotate` |
| Target | Opaque `BulkOperationTargetScope` (max 4000) — no live target enumeration |
| Grouping | `explicit-selection`, `scope-match`, `queue-context` — no typed `OperationalQueueId` |
| Safety | `BulkOperationSafetyIntent` — `MaxTargetCount >= 1`, `RequiresConfirmation`, `RequiresPreview`; declarative only |
| Reason | Optional `BulkOperationReason` (max 500) |
| Lifecycle | No status, timestamps, or transition methods |

**Verdict:** Sound declarative batch-action intent. Safety boundaries are modeled as intent flags, not enforced workflows.

### OperationalWorkspaceDefinition — application read model, not domain type

`OperationalWorkspaceDefinition` lives in `AIX.Operational.Application`. It composes one `OperationalWorkspace` with read-only collections of `OperationalWidgetDefinition`, `OperationalQueue`, and `BulkOperationIntent`. It performs defensive copies, exposes no I/O or mutation, and does not validate cross-entity workspace-id consistency.

```40:56:backend/src/AIX.Operational/Application/OperationalWorkspaceDefinition.cs
    public static OperationalWorkspaceDefinition Create(
        OperationalWorkspace workspace,
        IEnumerable<OperationalWidgetDefinition> widgets,
        IEnumerable<OperationalQueue> queues,
        IEnumerable<BulkOperationIntent> bulkOperationIntents)
    {
        ArgumentNullException.ThrowIfNull(workspace);
        // ...
        return new OperationalWorkspaceDefinition(
            workspace,
            widgets.ToList().AsReadOnly(),
            queues.ToList().AsReadOnly(),
            bulkOperationIntents.ToList().AsReadOnly());
    }
```

**Verdict:** Correct placement. Composition belongs in Application, not Domain — consistent with the slice-041 spec and Wave 6 application-port precedent.

---

## 5. Application port assessment

### IOperationalWorkspaceDefinitionReader

The port exposes a single synchronous method:

```10:17:backend/src/AIX.Operational/Application/IOperationalWorkspaceDefinitionReader.cs
public interface IOperationalWorkspaceDefinitionReader
{
    OperationalWorkspaceDefinition? Read(OperationalWorkspaceId workspaceId);
}
```

Surface tests confirm:

- Only `Read(OperationalWorkspaceId) → OperationalWorkspaceDefinition?`
- No forbidden members (`Save`, `Load`, `Persist`, `Execute`, `Plan`, `Process`, `Repository`, `Store`, `Search`, `Match`, etc.)
- No write/define, repository/store, separate widget/queue/bulk reader, provider, planner, or processor ports

### EmptyOperationalWorkspaceDefinitionReader

```10:18:backend/src/AIX.Operational/Application/EmptyOperationalWorkspaceDefinitionReader.cs
public sealed class EmptyOperationalWorkspaceDefinitionReader : IOperationalWorkspaceDefinitionReader
{
    public OperationalWorkspaceDefinition? Read(OperationalWorkspaceId workspaceId)
    {
        ArgumentNullException.ThrowIfNull(workspaceId);
        return null;
    }
}
```

**Sync/null-return decision:** Returning `null` when no definition is available (rather than throwing or returning an empty shell) is the correct contract for a read seam without persistence. Unavailability is not a programming error; a null workspace-id reference is. This mirrors the Governance resolver returning an empty collection rather than fabricating policies.

### No repository/store/provider/planner/handler/command drift

`OperationalApplicationPortSurfaceTests` asserts:

- No `Registrar`/`Writer`/`Definer` ports
- No `Repository`/`Store` ports
- No reader ports other than `IOperationalWorkspaceDefinitionReader`
- No `Provider`/`Planner`/`Processor`/`Worker` ports

**Verdict:** Application seam is minimal, pure, and correctly scoped. No drift toward runtime or persistence abstractions.

---

## 6. Tests and verification

### Test counts (confirmed at review time)

| Check | Result |
|-------|--------|
| `AIX.Operational.Tests` | **238 passed / 0 failed** |
| Full backend solution (`dotnet test AIX.sln`) | **755 passed / 0 failed** |
| `openspec validate --all` | **23 passed / 0 failed** |
| Active OpenSpec changes | **None** |
| Working tree | Clean after post-commit docs (`f03458c`) |

### Test coverage by slice

| Slice | Test files / themes |
|-------|---------------------|
| 037 | `OperationalWorkspaceIdTests`, value-object tests, `OperationalWorkspaceTests`, `OperationalBoundaryTests` (initial) |
| 038 | Widget id/value-object/`OperationalWidgetDefinitionTests`; boundary tests extended |
| 039 | Queue id/value-object/`OperationalQueueTests`; widget decoupling; search/membership surface guards |
| 040 | Bulk intent id/value-object/`BulkOperationIntentTests`; widget/queue decoupling; target-collection guards |
| 041 | `OperationalWorkspaceDefinitionTests`, `EmptyOperationalWorkspaceDefinitionReaderTests`, `OperationalApplicationPortSurfaceTests`; boundary tests extended for Application layer |

### Boundary and surface tests

`OperationalBoundaryTests` (18 facts) guards:

- Domain types in `AIX.Operational.Domain`; application types in `AIX.Operational.Application`
- SharedKernel-only production references
- Test project references Operational only
- No `AIX.Operational.Contracts` in solution
- Forbidden UI/persistence/execution member names per concept area
- Forbidden BC namespace references via type graph traversal
- Queue/widget and bulk/widget/queue decoupling
- No `SearchCriteria`/membership/target-collection surfaces

`OperationalApplicationPortSurfaceTests` (7 facts) guards the reader port contract and absence of drift ports.

> Note: Reflection-based boundary/surface tests continue the pattern established in Waves 4–6. This is consistent and effective; a periodic maintainability review remains optional hygiene, not a Wave 7 defect.

---

## 7. Guardrails confirmed

The following were explicitly verified absent from `AIX.Operational` production code and guarded by tests:

| Guardrail | Confirmed |
|-----------|-----------|
| No persistence | Yes |
| No EF Core | Yes |
| No APIs / controllers | Yes |
| No MediatR | Yes |
| No DI registration | Yes |
| No Infrastructure | Yes |
| No UI implementation | Yes |
| No runtime execution | Yes |
| No queue processors | Yes |
| No bulk operation execution | Yes |
| No search matching / scoring / ranking / evaluation | Yes |
| No runtime search | Yes |
| No event bus / outbox | Yes |
| No cross-BC domain references | Yes |
| No `AIX.Operational.Contracts` | Yes |

slice-021 and slice-026 were **not** reopened. No `SearchCriteria`, `DocumentId`, Security `WorkspaceId`, or Metadata layout types appear in the operational model.

---

## 8. Deferred items

The following remain correctly deferred and must not be assumed to exist:

| Item | Status |
|------|--------|
| slice-021 — capture context contract | **Deferred / Optional** — not pulled forward |
| slice-026 — search match evaluation policy | **Deferred / Optional** — not pulled forward |
| Runtime search | **Blocked** until explicitly planned (Security deferred ports, semantic discoverability, real authorization evaluator) |
| Persistence / EF Core / repositories | Future work |
| HTTP APIs / MediatR / DI / host wiring | Future work |
| UI / PrimeNG / Avalon / renderer runtime | Future work |
| Workspace definition persistence | Future work — reader port exists; default returns `null` |
| Operational UX rendering | Future work |
| Queue processors / background workers | Future work |
| Bulk operation execution / job lifecycle | Future work |
| `AIX.Operational.Contracts` | Not added unless a concrete cross-BC passive consumer is justified |

---

## 9. Risks / notes

All items are **non-blocking**; none requires Wave 7 rework.

1. **Application read model intentionally composes domain objects but stays in Application.** `OperationalWorkspaceDefinition` is the correct place for cross-entity snapshots. Future persistence adapters should hydrate this read model, not introduce a domain composition aggregate.

2. **Null-return reader is acceptable as safe baseline until persistence adapters exist.** Consumers of `IOperationalWorkspaceDefinitionReader` must treat `null` as "no definition available" and must not infer that operational UX is unmodeled — the domain vocabulary exists; only materialized snapshots are absent.

3. **The operational queue model is declarative, not runtime queue processing.** `OperationalQueueScope` is an opaque membership-intent string. Runtime waves must evaluate scope (potentially via Search adapters) outside the domain model.

4. **Bulk operation intent is declarative, not execution.** `BulkOperationSafetyIntent` flags (`RequiresConfirmation`, `RequiresPreview`) express intended boundaries only. No confirmation UI, preview generation, or dry-run logic exists.

5. **Opaque scopes defer Search and Security integration.** This was the planning decision (Path A from `docs/roadmap/wave-7-readiness-and-dependency-alignment.md`). When bridging becomes necessary, use application/infrastructure adapters — do not embed `SearchCriteria` or `AccessContext` into `AIX.Operational.Domain`.

6. **Optional backlog folder.** `ai/backlog/mvp/wave-7-operational-ux/` is noted as not yet created in the slice registry. Control docs (`ai/backlog/mvp/index.md`, `ai/context/current-state.md`, `ai/tasks/current-task.md`) are current.

---

## 10. Final recommendation

### Can Wave 7 be considered closed?

**Yes.** Wave 7 — Operational UX Foundation is architecturally sound and ready to close. All five planned slices (037–041) are synced, archived, and committed. The `AIX.Operational` bounded context delivers a stable declarative vocabulary and a minimal application read seam that future persistence, API, UI, and runtime waves can consume without retrofitting.

### Next correct action

1. **Treat Wave 7 as closed** following this review.
2. **Do not start a new implementation wave** unless explicitly requested and planned.
3. **Do not create a next-wave OpenSpec proposal** unless explicitly requested.
4. **Do not reopen slice-021 or slice-026** without explicit justification.
5. **Keep runtime search blocked** until semantic discoverability, deferred Security runtime ports, and a real authorization evaluator are explicitly planned.

When operational UX runtime is eventually scheduled, prerequisite foundation waves identified in readiness alignment remain separate concerns: Platform Runtime, Persistence, API/Runtime, UI/Renderer Foundation — none of which Wave 7 was intended to deliver.

### Verdict summary

| Dimension | Verdict |
|-----------|---------|
| `AIX.Operational` bounded-context integrity | **Healthy** — SharedKernel only; Domain/Application layering correct |
| Operational workspace model | **Sound** — pure declarative; opaque scope |
| Widget definition model | **Sound** — intent categories without rendering coupling |
| Queue model | **Sound** — declarative grouping; no processing |
| Bulk operation intent model | **Sound** — declarative intent with safety boundaries |
| Application ports | **Correct** — single read seam with null-return default |
| Forbidden cross-BC references | **None** — test-guarded |
| Premature runtime/infrastructure/persistence/API/UI | **None** |
| slice-021 / slice-026 deferral | **Correctly held** |
| OpenSpec / test health | **Green** — 23/23 specs; 755/755 solution; 238/238 operational |

**PASS WITH NOTES — Wave 7 Operational UX Foundation review complete.** No rework required.

---

## Appendix: validation commands

```bash
cd backend && dotnet test AIX.sln              # 755 passed / 0 failed
cd backend && dotnet test tests/AIX.Operational.Tests/AIX.Operational.Tests.csproj  # 238 passed / 0 failed
openspec validate --all                        # 23 passed / 0 failed
```

### Wave 7 commits

| Commit | Message |
|--------|---------|
| `76bf3a6` | feat(operational): add operational workspace model |
| `919a433` | feat(operational): add operational widget definition model |
| `f43929b` | feat(operational): add operational queue model |
| `56e372c` | feat(operational): add bulk operation intent model |
| `9586cef` | feat(operational): add operational UX application ports |
| `f03458c` | docs(context): close slice-041 post-commit state |

### Review inputs

- `backend/src/AIX.Operational/*` (Domain + Application), `AIX.Operational.csproj`, `AssemblyReference.cs`
- `backend/tests/AIX.Operational.Tests/*` (27 test files)
- `openspec/specs/operational-*/spec.md` (five canonical specs)
- `ai/planning/wave-7-operational-ux-foundation.md`
- `ai/backlog/mvp/index.md`, `ai/context/current-state.md`, `ai/context/memory.md`, `ai/tasks/current-task.md`
- `docs/reviews/wave-6-governance-mvp-review.md` (format precedent)
