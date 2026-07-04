# Wave 8 Planning — Persistence Foundation

> **Planning snapshot.** Live execution status is in `ai/tasks/current-task.md` and `ai/backlog/mvp/index.md`. Do not infer current implementation status from this planning file alone.

**Status:** PLANNING ONLY — no OpenSpec proposal yet, no implementation authorized.
**Date:** 2026-07-04
**Roadmap anchor:** Post-Wave 7 review recommends **Persistence Foundation** as the next substantive wave (`docs/reviews/post-wave-7-roadmap-context-review.md`, commit 9268999).
**Prerequisite:** Wave 7 — Operational UX Foundation **closed and reviewed** (`docs/reviews/wave-7-operational-ux-foundation-review.md`, commit bcab40a). Post-Wave 7 cleanup / alignment **complete** (commit f8f0379).

**Current source-of-truth commits:**

| Commit | Role |
|--------|------|
| `bcf233d` | docs(context): set wave 8 planning focus |
| `f8f0379` | docs(context): align post-wave-7 planning state |
| `9268999` | docs(reviews): add post-wave-7 roadmap context review |
| `bcab40a` | docs(reviews): add wave 7 operational UX foundation review |

**This document is not `proposal.md`, not `tasks.md`, and not a spec.** It is a planning artifact only. No production code, tests, OpenSpec changes, package installation, migrations, or slice backlog entries should be created from this document alone.

---

## 0. Where we are

Waves 0–7 are closed. The domain/application foundation layer is strong; the runtime/infrastructure layer is absent by design.

| Check | Status |
|-------|--------|
| Backend tests | **755 passed / 0 failed** (Wave 7 review) |
| OpenSpec `validate --all` | **23 passed / 0 failed** |
| Active OpenSpec changes | **None** |
| Working tree | Clean after commit `f8f0379` |
| Wave 7 — Operational UX Foundation | **Closed / reviewed** |
| slice-021 | **Deferred / Optional** — not reopened |
| slice-026 | **Deferred / Optional** — not reopened |
| Runtime search | **Blocked** until explicitly planned |

**Standing constraints carried into Wave 8:**

- *Domain-first, slice-scoped delivery* — no big-bang infrastructure.
- *BC isolation* — BC references stay explicit and reviewed; domain projects avoid cross-BC domain references; contract-only references are allowed only where justified and already reviewed (e.g., `AIX.Security` → `AIX.Search.Contracts`). `AIX.Operational` specifically references `AIX.SharedKernel` only and has no `AIX.Operational.Contracts`.
- *No generic repository pattern by default* — introduce persistence only when a slice requires it (`ai/context/active-decisions.md`).
- *No persistence work before the corresponding slice* — EF Core, PostgreSQL, DbContext, and migrations remain absent until an approved OpenSpec proposal authorizes them.
- *Runtime search stays blocked* — persistence does not unblock search execution.
- *slice-021 and slice-026 stay deferred* — not prerequisites for persistence foundation.

---

## 1. Why Wave 8 exists

Waves 0–7 delivered a strong **domain/application foundation** across Document Core, Metadata, Capture, Search, Security, Governance, and Operational UX. Each wave followed a deliberate discipline: pure domain models, selective application ports with safe empty defaults, and explicit deferral of runtime/infrastructure concerns.

That discipline succeeded. It also leaves the **largest structural gap** in the capability dependency map: **persistence and storage**.

### The gap is intentional and now actionable

Multiple bounded contexts already expose application ports awaiting real adapters:

| BC | Port | Current default |
|----|------|-----------------|
| Operational | `IOperationalWorkspaceDefinitionReader` | `EmptyOperationalWorkspaceDefinitionReader` → `null` |
| Governance | `IGovernancePolicyResolver` | `EmptyGovernancePolicyResolver` → empty collection |
| Governance | `IGovernanceAuditEventRecorder` | `NoOpGovernanceAuditEventRecorder` → no-op |
| Search | (none yet) | `SavedSearch` aggregate exists with no store |
| Documents | (in-memory only) | `Document` aggregate has no durable store |

Operational workspace definitions, saved searches, governance scope bindings, audit evidence, and document aggregates are **meaningless at runtime without durable storage**. UI, API, Operational UX runtime, governance execution, and search runtime all **depend on** persistence; none should leapfrog it.

### Post-Wave 7 review recommendation

The post-Wave 7 roadmap/context review (`docs/reviews/post-wave-7-roadmap-context-review.md`) ranked **Persistence Foundation** as the **strongest candidate** for the next substantive wave after cleanup:

1. Addresses the largest dependency gap identified in Wave 7 readiness Path B assessment.
2. Unblocks adapters for Operational, Governance, Search, and Documents without requiring more domain models.
3. Aligns with the dependency map: Storage depends on Platform Runtime; Platform Runtime and persistence may be sequenced together or with persistence leading on minimal tenant context.
4. Preserves domain-first discipline via **slice-scoped persistence** — repositories for explicit aggregates only, not big-bang infrastructure.

