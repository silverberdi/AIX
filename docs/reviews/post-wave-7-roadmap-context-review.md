# Post-Wave 7 Roadmap / Context Review

**Date:** 2026-07-04  
**Scope:** Planning and context review only — no implementation, no OpenSpec change, no `/opsx` commands.  
**Prerequisite review:** Wave 7 Operational UX Foundation **PASS WITH NOTES** (`docs/reviews/wave-7-operational-ux-foundation-review.md`, commit `bcab40a`).  
**Purpose:** Assess what should happen after Wave 7 before creating any new OpenSpec proposal.

---

## 1. Executive summary

**Wave 7 is closed and reviewed.** All five planned slices (037–041) are synced, archived, and committed. `AIX.Operational` delivers a stable declarative vocabulary (workspaces, widget definitions, queues, bulk-operation intent) plus a minimal application read seam (`IOperationalWorkspaceDefinitionReader` with null-return default). The Wave 7 verdict is **PASS WITH NOTES** — notes are housekeeping and design constraints for future waves, not rework.

**This review does not authorize implementation.** It is a planning artifact only. No production code, tests, OpenSpec changes, or next-wave proposals should be created from this document alone.

**Confirmed project health at review time:**

| Check | Status |
|-------|--------|
| Backend tests | **755 passed / 0 failed** (per Wave 7 review) |
| OpenSpec `validate --all` | **23 passed / 0 failed** |
| Active OpenSpec changes | **None** |
| Working tree | Clean after review commit `bcab40a` |
| Wave 7 — Operational UX Foundation | **Closed / reviewed** |

**Recommended next move:** Conduct a **short Post-Wave 7 cleanup / alignment pass** (control docs, optional backlog folder hygiene, roadmap sequencing update), then hold a **Wave 8 readiness / planning decision** focused on **Persistence Foundation** as the primary candidate. Do **not** jump to UI, API, runtime search, or Operational UX runtime implementation.

---

## 2. Current platform state

### Numbered waves completed

| Wave | Name | Delivered | Deferred / notes |
|------|------|-----------|------------------|
| **Wave 0** | Foundation | Document aggregate, SharedKernel primitives, state transitions, files | — |
| **Wave 1** | Document Type System | DocumentType, versioning, keyword registry/groups/validation | — |
| **Wave 2** | Metadata & Layouts | Field schema, version composition, layouts, renderer **contracts**, validation integration | Renderer **runtime** not delivered |
| **Wave 3** | Capture MVP (core) | Capture contracts, metadata attachment, validation port, completion readiness, complete-with-enforcement | **slice-021** capture context contract — **Deferred / Optional** |
| **Wave 4** | Search MVP (Domain Foundation) | `SearchDocument` contract, `SearchCriteria`, projection builder, `SavedSearch` aggregate | **slice-026** match/evaluation policy — **Deferred / Optional**; **runtime search blocked** |
| **Wave 5** | Security / Runtime Foundation (Authorization MVP) | Principal, tenant/workspace, authorization decision surface, discoverability policy, `IAuthorizationEvaluator` seam | Current-principal accessor, discoverability filter, real evaluators — **deferred** |
| **Wave 6** | Governance MVP | Policy registry, retention definitions, audit model, scope binding, resolver/recorder ports | Execution, persistence, audit emission — **deferred** |
| **Wave 7** | Operational UX Foundation | `AIX.Operational`: workspace, widget, queue, bulk-intent models; `OperationalWorkspaceDefinition` read seam | Persistence, APIs, UI, processors, execution — **deferred** |

### Post-Wave 6 hygiene

Post-Wave 6 technical debt cleanup is **closed** (`docs/reviews/post-wave-6-technical-debt-review.md`): FluentAssertions v7 downgrade, Metadata CS8629 fixes, control-doc alignment. No open debt items block forward planning.

### Wave 7 architectural outcome

Wave 7 followed **Path A** from `docs/roadmap/wave-7-readiness-and-dependency-alignment.md`: domain/application-first Operational UX modeling without runtime layers. Key outcomes:

- New BC **`AIX.Operational`** references **`AIX.SharedKernel` only**
- **No `AIX.Operational.Contracts`**
- Opaque scope/criteria strings defer Search and Security integration to future adapter waves
- `EmptyOperationalWorkspaceDefinitionReader` returns `null` for every workspace — correct baseline until persistence exists
- **slice-021** and **slice-026** were **not** reopened

### OpenSpec canonical specs (23)

All specs validate. Wave 7 added five operational specs:

- `operational-workspace-model`
- `operational-widget-definition-model`
- `operational-queue-model`
- `bulk-operation-intent-model`
- `operational-ux-application-ports`

Prior waves contributed the remaining 18 specs (capture, search, security, governance). No active OpenSpec changes remain.

### Source note: `docs/roadmap/aix-architecture-decisions.md`

This file was listed as a source but **does not exist** in the repository. Locked architectural choices are captured in `ai/context/active-decisions.md`, `docs/roadmap/aix-capability-dependencies.md`, and per-wave planning/review documents. This review treats those as authoritative substitutes.

---

## 3. Dependency map after Wave 7

The capability dependency map (`docs/roadmap/aix-capability-dependencies.md`) and Wave 7 readiness alignment remain the structural reference. After Wave 7, the platform has **rich domain/application foundations** but **no runtime execution layers**.

### Readiness assessment

| Concern | Domain / model ready? | Runtime / infra ready? | Assessment |
|---------|----------------------|------------------------|------------|
| **Persistence foundation** | N/A — deliberately absent | **Not started** | **Highest-priority gap.** Workspaces, queues, saved searches, governance bindings, and audit evidence all need durable storage before meaningful runtime behavior. |
| **API / application runtime** | Ports exist in Security, Governance, Operational | **Not started** — skeleton API projects only | **Premature without persistence.** MediatR, DI, host composition, and handler pipelines are deferred guardrails. |
| **UI / renderer foundation** | Renderer **contracts** (Wave 2); Operational UX **models** (Wave 7) | **Not started** — PrimeNG/Avalon pending | **Premature without persistence + API + read models.** A UI shell without data sources yields non-validating prototypes. |
| **Operational UX runtime** | **Yes** — declarative vocabulary + read seam | **No** — no persistence, processors, or APIs | **Blocked** until persistence and likely API/runtime foundation exist. |
| **Runtime search** | **Yes** — criteria, projections, saved search, discoverability policy | **No** — matching, indexing, execution, real auth adapters | **Explicitly blocked** until semantic discoverability, deferred Security ports, and real authorization evaluator are planned. |
| **Governance runtime** | **Yes** — policies, retention, audit, scope binding, ports | **No** — no execution, persistence, outbox | **Deferred** — needs persistence + runtime host + likely search runtime for governance-aware flows. |
| **Capture-context read models** | Capture completion path complete (016–020) | **No** — slice-021 not implemented | **Not blocking** current state. Needed before capture renderer/API screens, not before persistence. |
| **Cross-BC contracts** | Passive contracts exist where justified (`Documents.Contracts`, `Search.Contracts`, `Metadata.Contracts`; Security→Search.Contracts bridge) | Adapters absent | **Disciplined.** No new `*.Contracts` without justified passive consumer. Operational vocabulary stays internal. |
| **Platform / runtime host** | Security tenant/workspace **models** only | **Not implemented** — tenants, provisioning, runtime resolution | **Structural gap.** Storage depends on Platform Runtime per dependency map. May be sequenced with or immediately before persistence. |

### Foundation layer status (post-Wave 7)

```
Foundation Layer
├── Document Core          ✓  Waves 0–3 (domain)
├── Metadata System        ✓  Waves 1–2 (domain + renderer contracts)
├── Security & Authorization ✓  Wave 5 (domain + authorization seam; no runtime adapters)
├── Search (domain)        ✓  Wave 4 (no runtime)
├── Governance (domain)    ✓  Wave 6 (no execution)
├── Operational UX (domain)  ✓  Wave 7 (no runtime)
└── Platform Runtime         ✗  Not delivered

Runtime / Infrastructure Layer (all absent)
├── Persistence / EF Core    ✗
├── Storage abstraction        ✗
├── HTTP API / application host ✗  (skeleton only)
├── MediatR / DI / Infrastructure ✗
├── UI / renderer runtime      ✗
├── Event bus / outbox           ✗
├── Runtime search               ✗  (blocked)
└── Governance / Operational execution ✗
```

### Core tension (resolved for Wave 7, persists for Wave 8+)

The **numbered sequence** named Wave 7 as Operational UX. Readiness alignment correctly identified that full-stack Operational UX requires runtime layers Wave 7 did not deliver. Wave 7 **re-scoped** to foundation-only (Path A), resolving the tension for that wave. The tension **re-emerges** for any wave that attempts user-facing or executing behavior without prerequisite infrastructure.

---

## 4. Candidate next moves

### A. Post-Wave 7 cleanup / alignment

