# Wave 7 Readiness and Dependency Alignment

> **Readiness/alignment snapshot.** This document is not live execution status. Consult `ai/tasks/current-task.md` and `ai/backlog/mvp/index.md` for current slice state.

**Created:** 2026-07-04  
**Status:** Alignment document — not an implementation plan, not a Wave 7 proposal  
**Prerequisite context:** `docs/context/next-wave-roadmap-alignment-context.md`

> **Status update (2026-07-04):** Superseded/updated by Wave 7 completion and reviews. Wave 7 executed **Path A: Operational UX Foundation only** (domain/application-first; slices 037–041). Full-stack Operational UX runtime remains deferred. Post-Wave 7 recommendation: cleanup/alignment, then **Wave 8 Persistence Foundation planning** (planning only — no implementation authorized). See `docs/reviews/wave-7-operational-ux-foundation-review.md` (commit bcab40a) and `docs/reviews/post-wave-7-roadmap-context-review.md` (commit 9268999). The remainder of this document is preserved as historical readiness analysis.

---

## 1. Executive summary

AIX has completed **Waves 0–6** and **post-Wave 6 cleanup**. The official MVP sequencing document names **Wave 7 — Operational UX** as the nominal next wave. However, Wave 7 is **not ready for implementation**: there is no planning document, no slices, no OpenSpec change, and no approved plan.

More importantly, the capability dependency map reveals that Operational UX capabilities (workspaces, widgets, queues, bulk operations) likely require **runtime, application, persistence, storage, and UI foundations** that the numbered wave sequence has not yet delivered. Waves 0–6 delivered **domain and selective application-port foundations** only; persistence, EF Core, HTTP APIs, MediatR, DI, Infrastructure, UI (PrimeNG/Avalon), event bus/outbox, and runtime execution remain explicitly deferred.

**Recommendation:** Do **not** implement Wave 7 yet. First complete a **Wave 7 readiness / planning conversation** and decide whether the next concrete wave is truly Operational UX or a **prerequisite foundation wave** (Platform Runtime, Persistence, API/Runtime, and/or UI/Renderer Foundation). Produce a Wave 7 planning document only after this alignment is reviewed and a path is chosen.

**Confirmed project health at alignment time:**

| Check | Status |
|-------|--------|
| Backend tests | **516 passed / 0 failed** |
| OpenSpec | **18 passed / 0 failed** |
| Working tree | Clean |
| Wave 6 — Governance MVP | Closed |
| Post-Wave 6 cleanup | Closed |
| Wave 7 | Not started |

---

## 2. What the roadmap says after Wave 6

### Canonical sequencing

`docs/roadmap/aix-mvp-sequencing.md` lists Waves 0–6 as complete in execution and defines one further numbered wave:

| Wave | Name | Goal |
|------|------|------|
| **Wave 7** | **Operational UX** | Optimize operational workflows for SMEs |

No Wave 8 or later waves are defined in the sequencing document.

### Capability board

`docs/roadmap/aix-mvp-capability-board.md` associates Wave 7 with:

- **Workspaces**
- **Widgets**
- **Queues**
- **Bulk Operations**

### Product roadmap (higher level)

`docs/roadmap/aix-product-roadmap.md` Phase 1 — Operational DMS includes aligned themes (bulk operations, queues/workspaces, advanced search, capture optimization). Phase 0 — Foundation lists capabilities whose **domain models** exist but whose **runtime layers** do not.

### What the roadmap does **not** provide

| Gap | Current state |
|-----|---------------|
| Wave 7 planning document | Missing (no `ai/planning/wave-7-*.md`) |
| Wave 7 slices | Missing from `ai/backlog/mvp/index.md` |
| OpenSpec change | None active |
| Approved implementation plan | None |
| Explicit prerequisite waves | Persistence, Platform Runtime, API/runtime, Storage, UI foundation are **not** numbered as waves in `aix-mvp-sequencing.md` |

The slice registry ends at **slice-036** (last Wave 6 slice). Control docs state: **"Roadmap alignment / next-wave selection. Wave 7 has not started."**