### What Wave 8 is not

Wave 8 is **not** an API wave, a UI wave, a runtime search wave, or a governance execution wave. It is the **infrastructure foundation** that makes those waves possible later — introduced incrementally, slice by slice, with explicit OpenSpec authorization for each step.

---

## 2. Current foundation inventory

### What exists (domain/application layer)

| Capability | BC / location | Delivered | Notes |
|------------|---------------|-----------|-------|
| **Documents / Capture** | `AIX.Documents`, `AIX.Documents.Contracts` | Waves 0–3 (slices 001–004, 016–020) | `Document` aggregate, files, metadata attachment, validation port, completion enforcement; in-memory only |
| **Metadata** | `AIX.Metadata`, `AIX.Metadata.Contracts` | Waves 1–2 (slices 005–015) | Document types, schemas, layouts, renderer **contracts**; no renderer runtime |
| **Search domain** | `AIX.Search`, `AIX.Search.Contracts` | Wave 4 (slices 022–025) | `SearchCriteria`, projection builder, `SavedSearch` aggregate; **runtime search blocked** |
| **Security domain/application seam** | `AIX.Security` | Wave 5 (slices 027–031) | Principal, `TenantId`/`WorkspaceId`/`AccessContext`, authorization decision surface, discoverability policy, `IAuthorizationEvaluator` (deny-by-default); no runtime adapters |
| **Governance domain/application ports** | `AIX.Governance` | Wave 6 (slices 032–036) | Policy registry, retention definitions, audit model, scope binding, resolver/recorder ports (empty/no-op defaults) |
| **Operational domain/application ports** | `AIX.Operational` | Wave 7 (slices 037–041) | Workspace, widget, queue, bulk-intent models; `IOperationalWorkspaceDefinitionReader` (null-return default); **`AIX.SharedKernel` only** |
| **Platform tenant/workspace concepts** | Architecture docs, `AIX.Security` models | Partial | `TenantId`, `WorkspaceId`, `AccessContext` model isolation boundaries; **no Platform Runtime**, no tenant resolver, no provisioning |

**OpenSpec canonical specs (23):** All validate. No active OpenSpec changes.

**Passive contracts (where justified):**

- `AIX.Documents.Contracts` — zero project references
- `AIX.Metadata.Contracts` — renderer DTOs
- `AIX.Search.Contracts` — passive `SearchDocument` projection
- `AIX.Security` → `AIX.Search.Contracts` — contract-only bridge (slice-030)

**No `AIX.Operational.Contracts`, `AIX.Governance.Contracts`, or `AIX.Security.Contracts`.**

### What is deliberately absent (runtime/infrastructure layer)

| Concern | Status |
|---------|--------|
| EF Core | Not installed |
| PostgreSQL integration | Not configured |
| DbContext | None |
| Migrations | None |
| Repositories / persistence adapters | None |
| Infrastructure projects/adapters (beyond placeholders) | `AIX.Infrastructure` skeleton only; BC `Infrastructure/` folders empty |
| Runtime host / DI composition | Skeleton API projects only (`AIX.Platform.Api`, `AIX.Business.Api`) |
| HTTP APIs (behavioral) | Skeleton only |
| MediatR / handler pipeline | Deferred |
| UI / PrimeNG / Avalon | Not installed |
| Runtime search / indexing / query execution | **Blocked** |
| Event bus / outbox | Deferred |
| Queue processors / bulk operation execution | Deferred |
| Governance execution / retention enforcement | Deferred |
| Audit event emission pipeline | Deferred |
| OCR / file processing runtime | Deferred |
| Platform Runtime (tenant resolver, provisioning) | Not delivered as slices |

### Foundation layer diagram (post-Wave 7)

```
Foundation Layer (delivered)
├── Document Core          ✓  Waves 0–3
├── Metadata System        ✓  Waves 1–2 (+ renderer contracts)
├── Search (domain)        ✓  Wave 4 (no runtime)
├── Security & Authorization ✓  Wave 5 (domain + authorization seam; no runtime adapters)
├── Governance (domain)    ✓  Wave 6 (no execution)
├── Operational UX (domain)  ✓  Wave 7 (no runtime)
└── Platform Runtime         ✗  Not delivered

Runtime / Infrastructure Layer (all absent)
├── Persistence / EF Core    ✗  ← Wave 8 target
├── Storage abstraction        ✗
├── HTTP API / application host ✗  (skeleton only)
├── MediatR / DI / Infrastructure ✗
├── UI / renderer runtime      ✗
├── Event bus / outbox           ✗
├── Runtime search               ✗  (blocked)
└── Governance / Operational execution ✗
```

---

## 3. Persistence architecture decision space

Wave 8 planning must analyze structural options **without choosing implementation prematurely**. The first OpenSpec proposal (likely slice-042) should **lock decisions** from this section; until then, these are planning hypotheses only.

### Option A — Per-BC DbContext

Each bounded context owns its own `DbContext` (e.g., `OperationalDbContext`, `GovernanceDbContext`, `SearchDbContext`).

