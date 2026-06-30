## Context

Wave 5 is the **Security / Runtime Foundation** (Authorization MVP), delivered **domain/application-first** by extending the **existing** `AIX.Security` bounded context (`ai/planning/wave-5-security-runtime-foundation.md`). slice-027 established **who** acts (`SecurityPrincipal`), slice-028 established **where** they act (`AccessContext` over `TenantId`/`WorkspaceId`), slice-029 established the **authorization decision surface** (`AuthorizationAction`, `AuthorizationResource`, `AuthorizationDecision` with explicit `Allow`/`Deny` factories and a default `SecurityErrors.AuthorizationDenied` reason), and slice-030 added the first pure cross-BC policy (`SearchDiscoverabilityPolicy`, returning an `AuthorizationDecision`) — all **complete, synced, archived, and committed**. slice-031 adds the **last** Wave 5 building block: the minimal **application-layer authorization seam** a future runtime calls to obtain an `AuthorizationDecision`, defined before any runtime exists so adapters plug in without touching the domain.

**Current state (relevant facts):**

- `backend/src/AIX.Security/Domain/` contains the slice-027 principal model, slice-028 `AccessContext`, slice-029 `AuthorizationAction`/`AuthorizationResource`/`AuthorizationDecision`, the slice-030 `SearchDiscoverabilityPolicy`, and the dedicated `SecurityErrors` catalog (which already includes `AuthorizationDenied` = `Security.Authorization.Denied`). All security types live under namespace `AIX.Security.Domain`. There is **no** `Application/` folder yet.
- `AuthorizationDecision` (a `ValueObject`) exposes `Context`/`Action`/`Resource`/`IsAllowed`/`DenialReason`, built via static `Allow(context, action, resource)` and `Deny(context, action, resource, Error reason)` factories that reject a default/empty `Error` reason. Its three parts (`AccessContext`, `AuthorizationAction`, `AuthorizationResource`) are already-valid value objects.
- `AIX.Search/Application/SearchProjectionBuilder` is the established **`Application/` folder precedent** for the modular monolith (a pure application-layer type alongside `Domain/`).
- `AIX.Security` references **`AIX.SharedKernel` + `AIX.Search.Contracts` only** (the contract-only bridge added in slice-030). It does **not** reference `AIX.Search` (domain), `AIX.Documents`/`AIX.Documents.Contracts`, or `AIX.Metadata`/`AIX.Metadata.Contracts`.
- `backend/tests/AIX.Security.Tests/` contains the slice-027–030 tests plus `SecurityBoundaryTests` (asserts the security types live in the `AIX.Security` assembly under `AIX.Security.Domain`, and that `AIX.Security` references `AIX.SharedKernel` + `AIX.Search.Contracts` only and **not** `AIX.Search`/`AIX.Documents`/`AIX.Metadata` + their contracts) and `AuthorizationSurfaceTests`. The test project references `AIX.Security` + `AIX.Search.Contracts`.
- **Load-bearing existing test:** `AuthorizationSurfaceTests.no_authorization_application_port_or_policy_interface_exists` currently asserts that **no** interface in the `AIX.Security` assembly has a name containing `Authorization` or `Policy`. Introducing `IAuthorizationEvaluator` **intentionally** changes this invariant; the test must be reframed (Decision 7).
- `AIX.SharedKernel.Primitives` provides `Result`, `Result<T>`, `Error(string Code, string Message)` (a `readonly record struct`), `ValueObject`, etc. Established convention: structural-well-formedness-only validation via `Result`-returning factories + a dedicated `*Errors` catalog; `ArgumentNullException.ThrowIfNull` only for true null-reference programming errors.