---

## 3. What Wave 7 nominally means

### Strategic intent

Wave 7 — Operational UX targets **operational efficiency for SME users**: organizing work (workspaces), surfacing actionable information (widgets), managing document flow (queues), and performing batch actions (bulk operations). This aligns with product principles:

- *Workspaces over dashboards*
- *Declarative UX over hardcoded forms*
- *Operational simplicity over enterprise complexity*

### Capability domain mapping

From `docs/roadmap/aix-capability-map.md`, Wave 7 capabilities map primarily to **Renderer & UX Engine**:

| Wave 7 capability | Capability domain | Domain foundation today |
|-------------------|-------------------|-------------------------|
| Workspaces | Renderer & UX Engine | Metadata layouts/contracts exist; no workspace model or runtime |
| Widgets | Renderer & UX Engine | No widget model or runtime |
| Queues | Renderer & UX Engine | No queue model or runtime |
| Bulk Operations | Capture System / operational layer | Document domain supports single-document flows; no bulk orchestration |

### What Waves 0–6 already provide (relevant to Wave 7)

| Layer | Delivered | Relevant to Wave 7 |
|-------|-----------|-------------------|
| Document Core | ✓ | Documents, files, lifecycle, completion |
| Metadata System | ✓ | Schemas, layouts, renderer **contracts** (`AIX.Metadata.Contracts`) |
| Capture (domain) | ✓ (016–020) | Metadata attachment, validation, completion enforcement |
| Search (domain) | ✓ (022–025) | Criteria, projections, saved searches — **no runtime search** |
| Security (domain + ports) | ✓ (027–031) | Principal, tenant/workspace, authorization seam — **no runtime adapters** |
| Governance (domain + ports) | ✓ (032–036) | Policy registry, retention defs, audit model, scope binding — **no execution** |

Wave 7 is therefore **nominal UX/operational capability on top of domain foundations**, not a continuation of the domain-only slice pattern unless deliberately scoped that way.

---

## 4. What is missing before Wave 7 can be implemented safely

### Technical foundations not yet built

| Foundation | Status | Why Wave 7 likely needs it |
|------------|--------|----------------------------|
| **Platform Runtime** | Not implemented | Tenants, provisioning, runtime resolution — foundation layer per dependency map; referenced in architecture docs (`AIX.Platform.Api`) but not delivered as slices |
| **Persistence / EF Core** | Deferred | Workspaces, queues, bulk ops, and saved state require durable storage |
| **Storage abstraction** | Not implemented | Capture System depends on Storage; bulk file operations need storage provider |
| **HTTP APIs / application host** | Skeleton only | Operational UX is user-facing; needs request/response boundary |
| **MediatR / handler pipeline** | Deferred | Application orchestration for commands/queries |
| **DI / Infrastructure wiring** | Deferred | Port implementations, adapters, host composition |
| **UI foundation (PrimeNG 21 / Avalon)** | Not installed | Operational UX is inherently UI-facing |
| **Renderer runtime** | Not implemented | Renderer **contracts** exist (Wave 2); no runtime that renders layouts for capture or workspaces |
| **Event bus / outbox** | Deferred | Bulk operations and queue processing often need async/event patterns |
| **Runtime search** | **Blocked** | Explicitly blocked until planned; widgets/queues may surface search results |
| **Governance runtime** | Deferred | Policy resolution, audit recording, retention execution — ports exist (empty/no-op) |
| **Security runtime adapters** | Deferred | Current-principal accessor, discoverability filter, real evaluators — deferred from slice-031 |

### Planning artifacts missing for Wave 7

- Wave 7 planning document (`ai/planning/wave-7-*.md`)
- Slice inventory and dependency ordering
- OpenSpec proposal with explicit scope and out-of-scope boundaries
- Decision on domain-only vs runtime/full-stack delivery model for Wave 7
- Reconciliation with `docs/roadmap/aix-capability-dependencies.md`

### Deferred slices (not missing, but relevant)