| Dimension | Assessment |
|-----------|------------|
| **Benefits** | Strong BC isolation; migrations scoped per context; aligns with modular monolith folder layout (`Infrastructure/` per BC); limits cross-BC EF coupling |
| **Risks** | Multiple contexts against one tenant database require coordinated migration ordering; connection management duplication; harder cross-aggregate queries (usually desirable to avoid) |
| **Modular monolith fit** | **High** — matches existing BC project boundaries |
| **BC isolation impact** | **Positive** — EF types stay inside BC Infrastructure |
| **Test impact** | Each BC can own integration test fixtures; more test projects or shared test harness needed |
| **Allowed in Wave 8?** | **Yes** — strong candidate for MVP |

### Option B — Shared application DbContext with per-BC mappings

Single `AixDbContext` (or `BusinessDbContext`) with entity configurations grouped by BC namespace/folder.

| Dimension | Assessment |
|-----------|------------|
| **Benefits** | Single migration stream per tenant database; simpler integration test setup; one connection per request |
| **Risks** | Central DbContext becomes a coupling surface; BC teams may accidentally share entities; violates "extend BC placeholders" if a new monolithic context project appears without guardrails |
| **Modular monolith fit** | **Moderate** — works if configurations are strictly partitioned and BC Infrastructure owns its configurations |
| **BC isolation impact** | **Negative unless disciplined** — requires strict configuration ownership and no cross-BC navigation properties |
| **Test impact** | Simpler single-database integration tests; risk of tests coupling unrelated BC tables |
| **Allowed in Wave 8?** | **Yes, with guardrails** — acceptable if configurations remain BC-owned and no cross-BC entity references |

### Option C — Infrastructure-per-BC adapters (no shared DbContext project)

Each BC's `Infrastructure/` folder contains EF configurations, repositories/adapters, and optionally a BC-local DbContext; shared bootstrap lives in `AIX.Infrastructure` only for cross-cutting concerns (connection factory, tenant scope).

| Dimension | Assessment |
|-----------|------------|
| **Benefits** | Matches architecture map (`BC persistence / adapter → src/AIX.<Context>/Infrastructure/`); keeps domain/application pure; adapters implement existing ports |
| **Risks** | Requires clear decision on whether DbContext is per-BC (A) or shared (B); `AIX.Infrastructure` must not become a junk drawer |
| **Modular monolith fit** | **High** — aligns with documented project layout |
| **BC isolation impact** | **Positive** — domain never references EF |
| **Test impact** | Adapter tests per slice; integration tests target specific port implementations |
| **Allowed in Wave 8?** | **Yes** — recommended pattern regardless of A vs B |

### Option D — Single infrastructure project for MVP

One new `AIX.Persistence` (or expand `AIX.Infrastructure`) holding all EF Core, all migrations, all repositories.

| Dimension | Assessment |
|-----------|------------|
| **Benefits** | Fastest initial setup; one place for packages and migrations |
| **Risks** | **Big-bang anti-pattern**; contradicts slice-scoped delivery; creates cross-BC coupling hub; harder to review per-slice diffs |
| **Modular monolith fit** | **Low** — fights BC ownership model |
| **BC isolation impact** | **Negative** — central project attracts cross-BC references |
| **Test impact** | Monolithic test suite; unclear slice boundaries |
| **Allowed in Wave 8?** | **No** — reject as primary strategy; at most a thin shared connection/tenant-scope helper in `AIX.Infrastructure` |

### Option E — Tenant database strategy aligned with active decisions

Per `ai/context/memory.md` and `ai/context/architecture-map.md`:

- **PostgreSQL** is the canonical database.
- **One database per tenant** for business data.
- **Platform DB** for registry and identity (separate from business data).
- Tokens carry identity/context only — never connection strings.

| Dimension | Assessment |
|-----------|------------|
| **Benefits** | Matches locked architecture; strong tenant isolation; aligns with future `TenantRuntimeResolver` flow |
| **Risks** | Wave 8 cannot deliver full Platform Runtime; persistence slices must accept **explicit tenant context** (parameter or scope) without building the resolver |
| **Modular monolith fit** | **Required** — not optional |
| **BC isolation impact** | Neutral — tenant scope is orthogonal to BC boundaries |
| **Test impact** | Integration tests need a tenant-scoped database strategy (single test tenant DB, Testcontainers, or in-memory provider with documented limitations) |
| **Allowed in Wave 8?** | **Yes — mandatory planning constraint**; full provisioning UI/API/resolver deferred |

### Planning recommendation (hypothesis, not locked)

Combine **Option C** (BC Infrastructure adapters) with either **Option A** (per-BC DbContext) or **Option B** (shared DbContext with BC-owned configurations) — decision deferred to slice-042. Reject **Option D** as the primary strategy. Enforce **Option E** tenant assumptions in all schema design.

---

## 4. Tenant and workspace persistence considerations

### Authority: active decisions and architecture map