**Constraints for this change:** The **proposal phase introduces no code and no project/solution edits**. When the slice is **applied** (separately), scope stays **pure Security-layer domain + application seam, no new references**: an `AuthorizationRequest` value object in `Domain/`, an `IAuthorizationEvaluator` port and one pure `DenyByDefaultAuthorizationEvaluator` in a new `Application/` folder, and tests (plus an `AuthorizationSurfaceTests` update) in the existing `AIX.Security.Tests`. No `Infrastructure/`, no `Contracts/` project, no `Events/`, no runtime path, no DI registration, no concrete runtime adapter/host/transport: no authentication, no principal/tenant/workspace resolution, no role/permission storage, no claims transformation, no external policy engine, no runtime search / `SearchCriteria` evaluation / result-filtering pipeline.

## Goals / Non-Goals

**Goals:**

- Define the **minimal application-layer authorization seam** in `AIX.Security`: a port `IAuthorizationEvaluator` that maps an `AuthorizationRequest` to the existing slice-029 `AuthorizationDecision`, so a future runtime can request a decision using existing domain vocabulary.
- Introduce a pure **`AuthorizationRequest`** value object composing `AccessContext` + `AuthorizationAction` + `AuthorizationResource`, mirroring `AuthorizationDecision` and avoiding primitive-parameter drift at the boundary.
- Provide the **safest default behavior** when no concrete policy exists yet: one pure, deterministic `DenyByDefaultAuthorizationEvaluator` that always denies with the existing `SecurityErrors.AuthorizationDenied`.
- **Separate the boundary contract (the port) from policy computation** — the port defines *how a decision is requested*, not *how it is decided* — so future evaluators (RBAC, policy-backed, etc.) can be supplied later without changing the seam.
- Lock in the **boundary decisions** so apply cannot drift: model/port location, **no new references**, no new project, no runtime adapter/host, no bridge to `SearchDiscoverabilityPolicy`, no current-principal accessor, no discoverability filter, deny-by-default (never allow-by-default).

**Non-Goals:**

- No code or `backend/AIX.sln` edits in the **proposal phase**.
- No authentication, tokens, passwords, credentials, JWT, OAuth/OIDC, SSO, or identity-provider integration; the boundary authenticates no one.
- No current-principal/tenant/workspace **resolution** (no `ICurrentPrincipalAccessor`); the caller supplies an already-valid `AccessContext`.
- No roles/permissions/claims storage, transformation, or evaluation; no RBAC system; no role/permission store.
- No external policy engine (OPA/Casbin), rule engine, or policy DSL.
- No runtime search; no `ISearchDiscoverabilityFilter`; no `SearchCriteria` matching/evaluation (slice-026, stays Optional/Deferred); no ranking/scoring/relevance/pagination/indexing; no runtime result-filtering pipeline.
- No bridge/wrap/call into `SearchDiscoverabilityPolicy` and no modification to it; no modification to `AuthorizationDecision`/`AccessContext`/`AuthorizationAction`/`AuthorizationResource`/`SecurityErrors`.
- No ASP.NET middleware, API filters, controllers, MediatR handlers, DI registration, EF Core, repositories, database storage, external services, Infrastructure, domain Events, or UI; no concrete runtime adapter, host, or transport.
- No new project (no duplicate `AIX.Security`, no `AIX.Security.Domain`, no `AIX.Security.Contracts`). No new references; no modification to `AIX.Search`/`AIX.Search.Contracts`/`SearchDocument`/`SearchCriteria`/`SearchProjectionBuilder`/`SavedSearch`/`AIX.Documents`/`AIX.Metadata`.

## Decisions

### 1. Extend the **existing** `AIX.Security` project; no new project; introduce an `Application/` folder

`AuthorizationRequest` is added to the **existing** `backend/src/AIX.Security/Domain/` (namespace `AIX.Security.Domain`), alongside the slice-027–030 types. The application seam — `IAuthorizationEvaluator` and `DenyByDefaultAuthorizationEvaluator` — is added to a **new `Application/` folder** in the same project (namespace `AIX.Security.Application`). No new project of any kind is created.

**Rationale:** The backlog/Wave 5 plan require Wave 5 to **extend** the existing `AIX.Security`; a duplicate `AIX.Security`, an `AIX.Security.Domain`, or an `AIX.Security.Contracts` would fragment the BC and violate the guardrail. The `Application/` folder is the established pattern (`AIX.Search/Application/SearchProjectionBuilder`) for an application-layer port, and it cleanly separates the runtime seam (Application) from pure model types (Domain).

