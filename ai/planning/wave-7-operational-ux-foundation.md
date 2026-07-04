# Wave 7 Planning — Operational UX Foundation

> **Planning snapshot.** Live execution status is in `ai/tasks/current-task.md` and `ai/backlog/mvp/index.md`. Do not infer current implementation status from this planning file alone.

**Status:** CLOSED / REVIEWED — slices 037–041 complete; historical planning artifact only.
**Wave 7 review:** `docs/reviews/wave-7-operational-ux-foundation-review.md` (commit bcab40a).
**Post-Wave 7 review:** `docs/reviews/post-wave-7-roadmap-context-review.md` (commit 9268999).
**Date:** 2026-07-04
**Roadmap anchor:** Wave 7 — Operational UX (`docs/roadmap/aix-mvp-sequencing.md`) — "Optimize operational workflows for SMEs."
**Prerequisite:** Wave 6 — Governance MVP **closed** (Wave 6 Review **PASS WITH NOTES** — `docs/reviews/wave-6-governance-mvp-review.md`). Post-Wave 6 cleanup **closed** (`docs/reviews/post-wave-6-technical-debt-review.md`, commit 126084d). Roadmap alignment **complete** (`docs/roadmap/wave-7-readiness-and-dependency-alignment.md`, commit b2ffa68).

**Planning decision:** Wave 7 is defined as **Operational UX Foundation** — a domain/application-first wave that models operational work surfaces without persistence, APIs, UI, or runtime execution. This document is **not** an OpenSpec change.

---

## 0. Where we are

Waves 0–6 are closed:

| Wave | Theme | Status |
|------|-------|--------|
| Wave 0 | Core Document | Closed |
| Wave 1 | Document Type System | Closed |
| Wave 2 | Metadata & Layouts | Closed |
| Wave 3 | Capture MVP | Closed |
| Wave 4 | Search MVP (Domain Foundation) | Closed |
| Wave 5 | Security / Runtime Foundation (Authorization MVP) | Closed |
| Wave 6 | Governance MVP | Closed |

Post-Wave 6 cleanup is **closed**. Roadmap alignment is **complete** (commit b2ffa68).

`slice-021-capture-context-contract` and `slice-026-search-match-evaluation-policy` remain **Deferred / Optional** and must not be pulled forward.

**Critical standing constraints carried into Wave 7:**

- *Runtime search must not be exposed* until semantic discoverability, deferred runtime ports, and a real authorization evaluator are explicitly planned.
- *Operational UX is declarative modeling only* in this wave — no execution, no persistence, no runtime wiring.
- *A dedicated operational bounded context* (`AIX.Operational` recommended) — not Search, Security, Governance, or Workflow.

---

## 1. Executive summary

Wave 7 remains **aligned with the roadmap's Operational UX direction** (`docs/roadmap/aix-mvp-capability-board.md`: Workspaces, Widgets, Queues, Bulk Operations). The readiness alignment (`docs/roadmap/wave-7-readiness-and-dependency-alignment.md`) established that full-stack Operational UX cannot be implemented safely today because persistence, Platform Runtime, APIs, UI foundation, renderer runtime, storage, and background processing do not yet exist.

**This wave is a foundation wave, not UI/runtime implementation.** It translates "Operational UX" into stable domain and selective application concepts — workspaces, operational widget definitions, operational queues, and bulk-operation intent — that later persistence, API, UI, and runtime waves can consume without retrofitting.

**It prepares concepts for future operational screens and workflows** while preserving the domain-first discipline that kept Waves 0–6 clean. No Angular screens, no PrimeNG/Avalon, no dashboards, no queue processors, no bulk job execution, and no runtime search.

**Confirmed project health at planning time:**

| Check | Status |
|-------|--------|
| Backend tests | **516 passed / 0 failed** |
| OpenSpec | **18 passed / 0 failed** |
| Working tree | Clean |
| Wave 6 — Governance MVP | Closed |
| Post-Wave 6 cleanup | Closed |
| Wave 7 | Closed / reviewed — executed as Operational UX Foundation only (Path A); slices 037–041 complete |

---

## 2. Goal

Model the **operational work surface** for SMEs as pure domain concepts:

1. **Operational workspaces** — declarative organizational units for operational work (not UI dashboards).
2. **Operational widget definitions** — declarative operational intent surfaces (not Angular components).
3. **Operational queues** — declarative work-intent groupings (not runtime processors).
4. **Bulk-operation intent** — declarative batch-action intent with safety boundaries (not executed jobs).

**Keep everything domain-first and runtime-free.** Follow the established pattern from Search (Wave 4), Security (Wave 5), and Governance (Wave 6):

- Pure domain models with `Result`-based validation and strongly-typed IDs.
- Application ports **only** when they define necessary seams (optional slice-041).
- No infrastructure, no cross-BC domain references unless explicitly justified and approved.
- Boundary tests guarding BC isolation.

**Provide application seams only if needed in the final slice.** slice-041 is optional and should be included only if slices 037–040 establish a genuine need for resolution/planning ports without implying repositories or runtime services.

---

## 3. Non-goals

The following are **explicitly excluded** from Wave 7:

| Category | Excluded |
|----------|----------|
| **UI** | Angular screens; PrimeNG/Avalon implementation; dashboards; renderer runtime |
| **Persistence** | EF Core; repositories; durable storage of workspaces, widgets, queues, or bulk jobs |
| **APIs / application host** | HTTP controllers/endpoints; MediatR; DI registration |
| **Infrastructure** | Background workers; queue processors; event bus/outbox |
| **Execution** | Bulk operation execution; job scheduling; document mutation; retention execution; governance policy execution |
| **Search runtime** | Runtime search execution; search matching/scoring/ranking/evaluation |
| **Storage runtime** | File upload pipeline runtime; storage provider adapters |
| **Security runtime** | Real authorization adapters; `ICurrentPrincipalAccessor`; `ISearchDiscoverabilityFilter` |
| **Audit runtime** | Audit persistence/emission |
| **Deferred slices** | Reopening slice-021 or slice-026 unless explicitly justified by a later slice |

Wave 7 does **not** deliver the prerequisite foundation waves identified in readiness alignment (Platform Runtime, Persistence, API/Runtime, UI/Renderer Foundation). Those remain separate future waves.

---

## 4. Architectural stance

This wave translates **"Operational UX"** into **domain/application foundations**, not user-facing features.

| Roadmap term | What it is in Wave 7 | What it is NOT |
|--------------|----------------------|----------------|
| **Workspaces** | Declarative operational workspace model (purpose, scope, identity) | UI dashboards; Angular layout shells; tenant/workspace runtime mapping |
| **Widgets** | Declarative operational widget definitions (type, configuration, intent) | Angular components; PrimeNG widgets; runtime data binding; dashboard layout engine |
| **Queues** | Declarative work-intent groupings (criteria/scope, priority) | Runtime queue processors; background workers; search execution |
| **Bulk Operations** | Declarative bulk-operation intent (target, action, safety policy) | Executed jobs; scheduled tasks; document mutations; event-driven orchestration |

**The model describes intent, configuration, and scope — not runtime behavior.**

### Pattern alignment (Waves 4–6)

| Principle | Wave 7 application |
|-----------|-------------------|
| Domain-first | All concepts live in a dedicated bounded context as pure models |
| Application ports only when needed | slice-041 optional; ports express seams, not I/O |
| No infrastructure until later | No EF, APIs, DI, messaging, or workers |
| No cross-BC references unless justified | Prefer opaque references over `SearchCriteria`, `AccessContext`, `DocumentId`, etc. |
| Extend or create BC deliberately | BC name and project creation subject to slice-037 approval |
| Contracts passive if introduced | `AIX.Operational.Contracts` only if a concrete cross-BC consumer is justified |

### Naming discipline

- Use **"operational"** prefix on domain types to distinguish from Security `WorkspaceId` (tenant isolation) and Metadata layout concepts.
- Avoid UI-specific naming (`Dashboard`, `Component`, `Screen`) in domain types.
- Avoid execution-oriented naming (`Processor`, `Executor`, `Job`, `Worker`) in domain types.

---

## 5. Candidate slices

> Naming/numbering continues the registry in `ai/backlog/mvp/index.md`. These are **candidates** — author OpenSpec proposals only after this planning document is accepted and BC placement is confirmed in slice-037.

### slice-037 — Operational workspace model

