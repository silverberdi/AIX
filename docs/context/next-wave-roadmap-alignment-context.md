# Next-Wave Roadmap Alignment — Context Handoff

**Created:** 2026-07-04  
**Purpose:** Hand off from the Wave 6 closure / post-Wave 6 cleanup conversation to a new conversation focused on **roadmap alignment and next-wave selection**.  
**Important:** The next conversation must **not** start implementation immediately. It should first align the roadmap and decide what the next wave should be.

---

## 1. Current project state

| Item | Value |
|------|--------|
| **Latest commit** | `fdba17a` — `docs(context): align post-wave-6 closure state` |
| **Working tree** | Clean |
| **Backend tests** | **516 passed / 0 failed** (`dotnet test backend/AIX.sln`) |
| **OpenSpec** | **18 passed / 0 failed** (`openspec validate --all`) |
| **Wave 6 — Governance MVP** | Complete and **CLOSED** (reviewed: `docs/reviews/wave-6-governance-mvp-review.md`) |
| **Post-Wave 6 cleanup** | Complete and **CLOSED** (reviewed: `docs/reviews/post-wave-6-technical-debt-review.md`) |
| **Control docs** | Aligned after cleanup |
| **Current focus** | Roadmap alignment / next-wave selection |
| **Wave 7** | **Not started** — no slice files, no OpenSpec change, no implementation |

### Recent commits (newest first)

| Commit | Message |
|--------|---------|
| `fdba17a` | docs(context): align post-wave-6 closure state |
| `126084d` | docs/reviews: add post-wave-6 technical debt review |
| `bce6346` | docs(context): align post-wave-6 control state |
| `6ec385c` | fix(metadata): remove nullable error warnings |
| `bb752b0` | chore(tests): downgrade FluentAssertions to v7 |
| `2d62e1e` | docs/reviews: add wave 6 governance MVP review |
| `4056277` | feat(governance): add governance application ports |
| `3fe3097` | feat(governance): add document type scope binding |
| `e78ffa2` | feat(governance): add audit event model |
| `9d9d37e` | feat(governance): add retention policy definitions |
| `6d86ec7` | feat(governance): add policy registry foundation |

### Post-Wave 6 cleanup completed

- **FluentAssertions / Xceed licensing:** Test projects downgraded to FluentAssertions v7 (`bb752b0`).
- **`AIX.Metadata` CS8629 nullable warnings:** Fixed via explicit failed-result error extraction (`6ec385c`).
- **Boundary/surface helper extraction:** Reviewed and **intentionally deferred** — local boundary tests remain in place.
- **Control docs:** Aligned after cleanup (`bce6346`, `fdba17a`).

### Frontend health (unchanged)

- Nx workspace exists; Angular 21 app at `apps/aix-ui`.
- Shared libs: `libs/shared-ui`, `libs/shared-core`.
- **PrimeNG 21:** Not installed yet.
- **Avalon theme:** Not configured yet.

---

## 2. Completed waves and architectural outcomes

### Wave 0 — Foundation (Done)

- **Slices:** 001–004  
- **Outcome:** `Document` aggregate, SharedKernel primitives, state transitions (Draft → Complete), file attachment model.  
- **Review:** `docs/reviews/wave-0-domain-review.md`

### Wave 1 — Document Type System (Done)

- **Slices:** 005–009  
- **Outcome:** `DocumentType` aggregate, versioning, keyword registry/groups, centralized keyword validation in `AIX.Metadata`.  
- **Review:** `docs/reviews/wave-1-domain-review.md`

### Wave 2 — Metadata & Layouts (Done)

- **Slices:** 010–015  
- **Outcome:** Field schema, version schema composition, keyword group assignment, layout schema, renderer contracts (`AIX.Metadata.Contracts`), schema validation integration. Composition vs layout separation enforced.  
- **Review:** `docs/reviews/wave-2-domain-review.md` — **PASS**

### Wave 3 — Capture MVP (Done through 016–020)