**Alternative considered (rejected):** Put everything in `Domain/` — acceptable but blurs the domain/application separation the user asked for ("Prefer adding minimal application boundary abstractions under the existing `AIX.Security/Application` folder"); a port is an application concept, so `Application/` is the honest home. **Alternative (rejected):** a separate `AIX.Security.Application` *project* — over-engineering for one interface + one class; the BC is one assembly with folder-based layering.

### 2. Model the request as an **`AuthorizationRequest` value object** (Design Q1)

Introduce `public sealed class AuthorizationRequest : ValueObject` in `Domain/`, composing the three already-valid parts: `AccessContext Context`, `AuthorizationAction Action`, `AuthorizationResource Resource`. It mirrors `AuthorizationDecision`'s shape (same three parts, no decision outcome) and is created via a static factory `Create(AccessContext context, AuthorizationAction action, AuthorizationResource resource)` (or a guarded constructor) that `ArgumentNullException.ThrowIfNull`s each part (a null reference is a programming error — the parts are already validated by their own factories, so there is no additional structural validation and no `Result` is needed). Equality is by value over the three components.

**Rationale (request object over loose parameters):** The user prefers an `AuthorizationRequest` "if it improves clarity and avoids primitive parameter drift" — it does. A single request parameter gives the port **one stable, evolvable shape**: future fields (correlation id, requested-at, batch) can be added to the request without changing `IAuthorizationEvaluator`'s signature, and callers compose the request once. It also reads symmetrically with `AuthorizationDecision` (request in → decision out, both carrying the same three parts). Because the three parts are already-valid value objects, `AuthorizationRequest` is a pure composition with no new validation rules (no new `SecurityErrors` entry).

**Alternative considered (rejected):** Have the port accept `Evaluate(AccessContext, AuthorizationAction, AuthorizationResource)` directly — fewer types, but it drifts toward primitive/parameter-list coupling, forces every future field to break the interface signature, and loses the request/decision symmetry. Rejected as the default per the user's preferred direction.

### 3. Name the port **`IAuthorizationEvaluator`** (Design Q2)

The application port is `IAuthorizationEvaluator` (namespace `AIX.Security.Application`) with a single method `AuthorizationDecision Evaluate(AuthorizationRequest request)`.

**Rationale (over `IAuthorizationService` / `IAuthorizationDecisionProvider`):**
- **`IAuthorizationEvaluator` (chosen):** "Evaluate an authorization request into a decision" is exactly the seam's job; `Evaluate` matches the verb already used by `SearchDiscoverabilityPolicy.Evaluate`, keeping the vocabulary consistent. It does **not** imply authentication, storage, or an external engine.
- **`IAuthorizationService` (rejected):** "Service" implies a broad, stateful, possibly RBAC/identity service — exactly the "full authentication / general-purpose RBAC" connotation the user wants to avoid.
- **`IAuthorizationDecisionProvider` (rejected):** Accurate but verbose, and "Provider" reads like a DI/factory abstraction (it *provides* a decision per call); `Evaluator` better conveys that it *computes* a decision from a request. Acceptable as a fallback name; not chosen.

The name avoids `*Authenticator`/`*Authentication` (no auth), `*PolicyEngine`/`*RuleEngine` (no external engine), and general RBAC language.

### 4. Ship **one pure, deterministic default implementation**: `DenyByDefaultAuthorizationEvaluator` (Design Q3)

Introduce `public sealed class DenyByDefaultAuthorizationEvaluator : IAuthorizationEvaluator` in `Application/`. Its `Evaluate(AuthorizationRequest request)` `ArgumentNullException.ThrowIfNull`s the request and returns `AuthorizationDecision.Deny(request.Context, request.Action, request.Resource, SecurityErrors.AuthorizationDenied)` for **every** request. It holds no state, takes no constructor dependencies, performs no I/O, and is fully deterministic.

