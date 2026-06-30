# Wave 5 Review — Security / Runtime Foundation (Authorization MVP)

**Date:** 2026-06-30
**Scope:** Slices 027–031 (security principal model, tenant/workspace boundary, authorization decision surface, search discoverability policy, runtime authorization boundary). Slice 031 assessed as delivered in its **narrowed** form (authorization-evaluation seam only). Slices 021 and 026 assessed for defer/continue only — not implemented.
**Reviewer role:** Architectural / domain + application review (no implementation; no production code, tests, OpenSpec changes, or specs modified; nothing archived).
**Prerequisite review:** Wave 4 Search MVP Domain Foundation **PASS** (2026-06-26 — `docs/reviews/wave-4-search-domain-review.md`).

---

## Verdict

**PASS WITH NOTES.**

The `AIX.Security` bounded context is a clean, pure, test-guarded domain + application foundation. All five slices are cohesive and correctly scoped, the boundary is healthy (contract-only `AIX.Security` → `AIX.Search.Contracts`, no forbidden cross-BC domain references), no premature runtime/auth/persistence/API/search implementation leaked in, and the deferred work (slice-021, slice-026, the two narrowed-out runtime ports) is correctly held back. No rework is required and **Wave 6 can be planned**.

The verdict is **PASS WITH NOTES** rather than a clean PASS because two design properties must be carried forward explicitly and not forgotten:

1. **`SearchDiscoverabilityPolicy` is a structural gate only** — it accepts an `AccessContext` but does **not** consult the principal, tenant, or workspace when deciding discoverability. It currently allows any projection with a non-empty lifecycle `State`. This is deliberate (semantic isolation deferred until the projection carries tenant/workspace/owner data), but it means the Security↔Search *bridge exists without yet enforcing isolation*. This caveat must gate any future runtime-search work.
2. **slice-031 was narrowed to one of three planned ports.** Only the authorization-evaluation seam (`AuthorizationRequest` + `IAuthorizationEvaluator` + `DenyByDefaultAuthorizationEvaluator`) shipped. The current-principal accessor and the search-discoverability *filter* port — the seams a runtime would actually compose — remain unbuilt. This is appropriate and keeps runtime search blocked, but it means "runtime application boundary" is, today, an authorization seam only.

Both notes are non-blocking and consistent with the wave's domain-first intent.

---

## Executive summary

Wave 5 establishes the **Security** bounded context as the access-control foundation that the roadmap requires before any runtime search, persistence, or API work. It was delivered **domain/application-first** inside the pre-existing `AIX.Security` placeholder project (no duplicate project, no `AIX.Security.Contracts`), as five cohesive, side-effect-free pieces:

- **slice-027** — the pure `SecurityPrincipal` (`Entity<PrincipalId>`) identity model with `PrincipalId` (`StronglyTypedId<Guid>`), a `PrincipalType` enum (`User`/`Service`), and a dedicated `SecurityErrors` catalog. Validates structural well-formedness only; carries no authentication, tokens, claims, or provider semantics.
- **slice-028** — the tenant/workspace isolation boundary: strongly-typed `TenantId` / `WorkspaceId` and a pure `AccessContext` value object binding *who* (principal) to *where* (tenant + workspace). Models where a principal acts, not how the boundary was resolved.
- **slice-029** — the pure authorization **decision surface**: `AuthorizationAction` (open action-code vocabulary), `AuthorizationResource` (opaque type + reference, no cross-BC identity coupling), and `AuthorizationDecision` (allow/deny with an unrepresentable invalid state). A surface, not an evaluator.
- **slice-030** — the pure `SearchDiscoverabilityPolicy`, the first and only contract-only Security↔Search bridge: it reads the passive `AIX.Search.Contracts.SearchDocument` shape and returns an `AuthorizationDecision` (allow when discoverable, explicit deny otherwise — never a silent miss).
- **slice-031** (narrowed) — the authorization-evaluation seam: a pure `AuthorizationRequest` value object, an `IAuthorizationEvaluator` application port, and a pure, deterministic `DenyByDefaultAuthorizationEvaluator` that fails closed (denies every request).

The boundary is **healthy and regression-guarded**: `AIX.Security` references only `AIX.SharedKernel` + `AIX.Search.Contracts`, with **no** reference to `AIX.Search` (domain), `AIX.Documents`(.Contracts), or `AIX.Metadata`(.Contracts) — asserted by reflection tests over the live assembly graph. `AIX.Search.Contracts` stays passive and is not reverse-coupled.

