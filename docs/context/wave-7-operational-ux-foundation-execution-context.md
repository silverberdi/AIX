# Wave 7 — Operational UX Foundation — Execution Handoff

**Created:** 2026-07-04  
**Purpose:** Hand off from Wave 7 planning acceptance to a new conversation dedicated to **executing Wave 7**.  
**Important:** Wave 7 is **already defined and accepted**. The next conversation must **not** re-decide Wave 7 scope or direction. It should begin execution with **slice-037 OpenSpec proposal** only — no code before an approved proposal.

---

## 1. Current project state

| Item | Value |
|------|--------|
| **Wave 6 — Governance MVP** | Complete and **CLOSED** |
| **Post-Wave 6 cleanup** | Complete and **CLOSED** |
| **Wave 7 planning** | **Accepted** — `ai/planning/wave-7-operational-ux-foundation.md` |
| **Wave 7 implementation** | **Not started** — no OpenSpec change, no slice files, no production code |
| **Working tree** | Clean |
| **Backend tests** | **516 passed / 0 failed** (`dotnet test backend/AIX.sln`) |
| **OpenSpec** | **18 passed / 0 failed** (`openspec validate --all`) |
| **Current focus** | Begin Wave 7 execution with slice-037 OpenSpec proposal |

### Recent commits (newest first)

| Commit | Message |
|--------|---------|
| `ef6d592` | docs(context): register planned wave 7 slices |
| `a8bba93` | docs(planning): define wave 7 operational UX foundation |
| `b2ffa68` | docs(roadmap): add wave 7 readiness alignment |
| `5b331be` | docs(context): add next-wave roadmap alignment handoff |
| `fdba17a` | docs(context): align post-wave-6 closure state |

### Completed waves (0–6)

Waves 0–6 are closed. The domain foundation stack:

```
AIX.SharedKernel
├── AIX.Documents (+ AIX.Documents.Contracts)
├── AIX.Metadata (+ AIX.Metadata.Contracts)
├── AIX.Search (+ AIX.Search.Contracts)
├── AIX.Security → SharedKernel + Search.Contracts (contract-only bridge)
└── AIX.Governance → SharedKernel only
```

**Deferred slices (do not pull forward):** slice-021 (capture context contract), slice-026 (search match/evaluation policy). **Runtime search remains blocked** until explicitly planned.

---

## 2. Wave 7 definition (accepted — do not re-decide)

**Wave 7 — Operational UX Foundation**

| Aspect | Definition |
|--------|------------|
| **Purpose** | Define the operational work surface model for SMEs — operational workspaces, operational widget definitions, operational queues, and bulk-operation intent — **without** persistence, APIs, UI screens, runtime execution, background processing, queue processors, search runtime, or adapters. |
| **Planning document** | `ai/planning/wave-7-operational-ux-foundation.md` |
| **Readiness alignment** | `docs/roadmap/wave-7-readiness-and-dependency-alignment.md` (Path A — domain/application-first foundation) |
| **Wave type** | Foundation wave — **not** UI/runtime implementation |

### Candidate bounded context

| Item | Value |
|------|--------|
| **Recommended** | `AIX.Operational` |
| **Approval** | Subject to approval in **slice-037 OpenSpec proposal** |
| **Do not assume** | The project exists — verify before creating |
| **Do not duplicate** | Bounded contexts — extend or create once only |
| **Do not place Wave 7 concepts in** | `AIX.Search`, `AIX.Security`, `AIX.Governance`, `AIX.Metadata`, `AIX.Documents`, or `AIX.Workflow` |

If `backend/src/AIX.Operational/` does not exist, slice-037 may create a **placeholder** project (references `AIX.SharedKernel` only; `AssemblyReference.cs` pattern) — mirroring Wave 5/6 placeholder extension precedent. **Do not add `AIX.Operational.Contracts`** unless a concrete cross-BC passive contract consumer is justified and approved.

### Architectural stance

| Roadmap term | What it is in Wave 7 | What it is NOT |
|--------------|----------------------|----------------|
| **Workspaces** | Declarative operational workspace model (purpose, scope, identity) | UI dashboards; Angular layout shells; tenant/workspace runtime mapping |
| **Widgets** | Declarative operational widget definitions (type, configuration, intent) | Angular components; PrimeNG widgets; runtime data binding |
| **Queues** | Declarative work-intent groupings (criteria/scope, priority) | Runtime queue processors; background workers; search execution |
| **Bulk Operations** | Declarative bulk-operation intent (target, action, safety policy) | Executed jobs; scheduled tasks; document mutations; event-driven orchestration |

**The model describes intent, configuration, and scope — not runtime behavior.**

---

## 3. Candidate slices (037–041)

All slices are **Planned** in `ai/backlog/mvp/index.md`. **None are Done.** Execute in order; do not skip ahead.

### slice-037 — Operational workspace model *(first — start here)*