- **Slices:** 016–020 Done; **021 deferred/optional**  
- **Outcome:** Passive capture contracts (`AIX.Documents.Contracts`), metadata attachment, capture validation port, completion readiness, complete-with-capture enforcement. Documents/Metadata boundary healthy; no production `AIX.Documents` → `AIX.Metadata` reference.  
- **Review:** `docs/reviews/wave-3-domain-review.md` — **PASS**

### Wave 4 — Search MVP Domain Foundation (Done through 022–025)

- **Slices:** 022–025 Done; **026 deferred/optional**  
- **Outcome:** Passive `AIX.Search.Contracts` (`SearchDocument`), structured `SearchCriteria`, pure `SearchProjectionBuilder`, `SavedSearch` aggregate. `AIX.Search` references **`AIX.SharedKernel` + `AIX.Search.Contracts` only**. No persistence, APIs, indexing, or runtime search execution.  
- **Review:** `docs/reviews/wave-4-search-domain-review.md` — **PASS**

### Wave 5 — Security / Runtime Foundation (Done through 027–031)

- **Slices:** 027–031 Done  
- **Outcome:** Principal model, tenant/workspace boundary (`AccessContext`), authorization decision surface, search discoverability policy (contract-only bridge `AIX.Security` → `AIX.Search.Contracts`), runtime authorization boundary (`IAuthorizationEvaluator` + deny-by-default evaluator). **slice-031 narrowed** to the authorization-evaluation seam only.  
- **Review:** `docs/reviews/wave-5-security-runtime-foundation-review.md` — **PASS WITH NOTES**

### Wave 6 — Governance MVP (Done through 032–036)

- **Slices:** 032–036 Done  
- **Outcome:** Policy registry, retention definitions, audit event model, governance scope binding (opaque references), governance application ports (`IGovernancePolicyResolver`, `IGovernanceAuditEventRecorder` + empty/no-op implementations). `AIX.Governance` references **`AIX.SharedKernel` only** — no `AIX.Governance.Contracts`, no cross-BC references. Declarative/evidence-only; no execution, persistence, or adapters.  
- **Review:** `docs/reviews/wave-6-governance-mvp-review.md` — **PASS WITH NOTES**

### What the domain foundation stack looks like now

```
AIX.SharedKernel
├── AIX.Documents (+ AIX.Documents.Contracts)
├── AIX.Metadata (+ AIX.Metadata.Contracts)
├── AIX.Search (+ AIX.Search.Contracts)
├── AIX.Security → SharedKernel + Search.Contracts (contract-only bridge)
└── AIX.Governance → SharedKernel only
```

All six bounded contexts have pure domain (and selective application-port) foundations. The repository remains **mostly skeleton/placeholder** outside completed slices — no persistence, EF Core, HTTP APIs, MediatR, DI wiring, event bus/outbox, or real infrastructure adapters.

---

## 3. Known guardrails

These are locked decisions and recurring constraints. Do not violate them during roadmap alignment or subsequent implementation.

### Architecture

- **Modular monolith first** — no microservices during MVP.
- **Vertical Slice Architecture** — deliver behavior in thin slices with explicit Definition of Done.
- **Bounded Context isolation** — BCs reference `AIX.SharedKernel` only; integrate via contracts/events, not cross-BC domain references.
- **SharedKernel minimal** — primitives only (`Result`, `Entity`, IDs, clock, domain event base).
- **Extend existing placeholder projects** — do not duplicate `AIX.Security`, `AIX.Governance`, `AIX.Search`, etc.
- **No `*.Contracts` projects** unless a concrete cross-BC consumer is justified and approved.
- **Test-first execution** — behavior tests before or alongside implementation.
- **Use `ai/`** for agent context — never create `.ai/`.

### Scope discipline

