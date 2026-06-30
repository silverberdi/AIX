# Wave 5 Planning — Security / Runtime Foundation

**Status:** DELIVERED & CLOSED — slices 027–031 implemented, synced, archived, and committed (working tree clean). Note: the planned slice-031 "runtime application boundary (ports only)" sketch below was deliberately **narrowed** during delivery to the single authorization-evaluation seam (`AuthorizationRequest` + `IAuthorizationEvaluator` + pure `DenyByDefaultAuthorizationEvaluator`); the current-principal accessor and search-discoverability *filter* ports (and all runtime adapters) were deferred. This document is retained as historical planning context.
**Date:** 2026-06-26 (closed 2026-06-30)
**Roadmap anchor:** Wave 5 — Authorization MVP (`docs/roadmap/aix-mvp-sequencing.md`) — "Enable secure multi-user operation."
**Prerequisite:** Wave 4 Search MVP Domain Foundation **closed** (Wave 4 Domain Review **PASS**, 2026-06-26 — `docs/reviews/wave-4-search-domain-review.md`).

---

## 0. Where we are

Waves 0–4 are closed:

| Wave | Theme | Status |
|------|-------|--------|
| Wave 0 | Core Document | Closed |
| Wave 1 | Document Type System | Closed |
| Wave 2 | Metadata & Layouts | Closed |
| Wave 3 | Capture MVP | Closed |
| Wave 4 | Search MVP (Domain Foundation) | Closed |

Wave 4 delivered, **domain-first**, inside the isolated `AIX.Search` bounded context:

- **`SearchDocument`** — passive projection contract (discoverable shape of a completed document).
- **`SearchCriteria`** — structured query intent (AND-composition of per-facet criteria; well-defined unconstrained form).
- **`SearchProjectionBuilder`** — pure, deterministic projection mapping (`SearchProjectionSource` → `SearchDocument`).
- **`SavedSearch`** — pure aggregate capturing reusable, named search intent (composes `SearchCriteria`).

`slice-026-search-match-evaluation-policy` (search match/evaluation) remains **optional / deferred** and must not be pulled forward.

Final validation after Wave 4: full solution **320 passed / 0 failed**; `openspec validate` **8 passed / 0 failed**; working tree clean after commits.

**Critical standing constraint carried into Wave 5:** *runtime search must not be exposed before Security exists.* Wave 4 deliberately delivered the model only — there is no query execution, matching, ranking, persistence, or API. Wave 5 is the wave that makes a future runtime path *safe to build*.

---

## 1. Why Security must come before runtime search exposure

The capability dependency map (`docs/roadmap/aix-capability-dependencies.md`) states **Search & Retrieval depends on Security**, and that **Security & Authorization** is a foundational capability for Platform Runtime, Documents, Governance, and Integrations. Concretely:

1. **Search results are an access-control surface.** A runtime search that returns `SearchDocument` projections is, by definition, a way to *enumerate documents*. Without a discoverability/authorization rule, any search endpoint leaks the existence, identities, type/version, and indexed keyword values of documents to whoever can call it. Exposing execution before Security is a data-exposure defect, not a missing feature.

2. **Discoverability is a security decision, not a query optimization.** "Which documents may this principal see?" must be answered by an explicit, testable policy owned alongside Security — not implicitly by whatever filters a caller happens to pass in `SearchCriteria`. `SearchCriteria` expresses *what the user is looking for*; a discoverability policy expresses *what the user is allowed to find*. These are different concerns and must not be conflated.

3. **Persistence and indexing bake in an access model.** Once documents are indexed/stored for runtime search, the index inherits whatever (or no) tenancy/authorization boundary existed at design time. Designing persistence/indexing *before* the principal, tenant, and authorization concepts exist risks an index with no enforceable boundary — expensive to retrofit. Security-first keeps the boundary a first-class input to persistence design.

4. **Multi-user operation is the Wave 5 roadmap goal.** "Enable secure multi-user operation" is meaningless without a principal identity, a tenant/workspace boundary, and an authorization policy. APIs and runtime search are the *consumers* of those concepts; they cannot be correct before the concepts exist.

**Conclusion:** Security is the gate. Wave 5 builds the minimum Security/Runtime *domain + application* foundation so that later waves (persistence, APIs, runtime search) can be built **on top of** an enforceable access model rather than retrofitting one.

---

## 2. Minimum concepts needed before APIs / persistence / search runtime

The smallest set of concepts that must exist (as pure domain + application abstractions) before any runtime/API/persistence work is safe:

1. **Security principal** — a stable identity for "who is acting" (user/service principal) with an identity type, independent of any auth provider, token format, or persistence.
2. **Tenant / workspace boundary** — the isolation unit that scopes documents, saved searches, and discoverability. Every access decision is evaluated *within* a tenant/workspace context.
3. **Authorization policy foundation** — a pure decision surface ("may principal P perform action A on resource R within context C?") returning an explicit allow/deny `Result`, with no I/O and no provider coupling. This is the seam later enforced by APIs.
4. **Search discoverability policy** — a pure rule that, given a principal + context, constrains/filters which `SearchDocument` projections are discoverable. This is the explicit bridge between Search (Wave 4) and Security, and the precondition for any runtime search.
5. **Runtime application boundary (abstractions only)** — the *ports* (interfaces) through which a future runtime obtains the current principal/context and applies authorization — defined in the application layer, with **no concrete implementation, no DI host, no transport**. This lets later waves implement adapters without changing the domain.

Everything above is **domain/application** modeling, consistent with the project's domain-first discipline. None of it requires EF Core, APIs, MediatR, UI, or a search runtime — and none should introduce them.

---

## 3. Candidate slices for Wave 5

> Naming/numbering continues the registry in `ai/backlog/mvp/index.md`. These are **candidates** — author OpenSpec proposals only after the Wave 5 objective and BC placement are confirmed.

Proposed bounded-context placement: a new **`AIX.Security`** domain assembly (+ passive **`AIX.Security.Contracts`** if/when a cross-BC contract is genuinely needed), mirroring the Search BC pattern (pure domain, passive contracts, no cross-BC domain references).

### slice-027 — Security principal model

- **Purpose:** Introduce a pure `SecurityPrincipal` domain concept with a strongly-typed identity (`PrincipalId`) and a principal type (e.g. user vs. service), plus a `SecurityErrors` catalog for malformed principal input.
- **Why now:** Every other Wave 5 concept (tenancy, authorization, discoverability) is meaningless without a stable "who is acting" identity. It is the lowest-dependency building block.
- **In scope:** `PrincipalId` (`StronglyTypedId<Guid>` per project convention, mirroring `SavedSearchId`/`DocumentId`); `SecurityPrincipal` value/entity with validated identity + type; `Result`-returning factory; dedicated error catalog. Pure domain in `AIX.Security`.
- **Explicitly out of scope:** Authentication, tokens/JWT/OAuth/OIDC, password/credential handling, identity providers, user persistence, user directory sync, roles/claims storage, any API or DI wiring.
- **Dependencies:** `AIX.SharedKernel` only.
- **Risks:** Scope creep into authentication or an identity-provider model. *Mitigation:* model identity only; auth provider integration is a later, explicitly-scoped concern.
- **Recommended order:** **1st.**

### slice-028 — Tenant / workspace boundary

- **Purpose:** Model the tenant/workspace isolation unit (`TenantId` / `WorkspaceId`) and a lightweight context value object that scopes access decisions and discoverability.
- **Why now:** Isolation is the spine of "secure multi-user operation." Authorization and discoverability policies both evaluate *within* a tenant/workspace; defining it early prevents an access model with no boundary.
- **In scope:** Strongly-typed tenant/workspace identities; a pure `SecurityContext` (or `AccessContext`) value object bundling principal + tenant/workspace; validation + `Result` factory; error catalog entries. Pure domain.
- **Explicitly out of scope:** Tenant provisioning/onboarding, tenant persistence/registry, per-tenant configuration storage, tenant resolution from HTTP host/header (a runtime adapter concern), billing/quotas.
- **Dependencies:** slice-027 (principal).
- **Risks:** Conflating "tenant" (billing/org isolation) with "workspace" (sub-scoping) prematurely. *Mitigation:* model the minimum needed for an access decision; keep richer hierarchy deferred until a consumer requires it.
- **Recommended order:** **2nd.**

### slice-029 — Authorization policy foundation

