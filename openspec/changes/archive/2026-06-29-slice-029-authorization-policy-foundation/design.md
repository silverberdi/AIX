## Context

Wave 5 is the **Security / Runtime Foundation** (Authorization MVP), delivered **domain-first** by extending the **existing** `AIX.Security` bounded context (`ai/planning/wave-5-security-runtime-foundation.md`). slice-027 established the "who is acting?" identity (`SecurityPrincipal`, `PrincipalId`, `PrincipalType`, `SecurityErrors`) and slice-028 established the "where do they act?" isolation boundary (`TenantId`, `WorkspaceId`, `AccessContext`) — both **complete, synced, archived, and committed**. slice-029 adds the next building block: the **authorization decision surface** — *can this principal perform this action on this resource inside this access context?* — expressed as an explicit allow/deny outcome.

**Current state (relevant facts):**

- `backend/src/AIX.Security/Domain/` already contains slice-027's `PrincipalId`, `PrincipalType`, `SecurityPrincipal` and slice-028's `TenantId`, `WorkspaceId`, `AccessContext`, plus the shared `SecurityErrors` catalog (`Security.Principal.Id.Required`, `Security.Principal.Type.Unknown`, `Security.Tenant.Id.Required`, `Security.Workspace.Id.Required`). The project references **`AIX.SharedKernel` only**.
- `AccessContext : ValueObject` exposes read-only `Principal` (`SecurityPrincipal`), `TenantId`, `WorkspaceId` and is created via `static Result<AccessContext> Create(SecurityPrincipal, TenantId, WorkspaceId)` validating structural well-formedness only. slice-029 **composes** this context unchanged.
- `backend/tests/AIX.Security.Tests/` already contains `PrincipalIdTests`, `SecurityPrincipalTests`, `TenantIdTests`, `WorkspaceIdTests`, `AccessContextTests`, and `SecurityBoundaryTests` (which asserts the security types live in the `AIX.Security` assembly under `AIX.Security.Domain` and that the assembly references `AIX.SharedKernel` only).
- `AIX.SharedKernel.Primitives` provides `Result`, `Result<T>`, `Error(string Code, string Message)` (a `readonly record struct`), `StronglyTypedId<TValue>`, `Entity<TId>`, `ValueObject`, `IClock`/`SystemClock`, and `DomainEvent`.
- Established conventions: domain models that validate input use a **private constructor + static `Result<T> Create(...)`** factory and report malformed input via a dedicated `*Errors` catalog of `static readonly Error` fields; value objects derive `ValueObject` and implement `GetEqualityComponents`; `ArgumentNullException.ThrowIfNull` is used only for true null-reference programming errors. The boundary-test pattern guards `AIX.SharedKernel`-only references.

**Constraints for this change:** The **proposal phase introduces no code and no project/solution edits**. When the slice is **applied** (separately), scope stays **pure Security-layer domain only** — `AuthorizationAction`, `AuthorizationResource`, `AuthorizationDecision`, and new `SecurityErrors` entries in `AIX.Security` `Domain/`, plus tests (and a `SecurityBoundaryTests` extension) in the existing `AIX.Security.Tests`. No `Infrastructure/`, no `Contracts/`, no `Events/`, no runtime path, **no application port / policy interface**: no evaluator, no policy/rule engine, no DSL, no OPA/Casbin, no role/permission storage, no claims transformation, no authentication, no provisioning/persistence, no search/discoverability/matching.

## Goals / Non-Goals

**Goals:**