| Decision | Source | Implication for Wave 8 |
|----------|--------|--------------------------|
| PostgreSQL canonical | `ai/context/active-decisions.md`, `ai/context/memory.md` | EF Core + Npgsql provider when authorized |
| One DB per tenant (business data) | `ai/context/architecture-map.md`, `ai/context/memory.md` | Business aggregates live in tenant-scoped databases; schema design must not assume a single shared business database |
| Platform DB separate | `ai/context/architecture-map.md` | Tenant registry, identity — **not** Wave 8 business persistence target |
| `TenantId` / `WorkspaceId` exist as domain types | Wave 5 slice-028 | Security models isolation; they do **not** resolve tenants |
| No generic repository by default | `ai/context/active-decisions.md` | Slice-specific adapters, not a framework |

### Platform tenant identity vs business tenant data

- **Platform tenant identity:** registry entry, provisioning state, connection metadata, auth/session — lives in Platform DB and Platform Runtime (not delivered).
- **Business tenant data:** documents, metadata definitions, saved searches, operational workspace definitions, governance bindings, audit records — lives in **per-tenant business databases**.

Wave 8 persistence targets **business tenant data** only. Platform registry persistence is a **Platform Runtime** concern and should not be pulled into Wave 8 unless a future slice explicitly scopes minimal platform registry tables — **not recommended** as an early Wave 8 slice.

### How persistence planning must avoid single-tenant assumptions

Even before `TenantRuntimeResolver` exists, Wave 8 schema and adapter design must:

1. **Accept tenant context explicitly** — adapters receive `TenantId` (or a tenant-scoped unit-of-work factory interface) rather than assuming a single connection string in configuration.
2. **Avoid global static DbContext** — no singleton database assumption.
3. **Design tables for tenant-scoped databases** — within a tenant DB, rows need not repeat `TenantId` on every table if the database itself is tenant-scoped; however, **`WorkspaceId` or equivalent scoping** may still be required for multi-workspace tenants on operational/governance data.
4. **Document the bootstrap path** — integration tests and local dev may use a single test tenant database; this is a **test/dev simplification**, not an architectural single-tenant decision.

### What can be deferred

| Concern | Rationale |
|---------|-----------|
| Full provisioning UI | Platform Runtime / UI wave |
| Tenant management API | Platform Runtime wave |
| Runtime tenant resolver (`TenantRuntimeResolver`) | Platform Runtime wave; persistence adapters accept injected tenant context |
| Multi-tenant operational UX | UI + API waves after persistence |
| Platform DB schema / EF mappings | Separate from business persistence |
| Secret store / connection string rotation | Platform Runtime |
| Cross-tenant admin queries | Out of MVP scope |

### What cannot be ignored

| Concern | Rationale |
|---------|-----------|
| Aggregate tables compatible with tenant-scoped storage | Locked architecture decision |
| Future runtime resolution must be possible | Adapters must not hardcode a single connection string into domain code |
| `TenantId` available at adapter boundary | Even if not stored on every row, tenant scope must be explicit in adapter/factory design |
| Migration strategy per tenant database | Operations model — document even if first slice uses one test DB |

---

## 5. Candidate Wave 8 scope

At **planning level only**, Wave 8 may include the following themes. None are authorized until respective OpenSpec proposals are approved.

### In scope (when sliced and approved)

| Theme | Description |
|-------|-------------|
| **Persistence project/folder strategy** | Where EF Core packages live; BC `Infrastructure/` vs shared bootstrap; solution folder structure |
| **EF Core package introduction** | `Microsoft.EntityFrameworkCore`, design-time tools — first authorized in foundation slice |
| **PostgreSQL provider choice** | `Npgsql.EntityFrameworkCore.PostgreSQL` — canonical per active decisions |
| **Base persistence conventions** | Naming, configuration patterns, owned types vs tables, strongly-typed ID conversions, no domain entity EF attributes |
| **Migrations strategy** | Who owns migrations (BC vs shared); per-tenant application model; baseline migration approach |
| **Test strategy** | Integration tests behind explicit slice boundaries; test database approach (Testcontainers PostgreSQL, local Docker, or documented in-memory limitations) |
| **Repository/adapter pattern decision** | Port implementations vs direct DbContext in handlers — prefer **existing application port adapters** over new generic repositories |
| **First persisted aggregate candidates** | See §8 — introduced one slice at a time |
| **Minimal persistence-backed application ports** | Where already justified: e.g., `IOperationalWorkspaceDefinitionReader` implementation after operational workspace persistence exists |
| **Durable audit/retention consideration** | Schema/design notes for append-only audit storage and retention metadata — **planning and schema only**, not enforcement |

### Wave 8 delivery model

Follow the established pattern from Waves 4–7:

1. **Planning document** (this file) — no implementation.
2. **Roadmap/backlog amendment** — after planning accepted.
3. **OpenSpec proposal per slice** — explicit in/out of scope.
4. **Implementation** — only after proposal approved.
5. **Sync/archive** — delta specs if behavioral surface changes.

---

## 6. Explicit out of scope