**Validation at review time:** full solution **401 passed / 0 failed** (`dotnet test AIX.sln`); `openspec validate --all` **13 passed / 0 failed**; production source for `AIX.Security` unchanged during review. `AIX.Security.Tests` = 82 of the 401.

---

## What was reviewed

| Artifact | Reviewed |
|----------|----------|
| `backend/src/AIX.Security/AIX.Security.csproj` | Project references (boundary) |
| `backend/src/AIX.Security/Domain/PrincipalId.cs`, `PrincipalType.cs`, `SecurityPrincipal.cs`, `SecurityErrors.cs` | slice-027 |
| `backend/src/AIX.Security/Domain/TenantId.cs`, `WorkspaceId.cs`, `AccessContext.cs` | slice-028 |
| `backend/src/AIX.Security/Domain/AuthorizationAction.cs`, `AuthorizationResource.cs`, `AuthorizationDecision.cs` | slice-029 |
| `backend/src/AIX.Security/Domain/SearchDiscoverabilityPolicy.cs` | slice-030 |
| `backend/src/AIX.Security/Domain/AuthorizationRequest.cs`, `Application/IAuthorizationEvaluator.cs`, `Application/DenyByDefaultAuthorizationEvaluator.cs` | slice-031 (narrowed) |
| `backend/tests/AIX.Security.Tests/*` (14 test files) | All Wave 5 behavior + boundary/surface guards |
| `openspec/specs/security-principal-model`, `tenant-workspace-boundary`, `authorization-policy-foundation`, `search-discoverability-policy`, `runtime-authorization-boundary` | Synced specs |
| `ai/planning/wave-5-security-runtime-foundation.md`, `ai/backlog/mvp/index.md`, `ai/context/current-state.md` | Planning / status |
| `docs/reviews/wave-3-domain-review.md`, `docs/reviews/wave-4-search-domain-review.md` | Format / precedent |

---

## Boundary assessment

### Evaluation

| Area | Assessment |
|------|------------|
| `AIX.Security` production references | **Correct** — only `AIX.SharedKernel` + `AIX.Search.Contracts` (`AIX.Security.csproj`) |
| `AIX.Security` → `AIX.Search` (domain) | **Absent** — asserted by `SecurityBoundaryTests` and `SearchDiscoverabilityPolicyTests` |
| `AIX.Security` → `AIX.Documents` / `AIX.Documents.Contracts` | **Absent** — asserted by `SecurityBoundaryTests` |
| `AIX.Security` → `AIX.Metadata` / `AIX.Metadata.Contracts` | **Absent** — asserted by `SecurityBoundaryTests` |
| Security↔Search bridge | **Contract-only** — reads passive `AIX.Search.Contracts.SearchDocument`; no `AIX.Search` domain type |
| `AIX.Search.Contracts` passivity / reverse-coupling | **Preserved** — read-only consumption; the projection is not mutated and Contracts gains no dependency on `AIX.Security` |
| New project / `AIX.Security.Contracts` | **Not created** — existing placeholder extended, as required |
| Domain vs. application layering | **Correct** — pure model in `Domain/`; the only port (`IAuthorizationEvaluator`) + its default live in `Application/` |

### Findings

- The csproj declares exactly the two intended references — the single contract-only cross-BC link added by slice-030:

```9:12:backend/src/AIX.Security/AIX.Security.csproj
  <ItemGroup>
    <ProjectReference Include="..\AIX.SharedKernel\AIX.SharedKernel.csproj" />
    <ProjectReference Include="..\AIX.Search.Contracts\AIX.Search.Contracts.csproj" />
  </ItemGroup>
```

- Isolation is not just declared but **regression-guarded** over the live assembly graph:

```51:65:backend/tests/AIX.Security.Tests/SecurityBoundaryTests.cs
    public void security_references_sharedkernel_and_search_contracts_only()
    {
        var assembly = typeof(SecurityPrincipal).Assembly;
        var referencedNames = assembly.GetReferencedAssemblies().Select(a => a.Name).ToList();

        assembly.GetName().Name.Should().Be("AIX.Security");
        referencedNames.Should().Contain("AIX.SharedKernel");
        referencedNames.Should().Contain("AIX.Search.Contracts");
        referencedNames.Should().NotContain("AIX.Search");
        referencedNames.Should().NotContain("AIX.Documents");
        referencedNames.Should().NotContain("AIX.Documents.Contracts");
        referencedNames.Should().NotContain("AIX.Metadata");
        referencedNames.Should().NotContain("AIX.Metadata.Contracts");
    }
```