- **Purpose:** Define the operational workspace concept — a declarative organizational unit for SME operational work surfaces.
- **Potential concepts:** `OperationalWorkspace`, `OperationalWorkspaceId`, `OperationalWorkspaceName`, `OperationalWorkspacePurpose`, `OperationalWorkspaceScope`.
- **In scope:** Pure domain model in the approved bounded context; strongly-typed IDs per project convention; `Result`-returning factories; dedicated error catalog; validation of structural invariants (non-empty identity, meaningful name/purpose).
- **Explicitly out of scope:** UI layout; persistence; authorization/runtime resolution; tenant/workspace runtime mapping unless explicitly modeled as **opaque scope** (not `AIX.Security` `WorkspaceId` domain reference); cross-BC domain references.
- **Dependencies:** `AIX.SharedKernel` only.
- **BC placement:** **Subject to approval in this slice's OpenSpec proposal** — recommend new `AIX.Operational` (see §6).
- **Recommended order:** **1st.**

### slice-038 — Operational widget definition model

- **Purpose:** Define declarative operational widget definitions that describe operational intent, not rendering.
- **Potential concepts:** `OperationalWidgetDefinition`, `OperationalWidgetId`, `OperationalWidgetType`, `OperationalWidgetConfiguration`.
- **In scope:** Pure domain model; widget type vocabulary (operational intent categories — e.g. summary, list, action panel — without UI framework coupling); validated configuration value object (opaque structured configuration, not renderer bindings); `Result`-returning factories; error catalog extensions.
- **Explicitly out of scope:** Rendering; PrimeNG/Avalon; runtime data loading; dashboard layout engine; references to `AIX.Metadata.Contracts` layout types unless explicitly approved as passive opaque references; Angular component mapping.
- **Dependencies:** slice-037 (workspace model provides organizational context).
- **Recommended order:** **2nd.**

### slice-039 — Operational queue model

- **Purpose:** Define operational queues as declarative work-intent groupings — what work belongs in a queue, not how it is processed.
- **Potential concepts:** `OperationalQueue`, `OperationalQueueId`, `OperationalQueueName`, `OperationalQueueCriteria` or `OperationalQueueScope`, `OperationalQueuePriority`.
- **In scope:** Pure domain model; queue identity, name, scope/criteria (prefer **opaque** criteria over `SearchCriteria` — see open questions); priority as a domain value (not a runtime scheduling mechanism); `Result`-returning factories; error catalog extensions.
- **Explicitly out of scope:** Search execution; evaluation of `SearchCriteria` unless explicitly approved in OpenSpec; runtime search dependency; queue processors; background workers; cross-BC references to `AIX.Search` domain or contracts unless a passive contract dependency is explicitly justified and approved; pulling slice-026 forward.
- **Dependencies:** slice-037 (workspace scope); slice-038 optional (widgets may surface queue summaries later — not required for queue model).
- **Risks:** Accidentally modeling search execution or importing `SearchCriteria`. *Mitigation:* opaque scope/criteria; no search BC references; boundary tests.
- **Recommended order:** **3rd.**

### slice-040 — Bulk operation intent model

- **Purpose:** Define bulk-operation intent and safety boundaries — what a batch action intends to do, not how it executes.
- **Potential concepts:** `BulkOperationIntent`, `BulkOperationId`, `BulkOperationTarget`, `BulkOperationAction`, `BulkOperationSafetyPolicy`.
- **In scope:** Pure domain model; target as opaque reference or validated descriptor (not live document enumeration); action vocabulary (intent only — e.g. assign, tag, route — without execution); safety policy (e.g. max batch size, confirmation required, dry-run flag as declarative constraints); `Result`-returning factories; error catalog extensions.
- **Explicitly out of scope:** Operation execution; job scheduling; persisted job state; document mutation; event bus/outbox; background workers; storage provider calls; cross-BC domain references to `AIX.Documents` or `AIX.Search`.
- **Dependencies:** slice-037 (workspace scope); slice-039 optional (bulk ops may target queue contents conceptually — via opaque references only).
- **Recommended order:** **4th.**

### slice-041 — Operational UX application ports *(optional)*