The following remain **out of scope** for Wave 8 unless a future planning revision explicitly reopens them (unlikely):

| Category | Items |
|----------|-------|
| **API layer** | HTTP controllers, minimal API endpoints, OpenAPI exposure, `AIX.Business.Api` behavioral wiring |
| **Application runtime** | MediatR, command/query handlers, DI host composition, middleware pipeline |
| **UI** | Angular, PrimeNG 21, Avalon, renderer runtime, operational screens |
| **Search runtime** | Indexing, query execution, paging, match/score/rank, `slice-026` |
| **Operational runtime** | Queue processors, bulk operation execution, widget data binding, background workers |
| **Governance runtime** | Policy evaluation, retention enforcement, tier movement, disposition |
| **Audit pipeline** | Audit event **emission** from domain factories, outbox, event bus, background publish |
| **Messaging** | Event bus, outbox pattern implementation, integration events |
| **Capture runtime** | OCR, file processing pipeline, storage provider abstraction execution |
| **Deferred slices** | slice-021 (capture context contract), slice-026 (search match evaluation) |
| **Cross-BC domain references** | Documents→Metadata production refs, Operational→Search, etc. |
| **New Contracts projects** | Unless a passive consumer is explicitly justified and approved |
| **Platform Runtime** | Tenant resolver, provisioning API/UI, Platform DB EF mappings (deferred as primary work) |
| **Security runtime adapters** | `ICurrentPrincipalAccessor`, discoverability filter, real `IAuthorizationEvaluator` |
| **Big-bang delivery** | All tables, all BCs, all ports in one slice |

---

## 7. First persisted aggregate candidates

Evaluation only — **no blind selection**. Order should follow dependency leverage, BC isolation, and existing application ports.

### Operational workspace definitions (workspace + widgets + queues + bulk intents)

| Dimension | Assessment |
|-----------|------------|
| **Why tempting** | Wave 7 closed with `IOperationalWorkspaceDefinitionReader` returning `null`; natural first vertical slice; same-BC composition (`OperationalWorkspaceDefinition`); no cross-BC refs |
| **Dependencies** | slice-042/043 foundation decisions; EF Core authorized |
| **Risk** | Composed read model spans four entity types — slice must define persistence shape without turning `OperationalWorkspaceDefinition` into a domain aggregate |
| **Good first aggregate slice?** | **Yes — strong candidate after foundation slices (044)** |

### SavedSearch

| Dimension | Assessment |
|-----------|------------|
| **Why tempting** | Pure aggregate already exists (`SavedSearch` + `SearchCriteria`); self-contained in `AIX.Search`; enables future UI saved-search features |
| **Dependencies** | EF Core; `SearchCriteria` serialization strategy (owned JSON vs normalized tables) |
| **Risk** | Criteria serialization complexity; no application port yet — may need a new read/write port or repository interface in a dedicated slice |
| **Good first aggregate slice?** | **Yes — good second or third aggregate slice (045)** |

### Governance policy registry / scope bindings

| Dimension | Assessment |
|-----------|------------|
| **Why tempting** | `IGovernancePolicyResolver` awaits DB-backed implementation; policies + bindings are declarative |
| **Dependencies** | Foundation slices; retention definitions may compose with policies |
| **Risk** | Multiple entity types (policy, retention definition, scope binding); resolver port semantics must stay read-only; opaque `GovernanceScopeReference` mapping deferred |
| **Good first aggregate slice?** | **Moderate — after operational or saved search (046)** |

### Retention definitions

| Dimension | Assessment |
|-----------|------------|
| **Why tempting** | Declarative value objects tied to `GovernancePolicyId` |
| **Dependencies** | Governance policy persistence |
| **Risk** | Low value without policy registry persisted first; enforcement explicitly out of scope |
| **Good first aggregate slice?** | **No — bundle with governance policy slice or defer** |

### Documents (+ captured metadata)

| Dimension | Assessment |
|-----------|------------|
| **Why tempting** | Core DMS aggregate; highest product value |
| **Dependencies** | Metadata references, file storage abstraction, likely largest schema; Capture path complexity |
| **Risk** | **Highest complexity** — events, files, metadata payloads, completion state; pulls toward storage abstraction; cross-cutting |
| **Good first aggregate slice?** | **No for first slice — defer to later Wave 8 or Wave 9 slice** |

### Metadata document attachments / captured metadata

| Dimension | Assessment |
|-----------|------------|
| **Why tempting** | Capture path needs durable metadata |
| **Dependencies** | Document persistence; metadata schema references |
| **Risk** | Not a standalone aggregate — part of Document persistence |
| **Good first aggregate slice?** | **No — part of future Document persistence slice** |

### Audit events

| Dimension | Assessment |
|-----------|------------|
| **Why tempting** | `IGovernanceAuditEventRecorder` port exists; append-only store is a well-scoped pattern |
| **Dependencies** | Foundation slices; governance domain types |
| **Risk** | **Emission pipeline out of scope** — persistence-only recorder adapter stores events but domain factories must not emit yet; JSON payload sizing; correlation fields |
| **Good first aggregate slice?** | **Moderate — viable as focused slice (047) after governance policies or in parallel; not first** |