- Model an **action descriptor** (`AuthorizationAction`) — a value object wrapping a well-formed, non-empty action code — in `AIX.Security` `Domain/`, validated via `Result<AuthorizationAction>`.
- Model a **resource descriptor** (`AuthorizationResource`) — a value object wrapping a well-formed, non-empty resource type plus a non-empty resource reference/id, as opaque strings with no cross-BC identity coupling — validated via `Result<AuthorizationResource>`.
- Model an **authorization decision** (`AuthorizationDecision`) — a value object that explicitly represents **Allow** or **Deny**, tied to an `AccessContext` + `AuthorizationAction` + `AuthorizationResource`, where a **denied** decision carries a domain `Error` reason and an **allowed** decision carries none.
- Validate **structural invariants** at construction via `Result`/`Result<T>` + the existing dedicated **`SecurityErrors`** catalog (non-empty action code, non-empty resource type, non-empty resource reference); a default denial reason is added to the same catalog.
- Lock in the **boundary decisions** so apply cannot drift: model location (existing `AIX.Security` `Domain/`), `AIX.SharedKernel`-only references, no new project, no contracts, no cross-BC reference, **no evaluator and no application port**.
- Decide explicitly that **the evaluator/policy engine, application ports, role/permission storage, claims transformation, authentication, persistence, runtime, and search are excluded**, and that this slice defines the decision **surface** — the vocabulary and the outcome shape — not the logic that *computes* the decision.

**Non-Goals:**

- No code or `backend/AIX.sln` edits in the **proposal phase**.
- No rule/policy **evaluator**, policy engine, policy DSL, rule engine, external policy engine (OPA, Casbin), or RBAC system; no logic that decides allow vs. deny.
- No application port / policy interface (`IAuthorizationPolicy`, authorization guard, current-principal accessor) — deferred to **slice-031**.
- No role/permission storage, role store, permission store, role/permission catalog or registry; no claims transformation or claims/roles/permissions mapping.
- No authentication, tokens, claims, credentials, JWT, OAuth, OIDC, SSO, or identity-provider / user-directory integration.
- No tenant/workspace provisioning, registry, settings, billing, quotas, or persistence; no existence verification of principal/tenant/workspace/resource.
- No search discoverability, runtime search, matching/evaluation/scoring/ranking, or coupling to `AIX.Search` / `AIX.Search.Contracts` / `SearchDocument` / `SearchCriteria` / `SavedSearch` (slice-030; slice-026 stays deferred).
- No persistence, EF Core, repositories, APIs/controllers, MediatR, DI, middleware, or UI.
- No new project (no duplicate `AIX.Security`, no `AIX.Security.Domain`, no `AIX.Security.Contracts`).

## Decisions

### 1. Extend the **existing** `AIX.Security` project; no new project

The model is added to the **existing** `backend/src/AIX.Security/` assembly under its `Domain/` folder (namespace `AIX.Security.Domain`), alongside the slice-027 principal types and slice-028 boundary types. No new project of any kind is created.

**Rationale:** The backlog and Wave 5 plan are explicit: Wave 5 work **must extend** the existing `AIX.Security`; creating a duplicate `AIX.Security`, an `AIX.Security.Domain`, or an `AIX.Security.Contracts` would fragment the BC and violate the stated guardrail. slices 027–028 already established this placement.

**Alternative considered (rejected):** A separate `AIX.Security.Domain` or `AIX.Security.Authorization` project — rejected; the user's guardrails forbid it, and the codebase places a BC's domain types directly in the BC assembly's `Domain/` folder.

### 2. Action descriptor: `AuthorizationAction : ValueObject` over a non-empty code

Introduce `public sealed class AuthorizationAction : ValueObject` carrying a read-only `Code` (`string`), constructed via a private ctor + `static Result<AuthorizationAction> Create(string code)`. `Create` trims the input and rejects null/empty/whitespace with `SecurityErrors.AuthorizationActionRequired`. Equality is by the normalized `Code` via `GetEqualityComponents`.

**Rationale:** An action is defined entirely by its code (it has no identity) — exactly what `ValueObject` models here. Wrapping the code (rather than passing a bare `string`) prevents primitive-obsession and gives one validation seam mirroring `SecurityPrincipal.Create` / `SavedSearch.Create`. The action vocabulary (which concrete codes exist) is intentionally **open** — this slice models the descriptor shape, not an enum of permissions.