- **Purpose:** Define minimal application seams for resolving operational UX definitions — only if justified after slices 037–040.
- **Potential ports:** `IOperationalWorkspaceResolver`, `IOperationalQueueProvider`, `IBulkOperationPlanner`.
- **In scope:** Port interfaces in `AIX.Operational/Application/` expressing **intent and resolution contracts only**; test-only fakes proving composition (slice-018 / slice-031 / slice-036 precedent); optional pure deterministic defaults (e.g. empty resolver) if explicitly justified.
- **Explicitly out of scope:** Repositories; runtime services; EF Core; HTTP APIs; MediatR; DI; Infrastructure; implementations that perform I/O; cross-BC domain references.
- **Dependencies:** slice-037–040.
- **Decision gate:** Include in Wave 7 only if slices 037–040 establish a genuine seam need. Otherwise defer to a later wave alongside persistence/runtime.
- **Recommended order:** **5th (last, if included).**

### Recommended Wave 7 order

```
slice-037  →  slice-038  →  slice-039  →  slice-040  →  slice-041 (optional)
operational    operational     operational     bulk operation    operational UX
workspace      widget          queue           intent model      application
model          definition      model                             ports (if justified)
               model
```

| Slice | Depends on | Priority |
|-------|------------|----------|
| slice-037-operational-workspace-model | SharedKernel | Core |
| slice-038-operational-widget-definition-model | 037 | Core |
| slice-039-operational-queue-model | 037 | Core |
| slice-040-bulk-operation-intent-model | 037 | Core |
| slice-041-operational-ux-application-ports | 037–040 | Optional / last |

---

## 6. Candidate bounded context / project strategy

### Analysis

Wave 7 concepts do **not** belong in existing bounded contexts:

| Existing BC | Why not |
|-------------|---------|
| `AIX.Search` | Search owns query intent and projections; operational queues/widgets are UX operational layer, not search domain |
| `AIX.Security` | Security owns access control; operational workspaces are work-surface organization, not authorization (Security already has `WorkspaceId` for tenant isolation — a different concept) |
| `AIX.Governance` | Governance owns policies, retention, audit; bulk operations are operational intent, not governance execution |
| `AIX.Metadata` | Metadata owns schemas and layouts; operational widgets are not renderer layout definitions |
| `AIX.Documents` | Documents owns document aggregate lifecycle; bulk intent is operational, not document domain |
| `AIX.Workflow` | Workflow System (approvals, tasks, transitions per capability map) is a **separate** future domain — do not conflate with operational work surfaces |

### Recommendation

**Create a new bounded context: `AIX.Operational`**

| Criterion | `AIX.Operational` | `AIX.Operations` | `AIX.OperationalUx` |
|-----------|-------------------|------------------|---------------------|
| Implies UI? | No | No (but "operations" can imply execution) | Yes — "Ux" suffix |
| Distinct from Workflow? | Yes | Yes | Yes |
| Aligns with roadmap "Operational UX"? | Yes (Operational) | Partial | Yes |
| Room for future runtime adapters? | Yes | Risky (sounds like runtime) | Sounds UI-coupled |

**Rationale for `AIX.Operational`:**

- Owns operational work-surface concepts without implying Angular, dashboards, or job execution.
- Aligns with roadmap language ("Operational UX", "Operational DMS" in product roadmap).
- Distinct from `AIX.Workflow` (approvals/tasks/transitions) and from Security `WorkspaceId` (tenant isolation).
- Follows the pattern of dedicated BCs for cross-cutting operational concerns (like `AIX.Search`, `AIX.Security`, `AIX.Governance`).

### Approval and duplication guard

- **BC name and project creation are subject to approval in the slice-037 OpenSpec proposal.**
- If `backend/src/AIX.Operational/` does not exist, slice-037 may create a **placeholder** project (references `AIX.SharedKernel` only; `AssemblyReference.cs` pattern) — mirroring Wave 5/6 placeholder extension precedent.
- **Do NOT duplicate** if a placeholder already exists under a different approved name.
- **Do NOT use `AIX.Workflow`** for Wave 7 concepts — Workflow is a separate capability domain.
- **`AIX.Operational.Contracts`** — do not add unless a concrete cross-BC passive contract consumer is justified and approved (same rule as Governance Wave 6).

---

## 7. Dependency analysis

### How Wave 7 relates to prior waves and future layers