| Field | Value |
|-------|--------|
| **ID** | `slice-037-operational-workspace-model` |
| **Purpose** | Define `OperationalWorkspace` and supporting value objects |
| **Likely concepts** | `OperationalWorkspace`, `OperationalWorkspaceId`, `OperationalWorkspaceName`, `OperationalWorkspacePurpose`, `OperationalWorkspaceScope` |
| **In scope** | Pure domain; `AIX.SharedKernel` only; strongly-typed IDs; `Result`-returning factories; dedicated error catalog; structural invariant validation |
| **Out of scope** | UI layout; persistence; authorization/runtime resolution; cross-BC domain references |
| **Dependencies** | `AIX.SharedKernel` only |
| **BC placement** | Subject to approval in this slice's OpenSpec proposal |

### slice-038 — Operational widget definition model

| Field | Value |
|-------|--------|
| **ID** | `slice-038-operational-widget-definition-model` |
| **Purpose** | Define declarative operational widget definitions |
| **Likely concepts** | `OperationalWidgetDefinition`, `OperationalWidgetId`, `OperationalWidgetType`, `OperationalWidgetConfiguration` |
| **Out of scope** | Rendering; PrimeNG/Avalon; runtime data loading; Angular component mapping |
| **Dependencies** | slice-037 |

### slice-039 — Operational queue model

| Field | Value |
|-------|--------|
| **ID** | `slice-039-operational-queue-model` |
| **Purpose** | Define operational queues as declarative work-intent groupings |
| **Likely concepts** | `OperationalQueue`, `OperationalQueueId`, `OperationalQueueName`, `OperationalQueueCriteria` or `OperationalQueueScope`, `OperationalQueuePriority` |
| **Out of scope** | Queue processors; background workers; runtime search; pulling slice-026 forward |
| **Dependencies** | slice-037 |

### slice-040 — Bulk operation intent model

| Field | Value |
|-------|--------|
| **ID** | `slice-040-bulk-operation-intent-model` |
| **Purpose** | Define bulk-operation intent and safety policy |
| **Likely concepts** | `BulkOperationIntent`, `BulkOperationId`, `BulkOperationTarget`, `BulkOperationAction`, `BulkOperationSafetyPolicy` |
| **Out of scope** | Execution; jobs; document mutation; event bus/outbox |
| **Dependencies** | slice-037 |

### slice-041 — Operational UX application ports *(optional / last)*

| Field | Value |
|-------|--------|
| **ID** | `slice-041-operational-ux-application-ports` |
| **Purpose** | Define minimal application seams — **only if justified** after slices 037–040 |
| **Potential ports** | `IOperationalWorkspaceResolver`, `IOperationalQueueProvider`, `IBulkOperationPlanner` |
| **Out of scope** | Repositories; runtime services; EF Core; HTTP APIs; MediatR; DI; Infrastructure; I/O implementations |
| **Dependencies** | slice-037–040 |
| **Decision gate** | Include only if slices 037–040 establish a genuine seam need |

### Recommended order

```
slice-037  →  slice-038  →  slice-039  →  slice-040  →  slice-041 (optional)
operational    operational     operational     bulk operation    operational UX
workspace      widget          queue           intent model      application
model          definition      model                             ports (if justified)
               model
```

---

## 4. Guardrails (locked for all Wave 7 work)

### Workflow

- **No implementation without approved OpenSpec proposal.**
- **Start with slice-037 proposal only.**
- Do not implement code before proposal/tasks/spec are reviewed.
- Do not mark any Wave 7 slice as **Done** without DoD verification.
- Do not create OpenSpec specs directly without proposal flow.
- Do not archive anything until a slice is complete and approved for archive/sync.
- Do not reopen slice-021 or slice-026 by default.
- Move to slice-038 **only after** slice-037 is closed.

### Explicit exclusions

| Category | Excluded |
|----------|----------|
| **Persistence** | EF Core; repositories; durable storage |
| **APIs / host** | HTTP controllers/endpoints; MediatR; DI registration |
| **Infrastructure** | Background workers; queue processors; event bus/outbox |
| **UI** | Angular; PrimeNG/Avalon; dashboards; renderer runtime |
| **Execution** | Bulk operation execution; job scheduling; document mutation; governance/retention execution |
| **Search runtime** | Search matching/scoring/ranking/evaluation; query execution; indexing |
| **Security runtime** | Real authorization adapters; `ICurrentPrincipalAccessor`; `ISearchDiscoverabilityFilter` |
| **Audit runtime** | Audit persistence/emission |
| **Cross-BC** | Domain references to other BCs (default: `AIX.SharedKernel` only) |

### Naming discipline

- Use **"operational"** prefix on domain types to distinguish from Security `WorkspaceId` (tenant isolation) and Metadata layout concepts.
- Avoid UI-specific naming (`Dashboard`, `Component`, `Screen`) in domain types.
- Avoid execution-oriented naming (`Processor`, `Executor`, `Job`, `Worker`) in domain types.

### Open questions (resolve in slice OpenSpec proposals)