**Rationale (ship a default, not interface-only):** The user permits "a minimal default implementation only if pure and deterministic, and only if justified," and asks (Design Q6) for the safest default behavior. Shipping the deny-by-default evaluator is justified because it: (a) **answers Q6 concretely** — establishes deny-by-default as the safe baseline future evaluators override; (b) **proves the seam composes end-to-end** (request → port → real `AuthorizationDecision`) without polluting the test project with a test-only fake; (c) is **pure and side-effect-free**, so it introduces none of the forbidden runtime/infrastructure concerns; and (d) reuses the **existing** `SecurityErrors.AuthorizationDenied` reason that slice-029 added *specifically* as the default denial reason ("Callers without a more specific reason may use `SecurityErrors.AuthorizationDenied`") — so no new error and no new vocabulary are introduced. The interface stays free of behavior; the *one* concrete type is the deliberately trivial safe default.

**Alternative considered (rejected):** Ship only the interface + request, no implementation — defensible (matches the "no premature implementation" discipline of slices 025/027–030), but here the interface **is** the deliverable, and an interface with no concrete returns leaves Q6 unanswered and the seam unproven; a one-line pure deny default is lower risk than a test-only fake and gives a real safe baseline. **Alternative (rejected):** an allow-by-default or pass-through evaluator — explicitly unsafe; the user states deny-by-default is safer than allow-by-default, and a security seam must fail closed. **Alternative (rejected):** a configurable/predicate-driven evaluator — that is policy computation (toward RBAC/DSL) and belongs to a later, explicitly-scoped slice; the default must be trivial and fixed.

### 5. Deny-by-default reuses the existing `SecurityErrors.AuthorizationDenied`; no new error (Design Q6)

The safe default denial reason is the **existing** `SecurityErrors.AuthorizationDenied` (`Security.Authorization.Denied`). No new `SecurityErrors` entry is added by this slice.