**What:** Light documentation hygiene before the next planning decision.

| Item | Evidence | Recommendation |
|------|----------|----------------|
| Control docs still say "prepare Wave 7 review" | `ai/tasks/current-task.md`, `ai/context/current-state.md`, `ai/context/memory.md`, `ai/backlog/mvp/index.md` | Update to reflect Wave 7 **closed / reviewed** and next focus = post-Wave 7 planning |
| Wave 7 backlog folder missing | Noted in Wave 7 review | Optional: create `ai/backlog/mvp/wave-7-operational-ux/` for consistency with Waves 0–3 |
| `aix-mvp-sequencing.md` ends at Wave 7 | No Wave 8+ named | Amend when a prerequisite wave is chosen (e.g., Wave 8 — Persistence Foundation) |
| `wave-7-readiness-and-dependency-alignment.md` pre-dates Wave 7 execution | States "Wave 7 not started" | Add status note or supersede with this review for post-Wave 7 context |
| `ai/planning/wave-7-operational-ux-foundation.md` header says "PLANNED" | Stale relative to closure | Update planning snapshot status when cleanup runs |

**Verdict:** **Recommended as first step** — low risk, no implementation. Prevents agents from inferring stale "review-ready" or "not started" states. Does **not** require reopening slice-021 or slice-026.

---

### B. Persistence foundation wave

**Why it may be necessary now:**

1. **Largest structural gap** identified in Wave 7 readiness alignment (Path B was the "strong candidate" prerequisite).
2. **Multiple BCs have application ports with empty/no-op defaults** awaiting real adapters: `IOperationalWorkspaceDefinitionReader`, `IGovernancePolicyResolver`, `IGovernanceAuditEventRecorder`, future repository patterns for `SavedSearch`, document aggregates, etc.
3. **Operational UX, governance bindings, and saved searches are meaningless at runtime without durable storage.**
4. **Storage abstraction** (Capture bulk ops, file pipeline) depends on persistence and Platform Runtime per the dependency map.
5. Domain-first discipline can be preserved by **slice-scoped persistence** — repositories for explicit aggregates only, not big-bang infrastructure.

**What should be in scope (when planned):**

- Explicit wave naming in roadmap (e.g., Wave 8 — Persistence Foundation)
- PostgreSQL + EF Core introduction **as authorized by planning + OpenSpec**
- Repository patterns scoped to specific slices (e.g., operational workspace definitions, saved searches, governance scope bindings — introduced incrementally)
- Migration strategy and tenant-scoped data model alignment with `ai/context/active-decisions.md` (one DB per tenant for business data)
- Test strategy: integration tests behind explicit slice boundaries
- Adapter implementations for existing ports where a slice justifies them (e.g., persistence-backed `IOperationalWorkspaceDefinitionReader`)

**What must remain out of scope:**

- HTTP APIs / controllers (unless a minimal host is explicitly sub-scoped — prefer deferral)
- UI / PrimeNG / Avalon
- Runtime search execution / indexing
- Queue processors / bulk operation execution
- Event bus / outbox (unless a slice explicitly requires audit persistence seam only)
- Cross-BC domain references
- Reopening slice-021 or slice-026
- New `*.Contracts` projects without justified passive consumers

**Verdict:** **Strongest candidate for the next substantive wave** after cleanup. Highest leverage; unblocks Storage, APIs, and most runtime adapters.

---

### C. API / application runtime foundation wave

**Why it may be premature:**

- Application ports exist but **have no persistence adapters** to call
- MediatR, DI, and Infrastructure wiring are **explicit deferred guardrails** across Waves 3–7
- An API layer without repositories returns empty/null for every query — same as today, but with more moving parts and boundary risk

**Relationship to persistence:**

- **Persistence should precede or be tightly paired with API foundation.** Handlers orchestrate domain + repositories; repositories require EF Core.
- A minimal API host *could* be the last slice of a persistence wave, but not a standalone first move.

**What ports/adapters would become necessary (eventually):**

| BC | Existing port | Future adapter need |
|----|---------------|---------------------|
| Security | `IAuthorizationEvaluator` | Real policy-backed evaluator; `ICurrentPrincipalAccessor` (deferred from slice-031) |
| Security | (deferred) discoverability filter | Search result filtering at runtime |
| Governance | `IGovernancePolicyResolver`, `IGovernanceAuditEventRecorder` | DB-backed resolver; persistent audit recorder |
| Operational | `IOperationalWorkspaceDefinitionReader` | Persistence-backed workspace definition hydration |
| Documents | `ICaptureMetadataValidator` | Production Metadata adapter (today test-only) |
| Search | (none yet) | Query executor, projection indexer — **blocked** until runtime search wave |