- **No persistence, EF Core, APIs, MediatR, DI, UI, Infrastructure, event bus/outbox, or runtime adapters** unless an explicitly approved slice requires them.
- **Domain/application-first** for domain waves — no "we'll need it eventually" pull-forward.
- **Runtime search must not be exposed** until explicitly planned — even with Security discoverability rules in place, execution stays blocked.
- **No UI implementation** before a UI slice explicitly requires it.
- **No generic repository pattern** by default.

### Agent workflow

1. Read `ai/tasks/current-task.md` and the active slice file.
2. Read `ai/context/memory.md`, `current-state.md`, `active-decisions.md`, `known-pitfalls.md`.
3. Stay inside bounded contexts listed in the active slice.
4. Do not mark a slice **Done** without DoD verification and passing tests.

---

## 4. Deferred items

| Item | Status | Notes |
|------|--------|-------|
| **slice-021** — capture context contract | Deferred / Optional | Does not block Wave 3 closure. Required before API/UI renderer or capture-context read-model work. |
| **slice-026** — search match/evaluation policy | Deferred / Optional | Does not block Wave 4 closure. Matching/scoring/ranking belongs to a later, explicitly scheduled slice. |
| **Runtime search exposure** | Blocked | Must not be exposed until explicitly planned. Security foundation exists; execution path does not. |
| **Current-principal accessor** | Deferred from slice-031 | `ICurrentPrincipalAccessor` not implemented. |
| **Search-discoverability filter port** | Deferred from slice-031 | Filter port not implemented; slice-031 narrowed to authorization-evaluation seam only. |
| **Concrete authorization evaluators / adapters** | Deferred | Only deny-by-default baseline exists; no RBAC/policy-backed evaluators, host, transport, or DI wiring. |
| **Governance runtime/adapters** | Deferred | No binding reader, repository, persistence, policy execution, retention execution, or real adapters beyond empty/no-op ports. |
| **PrimeNG 21 installation** | Deferred | Dedicated UI task. |
| **Avalon theme setup** | Deferred | Dedicated UI task. |
| **Boundary/surface helper extraction** | Deferred | Reviewed post-Wave 6; local tests kept intentionally. |
| **Persistence / repositories** | Out of scope | Until explicitly planned. |
| **EF Core** | Out of scope | Until explicitly planned. |
| **HTTP APIs and controllers** | Out of scope | Beyond skeleton. |
| **MediatR / application-handler pipeline** | Out of scope | Until explicitly planned. |
| **UI workflows and feature screens** | Out of scope | Until explicitly planned. |
| **Infrastructure / event bus / outbox** | Out of scope | Until explicitly planned. |

---

## 5. What must not be pulled forward accidentally

During roadmap alignment or the next wave, **do not** start these without an explicit, approved slice:

1. **Persistence / EF Core / repositories** — domain models are in-memory only today.
2. **HTTP APIs, controllers, MediatR, DI container wiring** — no application runtime host exists.
3. **Runtime search execution** — criteria, projection, and saved-search models exist; no query engine, indexing, or exposed search path.
4. **Search matching/scoring/ranking** — slice-026 stays deferred.
5. **PrimeNG / Avalon / UI feature screens** — frontend is skeleton only.
6. **Governance policy execution, retention enforcement, tier movement, audit persistence** — declarative models and no-op ports only.
7. **Real authorization adapters** — current-principal accessor, discoverability filter, RBAC/policy-backed evaluators, host/transport.
8. **Duplicate BC projects** — extend existing placeholders (`AIX.Security`, `AIX.Governance`, etc.).
9. **New `*.Contracts` projects** without justified cross-BC consumer.
10. **Cross-BC domain references** — contracts-only bridges where explicitly approved (e.g., `AIX.Security` → `AIX.Search.Contracts`).
11. **slice-021 or slice-026** — unless roadmap alignment explicitly reopens them.
12. **Wave 7 implementation** — until roadmap is aligned, slices are defined, and an OpenSpec change is approved.

---

## 6. Candidate next-wave directions

**Do not treat any candidate as final until roadmap alignment completes.** The canonical sequencing doc names Wave 7, but capability dependencies may imply prerequisite work.