| # | Question | Safest default |
|---|----------|----------------|
| 1 | Bounded context name? | `AIX.Operational` — decide in slice-037 |
| 2 | Queue criteria: `SearchCriteria` or opaque? | Opaque |
| 3 | Workspace scope: Security types or opaque? | Opaque |
| 4 | Widgets: reference renderer/layout metadata? | Independent |
| 5 | Bulk targets: Documents/Search projections or opaque? | Opaque |
| 6 | Include slice-041 in Wave 7? | Only if justified after 037–040 |

---

## 5. Documents the next conversation must read

Read these **before** starting slice-037:

| Priority | File | Why |
|----------|------|-----|
| 1 | `docs/context/wave-7-operational-ux-foundation-execution-context.md` | This handoff — execution scope and guardrails |
| 2 | `ai/context/memory.md` | Operational memory — stage, stack, implementation reality |
| 3 | `ai/context/current-state.md` | Execution health, wave progress, blockers |
| 4 | `ai/tasks/current-task.md` | Current task focus |
| 5 | `ai/backlog/mvp/index.md` | Canonical slice registry (037–041 Planned) |
| 6 | `ai/planning/wave-7-operational-ux-foundation.md` | Full Wave 7 planning definition |
| 7 | `docs/roadmap/wave-7-readiness-and-dependency-alignment.md` | Path A rationale; dependency context |

**Supplementary (as needed during slice work):**

- `docs/roadmap/aix-mvp-sequencing.md` — Wave 7 in official sequence
- `docs/roadmap/aix-mvp-capability-board.md` — Workspaces, Widgets, Queues, Bulk Operations
- `ai/planning/wave-6-governance-mvp.md` — Recent wave delivery pattern precedent
- `ai/planning/wave-5-security-runtime-foundation.md` — Domain-first wave precedent
- `docs/context/next-wave-roadmap-alignment-context.md` — Prior handoff context

---

## 6. Execution approach

Follow this sequence in the execution conversation:

1. **Validate current repo state**
   - `git status --short`
   - `openspec validate --all`
2. **Start slice-037 only** — do not begin slice-038 or later.
3. **Create an OpenSpec change** for `slice-037-operational-workspace-model`.
4. **Define proposal / tasks / spec** for slice-037 (including BC placement decision).
5. **Review proposal before implementation** — get explicit approval.
6. **Only after approval**, implement the slice (domain model, tests, boundary tests).
7. **Run verification**
   - `dotnet test backend/AIX.sln`
   - `openspec validate --all`
8. **Archive/sync slice** after completion (OpenSpec workflow).
9. **Commit** with appropriate message.
10. **Move to slice-038** only after slice-037 is fully closed.

### slice-037 OpenSpec change checklist

- [ ] Confirm `backend/src/AIX.Operational/` existence (create placeholder if approved and missing)
- [ ] Decide BC name in proposal (`AIX.Operational` recommended)
- [ ] Define domain types and error catalog in spec
- [ ] Define tasks with clear DoD
- [ ] Explicitly list out-of-scope items (persistence, UI, cross-BC, etc.)
- [ ] Plan boundary/forbidden-reference tests (Wave 4/5/6 pattern)
- [ ] **Do not implement code until proposal is reviewed and approved**

---

## 7. Pattern alignment (Waves 4–6 precedent)

| Principle | Wave 7 application |
|-----------|-------------------|
| Domain-first | All concepts in dedicated BC as pure models |
| Application ports only when needed | slice-041 optional; ports express seams, not I/O |
| No infrastructure until later | No EF, APIs, DI, messaging, or workers |
| No cross-BC references unless justified | Prefer opaque references over `SearchCriteria`, `AccessContext`, `DocumentId`, etc. |
| Extend or create BC deliberately | BC name and project creation subject to slice-037 approval |
| Contracts passive if introduced | `AIX.Operational.Contracts` only if cross-BC consumer justified |
| Boundary tests | Replicate forbidden-reference test pattern for `AIX.Operational` |

---

## 8. Expected Wave 7 outcomes (end state)

By end of Wave 7 (slices 037–040, plus optional 041):

| Outcome | Description |
|---------|-------------|
| Stable Operational UX Foundation model | Tested domain vocabulary in `AIX.Operational` |
| Workspaces defined | `OperationalWorkspace` and supporting types |
| Widgets defined | `OperationalWidgetDefinition` without rendering coupling |
| Queues defined | `OperationalQueue` without processors or search execution |
| Bulk intent defined | `BulkOperationIntent` with safety boundaries, without execution |
| Optional application seams | If slice-041 included, ports with test-only fakes |
| No runtime implementation | Zero persistence, APIs, UI, workers, or search execution |

---

## 9. Ready-to-paste opening prompt

Copy everything below into a new conversation:

---

Vamos a ejecutar Wave 7 — Operational UX Foundation de AIX. Wave 7 ya está definida y registrada; no necesitamos redefinirla. Usa como contexto principal docs/context/wave-7-operational-ux-foundation-execution-context.md y los documentos listados allí. Empezaremos únicamente con slice-037-operational-workspace-model. Primero valida el estado del repo y ayúdame a crear el OpenSpec proposal/tasks/spec para slice-037. No implementes código todavía.

---

*End of handoff document.*