**Alternative considered (rejected):** An `enum AuthorizationAction { Read, Write, ... }` — rejected; a fixed enum bakes in a permission catalog (out of scope) and would need editing for every new action. **Alternative (rejected):** a bare `string` action — rejected; loses the validation seam and type safety. **Decision deferred to apply (cosmetic):** whether to normalize case (e.g. lower-invariant) — default is trim-only, preserving the caller's casing; case-normalization can be added at apply if desired without changing the surface.

### 3. Resource descriptor: `AuthorizationResource : ValueObject` over a non-empty type + reference

Introduce `public sealed class AuthorizationResource : ValueObject` carrying read-only `ResourceType` (`string`) and `ResourceId` (`string`, an opaque reference), constructed via a private ctor + `static Result<AuthorizationResource> Create(string resourceType, string resourceId)`. `Create` trims both and rejects null/empty/whitespace `resourceType` with `SecurityErrors.AuthorizationResourceTypeRequired` and null/empty/whitespace `resourceId` with `SecurityErrors.AuthorizationResourceIdRequired`. Equality is by `(ResourceType, ResourceId)`.

**Rationale:** "Action A on resource R" requires a minimal, well-formed descriptor of *what* is being acted upon: a **type** (what kind of thing) plus a **reference** (which one). Both are modeled as **opaque strings** so the Security BC stays free of cross-BC identity types (`DocumentId`, `SavedSearchId`, etc.) — using those would create a forbidden cross-BC reference. The string reference is deliberately format-agnostic (a `Guid` text, a code, a slug — the model does not interpret it).

**Alternative considered (rejected):** Referencing concrete identity types (`DocumentId`) — rejected; forbidden cross-BC coupling and premature. **Alternative (rejected):** a type-only resource (no id) — rejected as the default because the slice's question is "action on resource R" (a concrete resource); a type-only/collection-scoped resource is a later concern and can be added without breaking this surface. **Alternative (rejected):** a strongly-typed `ResourceType` value object/enum — rejected as premature; a validated non-empty string keeps the descriptor minimal.

### 4. Decision: `AuthorizationDecision : ValueObject` representing explicit Allow or Deny

Introduce `public sealed class AuthorizationDecision : ValueObject` carrying read-only `Context` (`AccessContext`), `Action` (`AuthorizationAction`), `Resource` (`AuthorizationResource`), `IsAllowed` (`bool`), and `DenialReason` (`Error?`). It is created via two explicit static factories over **already-valid** parts:

- `static AuthorizationDecision Allow(AccessContext context, AuthorizationAction action, AuthorizationResource resource)` — `IsAllowed == true`, `DenialReason == null`.
- `static AuthorizationDecision Deny(AccessContext context, AuthorizationAction action, AuthorizationResource resource, Error reason)` — `IsAllowed == false`, `DenialReason == reason`.

Both factories `ArgumentNullException.ThrowIfNull` the reference parameters (`context`, `action`, `resource`) as programming errors. `Deny` requires a meaningful reason: a default/empty `Error` (empty `Code`) is a programming error and throws (callers may use `SecurityErrors.AuthorizationDenied` as the default reason). Equality is by `(Context, Action, Resource, IsAllowed, DenialReason)`.

**Rationale:** The decision is the slice's whole point — an **explicit** allow/deny outcome bound to *who/where* (`AccessContext`), *what action*, and *what resource*. Modeling Allow/Deny as two factories (rather than a bare boolean constructor) makes the invariant unmissable: **a denied decision always carries a reason; an allowed decision never does.** Because the inputs are already-validated value objects and an `Error`, there is no expected-invalid input to report — so the factories return the decision directly (composition of valid parts, mirroring how `AccessContext` composes a valid principal) and reserve exceptions for null/empty programming errors. A `ValueObject` is correct because a decision has no identity; it is fully defined by its parts.

**Alternative considered (rejected):** A single `Create(..., bool isAllowed, Error? reason)` factory — rejected; it permits the invalid states "allowed with a reason" and "denied without a reason." The `Allow`/`Deny` pair makes those unrepresentable. **Alternative (rejected):** an `enum AuthorizationEffect { Allow, Deny }` field instead of a `bool` — acceptable but heavier; `IsAllowed` is the minimal, idiomatic shape and the `Allow`/`Deny` factories already name the effect. **Alternative (rejected):** a separate `AuthorizationRequest(context, action, resource)` type plus a decision — rejected as premature; binding the three onto the decision keeps the surface minimal, and no evaluator exists yet to consume a separate request.