**Rationale:** slice-029 added `AuthorizationDenied` as the explicit "default denial reason" for exactly this case. Reusing it keeps the deny-by-default decision self-describing without expanding the catalog, and keeps `SecurityErrors` (and every other context's `*Errors`) unchanged.

### 6. Separate the boundary **contract** from policy **computation**

`IAuthorizationEvaluator` (the port / boundary contract) defines *how a decision is requested and returned*; it deliberately carries **no** logic for *how* allow/deny is decided. The only shipped behavior is the trivial deny-by-default baseline. Real policy computation (role/permission evaluation, composing multiple policies, etc.) is **not** in this slice and is supplied later as additional `IAuthorizationEvaluator` implementations.

**Rationale:** The user prefers separating the contract from computation. This keeps the seam stable and lets future waves add real evaluators (or wrap existing pure policies) behind the same port without touching the domain or the boundary contract.

### 7. **Reframe** the existing `AuthorizationSurfaceTests` "no port/policy interface" guard (Design Q7)

`AuthorizationSurfaceTests.no_authorization_application_port_or_policy_interface_exists` currently asserts no `AIX.Security` interface is named `*Authorization*`/`*Policy*`. This slice **intentionally** introduces `IAuthorizationEvaluator`, so the test is **reframed** to: (a) assert `IAuthorizationEvaluator` is the **only** authorization port (the assembly has no other unexpected `*Authorization*`/`*Policy*` interface), and (b) assert that port exposes **only** `AuthorizationDecision Evaluate(AuthorizationRequest)` and **no** forbidden member (no `Authenticate`/`Resolve`/`Role`/`Permission`/`Claim`/`Save`/`Load`/`Persist`/`Repository`/`Store`/`Search`/`Criteria`/`Rank`/`Score`/`Filter` members). The other surface assertions over `AuthorizationAction`/`AuthorizationResource`/`AuthorizationDecision` (which still must expose no evaluator/port/storage/search members) are **unchanged**.

**Rationale:** The "no port exists" invariant was correct for slices 029–030 (ports deferred to slice-031). slice-031 is *the* slice that introduces the port, so the guard is updated **deliberately and minimally** to admit exactly one named port and to keep guarding its surface (and everything else) against RBAC/storage/claims/auth/search leakage.

### 8. **No bridge to `SearchDiscoverabilityPolicy`**; it stays a direct pure policy (Design Q4 & Q5)

This slice does **not** call, wrap, compose, or add a bridge method to `SearchDiscoverabilityPolicy`, and does **not** modify it. The relationship between the boundary and the discoverability policy is **conceptual only**: both speak the shared `AuthorizationDecision` vocabulary, and a future runtime *could* expose `SearchDiscoverabilityPolicy` behind an `IAuthorizationEvaluator`-style adapter — but that adapter (and any discoverability *filter*) is deferred.

**Rationale (Q4):** Bridging to `SearchDiscoverabilityPolicy` now would (a) require Search-specific inputs (`SearchDocument`) at a general authorization seam, coupling the boundary to one policy, and (b) drift toward a discoverability *filter* / runtime result pipeline — i.e. toward runtime search, which is out of scope. Keeping the boundary general (request → decision) and the discoverability policy direct keeps both pure and independently testable. **Rationale (Q5):** `SearchDiscoverabilityPolicy` **remains a direct pure policy**; no bridge method is added in this slice. Wrapping it behind a port is a later, explicitly-scoped concern (the deferred discoverability-filter port), introduced only when a runtime consumer exists.

### 9. **Defer** the current-principal accessor and discoverability-filter ports (scope narrowing)

This slice introduces **only** the authorization-evaluation port. It does **not** introduce `ICurrentPrincipalAccessor` (or any principal/tenant/workspace resolution) or `ISearchDiscoverabilityFilter` (or any result-filtering pipeline), even though the Wave 5 planning doc's slice-031 sketch listed them.

**Rationale:** A current-principal accessor implies resolving identity/tenancy from a runtime source — out of scope (the caller supplies an already-valid `AccessContext`). A discoverability *filter* implies iterating/filtering `SearchDocument` collections at runtime — adjacent to runtime search and out of scope. Narrowing slice-031 to the authorization-evaluation seam keeps it minimal, pure, and free of runtime/result-pipeline scope, per the slice goal. These ports remain available for a later, explicitly-approved slice; the control-doc handoff records the narrowing.

### 10. **No `AIX.Security.Contracts`** and **no new references** this slice

No contract project and no passive contract type owned by Security are introduced; the boundary stays internal to `AIX.Security`. No new production reference is added — `AIX.Security` stays `AIX.SharedKernel` + `AIX.Search.Contracts` only.

**Rationale:** An `AIX.Security.Contracts` is justified only by a concrete cross-BC consumer of *Security's own* types — slice-031 has none (it defines an internal application seam consumed by future in-process runtime code, not by another BC's passive contract). The boundary uses only types `AIX.Security` already owns (`AccessContext`, `AuthorizationAction`, `AuthorizationResource`, `AuthorizationDecision`, `SecurityErrors`), so it needs no new reference; `AIX.Search.Contracts` (added in slice-030 for `SearchDiscoverabilityPolicy`) stays but is unused by this seam.

### 11. The boundary is pure and runtime-free: no I/O, storage, clock, events, framework, or transport

`AuthorizationRequest`, `IAuthorizationEvaluator`, and `DenyByDefaultAuthorizationEvaluator` perform **no** I/O; access **no** repository, database, cache, index, or external service; persist/load **no** roles/permissions; transform **no** claims; authenticate nothing; resolve no tenancy and verify no existence; inspect/evaluate **no** `SearchCriteria` and execute/filter/rank/score/page **no** search; take **no `IClock`**, carry **no** timestamps, emit **no** domain events; and have **no** knowledge of HTTP, controllers, middleware, MediatR, JWT/OAuth/OIDC, EF, DI, or UI. The deny-by-default evaluator is stateless and deterministic; equal requests produce equal decisions.

**Rationale:** This slice ships the **seam**, not the runtime. Keeping it pure makes it trivially testable and a safe anchor for the real runtime adapters that arrive in a later, explicitly-approved wave.