**Verdict:** **Defer as a standalone next wave.** Acceptable only as a **late slice** within a persistence wave or immediately after persistence foundation closes. Not recommended as Wave 8 primary theme.

---

### D. UI / renderer foundation wave

**Why it is tempting after Operational UX:**

- Wave 7 modeled workspaces, widgets, queues, and bulk intent — natural product surface
- Product principles: *Workspaces over dashboards*, *Declarative UX over hardcoded forms*
- Renderer **contracts** exist from Wave 2 (`AIX.Metadata.Contracts`)

**Why it is premature:**

| Prerequisite | Status |
|--------------|--------|
| Persistence for workspace/search/governance data | Absent |
| API/read models to bind UI | Absent |
| Capture context read model (slice-021) | Deferred |
| Renderer **runtime** (not just contracts) | Absent |
| PrimeNG 21 / Avalon | Not installed (`ai/context/current-state.md`) |

A UI-first wave produces a **shell without validating data flow** and risks rework once persistence shape and API contracts are known.

**Prerequisites that should exist first:**

1. Persistence foundation (at least for entities the UI must display)
2. API/runtime foundation (or BFF) exposing read models
3. slice-021 **if** capture screens are in scope
4. Renderer runtime consuming `AIX.Metadata.Contracts`

**Verdict:** **Do not select as next wave.** Likely follows Persistence + API (Path C from readiness alignment). Operational UX **foundation** is complete; Operational UX **screens** are not.

---

### E. Retake slice-021 — capture context contract

**When it becomes necessary:**

- Before **API/UI renderer or capture-context read-model work** (Wave 3 review, Wave 7 review, planning docs unanimous)
- When assembling a `DocumentCaptureContext` DTO bundling document identity, projected schema, and captured metadata snapshot

**Needed before API/UI/capture screens?**

- **Yes**, for capture renderer flows
- **No**, for persistence foundation, governance runtime, or operational workspace persistence

**Why it has remained deferred:**

- Capture completion path (016–020) is complete without it
- Implementing it makes `AIX.Documents.Contracts` reference `AIX.Metadata.Contracts` — ending zero-reference purity; requires explicit reviewed decision
- Wave 7 deliberately used opaque scopes instead of capture-context assembly
- No runtime layer exists to consume the read model yet

**Verdict:** **Remain Deferred / Optional.** Not a prerequisite for the recommended next wave (persistence). Promote only when a planning artifact explicitly scopes capture renderer or capture API read models.

---

### F. Retake slice-026 — search match evaluation policy

**When it becomes necessary:**

- When a **search runtime wave** needs pure match/evaluation semantics before execution infrastructure
- Distinct from runtime search exposure (indexing, query execution, paging)

**Is runtime search still blocked?**

- **Yes.** Explicitly blocked across Waves 4–7. Requires: semantic discoverability (tenant/workspace/role on projections), deferred Security runtime ports (`ICurrentPrincipalAccessor`, discoverability filter), real `IAuthorizationEvaluator`, and explicit planning.

**Should it be pulled forward?**

- **No**, not before persistence or as part of Post-Wave 7 cleanup
- Operational queue/widget scopes are **opaque strings** precisely to avoid pulling slice-026 forward
- Match/evaluation without persistence and indexing has limited integration value

**Verdict:** **Remain Deferred / Optional.** Revisit only inside an explicitly planned **Search Runtime** wave, after persistence and Security runtime adapters.

---

### G. Governance runtime / retention / audit persistence

**Is this next or still deferred?**

- **Still deferred** as a primary next wave
- Wave 6 delivered declarative foundation + ports; execution and persistence were explicitly out of scope

**Dependencies:**

| Dependency | Status |
|------------|--------|
| Persistence / EF Core | Required for policy bindings, audit store, retention state |
| Runtime host / DI | Required to register real resolver/recorder adapters |
| Search runtime | Required for governance-aware operational flows that surface search results |
| Metadata↔Governance bridge | `GovernanceScopeReference` is opaque; adapter needed to map `DocumentTypeId` |

**Verdict:** **Follow persistence foundation**, not precede it. Governance runtime slices should plug into existing ports (`IGovernancePolicyResolver`, `IGovernanceAuditEventRecorder`) without widening domain surfaces.

---

### H. Platform / runtime host foundation