### 5. Denial reason is a domain `Error` from the existing `SecurityErrors` catalog

A denied decision's reason is represented by the existing `AIX.SharedKernel.Primitives.Error` primitive, supplied by the caller. The catalog gains a **default denial reason** `AuthorizationDenied` (`Security.Authorization.Denied`) for callers that have no more specific reason.

**Rationale:** `Error(Code, Message)` is the project's established way to convey a domain reason (it backs every `Result.Failure`); reusing it keeps the denial reason consistent with the rest of the codebase and avoids inventing a parallel `AuthorizationDenialReason` type with no added behavior. Because a future evaluator (slice-031+) will produce these decisions, leaving the reason as an open `Error` lets callers supply specific reasons without this slice enumerating them.

**Alternative considered (rejected):** A dedicated `AuthorizationDenialReason` value object/enum — rejected as premature; it would either duplicate `Error` or bake in a fixed reason catalog this slice should not own. It remains an option for a later slice if richer denial semantics are needed.

### 6. **No evaluator and no application port / policy interface** this slice (deferred to slice-031)

This slice introduces **no** logic that *computes* a decision and **no** abstraction that *produces* one: no `IAuthorizationPolicy`, no `IAuthorizationService`/guard, no current-principal accessor, no rule/policy engine, no DSL, no OPA/Casbin adapter, no RBAC evaluation. It defines only the **surface**: the action/resource vocabulary and the `AuthorizationDecision` outcome shape.

**Rationale:** The user's guardrails state runtime application ports are deferred to **slice-031** unless the proposal proves they belong here — and they do not: an interface like `IAuthorizationPolicy` has **no consumer** in this slice (no runtime, no DI, no caller), so introducing it would be premature abstraction (the same "no premature abstraction" reasoning that deferred events/ports in slices 025/027/028) and would imply DI/runtime wiring with nothing to wire. Defining the decision *surface* first lets slice-031 introduce the port (and test-only fakes) over a stable, tested vocabulary, and lets slice-030 define discoverability against it. An evaluator/policy engine would also drag in role/permission storage and rule semantics that are explicitly out of scope.

**Alternative considered (rejected):** Introduce `interface IAuthorizationPolicy { AuthorizationDecision Evaluate(AccessContext, AuthorizationAction, AuthorizationResource); }` now — rejected; no consumer exists, it implies runtime wiring, and it belongs to slice-031 per the Wave 5 plan. **Alternative (rejected):** a static `AuthorizationPolicy.Evaluate(...)` with hard-coded rules — rejected; that is an evaluator/RBAC system, explicitly out of scope.

### 7. The model is pure and deterministic: no resolution, no storage, no clock, no events, no I/O

The authorization types carry **only** their declared values. They do **not** read or transform claims/roles/permissions; do **not** persist or look up roles/permissions; do **not** authenticate; do **not** resolve tenancy; do **not** verify that any principal/tenant/workspace/resource exists; take **no `IClock`**, carry **no timestamps**, emit **no `DomainEvent`s** (nothing under `AIX.Security/Events/`); and perform **no** persistence, I/O, search, or discoverability evaluation. Construction is deterministic — equal inputs produce equal value objects.

**Rationale:** The model answers **"what is the shape of an allow/deny decision and its action/resource vocabulary?"**, not "is this action actually allowed?" (evaluator, slice-031), "how was the boundary determined?" (resolution, slice-031), or "which documents are discoverable?" (slice-030). There is no persistence/runtime/dispatcher in slice-029, so timestamps and events would be premature surface area with no consumer.

**Alternative considered (rejected):** Add a `DecidedAt` timestamp or emit an `AuthorizationEvaluated` event — rejected; timestamps are an audit/persistence concern and events need a dispatcher/consumer, none of which exist in this slice.