### Recommended aggregate sequencing (hypothesis)

1. **Foundation** (042–043) — decisions + project conventions
2. **Operational workspace persistence** (044) — highest port readiness, same-BC, Wave 7 momentum
3. **SavedSearch persistence** (045) — isolated BC, existing aggregate
4. **Governance policy + scope binding persistence** (046) — enables resolver adapter
5. **Audit event persistence** (047) — append-only store backing recorder port

**Document persistence** — plan as a subsequent slice (048+) outside this initial inventory unless planning revision expands Wave 8.

---

## 8. Recommended Wave 8 slice inventory

> **NOT backlog-approved. NOT OpenSpec proposals.** Candidate slices for planning conversation only. Do not add to `ai/backlog/mvp/index.md` until planning is accepted.

Numbering continues from slice-041.

### slice-042-persistence-foundation-decision

| Field | Content |
|-------|---------|
| **Goal** | Lock Wave 8 persistence architecture decisions before any EF Core code |
| **Depends on** | This planning document accepted |
| **In scope** | Decision record: DbContext strategy (A vs B), adapter placement (C), tenant DB assumptions (E), migration ownership, package location, test database approach, repository vs port-adapter pattern |
| **Out of scope** | EF Core installation, entity mappings, migrations, any aggregate persistence, APIs, DI |
| **Expected artifacts** | OpenSpec proposal + delta spec for persistence foundation decisions; planning decision section in proposal |
| **Validation** | `openspec validate`; no backend production code required if decision-only |
| **Include/defer** | **Include first** — nothing else should proceed without locked decisions |

### slice-043-persistence-project-and-conventions

| Field | Content |
|-------|---------|
| **Goal** | Introduce EF Core + PostgreSQL packages and base conventions per slice-042 decisions |
| **Depends on** | slice-042 |
| **In scope** | Project/package setup, folder structure, baseline DbContext (empty or minimal), design-time factory, first empty migration or schema bootstrap, persistence conventions doc/spec, integration test harness skeleton |
| **Out of scope** | Business entity mappings, application port adapters, APIs, MediatR, tenant resolver |
| **Expected artifacts** | Infrastructure project changes, test harness, conventions spec, initial migration (empty/baseline only) |
| **Validation** | Build succeeds; integration test connects to test PostgreSQL; `openspec validate` |
| **Include/defer** | **Include second** — establishes tooling without aggregate risk |

### slice-044-operational-workspace-persistence

| Field | Content |
|-------|---------|
| **Goal** | Persist operational workspace, widget, queue, and bulk-intent definitions; implement `IOperationalWorkspaceDefinitionReader` |
| **Depends on** | slice-043, Wave 7 domain/application types |
| **In scope** | EF configurations for Operational entities, adapter implementing `IOperationalWorkspaceDefinitionReader`, composed read hydration to `OperationalWorkspaceDefinition`, integration tests |
| **Out of scope** | APIs, UI, queue processors, bulk execution, cross-BC refs, `AIX.Operational.Contracts`, runtime search scope evaluation |
| **Expected artifacts** | `AIX.Operational/Infrastructure/` adapter, migration(s), delta spec, tests |
| **Validation** | Full solution tests pass; reader returns hydrated definition for seeded workspace; boundary tests still pass (SharedKernel-only production refs in Domain/Application) |
| **Include/defer** | **Include** — best first aggregate slice; directly replaces null-return reader |

### slice-045-saved-search-persistence

| Field | Content |
|-------|---------|
| **Goal** | Persist `SavedSearch` aggregates with serialized `SearchCriteria` |
| **Depends on** | slice-043 |
| **In scope** | EF mapping for `SavedSearch`, criteria serialization strategy, load/save adapter (port TBD in proposal), integration tests |
| **Out of scope** | Search execution, indexing, runtime search, authorization filtering, APIs |
| **Expected artifacts** | `AIX.Search/Infrastructure/` adapter, migration(s), delta spec, tests |
| **Validation** | Round-trip save/load preserves criteria equality; boundary tests pass |
| **Include/defer** | **Include** — good second aggregate; isolated BC |

### slice-046-governance-policy-persistence

| Field | Content |
|-------|---------|
| **Goal** | Persist governance policies, retention definitions, and scope bindings; implement DB-backed `IGovernancePolicyResolver` |
| **Depends on** | slice-043 |
| **In scope** | EF mappings for policy registry + retention definitions + scope bindings, resolver adapter returning policy IDs for scope, integration tests |
| **Out of scope** | Policy execution, retention enforcement, audit emission from factories, APIs, scope reference → DocumentTypeId resolution |
| **Expected artifacts** | `AIX.Governance/Infrastructure/` adapter, migration(s), delta spec, tests |
| **Validation** | Resolver returns expected policy IDs for seeded bindings; empty scope still valid; boundary tests pass |
| **Include/defer** | **Include** — enables governance read path; moderate complexity |