| Layer / BC | Current state | Wave 7 relationship |
|------------|---------------|---------------------|
| **Metadata** | Schemas, layouts, renderer **contracts** (Wave 2) | Operational widgets are **independent** of renderer layout metadata unless open questions resolve otherwise; no Metadata BC changes in Wave 7 |
| **Search** | Domain foundation: `SearchCriteria`, `SavedSearch`, projections (Wave 4); **no runtime search** | Queue criteria may remain **opaque** to avoid pulling Search runtime or slice-026 forward; no Search BC changes |
| **Security** | Principal, `AccessContext`, authorization seam (Wave 5); **no runtime adapters** | Operational workspace scope may remain **opaque** rather than referencing `AccessContext`/`TenantId`/`WorkspaceId` domain types |
| **Governance** | Policy registry, retention, audit model, scope binding, ports (Wave 6); **no execution** | Bulk operations do not execute governance; future runtime may compose governance + operational intent |
| **Capture** | Domain capture flows (Wave 3) | No Capture BC changes; bulk capture runtime is a separate future concern |
| **Platform Runtime** | Not implemented | Wave 7 does not require it; future runtime resolves tenant/workspace context for operational surfaces |
| **Storage / Persistence** | Deferred | Wave 7 models are not persisted; future waves store workspace/widget/queue/bulk definitions |
| **UI / Renderer** | Contracts only (Wave 2); no PrimeNG/Avalon/runtime | Wave 7 prepares concepts that a future UI/Renderer wave will bind to components and layouts |

### Key clarifications

1. **Wave 7 can define operational UX concepts before runtime.** This is Path A from readiness alignment — the safest interpretation of Wave 7 given missing infrastructure.
2. **Runtime use of those concepts will still require later waves:** Persistence, Platform Runtime, API/Runtime, UI/Renderer Foundation, and eventually full-stack Operational UX implementation.
3. **Runtime search remains blocked** until explicitly planned (Security deferred ports, semantic discoverability, real authorization evaluator, governance runtime).
4. **slice-021** (capture context contract) and **slice-026** (search match/evaluation policy) remain **Deferred / Optional** — not pulled forward by Wave 7.

### Dependency diagram (conceptual)

```
Waves 0–3 (Document, Metadata, Capture)
         │
         ├── Wave 4 Search (domain) ──────────────┐
         ├── Wave 5 Security (domain + ports) ────┤
         └── Wave 6 Governance (domain + ports) ──┤
                                                  │
         Wave 7 Operational UX Foundation ◄────────┘
         (pure domain; optional ports)
                  │
                  ▼  (future — NOT Wave 7)
         ┌────────┴────────┬──────────────┬─────────────┐
         Platform Runtime   Persistence    API/Runtime   UI/Renderer
         Storage            Event bus      Search runtime  Full Operational UX
```

---

## 8. Guardrails

These remain in force for all Wave 7 work:

- **No implementation without OpenSpec proposal** — this planning document is not authorization to code.
- **No persistence** / EF Core / repositories / datastores.
- **No APIs** / controllers / HTTP endpoints.
- **No MediatR** / application-handler pipeline.
- **No DI** / host wiring / Infrastructure folder work.
- **No UI** — Angular, PrimeNG, Avalon, dashboards, renderer runtime.
- **No runtime execution** — queue processing, bulk job execution, document mutation, governance/retention execution.
- **No runtime search** — no search matching, scoring, ranking, evaluation, indexing, or query execution.
- **No background jobs** / queue processors / workers.
- **No event bus** / outbox / messaging.
- **No cross-BC domain references** — `AIX.Operational` references **`AIX.SharedKernel` only** by default; any cross-BC link must be contract-only, passive, reviewed, and test-guarded.
- **No reopening slice-021 or slice-026** by default.
- **No duplicate BC projects** — create `AIX.Operational` only once, subject to slice-037 approval; do not duplicate Search, Security, Governance, or Workflow.
- **Domain-first & `Result`-based** validation; strongly-typed IDs; pure models with no I/O.
- **Contracts remain passive** if introduced — data-only, dependency-free, behavior-free.
- **Boundary/forbidden-reference tests** — replicate Wave 4/5/6 pattern for `AIX.Operational`.

---

## 9. Expected outcomes