- The discoverability policy reads only the passive contract shape (`using AIX.Search.Contracts;`), never an `AIX.Search` domain type, and `security_assembly_references_no_search_domain_type` re-asserts `AIX.Search.Contracts` present / `AIX.Search` absent.
- Layering is asserted directly: domain types must live in `AIX.Security.Domain` and the seam in `AIX.Security.Application` (`principal_types_live_in_the_security_domain_assembly`, `the_authorization_seam_lives_in_the_security_application_layer`).

### Boundary verdict

**Healthy.** The Security BC depends only on SharedKernel and the passive Search contract; the cross-BC link is contract-only and the one approved exception; no forbidden domain references exist; the passive contract remains passive and is not reverse-coupled. All claims are test-enforced, not merely conventional.

---

## Domain / application model assessment

### Evaluation

| Piece | Role | Verdict |
|-------|------|---------|
| `SecurityPrincipal` (+ `PrincipalId`, `PrincipalType`, `SecurityErrors`) | *Who is acting* — pure identity | **Complete & pure** |
| `AccessContext` (+ `TenantId`, `WorkspaceId`) | *Where* a principal acts — isolation boundary | **Complete & pure** |
| `AuthorizationAction` / `AuthorizationResource` / `AuthorizationDecision` | Pure allow/deny decision **surface** | **Complete & pure** |
| `SearchDiscoverabilityPolicy` | Contract-only Security↔Search discoverability bridge | **Correct, pure — structural-only (see note)** |
| `AuthorizationRequest` / `IAuthorizationEvaluator` / `DenyByDefaultAuthorizationEvaluator` | Authorization-evaluation seam (request → decision) | **Correct & fail-closed** |

### Findings

- **Principal correctness.** `SecurityPrincipal.Create` validates structural well-formedness only — non-empty identity → `PrincipalIdRequired`, defined enum → `PrincipalTypeUnknown` — and throws only for a genuinely null reference (programming error), returning `Result` for expected-invalid input. It carries no authentication, tokens, claims, roles, tenancy, clock, events, or I/O. Idiomatic and minimal.

- **Tenant/workspace correctness.** `TenantId` and `WorkspaceId` are distinct strongly-typed records (not interchangeable despite both wrapping `Guid`). `AccessContext` composes the principal *without modifying it* and validates only non-empty tenant/workspace identities; it resolves nothing from headers/hosts/claims and makes no decision. It is a `ValueObject` with equality over `(Principal, TenantId, WorkspaceId)`.

- **Authorization decision-surface correctness.** The allow/deny invariant is made unrepresentable: `Allow(...)` yields `IsAllowed == true, DenialReason == null`; `Deny(..., reason)` yields `IsAllowed == false` and **requires a meaningful reason** (throws on an empty `Error.Code`):

```75:91:backend/src/AIX.Security/Domain/AuthorizationDecision.cs
    public static AuthorizationDecision Deny(
        AccessContext context,
        AuthorizationAction action,
        AuthorizationResource resource,
        Error reason)
    {
        ArgumentNullException.ThrowIfNull(context);
        ArgumentNullException.ThrowIfNull(action);
        ArgumentNullException.ThrowIfNull(resource);

        if (string.IsNullOrWhiteSpace(reason.Code))
        {
            throw new ArgumentException("A deny decision requires a meaningful denial reason.", nameof(reason));
        }

        return new AuthorizationDecision(context, action, resource, isAllowed: false, denialReason: reason);
    }
```

  `AuthorizationResource.ResourceId` is explicitly **opaque** (no `DocumentId`/`SavedSearchId` coupling), and the surface tests assert the public members carry no `Evaluate`/`Policy`/`Role`/`Permission`/`Claim`/`Search`/persistence members — i.e. it is a surface, not an evaluator.

- **Search discoverability boundary correctness.** `SearchDiscoverabilityPolicy.Evaluate(AccessContext, SearchDocument)` is a pure, deterministic, total function that builds a canonical `search.discover` action and an opaque `search.document` resource (reference = `DocumentId.ToString("D")`), then applies a structural gate:

```44:53:backend/src/AIX.Security/Domain/SearchDiscoverabilityPolicy.cs
        if (string.IsNullOrWhiteSpace(document.State))
        {
            return AuthorizationDecision.Deny(
                context,
                action,
                resource,
                SecurityErrors.SearchDocumentNotDiscoverable);
        }

        return AuthorizationDecision.Allow(context, action, resource);
```

  It inspects no `SearchCriteria`, does no matching/scoring/ranking/paging/execution, accesses no store/index, mutates nothing, and introduces no port/filter interface — all asserted by `SearchDiscoverabilityPolicyTests`. **Note (the structural-only caveat):** the `context` parameter is carried onto the decision but its principal/tenant/workspace are **not** consulted — so today the policy admits *any* non-empty-state projection regardless of who is asking. This is deliberate (semantic visibility deferred until the projection carries tenant/workspace/owner data) and is documented in the type, but it is the central caveat for downstream consumers.

- **Runtime authorization seam correctness.** `AuthorizationRequest` mirrors `AuthorizationDecision`'s three parts (request in → decision out), composing already-valid parts with per-part null guards and value equality, adding no new validation or `Result`. `IAuthorizationEvaluator` is a single-method port (`Evaluate(AuthorizationRequest) → AuthorizationDecision`) deliberately separating the *contract* from policy *computation*. The default fails **closed**:

```27:36:backend/src/AIX.Security/Application/DenyByDefaultAuthorizationEvaluator.cs
    public AuthorizationDecision Evaluate(AuthorizationRequest request)
    {
        ArgumentNullException.ThrowIfNull(request);

        return AuthorizationDecision.Deny(
            request.Context,
            request.Action,
            request.Resource,
            SecurityErrors.AuthorizationDenied);
    }
```

  It is stateless with no constructor dependencies, deterministic (equal requests → equal decisions), and does **not** call, wrap, or bridge `SearchDiscoverabilityPolicy`. `AuthorizationSurfaceTests` assert `IAuthorizationEvaluator` is the *only* authorization/policy interface in the assembly and exposes no forbidden member.

### Minor observations (non-blocking)

- **Two parallel decision surfaces, intentionally unbridged.** `DenyByDefaultAuthorizationEvaluator` denies by default; `SearchDiscoverabilityPolicy` allows non-empty-state documents by default. Both return `AuthorizationDecision`, but they are not connected. This asymmetry (authorization fails closed; discoverability currently passes structurally) is acceptable for a foundation, but the eventual runtime must compose them deliberately rather than assuming either alone enforces access.
- **Error-catalog growth.** `SecurityErrors` now spans principal, tenant/workspace, authorization, and search-discoverability reasons. It remains a single cohesive `AIX.Security`-owned catalog under the `Security.*` namespace and does not extend any other BC's catalog — fine today; worth monitoring as the surface grows.
- **`SearchDiscoverabilityPolicy.Evaluate` unwraps factory `Result`s with `.Value!`** for the canonical action/resource. The inputs are compile-time constants so this is safe, but it is a deliberate "known-valid" unwrap worth keeping in mind if those constants ever become dynamic.

### Model verdict

**Complete and cohesive for a domain/application foundation.** Each concept is pure, immutable/encapsulated, `Result`-based for expected-invalid input, and reuses rather than re-models its neighbors (context composes principal; request/decision compose context + action + resource; discoverability composes the decision surface). The single structural-only discoverability caveat is the one substantive note.

---

## Deferred-work assessment

### Was anything implemented prematurely?

| Concern | Present in Wave 5? |
|---------|--------------------|
| Authentication / tokens / JWT / OAuth / OIDC / credentials / sessions | **No** |
| Roles / permissions / claims storage or transformation | **No** |
| Persistence / EF Core / repositories / registries | **No** |
| HTTP APIs / controllers / endpoints / MediatR | **No** |
| UI | **No** |
| DI host / transport / middleware / ASP.NET filters | **No** |
| Concrete (RBAC/policy-backed) evaluator beyond deny-by-default | **No** |
| Runtime search execution / matching / scoring / ranking / paging | **No** |
| Search indexing / storage | **No** |
| Tenant/workspace resolution (from host/header/claims) | **No** |
| Clock / timestamps / domain events | **No** |
| `Infrastructure/` / `Contracts/` / `Events/` folders in `AIX.Security` | **No** |