### slice-047-audit-event-persistence

| Field | Content |
|-------|---------|
| **Goal** | Persist audit events via DB-backed `IGovernanceAuditEventRecorder` |
| **Depends on** | slice-043 (optionally slice-046 for governance cohesion) |
| **In scope** | Append-only audit table, recorder adapter, integration tests |
| **Out of scope** | Domain factory audit emission, outbox, bus, retention enforcement, query API |
| **Expected artifacts** | `AIX.Governance/Infrastructure/` recorder adapter, migration(s), delta spec, tests |
| **Validation** | Record persists event; recorder remains sync void; no emission pipeline |
| **Include/defer** | **Include later** — valuable but not blocking operational/search read paths; can defer if Wave 8 scope tightens |

### Optional later candidate (not numbered in backlog yet)

**slice-048-document-persistence** — Document aggregate + captured metadata persistence. High value, high complexity; likely spans Wave 8 tail or Wave 9. Requires separate planning discussion.

---

## 9. Recommended first OpenSpec proposal candidate

### What should the first proposal be?

**slice-042-persistence-foundation-decision**

### Why is it first?

1. **No EF Core code without decisions** — active decisions forbid persistence before slice authorization; architecture options A–E must be resolved first.
2. **Prevents rework** — aggregate slices (044–047) depend on DbContext strategy, tenant assumptions, migration ownership, and test harness approach.
3. **Matches Wave 5–7 pattern** — foundation/decision slices preceded domain modeling slices in prior waves.
4. **Lowest risk** — a decision-only or decision-plus-minimal-spec proposal can validate OpenSpec workflow without database migrations.
5. **Post-Wave 7 review alignment** — "do not defer tenant-scoping decisions implicitly during EF Core introduction."

### What must it decide?

| Decision | Options |
|----------|---------|
| DbContext ownership | Per-BC (A) vs shared with BC configurations (B) |
| Adapter placement | BC `Infrastructure/` (C) — required |
| Shared bootstrap scope | What lives in `AIX.Infrastructure` vs BC (connection factory, tenant scope factory only) |
| Tenant database model | One DB per tenant for business data; how adapters receive tenant context before resolver exists |
| Migration ownership | Per-BC migrations vs centralized migration project |
| PostgreSQL provider | Npgsql — confirm |
| Test strategy | Testcontainers vs local Docker vs other; single test tenant DB convention |
| Port adapter vs repository | Prefer implementing existing application ports; no generic `IRepository<T>` |
| Package introduction point | slice-042 (decision only) vs slice-043 (packages) — recommend decisions in 042, packages in 043 |

### What must it not implement?

- Entity mappings for business aggregates
- Migrations with business tables
- Application port adapter implementations
- HTTP APIs, MediatR, DI registration in host
- Tenant resolver, Platform DB, provisioning
- Runtime search, governance execution, audit emission
- slice-021, slice-026

### What guardrails must the proposal include?

1. BC domain/application projects remain EF-free — no EF attributes on domain types.
2. BC production references unchanged except Infrastructure projects adding EF packages.
3. No cross-BC Infrastructure references.
4. No generic repository framework.
5. No big-bang "persist everything" scope.
6. Tenant-scoped design — no single-tenant hardcoding inconsistent with architecture map.
7. Runtime search remains blocked.
8. slice-021 and slice-026 remain deferred.
9. No new `*.Contracts` unless justified passive consumer.
10. Test-first: integration test strategy defined before aggregate slices.
11. Each subsequent aggregate gets its own slice proposal (043–047).

---

## 10. Risks and open questions

| Risk / question | Notes | Planning stance |
|-----------------|-------|-----------------|
| **EF Core placement** | Per-BC vs shared DbContext | Resolve in slice-042; default hypothesis: BC Infrastructure + shared or per-BC DbContext |
| **Migration ownership** | Multiple BCs, one tenant DB | Resolve in slice-042; document operational runbook for per-tenant migration application |
| **Tenant database strategy** | One DB per tenant vs test simplification | Locked: one DB per tenant for business data; tests may use single test tenant DB with explicit documentation |
| **Integration test database approach** | Testcontainers, Docker, CI constraints | Resolve in slice-042/043; prefer Testcontainers PostgreSQL for fidelity |
| **Repository abstractions vs direct DbContext** | Active decision: no generic repository | Port adapters only; DbContext internal to Infrastructure |
| **Cross-BC leakage** | Shared DbContext temptation | Forbidden navigation properties across BC entities; separate configurations |
| **Big-bang persistence** | Pressure to persist Documents first | Reject — slice-scoped delivery |
| **Platform Runtime vs persistence ordering** | Dependency map: Storage depends on Platform Runtime | **Minimal tenant context** in persistence adapters is sufficient for Wave 8; full Platform Runtime can follow or interleave as Wave 8A — does not block 042–043 |
| **Audit persistence timing** | Recorder port exists; emission deferred | Persist-only adapter in slice-047; do not emit from domain factories until governance runtime wave |
| **SearchCriteria serialization** | Complex value object graph | Design in slice-045 proposal — JSON column vs owned tables |
| **OperationalWorkspaceDefinition hydration** | Application read model, not domain aggregate | Adapter assembles from persisted entities; do not add domain composition aggregate |
| **Connection string management** | No secrets in tokens | Adapters use tenant-scoped factory; test/dev uses config; production resolver deferred |
| **EF Core in SharedKernel** | Convenience primitives | **Forbidden** — SharedKernel stays minimal |
| **AIX.Infrastructure scope creep** | Shared adapters accumulate BC logic | Limit to connection/tenant scope bootstrap |