**Are host-level seams needed before persistence/API/UI?**

Per `docs/roadmap/aix-capability-dependencies.md`, **Storage depends on Platform Runtime**. Platform Runtime covers tenants, provisioning, and runtime resolution — referenced in architecture docs but never delivered as slices.

| Approach | Trade-off |
|----------|-----------|
| **Platform Runtime before persistence** | Clean tenant resolution and provisioning model before schema design; slower to first stored entity |
| **Persistence with minimal tenant context first** | Faster vertical progress; defers full provisioning; must not hardcode single-tenant assumptions inconsistent with `active-decisions.md` |
| **Combined wave: Platform Runtime + Persistence** | Higher scope; requires careful slicing to avoid big-bang delivery |

**Evidence from Security model:** `AccessContext` binds principal + `TenantId` + `WorkspaceId` but **does not resolve** tenants — resolution is explicitly deferred. Persistence schema design needs a tenant-scoping decision whether or not Platform Runtime is fully built.

**Verdict:** **Address in Wave 8 planning conversation** — either as leading slices within a Persistence Foundation wave or as a tightly scoped Wave 8A. Do not defer tenant-scoping decisions implicitly during EF Core introduction. Full provisioning UI/API is **not** required in the first persistence slices.

---

## 5. Recommended path

### Ranked recommendation

| Rank | Action | Rationale |
|------|--------|-----------|
| **1 (recommended)** | **Post-Wave 7 cleanup**, then **Wave 8 readiness / planning** with **Persistence Foundation** as primary candidate | Closes stale control-doc state; addresses largest dependency gap; unblocks adapters for Operational, Governance, Search, Documents; aligns with Wave 7 readiness Path B assessment |
| **2 (alternative)** | Post-Wave 7 cleanup, then **combined Platform Runtime + Persistence planning** | Stronger tenant/provisioning model upfront; higher planning complexity; still avoids UI/API/search runtime |
| **3 (acceptable only if product demands visible UI)** | Cleanup → minimal API → UI shell | High rework risk; contradicts dependency map; **not recommended** |

### What should explicitly **not** happen next

- **Operational UX runtime** (queue processors, bulk execution, widget data binding)
- **UI / PrimeNG / Avalon / renderer runtime** as the primary next wave
- **Runtime search** exposure or indexing
- **Standalone API/MediatR/DI wave** without persistence
- **Governance execution** (retention enforcement, audit emission, policy evaluation)
- **Reopening slice-021 or slice-026** without explicit proposal justification
- **New OpenSpec change or implementation** triggered by this review alone
- **Big-bang infrastructure** without slice boundaries and DoD

---

## 6. Proposed next work unit

This review does **not** create an OpenSpec proposal. The likely next artifacts, in lifecycle order:

```
review (this document)
    → planning decision (Wave 8 readiness conversation)
        → planning document (e.g., ai/planning/wave-8-persistence-foundation.md)
            → roadmap amendment (docs/roadmap/aix-mvp-sequencing.md — name Wave 8)
                → slice inventory in ai/backlog/mvp/index.md
                    → OpenSpec proposal(s) per slice
                        → implementation (only after explicit greenlight)
```

### Suggested immediate artifacts

| Artifact | Purpose |
|----------|---------|
| **Post-Wave 7 cleanup change** (docs-only) | Align `ai/tasks/current-task.md`, `ai/context/current-state.md`, `ai/context/memory.md`, `ai/backlog/mvp/index.md`; optional Wave 7 backlog folder; update `wave-7-operational-ux-foundation.md` status |
| **Wave 8 readiness review or planning document** | Decide Persistence vs Platform Runtime sequencing; define in/out of scope; tenant-scoping rules; first candidate slices |
| **Roadmap sequencing amendment** | Name Wave 8 explicitly (Persistence Foundation or Platform Runtime + Persistence) |

### Suggested prompt for the next session (do not execute from this review)

> "Using `docs/reviews/post-wave-7-roadmap-context-review.md`, perform Post-Wave 7 control-doc cleanup, then draft `ai/planning/wave-8-persistence-foundation.md` (planning only — no OpenSpec change, no implementation). Preserve guardrails: slice-021 and slice-026 deferred, runtime search blocked."

---

## 7. Guardrails

The following are **explicitly preserved** by this review:

| Guardrail | Status |
|-----------|--------|
| No new OpenSpec change from this review | **Preserved** |
| No implementation from this review | **Preserved** |
| slice-021 — capture context contract | **Deferred / Optional** — not promoted |
| slice-026 — search match evaluation policy | **Deferred / Optional** — not promoted |
| Runtime search | **Blocked** until explicitly planned |
| No UI / API / persistence / runtime implementation without approved proposal | **Preserved** |
| No cross-BC references without explicit contract decision | **Preserved** |
| `AIX.Operational` references `AIX.SharedKernel` only | **Preserved** |
| No `AIX.Operational.Contracts` unless justified consumer | **Preserved** |
| Extend existing BC placeholders — no duplicate projects | **Preserved** |
| Domain-first, slice-scoped delivery | **Preserved** |
| Test-first execution for behavioral changes | **Preserved** |
| Deferred Security ports (current-principal accessor, discoverability filter) | **Remain deferred** until security-runtime or search-runtime wave |
| Governance execution / retention enforcement / audit persistence | **Remain deferred** |
| PrimeNG 21 / Avalon installation | **Remain deferred** until UI wave |

---

## 8. Final recommendation

### Verdict

| Dimension | Assessment |
|-----------|------------|
| Wave 7 closure | **Complete** — PASS WITH NOTES; no rework required |
| Domain foundation coverage (Waves 0–7) | **Strong** — Document, Metadata, Capture, Search, Security, Governance, Operational |
| Runtime/infrastructure coverage | **Absent by design** — intentional gap to address next |
| Next wave readiness | **Planning required** — do not implement ad hoc |
| slice-021 / slice-026 | **Hold deferred** — not prerequisites for recommended path |
| Runtime search | **Stay blocked** |

### Recommended next step

**Post-Wave 7 cleanup**, followed by authoring a **Wave 8 — Persistence Foundation planning document** (planning only).

### Why

1. Wave 7 closed the last planned **domain-only** numbered wave in `aix-mvp-sequencing.md`; the dependency map's next structural layer is persistence/storage/platform runtime.
2. Multiple BCs already expose application ports with safe empty defaults — the natural next step is **adapters**, not more domain models.
3. UI, API, Operational UX runtime, governance execution, and search runtime all **depend on** persistence; none should leapfrog it.
4. slice-021 and slice-026 address **read-model and matching semantics** for renderer/search runtime — not storage — and remain correctly deferred.

### What command/prompt to use next (do not execute here)

After accepting this review:

1. **Cleanup session:** Update control docs to Wave 7 reviewed state; optional backlog folder hygiene.
2. **Planning session:** Use the suggested prompt in §6 to draft `ai/planning/wave-8-persistence-foundation.md`.
3. **After planning approval:** Amend `docs/roadmap/aix-mvp-sequencing.md`, register Wave 8 slices, then create the first OpenSpec proposal — **not before**.

---

## References

| Document | Role |
|----------|------|
| `docs/roadmap/aix-mvp-sequencing.md` | Official wave sequence (ends at Wave 7) |
| `docs/roadmap/aix-capability-map.md` | Capability domains |
| `docs/roadmap/aix-capability-dependencies.md` | Dependency gaps |
| `docs/roadmap/wave-7-readiness-and-dependency-alignment.md` | Pre-Wave 7 alignment; Path A/B/C analysis |
| `docs/reviews/wave-7-operational-ux-foundation-review.md` | Wave 7 closure (commit `bcab40a`) |
| `docs/reviews/post-wave-6-technical-debt-review.md` | Post-Wave 6 cleanup closure |
| `docs/reviews/wave-6-governance-mvp-review.md` | Governance foundation |
| `docs/reviews/wave-4-search-domain-review.md` | Search foundation; runtime search blocked |
| `docs/reviews/wave-3-domain-review.md` | Capture foundation; slice-021 deferral |
| `ai/planning/wave-7-operational-ux-foundation.md` | Wave 7 planning anchor |
| `ai/backlog/mvp/index.md` | Canonical slice registry (001–041) |
| `ai/context/current-state.md` | Execution health |
| `ai/context/memory.md` | Agent operational memory |
| `ai/tasks/current-task.md` | Current task pointer |
| `ai/context/active-decisions.md` | Locked stack and architecture decisions |
| `openspec/specs/` | 23 canonical specs (all passing) |

### Validation snapshot (Wave 7 review)

```bash
cd backend && dotnet test AIX.sln              # 755 passed / 0 failed
cd backend && dotnet test tests/AIX.Operational.Tests/AIX.Operational.Tests.csproj  # 238 passed / 0 failed
openspec validate --all                        # 23 passed / 0 failed
```

**Post-Wave 7 roadmap/context review complete. No implementation authorized.**