- **Purpose:** Provide a pure authorization decision surface: given principal + context + action + resource descriptor, return an explicit allow/deny `Result` with a domain reason on denial.
- **Why now:** This is the central seam every API/runtime path will call. Defining it as a pure policy (analogous to `DocumentCaptureReadiness`) lets later waves enforce it via thin adapters without re-deciding rules.
- **In scope:** An action/permission enumeration or descriptor; a resource descriptor abstraction; a pure `AuthorizationPolicy` (or `IAuthorizationDecision` port + a default in-domain policy) returning allow/deny + reason; `Result`-based outcomes; error/denial catalog. Pure domain/application.
- **Explicitly out of scope:** Role/permission *persistence*, claims transformation, policy *storage/configuration*, attribute providers, external policy engines (OPA/Casbin/etc.), middleware/filters, DI registration.
- **Dependencies:** slice-027, slice-028.
- **Risks:** Over-engineering into a generic rule engine / policy DSL. *Mitigation:* deliver the minimal decision contract + a concrete default policy; keep configurability deferred until a real consumer needs it (per the Wave 3 "no premature abstraction" precedent).
- **Recommended order:** **3rd.**

### slice-030 — Search discoverability policy

- **Purpose:** Define the pure rule that constrains which `SearchDocument` projections are discoverable for a given principal + context — the explicit Security↔Search bridge that makes a future runtime search safe.
- **Why now:** This is the precise concept that unblocks (later) runtime search. Until it exists, "no runtime search before Security" cannot be lifted. Building it now closes the open Wave 4 risk ("runtime search must not be exposed before Security/Wave 5").
- **In scope:** A pure discoverability policy taking a principal/context and producing either a filter/predicate over `SearchDocument` (or an allow/deny per projection) using the authorization foundation; tests proving non-discoverable documents are excluded. The policy reads the **passive** `AIX.Search.Contracts.SearchDocument` shape only.
- **Explicitly out of scope:** Query *execution*, matching/scoring/ranking (that is slice-026, still deferred), an index/store, an HTTP search endpoint, result pagination, and any reverse-coupling that would add behavior to `AIX.Search.Contracts`.
- **Dependencies:** slice-029, and Wave 4 `SearchDocument` / `SearchCriteria` (read-only). **Boundary note:** prefer evaluating discoverability over the **passive contract** shape to avoid a new cross-BC *domain* reference; if any cross-BC link is required it must be a contracts-only, reviewed decision (and must keep `AIX.Search.Contracts` passive).
- **Risks:** (a) Accidentally implementing matching/evaluation (slice-026) under the discoverability banner; (b) introducing a cross-BC domain reference between Security and Search. *Mitigation:* discoverability = *visibility*, not *relevance*; restrict inputs to the passive contract; guard with boundary tests like Wave 4's.
- **Recommended order:** **4th.**

### slice-031 — Runtime application boundary

- **Purpose:** Define the **application-layer ports** through which a future runtime supplies the current principal/context and applies authorization/discoverability — abstractions only, no host.
- **Why now:** It crystallizes the seam between pure Security/Search domain policies and a (later) runtime/API/persistence layer, so subsequent waves implement adapters without touching the domain. It also documents the explicit "this is where runtime plugs in" contract.
- **In scope:** Port interfaces (e.g. `ICurrentPrincipalAccessor`, `IAuthorizationGuard`, `ISearchDiscoverabilityFilter`) in the application layer; a test-only fake/adapter to prove the seam composes end-to-end (the slice-018 test-only-adapter precedent). No production implementation.
- **Explicitly out of scope:** EF Core, repositories, HTTP APIs/controllers, MediatR pipeline, DI container/host wiring, authentication middleware, real adapters, any search runtime. (All gated behind explicit future approval — see guardrails.)
- **Dependencies:** slice-027–030.
- **Risks:** Premature framework coupling (ASP.NET filters, MediatR behaviors) sneaking in via the "boundary." *Mitigation:* interfaces + test-only fakes only; any concrete adapter or host is a separate, explicitly-approved wave/slice.
- **Recommended order:** **5th (last).**

### Recommended Wave 5 order

```
slice-027  →  slice-028  →  slice-029  →  slice-030  →  slice-031
principal     tenant/        authorization    search           runtime
              workspace      policy           discoverability  application
              boundary       foundation       policy           boundary (ports only)
```

| Slice | Depends on | Priority |
|-------|------------|----------|
| slice-027-security-principal-model | SharedKernel | Core |
| slice-028-tenant-workspace-boundary | 027 | Core |
| slice-029-authorization-policy-foundation | 027, 028 | Core |
| slice-030-search-discoverability-policy | 029, Wave 4 contracts | Core (unblocks runtime search) |
| slice-031-runtime-application-boundary | 027–030 | Last (ports only) |

---

## 4. In scope vs. deferred

### In scope for Wave 5 (domain-first Security/Runtime foundation)