| Slice | Status | Wave 7 relevance |
|-------|--------|------------------|
| slice-021 — capture context contract | Deferred / Optional | Needed before API/UI renderer or capture-context read-model work |
| slice-026 — search match/evaluation policy | Deferred / Optional | Pure matching model; distinct from runtime search exposure |
| slice-031 deferred ports | Deferred | Current-principal accessor, search-discoverability filter |

These should **not** be reopened unless the chosen path explicitly requires them.

---

## 5. Dependency gap analysis

### Foundation layer status

```
Foundation Layer (capability map)
├── Document Core          ✓  Waves 0–3 (domain)
├── Security & Authorization ✓  Wave 5 (domain + authorization seam; no runtime adapters)
└── Platform Runtime         ✗  Not delivered as a wave
```

### UX operational layer gaps

```
Renderer & UX Engine
  depends on: Metadata ✓  +  Security (domain) ✓
  missing:    renderer runtime, UI shell, workspace/widget/queue models

Capture System
  depends on: Document Core ✓  +  Metadata ✓  +  Renderer ✗  +  Storage ✗
  impact:     bulk operations and capture optimization blocked at runtime

Search & Retrieval
  depends on: Document Core ✓  +  Metadata ✓  +  Security ✓
  missing:    runtime search (blocked), match/evaluation (slice-026 deferred)
  impact:     widgets/queues that surface search results cannot execute queries

Storage
  depends on: Platform Runtime ✗  +  Security ✓
  impact:     file bulk ops, upload pipeline runtime, tenant-owned storage

Governance (runtime)
  depends on: Document Core ✓  +  Metadata ✓  +  Security ✓  +  Search (runtime ✗)
  impact:     governance-aware operational flows need runtime adapters eventually
```

### Wave 7 capability vs readiness matrix

| Capability | Domain ready? | Runtime ready? | Safe to implement as Wave 7 today? |
|------------|---------------|----------------|-------------------------------------|
| Workspaces | Partial (metadata/layouts) | No | **No** — needs workspace model + persistence + UI |
| Widgets | No | No | **No** — needs widget framework + data binding + UI |
| Queues | No | No | **No** — needs queue model + persistence + possibly events |
| Bulk Operations | Partial (document domain) | No | **No** — needs orchestration + persistence + storage + API |

### Core tension

The **numbered sequence** says Wave 7 is next. The **dependency map** implies prerequisite layers (Platform Runtime, Storage, Renderer runtime, Persistence, API/UI) that were never sequenced as numbered waves. Waves 0–6 followed a **domain-first** discipline; Wave 7's nominal capabilities are predominantly **runtime and UX features**, creating a structural mismatch unless Wave 7 is deliberately re-scoped to domain-only concepts first.

---

## 6. Candidate paths

### Path A — Start Wave 7 planning directly, limit to non-runtime UX domain concepts

**Description:** Plan Wave 7 as a **domain/application-first** wave mirroring Waves 4–6: pure models for workspaces, widgets, queues, and bulk-operation **intent** without persistence, API, UI, or execution.

**Pros:**

- Consistent with established slice discipline
- Low risk of accidental infrastructure pull-forward
- Advances Wave 7 naming without violating guardrails

**Cons:**

- Workspaces/widgets/queues as pure domain models may feel abstract without UI validation
- Bulk operations domain modeling without orchestration may have limited value
- Does not resolve the eventual need for persistence/runtime/UI
- Risk of building domain models that require rework once runtime shape is known

**Deferred slice relevance:** slice-021 may become relevant if workspace/capture-context read models are in scope; slice-026 stays deferred unless search widgets are modeled.

---

### Path B — Insert a prerequisite Platform Runtime / Persistence Foundation wave

**Description:** Before Operational UX, deliver **Platform Runtime** and/or **Persistence Foundation** as an explicitly numbered prerequisite wave (e.g., Wave 7A or renumbering). Includes tenant runtime resolution, PostgreSQL/EF Core, repository patterns scoped to slices, and optionally a minimal API host.

**Pros:**