### 8. **No `AIX.Security.Contracts`** this slice (no concrete cross-BC consumer)

This slice introduces **no** contract project and **no** passive contract type. The authorization decision surface stays internal to `AIX.Security`.

**Rationale:** A contract is justified only by a **concrete cross-BC consumer**. slice-029 has none — no other BC consumes the authorization decision surface in this slice (discoverability, the first cross-BC Security↔Search touchpoint, is slice-030 and reads the passive `AIX.Search.Contracts.SearchDocument` only). Adding a contract now is premature abstraction and is explicitly discouraged by the user's guardrails and the Wave 5 plan.

**Alternative considered (rejected):** Pre-emptively add `AIX.Security.Contracts.AuthorizationDecisionDto` for later slices — rejected; speculative, unconsumed, and against the stated guardrails.

### 9. Boundary protections (regression guards): `AIX.SharedKernel`-only, no cross-BC references

`AIX.Security` continues to reference **`AIX.SharedKernel` only**; this slice adds **no new project references** and MUST NOT reference `AIX.Documents`, `AIX.Documents.Contracts`, `AIX.Metadata`, `AIX.Metadata.Contracts`, `AIX.Search`, or `AIX.Search.Contracts`. The resource descriptor's opaque-string reference (Decision 3) specifically avoids importing cross-BC identity types. The apply slice **extends the existing `SecurityBoundaryTests`** to include `AuthorizationAction`, `AuthorizationResource`, and `AuthorizationDecision` in its assembly/namespace assertions, re-asserting that the new types live in the `AIX.Security` assembly under `AIX.Security.Domain` and that the assembly references `AIX.SharedKernel` only.

**Rationale:** These are the load-bearing isolation invariants for the modular monolith. Extending the existing boundary test (rather than adding a parallel one) keeps the guard in one place and prevents accidental cross-BC coupling as later Wave 5 slices land.

### 10. Domain-first, no runtime exposure

No evaluator, persistence, API/UI, DI, middleware, or runtime. The model is a pure domain surface only.

**Rationale:** Wave 5 is domain/application-first by decision; slice-029 deliberately ships no runtime so later slices can build the authorization port + evaluator (031) and discoverability (030) over a stable, tested decision surface.

## Risks / Trade-offs

| Risk | Mitigation |
|------|------------|
| Scope creep into a rule/policy **evaluator** (deciding allow vs. deny) | Decisions 4 & 6: this slice ships only the decision *surface* (`Allow`/`Deny` factories over already-valid parts) and **no** evaluator/engine/DSL; spec scenarios forbid decision-computing logic; tasks forbid any `Evaluate`/policy-engine code |
| Scope creep into an application port / policy interface (`IAuthorizationPolicy`) | Decision 6: no interface/port; runtime ports are deferred to slice-031; the boundary test guards against `Infrastructure/`/port surface |
| Scope creep into role/permission **storage** or claims transformation | Decision 7 + out-of-scope list: no role/permission storage, no claims transformation, no persistence/I/O; spec states these are deferred |
| Coupling the resource descriptor to cross-BC identity types (`DocumentId`, `SavedSearchId`) | Decision 3: `ResourceType`/`ResourceId` are opaque strings; Decision 9 + `SecurityBoundaryTests` assert `AIX.SharedKernel`-only references |
| Invalid decision states ("allowed with a reason" / "denied without a reason") | Decision 4: separate `Allow`/`Deny` factories make those unrepresentable; `Deny` requires a non-empty `Error` reason |
| Baking in a fixed permission catalog (enum of actions/roles) | Decision 2: `AuthorizationAction` wraps an open, validated code string — no enum, no permission catalog |
| Creating a duplicate or extra project (`AIX.Security` dup, `AIX.Security.Domain`, `AIX.Security.Contracts`) | Decisions 1 & 8: extend the existing project's `Domain/` folder; no contract without a concrete consumer; boundary test asserts the types live in the `AIX.Security` assembly |
| Accidental cross-BC reference from `AIX.Security` (esp. to `AIX.Search`) | Decision 9 + extending `SecurityBoundaryTests`; `AIX.SharedKernel`-only references; no new references added |
| Premature timestamps/events with no consumer | Decision 7: no `IClock`, no timestamps, no domain events, nothing under `Events/` (same discipline as slices 025/027/028) |
| Empty/whitespace action code or resource type/reference slipping through | Decisions 2–3: `Create` factories trim and reject null/empty/whitespace → `SecurityErrors.AuthorizationActionRequired` / `AuthorizationResourceTypeRequired` / `AuthorizationResourceIdRequired` |