### What the roadmap documents say

| Source | Next named wave |
|--------|-----------------|
| `docs/roadmap/aix-mvp-sequencing.md` | **Wave 7 — Operational UX** — "Optimize operational workflows for SMEs." |
| `docs/roadmap/aix-mvp-capability-board.md` | Workspaces, Widgets, Queues, Bulk Operations |

However, `docs/roadmap/aix-capability-dependencies.md` shows several capabilities Wave 7 touches depend on layers not yet built:

- **Renderer & UX Engine** depends on Metadata + Security (Metadata ✓, Security domain ✓, but no renderer runtime or UI foundation).
- **Capture System** depends on Document Core + Metadata + **Renderer + Storage** (Renderer and Storage not built).
- **Storage** depends on **Platform Runtime** + Security (Platform Runtime not built).
- **Governance** (runtime) depends on Search (domain ✓, runtime ✗).

This tension — **Wave 7 named in sequencing vs. missing Platform Runtime / Storage / Renderer / API foundations** — is the core alignment question.

### Candidate directions (unordered; not pre-selected)

| Direction | What it would deliver | Dependency notes |
|-----------|----------------------|------------------|
| **Persistence foundation** | EF Core, repositories, PostgreSQL, tenant DB model | Prerequisite for Storage, APIs, and most runtime adapters. Not named as its own wave in sequencing but implied by Platform Runtime / Storage dependencies. |
| **API / application runtime foundation** | ASP.NET host, MediatR/handlers, DI, first vertical API slice | Enables exposing domain behavior; depends on persistence decisions. |
| **Runtime search exposure** | Query execution, indexing, discoverability filter integration | **Blocked** until explicitly planned. Security domain exists; match/evaluation (slice-026) and discoverability filter port deferred. |
| **UI foundation / PrimeNG / Avalon** | Install PrimeNG 21, configure Avalon, shared component shell | Prerequisite for Operational UX and capture renderer. No UI slice active. |
| **Capture context contract / renderer support** | slice-021 — read model for renderer/API capture context | Deferred/optional; needed before API/UI renderer work per Wave 3 review. |
| **Governance runtime / adapters** | Binding reader, policy resolver adapters, audit persistence, retention execution | Domain ports exist (empty/no-op); execution explicitly deferred from Wave 6. |
| **Search match / evaluation policy** | slice-026 — pure matching/scoring model | Deferred/optional from Wave 4; distinct from runtime search exposure. |
| **Wave 7 — Operational UX (as named)** | Workspaces, widgets, queues, bulk operations | Named in roadmap; likely needs UI foundation + possibly persistence/API prerequisites. |

---

## 7. Recommended reading for the next conversation

Read these **before** proposing or starting any implementation:

| Priority | File | Why |
|----------|------|-----|
| 1 | `ai/context/memory.md` | Operational memory — stage, stack, implementation reality |
| 2 | `ai/context/current-state.md` | Execution health, wave progress, blockers, deferred work |
| 3 | `ai/context/active-decisions.md` | Locked architectural/product choices |
| 4 | `ai/context/known-pitfalls.md` | Anti-patterns to avoid |
| 5 | `ai/backlog/mvp/index.md` | Canonical slice registry and status |
| 6 | `docs/roadmap/aix-mvp-sequencing.md` | Official wave sequence (Wave 7 named here) |
| 7 | `docs/roadmap/aix-capability-dependencies.md` | Dependency graph — reveals prerequisite gaps |
| 8 | `docs/reviews/wave-6-governance-mvp-review.md` | Wave 6 closure verdict and deferred concerns |
| 9 | `docs/reviews/post-wave-6-technical-debt-review.md` | Cleanup closure; confirms no Wave 7 work started |

**Supplementary (as needed):**