### Deferred items — correctly held back?

| Item | Status | Assessment |
|------|--------|------------|
| **slice-031 narrowing** (to the authorization-evaluation seam) | Delivered narrowed | **Appropriate.** The evaluation seam is the highest-value, lowest-risk port and the one that crystallizes "request in → decision out." Shipping the three-port sketch (current-principal accessor, discoverability filter) would have implied a runtime composition that does not yet exist and would risk premature framework coupling. Narrowing keeps runtime search blocked, which is the desired state. |
| **Current-principal accessor** (`ICurrentPrincipalAccessor`) | Deferred | **Correctly deferred.** It is a runtime-adapter seam (who is the caller *now*) with no pure-domain consumer today; building it without a host would be a speculative interface. |
| **Search-discoverability *filter* port** (`ISearchDiscoverabilityFilter`) | Deferred | **Correctly deferred.** The *policy* (decision) exists; the *filter* (apply-over-a-result-set at runtime) belongs with the runtime-search wave, alongside the semantic-visibility data the policy will need. Building it now would invite premature execution coupling. |
| **Runtime search execution** | Deferred / blocked | **Correctly blocked.** The standing "no runtime search before Security" constraint is only *liftable* now that slice-030 exists, but execution itself remains out of scope until an explicitly-planned wave — and the structural-only discoverability caveat means it must not be lifted until semantic isolation is added. |
| **slice-021** (capture context contract) | Deferred / optional | **Correctly deferred.** Unrelated to Wave 5; required only before API/UI renderer / capture-context read-model work. Not pulled forward. |
| **slice-026** (search match / evaluation policy) | Deferred / optional | **Correctly deferred.** Matching/scoring/ranking is a later explicit slice; not pulled forward. |

### Deferred-work verdict

**Clean and disciplined.** No premature runtime/auth/persistence/API/search implementation entered the wave; every deferral matches an explicit slice or guardrail. The slice-031 narrowing and the two deferred ports are the right calls for a foundation wave.

---

## Risks and recommendations

All risks are **non-blocking**; none requires Wave 5 rework.

1. **Discoverability does not yet enforce isolation (primary note).** `SearchDiscoverabilityPolicy` is structural-only — it ignores the principal/tenant/workspace it is handed. *Recommendation:* before any runtime search is exposed, extend the policy to consult `AccessContext` against tenant/workspace/owner data carried on (an enriched) `SearchDocument` projection. Treat "structural gate ≠ access enforcement" as an explicit precondition on the runtime-search wave. Do not let a runtime caller treat the current allow-by-non-empty-state behavior as an access control.

2. **Two unbridged decision surfaces.** The runtime must deliberately compose authorization (`IAuthorizationEvaluator`, fail-closed) *and* discoverability (`SearchDiscoverabilityPolicy`) rather than relying on either alone. *Recommendation:* when the runtime-search/API wave is planned, define the composition order (authorize → discover/filter) as an explicit, tested seam, and replace `DenyByDefaultAuthorizationEvaluator` with a real evaluator behind the same port.

3. **Deferred runtime ports are needed before any runtime path.** The current-principal accessor and discoverability filter are prerequisites for a safe runtime; they are deferred, not cancelled. *Recommendation:* schedule them explicitly in the runtime-search/API wave (with test-only fakes first, per the slice-018 precedent) rather than letting a host introduce ad-hoc equivalents.

4. **`SearchDocument` projection lacks the data the policy will eventually need.** Tenant/workspace/owner are not on the passive projection today. *Recommendation:* when enriching `SearchDocument`, keep `AIX.Search.Contracts` passive and treat any shape change as a reviewed, contract-only decision so the bridge stays one-directional.

5. **`SecurityErrors` and bespoke surfaces will grow.** *Recommendation:* keep the catalog `AIX.Security`-owned and namespaced; monitor for proliferation as real evaluators arrive.

### Architectural concerns requiring immediate attention

**None.** Proceed to Wave 6 planning.

---

## Explicitly NOT implemented (by design)

The following are **absent on purpose** and must not be assumed to exist by any downstream consumer:

- **No authentication of any kind** — no tokens, JWT/OAuth/OIDC, credentials, passwords, sessions, or identity-provider integration. `SecurityPrincipal` is an identity *model*, not an authenticated subject.
- **No roles, permissions, or claims** — no role/permission storage, lookup, assignment, or claims transformation.
- **No real authorization logic** — the only evaluator is `DenyByDefaultAuthorizationEvaluator`, which denies everything. There is no RBAC, ABAC, policy DSL, OPA/Casbin, or rule engine.
- **No enforced discoverability/isolation** — `SearchDiscoverabilityPolicy` is a structural (non-empty `State`) gate that does not consult principal/tenant/workspace; it does not filter by who is asking.
- **No runtime application wiring** — no current-principal accessor, no discoverability *filter* port, no runtime adapters, no DI host, no transport, no middleware/filters.
- **No runtime search** — no query execution, matching, scoring, ranking, paging, or search endpoint. Runtime search remains **blocked** until explicitly planned.
- **No persistence** — no EF Core, repositories, registries, or datastore for principals/tenants/workspaces/permissions.
- **No APIs, no UI, no MediatR.**
- **No tenant/workspace resolution** — nothing maps a host/header/claim to a `TenantId`/`WorkspaceId`.
- **No clock, timestamps, or domain events** anywhere in `AIX.Security`.
- **No `AIX.Security.Contracts` project** and **no duplicate `AIX.Security` project** — the existing placeholder was extended.
- **slice-021** (capture context contract) and **slice-026** (search match/evaluation policy) — deferred / optional, not pulled forward.

---

## Validation at review time

```bash
cd backend && dotnet test AIX.sln    # 401 passed / 0 failed
openspec validate --all              # 13 passed / 0 failed
```

OpenSpec specs validated (13): `authorization-policy-foundation`, `capture-completion-rules`, `capture-contracts`, `capture-metadata-attachment`, `capture-metadata-validation`, `runtime-authorization-boundary`, `saved-search-aggregate`, `search-criteria-model`, `search-discoverability-policy`, `search-projection-builder`, `search-projection-contract`, `security-principal-model`, `tenant-workspace-boundary`.

Boundary checks:

- `AIX.Security.csproj` references only `AIX.SharedKernel` + `AIX.Search.Contracts`.
- `SecurityBoundaryTests` assert the assembly graph excludes `AIX.Search` (domain), `AIX.Documents`(.Contracts), and `AIX.Metadata`(.Contracts), and that domain/application types live in the correct namespaces.
- `AuthorizationSurfaceTests` assert `IAuthorizationEvaluator` is the only authorization/policy interface and the decision surface exposes no evaluator/policy/role/permission/claim/search/persistence members.
- `SearchDiscoverabilityPolicyTests` assert the policy reads `AIX.Search.Contracts` (not `AIX.Search`), introduces no port/filter interface, and never mutates the projection.

> Note: as in prior waves, the `AIX.Metadata` build emits pre-existing CS8629 warnings unrelated to Wave 5; the FluentAssertions/Xceed license notice is informational. Neither affects the result.

---

## Final conclusion — can Wave 6 be planned?

**Yes.** Wave 5 delivers exactly what the roadmap and capability-dependency map require before secure multi-user operation: a stable principal identity, a tenant/workspace isolation boundary, a pure authorization decision surface, a contract-only Security↔Search discoverability bridge, and a fail-closed authorization-evaluation seam — all pure, test-guarded, and free of premature runtime/auth/persistence/API/search implementation. The boundary is healthy, the deferrals are disciplined, and validation is green (401/0 tests; 13/0 specs).

**Wave 6 planning may proceed**, carrying these standing constraints forward:

- **Runtime search stays blocked** until an explicitly-planned wave adds (a) semantic discoverability that consults `AccessContext`, (b) the current-principal accessor and discoverability *filter* ports, and (c) a real evaluator behind `IAuthorizationEvaluator` — composed authorize→discover, fail-closed.
- **The structural-only discoverability caveat** must be resolved before any search-execution path returns results.
- **slice-021 and slice-026 remain deferred / optional** and are not pulled forward.
- **Boundary guardrails persist:** no cross-BC domain references; the Security↔Search link stays contract-only; `*.Contracts` stay passive and not reverse-coupled; no duplicate `AIX.Security` project and no `AIX.Security.Contracts` without a justified, approved consumer.

### Verdict summary