## Migration Plan

Not applicable for the proposal. When the slice is **applied** (separately, after approval):

1. Add `AuthorizationAction` (`ValueObject`, private ctor + static `Result<AuthorizationAction> Create(string code)`, read-only `Code`) to `backend/src/AIX.Security/Domain/`, referencing `AIX.SharedKernel` only.
2. Add `AuthorizationResource` (`ValueObject`, private ctor + static `Result<AuthorizationResource> Create(string resourceType, string resourceId)`, read-only `ResourceType`/`ResourceId`) to `Domain/`.
3. Extend the existing `SecurityErrors` catalog (`Domain/`) with `AuthorizationActionRequired` (`Security.Authorization.Action.Required`), `AuthorizationResourceTypeRequired` (`Security.Authorization.Resource.Type.Required`), `AuthorizationResourceIdRequired` (`Security.Authorization.Resource.Id.Required`), and `AuthorizationDenied` (`Security.Authorization.Denied`). Do not touch any other context's catalog.
4. Add `AuthorizationDecision` (`ValueObject`, private ctor + static `Allow(...)` / `Deny(..., Error reason)` factories, read-only `Context`/`Action`/`Resource`/`IsAllowed`/`DenialReason`) to `Domain/`; compose the slice-028 `AccessContext` unchanged; no clock/timestamps/events; no evaluator/port; no `Infrastructure/`, no `Contracts/`, no new project references.
5. Add slice-029 tests to the **existing** `backend/tests/AIX.Security.Tests` project: action/resource factory validation (valid succeeds and carries the value(s); null/empty/whitespace fails with the matching `SecurityErrors`; values are trimmed; value equality), decision construction (`Allow` is allowed with no reason; `Deny` is denied and carries the reason; each carries its context/action/resource; null references throw; `Deny` with an empty `Error` throws; value equality), and a no-evaluator/no-port regression test (the surface exposes only the declared members; no `Evaluate`/policy/role/permission/persistence members exist). **Extend `SecurityBoundaryTests`** to include the new types in its assembly/namespace + `AIX.SharedKernel`-only assertions.
6. Run local `dotnet restore/build/test` on `backend/AIX.sln` (developer-run); confirm no regression elsewhere and that `AIX.Security` still references `AIX.SharedKernel` only.
7. Update control docs (`ai/backlog/mvp/index.md`, `ai/tasks/current-task.md`, `ai/context/current-state.md`, `ai/context/memory.md`) and hand off to slice-030 (search discoverability policy) — confirm slice-021 and slice-026 remain deferred and are not pulled forward.

## Open Questions

- **None blocking.** The descriptors (`AuthorizationAction` over a validated code; `AuthorizationResource` over a validated type + opaque reference), the explicit `Allow`/`Deny` decision shape (denied carries an `Error` reason, allowed carries none), the `Result`/`SecurityErrors` validation style, the denial-reason-as-`Error` decision, and the no-evaluator / no-port / no-contract decisions are all fixed by the decisions above.
- **Cosmetic only:** final type/member naming (`AuthorizationAction`/`PermissionAction`, `AuthorizationResource`/`ResourceDescriptor`, `AuthorizationDecision`, `IsAllowed` vs. an `AuthorizationEffect` enum, `SecurityErrors.*` codes/messages), whether the action code is case-normalized or trim-only, and the exact factory parameter order — none affect the model intent or observable behavior and are settled at apply.