- Security **principal** identity model (pure domain).
- **Tenant / workspace** isolation boundary + access context (pure domain).
- **Authorization policy** decision surface (pure domain/application, `Result`-based).
- **Search discoverability policy** over the passive `SearchDocument` shape (pure).
- **Runtime application boundary** as **port interfaces only**, with test-only fakes proving composition.

### Explicitly deferred (NOT in Wave 5)

- Authentication, tokens, identity providers, credential/password handling, SSO/OIDC.
- Persistence of principals/tenants/roles/permissions; any datastore or registry.
- HTTP APIs, controllers, endpoints, request/response contracts.
- MediatR / application-handler pipeline.
- Any UI.
- **Runtime search execution, matching, scoring, ranking, evaluation** — `slice-026` stays **optional / deferred** and is **not** pulled forward.
- Search indexing/storage/infrastructure.
- DI host wiring, ASP.NET middleware/filters, real runtime adapters.
- Governance, retention, workflow, integrations (Waves 6+).

---

## 5. Guardrails preserved (carried from Waves 0–4)

These remain in force for all Wave 5 work:

- **No EF Core** unless explicitly approved.
- **No APIs** (HTTP/controllers/endpoints) unless explicitly approved.
- **No UI.**
- **No MediatR** unless explicitly approved.
- **No search execution** (matching/scoring/ranking/evaluation or any runtime search path) **without security/discoverability rules** — and even then, execution itself remains deferred to a later, explicitly-scoped wave.
- **No cross-BC domain references.** `AIX.Security` must not reference `AIX.Documents`/`AIX.Metadata`/`AIX.Search` *domain* projects. Any cross-BC link is **contracts-only** and a deliberate, reviewed decision; prefer the passive `*.Contracts` shapes (the slice-030 discoverability policy reads `AIX.Search.Contracts.SearchDocument` read-only).
- **Contracts remain passive.** `AIX.Search.Contracts` (and any new `AIX.Security.Contracts`) stay data-only, dependency-free, behavior-free, and must not be reverse-coupled. Boundary/forbidden-reference tests guard this, per the Wave 4 pattern (`SavedSearchBoundaryTests`).
- **Domain-first & `Result`-based** validation (no throwing for expected-invalid input), strongly-typed IDs per convention, pure policies with no I/O — consistent with Waves 0–4.

---

## 6. How Wave 5 unlocks later waves

Wave 5 is the enabling layer; it deliberately ships no runtime, but it makes the following **buildable and safe**:

- **Persistence wave (later):** With principal/tenant/workspace defined, a persistence design can model the **tenant boundary as a first-class storage scope** from day one, and persist `SavedSearch` / projections within an enforceable isolation unit — instead of retrofitting tenancy onto an existing store.
- **API wave (later):** APIs become **thin adapters** over the Wave 5 ports (`ICurrentPrincipalAccessor`, `IAuthorizationGuard`, `ISearchDiscoverabilityFilter`). Endpoints resolve the principal/context, call the existing authorization policy, and never re-decide access rules — keeping decisions in the domain.
- **Runtime search wave (later):** The standing "no runtime search before Security" constraint is **lifted only once slice-030 exists**. A future runtime search composes: `SearchCriteria` (intent, Wave 4) → discoverability policy (Wave 5) → match/evaluation (`slice-026`, when scheduled) → index/store (persistence wave). Each layer is independently testable and security is applied *before* results are returned.
- **Governance / Integrations (Waves 6+):** Both depend on Security per the capability map; Wave 5's principal + authorization foundation is their prerequisite.

**Net:** Wave 5 converts the Wave 4 domain foundation from "a model we cannot safely expose" into "a model with an enforceable access boundary," so persistence, APIs, and runtime search can be added later as adapters over stable, tested domain policies — without reworking the core.

---

## Appendix: references

- `docs/reviews/wave-4-search-domain-review.md` — Wave 4 PASS; standing risks (runtime search, ownership/permissions, evaluation, persistence/indexing) this plan addresses or re-defers.
- `docs/roadmap/aix-mvp-sequencing.md` — Wave 5 = Authorization MVP ("secure multi-user operation").
- `docs/roadmap/aix-capability-dependencies.md` — Search & Retrieval depends on Security; Security is foundational.
- `ai/backlog/mvp/index.md` — slice registry (slice-026 optional/deferred; slice numbering continues at 027).
- `docs/reviews/wave-3-domain-review.md` — precedent for port-in-domain + test-only-adapter (slice-018) and "no premature abstraction."
- `backend/tests/AIX.Search.Tests/SavedSearchBoundaryTests.cs` — boundary-test pattern to replicate for `AIX.Security`.