| Dimension | Verdict |
|-----------|---------|
| `AIX.Security` bounded-context integrity | **Healthy** — SharedKernel + Search.Contracts only; layering correct |
| Principal model correctness | **Sound** — pure identity, structural validation, `Result`-based |
| Tenant/workspace boundary correctness | **Sound** — distinct IDs, pure `AccessContext`, no resolution |
| Authorization decision-surface correctness | **Sound** — allow/deny invariant unrepresentable; surface, not evaluator |
| Search discoverability boundary | **Correct but structural-only** — contract-only bridge; isolation deferred (note) |
| Runtime authorization seam | **Correct & fail-closed** — narrowed appropriately |
| Contract-only `AIX.Security` → `AIX.Search.Contracts` | **Verified** — no `AIX.Search` domain reference |
| Forbidden cross-BC domain references | **None** — test-guarded |
| Premature runtime/auth/persistence/API/search | **None** |
| slice-031 narrowing | **Appropriate** |
| Current-principal accessor & discoverability filter deferral | **Correctly deferred** |
| Runtime search blocked until planned | **Yes** |
| slice-021 / slice-026 deferral | **Correctly held** |

**PASS WITH NOTES — Wave 5 Security / Runtime Foundation review complete.** No rework required; Wave 6 can be planned with the constraints above.

---

## Appendix: explicit answers to review questions

| Question | Answer |
|----------|--------|
| Is `AIX.Security` bounded-context integrity intact? | **Yes.** References only `AIX.SharedKernel` + `AIX.Search.Contracts`; correct Domain/Application layering; test-guarded. |
| Is the principal model correct? | **Yes.** Pure `SecurityPrincipal`/`PrincipalId`/`PrincipalType`; structural-only validation; no auth/claims/roles. |
| Is the tenant/workspace boundary correct? | **Yes.** Distinct `TenantId`/`WorkspaceId`; pure `AccessContext`; no resolution/provisioning. |
| Is the authorization decision surface correct? | **Yes.** Allow/deny invariant unrepresentable; opaque resource; a surface, not an evaluator. |
| Is the search discoverability policy boundary correct? | **Yes, with a note.** Contract-only over the passive projection, pure, explicit-deny — but **structural-only** (does not consult principal/tenant/workspace yet). |
| Is the runtime authorization boundary/application seam correct? | **Yes.** `AuthorizationRequest` + `IAuthorizationEvaluator` + fail-closed `DenyByDefaultAuthorizationEvaluator`; the only authorization port. |
| Is the `AIX.Security` → `AIX.Search.Contracts` reference contract-only? | **Yes.** No `AIX.Search` domain reference; passive read-only consumption. |
| Any forbidden cross-BC domain references? | **No.** Asserted by `SecurityBoundaryTests`. |
| Any premature runtime/auth/persistence/API/search implementation? | **No.** All deferred. |
| Was the slice-031 narrowing appropriate? | **Yes.** The evaluation seam is the right minimum; the other ports are runtime-adapter concerns. |
| Were the current-principal accessor and discoverability *filter* correctly deferred? | **Yes.** No pure-domain consumer today; they belong with the runtime-search/API wave. |
| Does runtime search remain blocked until explicitly planned? | **Yes**, and it must stay blocked until semantic discoverability + the runtime ports + a real evaluator exist. |
| Do slice-021 and slice-026 remain deferred/optional? | **Yes.** Not pulled forward. |
| Can Wave 6 be planned? | **Yes**, with the standing constraints above. |

### Appendix: review inputs

- `backend/src/AIX.Security/*` (Domain + Application), `AIX.Security.csproj`, `AssemblyReference.cs`
- `backend/src/AIX.Search.Contracts/SearchDocument.cs` (consumed shape)
- `backend/tests/AIX.Security.Tests/*` (all 14 files)
- `openspec/specs/{security-principal-model,tenant-workspace-boundary,authorization-policy-foundation,search-discoverability-policy,runtime-authorization-boundary}/spec.md`
- `ai/planning/wave-5-security-runtime-foundation.md`, `ai/backlog/mvp/index.md`, `ai/context/current-state.md`
- `docs/reviews/wave-3-domain-review.md`, `docs/reviews/wave-4-search-domain-review.md` (format reference)

Validation:

```bash
cd backend && dotnet test AIX.sln    # 401 passed / 0 failed
openspec validate --all              # 13 passed / 0 failed
```