- `docs/roadmap/aix-mvp-capability-board.md` — Wave 7 capability list
- `docs/roadmap/aix-capability-map.md` — Full capability domain map
- `ai/planning/wave-6-governance-mvp.md` — Wave 6 planning precedent
- `ai/planning/wave-5-security-runtime-foundation.md` — Wave 5 planning precedent
- `docs/reviews/wave-5-security-runtime-foundation-review.md` — Deferred ports from slice-031

---

## 8. Explicit questions for the next conversation

Answer these during roadmap alignment **before** authoring slices or opening an OpenSpec change:

1. **What does the roadmap say is next after Governance MVP?**  
   Wave 7 — Operational UX is named in `aix-mvp-sequencing.md`. Does the capability dependency map support going there directly, or are prerequisite waves (Platform Runtime, Storage, Renderer, API) required first?

2. **Are we ready for persistence, runtime/API, UI, or another domain wave?**  
   Six BCs have domain foundations. None have persistence or HTTP exposure. Which gap is the highest-leverage next step?

3. **Do slice-021 or slice-026 need to be reopened now, or remain deferred?**  
   slice-021 becomes necessary before API/UI renderer work. slice-026 is pure match/evaluation modeling. Neither blocks current closure state.

4. **What is the smallest safe next wave?**  
   Given guardrails (domain-first, no accidental pull-forward), what is the minimum slice set that advances the MVP without violating dependencies or scope discipline?

5. **What must stay blocked?**  
   Confirm: runtime search, persistence, APIs, UI features, governance execution, real auth adapters, and infrastructure remain blocked until explicitly planned and sliced.

6. **How do deferred Wave 5 ports (current-principal accessor, discoverability filter) fit?**  
   Are they part of the next wave, a follow-on security slice, or still deferred?

7. **Is Wave 7 Operational UX a backend wave, a frontend wave, or a full-stack wave?**  
   The capability board lists UX features; no Wave 7 planning doc or slices exist yet.

---

## 9. Ready-to-paste opening prompt

Copy everything below into a new conversation:

---

**AIX — Roadmap alignment and next-wave selection (post-Wave 6)**

Wave 6 (Governance MVP) and post-Wave 6 cleanup are complete and closed. Do **not** start implementation yet.

**Your task:** Align the roadmap and decide what the next wave should be. Read the handoff context and recommended sources first, then produce a recommendation — not code.

**Start by reading:**
- `docs/context/next-wave-roadmap-alignment-context.md` (this handoff)
- `ai/context/memory.md`
- `ai/context/current-state.md`
- `ai/context/active-decisions.md`
- `ai/context/known-pitfalls.md`
- `ai/backlog/mvp/index.md`
- `docs/roadmap/aix-mvp-sequencing.md`
- `docs/roadmap/aix-capability-dependencies.md`
- `docs/reviews/wave-6-governance-mvp-review.md`
- `docs/reviews/post-wave-6-technical-debt-review.md`

**Current state:**
- Backend: 516 passed / 0 failed; OpenSpec: 18 passed / 0 failed; working tree clean
- Latest commit: `fdba17a`
- Waves 0–6 complete; Wave 7 not started
- slice-021 and slice-026 deferred/optional; runtime search blocked

**Deliverables for this conversation:**
1. Answer the explicit alignment questions in the handoff doc (section 8).
2. Reconcile Wave 7 (Operational UX) in the sequencing doc with capability dependency gaps (Platform Runtime, Storage, Renderer, API/UI foundations).
3. Recommend the smallest safe next wave with rationale — or recommend a prerequisite wave if Wave 7 is not yet viable.
4. List what must remain blocked.
5. If a wave is chosen, outline what planning artifacts are needed next (planning doc, slice inventory, OpenSpec proposal) — but do **not** implement or create slices unless I explicitly approve.

**Hard constraints:**
- No production code, tests, or OpenSpec changes in this conversation unless I explicitly ask.
- Do not pull forward persistence, EF Core, APIs, MediatR, UI, runtime search, governance execution, or infrastructure without an approved slice.
- Extend existing BC placeholder projects; do not duplicate them.

---

*End of handoff document.*