---

## 11. Decision gates before first OpenSpec proposal

All of the following must be **reviewed and accepted** before creating the first OpenSpec proposal (slice-042):

| Gate | Question to answer |
|------|-------------------|
| **1. Planning document accepted** | Is this Wave 8 planning document approved as the planning baseline? |
| **2. Candidate slice order accepted** | Is 042 → 043 → 044 → 045 → 046 → 047 the approved sequence (with 047 optional/deferrable)? |
| **3. First proposal candidate accepted** | Is slice-042-persistence-foundation-decision confirmed as the first proposal? |
| **4. Package/project strategy accepted** | DbContext strategy (A or B), adapter placement (C), shared bootstrap scope — planning-level acceptance |
| **5. Tenant persistence assumption accepted** | One DB per tenant for business data; explicit tenant context at adapter boundary; Platform Runtime deferred |
| **6. Test strategy accepted** | Integration test database approach and CI expectations documented at planning level |

**Until all gates pass:** no OpenSpec change, no EF Core packages, no migrations, no backlog entries.

---

## 12. Final recommendation

| Dimension | Recommendation |
|-----------|----------------|
| **Recommended Wave 8 theme** | **Persistence Foundation** |
| **Recommended first proposal** | **slice-042-persistence-foundation-decision** |
| **Current lifecycle stop** | **Stop before OpenSpec proposal** — this document completes the planning step |
| **Next action after review** | If planning accepted: (1) update `docs/roadmap/aix-mvp-sequencing.md` to name Wave 8, (2) add slice entries to `ai/backlog/mvp/index.md`, (3) update control docs (`ai/tasks/current-task.md`, `ai/context/current-state.md`, `ai/context/memory.md`), (4) open slice-042 OpenSpec proposal in a **new step/conversation** |

### Why this path

1. Wave 7 closed the last planned domain-only numbered wave; the dependency map's next structural layer is persistence.
2. Multiple BCs expose application ports with empty defaults — adapters are the natural next step, not more domain models.
3. UI, API, Operational UX runtime, governance execution, and search runtime all depend on persistence.
4. slice-021 and slice-026 address read-model and matching semantics — not storage — and remain correctly deferred.
5. Conservative slice ordering minimizes big-bang risk: **decide → tooling → one aggregate at a time**.

### Lifecycle diagram

```
Wave 7 closed (037–041)
    → Wave 7 review (bcab40a) ✓
    → Post-Wave 7 roadmap/context review (9268999) ✓
    → Post-Wave 7 cleanup / alignment (f8f0379) ✓
    → Wave 8 planning (this document) ← current stop
        → [gates accepted]
            → roadmap/backlog/control doc update
                → OpenSpec proposal slice-042
                    → implementation only after approved proposal
```

---

## References

| Document | Role |
|----------|------|
| `docs/reviews/post-wave-7-roadmap-context-review.md` | Primary recommendation for Persistence Foundation |
| `docs/reviews/wave-7-operational-ux-foundation-review.md` | Wave 7 closure; null-return reader baseline |
| `docs/roadmap/aix-mvp-sequencing.md` | Official wave sequence (Wave 8 not yet named) |
| `docs/roadmap/aix-capability-map.md` | Capability domains |
| `docs/roadmap/aix-capability-dependencies.md` | Dependency gaps; Storage → Platform Runtime |
| `docs/roadmap/wave-7-readiness-and-dependency-alignment.md` | Path A/B/C analysis; historical readiness |
| `ai/context/current-state.md` | Execution health |
| `ai/context/memory.md` | Agent operational memory; PostgreSQL / one DB per tenant |
| `ai/context/active-decisions.md` | Locked stack; no generic repository; no persistence before slice |
| `ai/context/architecture-map.md` | Tenant runtime; Infrastructure folder layout |
| `ai/backlog/mvp/index.md` | Canonical slice registry (001–041) |
| `ai/tasks/current-task.md` | Current task pointer |
| `ai/planning/wave-7-operational-ux-foundation.md` | Wave 7 planning format precedent |
| `openspec/specs/` | 23 canonical specs (all passing) |

### Validation snapshot (Wave 7 review baseline)

```bash
cd backend && dotnet test AIX.sln              # 755 passed / 0 failed
openspec validate --all                        # 23 passed / 0 failed
```

**Wave 8 planning complete. No implementation authorized. No OpenSpec proposal authorized.**