## Risks / Trade-offs

| Risk | Mitigation |
|------|------------|
| The port drifts into a full RBAC / identity **service** | Decisions 3 & 6: named `IAuthorizationEvaluator` (not `*Service`/`*Authenticator`); single `Evaluate(AuthorizationRequest)→AuthorizationDecision` method; contract separated from computation; surface tests forbid role/permission/claim/authenticate members |
| The default implementation grows real policy / config / claims | Decision 4: the only shipped implementation is the **trivial, fixed** deny-by-default; configurable/predicate/policy-backed evaluators are deferred to later explicitly-scoped slices |
| Authentication / principal resolution sneaks in (`ICurrentPrincipalAccessor`) | Decisions 9 & 11: no accessor; the caller supplies an already-valid `AccessContext`; the boundary authenticates no one and resolves no tenancy; surface tests forbid `Authenticate`/`Resolve` members |
| Scope creep into runtime search / discoverability filter / result pipeline | Decisions 8, 9 & 11: no `ISearchDiscoverabilityFilter`, no `SearchCriteria`, no rank/score/page/filter; `SearchDiscoverabilityPolicy` unchanged and not bridged; surface tests forbid `Search`/`Criteria`/`Filter`/`Rank`/`Score` members |
| Bridging/wrapping `SearchDiscoverabilityPolicy` couples the seam to Search | Decision 8: no bridge/wrap/call/modify; the relationship is conceptual (shared `AuthorizationDecision` vocabulary) only |
| Allow-by-default makes the seam fail open | Decisions 4 & 5: **deny-by-default**, never allow-by-default; reuses `SecurityErrors.AuthorizationDenied`; spec requires the default to deny every request with a reason |
| Framework/transport coupling (ASP.NET filters, MediatR, DI host) via the "boundary" | Decision 11 + out-of-scope list: interface + one pure class only; no middleware/filters/MediatR/DI/EF/UI; any concrete adapter/host is a separate, explicitly-approved slice |
| Primitive-parameter drift at the boundary | Decision 2: a single `AuthorizationRequest` value object composes the three parts; future fields evolve the request, not the interface signature |
| Updating `AuthorizationSurfaceTests` accidentally weakens isolation guards | Decision 7: the guard is **reframed**, not removed — it now admits exactly one named port and still forbids all RBAC/storage/claims/auth/search members and any other unexpected `*Authorization*`/`*Policy*` interface |
| New cross-BC references creep in | Decision 10: **no new references**; `AIX.Security` stays `AIX.SharedKernel` + `AIX.Search.Contracts` only; `SecurityBoundaryTests` continues to forbid `AIX.Search` (domain)/`AIX.Documents`/`AIX.Metadata` + their contracts |
| Creating a duplicate or extra project | Decisions 1 & 10: extend the existing project (`Domain/` + new `Application/` folder); no `AIX.Security.Domain`/`AIX.Security.Contracts` project |
| Premature timestamps/events/clock with no consumer | Decision 11: no `IClock`, no timestamps, no domain events (same discipline as slices 025/027–030) |
| Pulling **slice-026** (match evaluation) forward | Out-of-scope list + Decision 8: matching/evaluation/scoring/ranking stay slice-026 (Optional/Deferred) and are not implemented |

## Migration Plan

Not applicable for the proposal. When the slice is **applied** (separately, after approval):