By end of Wave 7 (slices 037–040, plus optional 041):

| Outcome | Description |
|---------|-------------|
| **Stable Operational UX Foundation model** | A tested domain vocabulary for operational work surfaces exists in `AIX.Operational` |
| **Workspaces defined** | `OperationalWorkspace` and supporting types model declarative work-surface organization |
| **Widgets defined** | `OperationalWidgetDefinition` models operational intent without rendering coupling |
| **Queues defined** | `OperationalQueue` models work-intent groupings without processors or search execution |
| **Bulk intent defined** | `BulkOperationIntent` models batch-action intent with safety boundaries, without execution |
| **Optional application seams** | If slice-041 is included, ports express resolution/planning contracts with test-only fakes |
| **No runtime implementation** | Zero persistence, APIs, UI, workers, or search execution |
| **Future waves unblocked** | Persistence, API, UI/Renderer, and full Operational UX runtime waves can consume stable concepts |

---

## 10. Open questions

Resolve these during planning review or in individual slice OpenSpec proposals:

| # | Question | Options / notes |
|---|----------|-----------------|
| 1 | **What bounded context name should own Operational UX Foundation?** | **Recommended:** `AIX.Operational`. Alternatives: `AIX.Operations`, `AIX.OperationalUx`. **Not recommended:** `AIX.Workflow`. Final decision in slice-037 proposal. |
| 2 | **Should queue criteria reference `SearchCriteria` or remain opaque?** | Opaque scope/criteria is safest (avoids Search BC coupling and slice-026 pull-forward). `SearchCriteria` reference only if passive contract dependency is explicitly justified. |
| 3 | **Should operational workspace scope reference Security `AccessContext` / `TenantId` / `WorkspaceId`, or remain opaque?** | Opaque scope is safest (avoids Security BC coupling and confusion with Security `WorkspaceId`). Structured scope referencing Security types only if explicitly approved with boundary tests. |
| 4 | **Should widgets reference renderer/layout metadata or remain independent?** | Independent is safest for Wave 7. Passive opaque references to layout codes only if a concrete cross-BC need is justified — not `AIX.Metadata` domain types. |
| 5 | **Should bulk operation targets reference Documents/Search projections or remain opaque?** | Opaque target descriptors are safest. Document/search references deferred to runtime waves with passive contracts. |
| 6 | **Should slice-041 be included in Wave 7 or deferred?** | Include only if slices 037–040 establish genuine seam need. Defer if models are self-contained without resolution ports. |

---

## 11. Recommended next step

1. **Review this planning document** — confirm Wave 7 scope as Operational UX Foundation (Path A from readiness alignment).
2. **If approved**, update `ai/backlog/mvp/index.md` with Wave 7 candidate slices 037–041.
3. **Generate the context handoff** for a new execution conversation (`ai/context/` or `docs/context/` as per project convention).
4. **The next conversation should execute Wave 7 only after this planning document is accepted** — beginning with slice-037 OpenSpec proposal, not code without proposal.

Do **not** modify production code, tests, OpenSpec specs, or archived changes until execution is explicitly greenlit.

---

## Appendix: references

- `docs/roadmap/wave-7-readiness-and-dependency-alignment.md` — readiness analysis; Path A selection rationale.
- `docs/context/next-wave-roadmap-alignment-context.md` — handoff context from Wave 6 closure.
- `docs/roadmap/aix-mvp-sequencing.md` — Wave 7 = Operational UX.
- `docs/roadmap/aix-mvp-capability-board.md` — Workspaces, Widgets, Queues, Bulk Operations.
- `docs/roadmap/aix-capability-map.md` — Renderer & UX Engine vs Workflow System distinction.
- `docs/roadmap/aix-capability-dependencies.md` — dependency gaps for runtime layers.
- `docs/reviews/wave-6-governance-mvp-review.md` — Wave 6 PASS WITH NOTES.
- `docs/reviews/post-wave-6-technical-debt-review.md` — post-Wave 6 cleanup closure.
- `ai/backlog/mvp/index.md` — slice registry (ends at slice-036).
- `ai/planning/wave-6-governance-mvp.md` — format and delivery-pattern precedent.
- `ai/planning/wave-5-security-runtime-foundation.md` — domain-first wave precedent.