- Addresses the largest structural gap in the dependency map
- Unblocks Storage, APIs, and most runtime adapters for all subsequent waves
- Aligns with architecture docs referencing `AIX.Platform.Api` and multi-tenant runtime canon
- Makes later Wave 7 (Operational UX) implementation concrete rather than theoretical

**Cons:**

- Not named in current `aix-mvp-sequencing.md` — requires explicit roadmap amendment
- Higher scope and risk than domain-only waves
- Must be sliced carefully to avoid big-bang infrastructure delivery
- Introduces persistence, EF Core, DI — all currently deferred guardrails

**Deferred slice relevance:** slice-021 and slice-026 remain deferred unless persistence wave explicitly needs them (unlikely).

---

### Path C — Insert UI / Renderer Foundation before Operational UX

**Description:** Deliver PrimeNG 21 + Avalon setup, shared UI shell, and renderer runtime (consuming `AIX.Metadata.Contracts`) before workspace/widget/queue features.

**Pros:**

- Operational UX is inherently UI-facing; foundation-first reduces rework
- Renderer runtime unblocks Capture System dependency chain
- Enables early visual validation of declarative layouts from Wave 2
- Can proceed in parallel planning with Path B (but full-stack slices need both)

**Cons:**

- UI-only foundation without persistence/API yields a shell without data
- Renderer runtime may need slice-021 (capture context contract) for capture flows
- Not named as a numbered wave in sequencing doc
- PrimeNG/Avalon installation is explicitly deferred today

**Deferred slice relevance:** slice-021 **may need explicit reopening** if capture renderer is in scope for UI foundation.

---

### Path D — Reopen a deferred slice only if it directly unblocks the chosen path

**Description:** Keep slice-021 and slice-026 deferred by default. Reopen **only** when the chosen path (A, B, or C) has a documented, explicit dependency.

| Slice | Reopen when | Do not reopen when |
|-------|-------------|-------------------|
| slice-021 — capture context contract | Path C includes capture renderer or capture-context read model | Path B (persistence only) or Path A (pure workspace domain models without capture context) |
| slice-026 — search match/evaluation policy | A future search-runtime wave needs pure match/evaluation before execution | Any Wave 7 path — runtime search remains blocked |
| slice-031 deferred ports | A security-runtime or search-runtime wave is explicitly planned | Domain-only Wave 7 or persistence foundation |

---

## 7. Recommendation

### Do not implement Wave 7 yet

Wave 7 is **named** in the roadmap but **not authorized** for implementation. Starting slices, OpenSpec changes, or code without resolving the dependency gap risks violating the domain-first discipline that kept Waves 0–6 clean.

### First create a Wave 7 readiness / planning conversation

Before any implementation:

1. Review this alignment document.
2. Choose a candidate path (A, B, C, or a hybrid).
3. Decide whether the **next concrete wave** is Operational UX (re-scoped) or a **prerequisite foundation wave**.
4. If prerequisite: amend or extend the roadmap sequencing doc to name it explicitly.
5. Only then author `ai/planning/wave-7-*.md` (or `wave-7a-*.md`) and define slices.

### Preliminary path assessment

| Path | Fit with current state | Suggested priority |
|------|------------------------|-------------------|
| **A** — Domain-only Wave 7 | Safest short-term; consistent with slice discipline | Viable if product accepts abstract domain models first |
| **B** — Platform Runtime / Persistence | Highest structural leverage; closes largest dependency gap | **Strong candidate** as prerequisite before full Operational UX |
| **C** — UI/Renderer Foundation | Necessary for real Operational UX; insufficient alone | Likely follows or pairs with Path B |
| **D** — Deferred slice reopen | Conditional only | slice-021 if Path C; slice-026 only for future search-runtime wave |

**No single path is pre-selected here.** The planning conversation must choose.

---

## 8. Guardrails

These apply during alignment, planning, and any future Wave 7 implementation:

1. **Do not start Wave 7 by assumption.** Nominal sequencing is not implementation authorization.
2. **Do not pull slice-021 or slice-026 forward** without explicit justification tied to the chosen path.
3. **Do not expose runtime search** until explicitly planned and sliced.
4. **Do not introduce persistence, EF Core, APIs, MediatR, DI, Infrastructure, UI, event bus/outbox, or runtime execution** unless the next wave explicitly authorizes it in planning docs and OpenSpec.
5. **Extend existing BC placeholder projects** — do not duplicate `AIX.Security`, `AIX.Governance`, `AIX.Search`, etc.
6. **Do not add `*.Contracts` projects** unless a concrete cross-BC consumer is justified and approved.
7. **Maintain BC isolation** — cross-BC links are contracts-only and reviewed.
8. **Test-first, slice-scoped delivery** — no big-bang infrastructure without slice boundaries and DoD.
9. **Do not mark work Done** without verification and control-doc updates.
10. **Runtime search, governance execution, retention enforcement, and real auth adapters** remain blocked until their own explicit waves.

---

## 9. Proposed next decision questions

Answer these in the Wave 7 readiness / planning conversation before authoring slices or OpenSpec changes:

1. **Is Wave 7 allowed to depend on persistence/runtime/API/UI, or must those be introduced first?**  
   If Wave 7 requires runtime, a prerequisite wave is mandatory.

2. **Should Platform Runtime become Wave 7A / Wave 7 prerequisite?**  
   Platform Runtime is a foundation capability in the dependency map but not a numbered wave today.

3. **Should UI/Renderer Foundation precede Operational UX?**  
   Workspaces, widgets, and queues are UI-native; can domain models precede UI, or is UI foundation required first?

4. **Are Workspaces / Widgets / Queues / Bulk Operations domain-only at first, or runtime features?**  
   This determines whether Path A alone is sufficient or Paths B/C are mandatory.

5. **What is the smallest safe next wave?**  
   Minimum slice set that advances MVP without violating dependencies or guardrails.

6. **Does the roadmap sequencing doc need amendment?**  
   If a prerequisite wave is chosen, should `aix-mvp-sequencing.md` be updated to reflect Wave 7A (or renumbering)?

7. **When, if ever, should slice-021 be reopened?**  
   Only if capture renderer or capture-context read model is in the chosen path.

8. **How do deferred Wave 5 ports (current-principal accessor, discoverability filter) fit?**  
   Security-runtime slice, search-runtime wave, or remain deferred?

---

## 10. Final recommendation

| Action | Status |
|--------|--------|
| Implement Wave 7 now | **Do not** |
| Create Wave 7 planning document now | **Do not** — not until this alignment is reviewed and a path is chosen |
| Next step | **Wave 7 readiness / planning conversation** using this document and `docs/context/next-wave-roadmap-alignment-context.md` |
| After path is chosen | Author planning doc → define slices → OpenSpec proposal → implementation greenlight |

Wave 7 — Operational UX remains the **nominal strategic direction** after Wave 6. It is **not yet a safe implementation target**. The project should decide whether to approach it via domain-only modeling (Path A), prerequisite infrastructure (Path B), UI foundation (Path C), or a sequenced combination — and only then produce a Wave 7 (or Wave 7A) planning document.

---

## References

| Document | Role |
|----------|------|
| `docs/context/next-wave-roadmap-alignment-context.md` | Handoff context from Wave 6 closure |
| `docs/roadmap/aix-mvp-sequencing.md` | Official wave sequence |
| `docs/roadmap/aix-mvp-capability-board.md` | Wave 7 capability list |
| `docs/roadmap/aix-capability-dependencies.md` | Dependency gap source |
| `docs/roadmap/aix-capability-map.md` | Full capability domains |
| `docs/roadmap/aix-product-roadmap.md` | Product phases and principles |
| `ai/backlog/mvp/index.md` | Canonical slice registry (ends at slice-036) |
| `docs/reviews/wave-6-governance-mvp-review.md` | Wave 6 closure |
| `docs/reviews/post-wave-6-technical-debt-review.md` | Post-Wave 6 cleanup closure |