1. Add `AuthorizationRequest` to `backend/src/AIX.Security/Domain/` (`public sealed class … : ValueObject`): read-only `Context`/`Action`/`Resource`; a static `Create(AccessContext, AuthorizationAction, AuthorizationResource)` (or guarded constructor) that `ArgumentNullException.ThrowIfNull`s each part; value equality over the three components. No `Result`/new `SecurityErrors` (the parts are already valid).
2. Add a new `backend/src/AIX.Security/Application/` folder (namespace `AIX.Security.Application`) with `IAuthorizationEvaluator` (single method `AuthorizationDecision Evaluate(AuthorizationRequest request)`).
3. Add `DenyByDefaultAuthorizationEvaluator : IAuthorizationEvaluator` to `Application/`: stateless; `Evaluate` `ArgumentNullException.ThrowIfNull`s the request and returns `AuthorizationDecision.Deny(request.Context, request.Action, request.Resource, SecurityErrors.AuthorizationDenied)`. No I/O, no state, no clock/timestamps/events, no roles/permissions/claims, no search/criteria, no DI/framework.
4. Add **no** new project reference. Confirm `AIX.Security` still references `AIX.SharedKernel` + `AIX.Search.Contracts` only.
5. Add slice-031 tests to the **existing** `backend/tests/AIX.Security.Tests`: `AuthorizationRequest` composes/round-trips the three parts and is value-equal for equal parts; null parts throw. `DenyByDefaultAuthorizationEvaluator` denies every request with `SecurityErrors.AuthorizationDenied`, carrying the request's context/action/resource; it never allows; null request throws; equal requests yield equal (deny) decisions; it is stateless/deterministic and performs no I/O. A boundary/surface test: `IAuthorizationEvaluator` exposes only `Evaluate(AuthorizationRequest)→AuthorizationDecision` with no forbidden member.
6. **Update `AuthorizationSurfaceTests`**: reframe `no_authorization_application_port_or_policy_interface_exists` to assert `IAuthorizationEvaluator` is the only authorization port and carries no forbidden member; keep the existing `AuthorizationAction`/`AuthorizationResource`/`AuthorizationDecision` surface assertions unchanged.
7. (Optional) Extend `SecurityBoundaryTests` to include `AuthorizationRequest`/`IAuthorizationEvaluator`/`DenyByDefaultAuthorizationEvaluator` in the assembly assertion (assembly = `AIX.Security`; allow the `AIX.Security.Application` namespace for the port/impl while `Domain/` types stay under `AIX.Security.Domain`); the reference assertion is unchanged (`AIX.SharedKernel` + `AIX.Search.Contracts` only).
8. Run local `dotnet restore/build/test` on `backend/AIX.sln` (developer-run); confirm no regression, that `SearchDiscoverabilityPolicy`/`AuthorizationDecision`/`AccessContext`/`AuthorizationAction`/`AuthorizationResource`/`SecurityErrors` are **unchanged**, and that `AIX.Security` references **`AIX.SharedKernel` + `AIX.Search.Contracts` only**.
9. Update control docs (`ai/backlog/mvp/index.md`, `ai/tasks/current-task.md`, `ai/context/current-state.md`, `ai/context/memory.md`) — record that slice-031 was **narrowed** to the authorization-evaluation seam and that the current-principal accessor + discoverability-filter ports remain **deferred**; confirm **slice-021 and slice-026 remain Deferred/Optional** and are not pulled forward.

## Open Questions

- **None blocking.** The design questions are answered by the decisions above: **Q1** → model an `AuthorizationRequest` value object (Decision 2); **Q2** → name the port `IAuthorizationEvaluator` (Decision 3); **Q3** → ship the interface, request, **and** one pure deny-by-default implementation (Decision 4); **Q4/Q5** → no bridge to `SearchDiscoverabilityPolicy`; it stays a direct pure policy, wrapping deferred (Decision 8); **Q6** → safest default is deny-by-default reusing `SecurityErrors.AuthorizationDenied` (Decisions 4–5); **Q7** → boundary/surface + reframed `AuthorizationSurfaceTests` guard against RBAC/storage/claims/auth/runtime-search leakage (Decision 7).
- **Cosmetic only (settled at apply):** port name (`IAuthorizationEvaluator` vs. fallback `IAuthorizationDecisionProvider`), default-impl name (`DenyByDefaultAuthorizationEvaluator` vs. `DenyAllAuthorizationEvaluator`), `AuthorizationRequest` factory style (`Create` vs. guarded `public` constructor) and its folder (`Domain/` chosen; an `Application/` placement is acceptable), and whether `SecurityBoundaryTests` is extended (task 7, optional) — none affect the model intent or observable behavior.
