## Context

Wave 5 is the **Security / Runtime Foundation** (Authorization MVP), delivered **domain-first** by extending the **existing** `AIX.Security` bounded context (`ai/planning/wave-5-security-runtime-foundation.md`). slice-027 established the "who is acting?" identity (`SecurityPrincipal`, `PrincipalId`, `PrincipalType`, `SecurityErrors`) and is **complete, synced, archived, and committed**. slice-028 adds the next-lowest-dependency building block: the **isolation boundary** in which future authorization (029), discoverability (030), and runtime (031) decisions will be evaluated — *where* a principal acts.

**Current state (relevant facts):**

- `backend/src/AIX.Security/Domain/` already contains slice-027's `PrincipalId` (`sealed record … : StronglyTypedId<Guid>` with `New()`), `PrincipalType` (`enum { User, Service }`), `SecurityPrincipal` (`Entity<PrincipalId>`, private ctor + static `Result<SecurityPrincipal> Create(PrincipalId, PrincipalType)`), and `SecurityErrors` (`Security.Principal.Id.Required`, `Security.Principal.Type.Unknown`). The project references **`AIX.SharedKernel` only**.
- `backend/tests/AIX.Security.Tests/` already contains `PrincipalIdTests`, `SecurityPrincipalTests`, and `SecurityBoundaryTests` (which asserts the principal types live in the `AIX.Security` assembly under `AIX.Security.Domain` and that the assembly references `AIX.SharedKernel` only).
- `AIX.SharedKernel.Primitives` provides `Result`, `Result<T>`, `Error(string Code, string Message)`, `StronglyTypedId<TValue>` (abstract `record`), `Entity<TId>`, `ValueObject`, `IClock`/`SystemClock`, and `DomainEvent`.
- Established conventions: strongly-typed IDs are `sealed record XId(Guid Value) : StronglyTypedId<Guid>` with a static `New()` (`PrincipalId`, `DocumentId`, `SavedSearchId`). Domain models that validate input use a private constructor + static `Result<T> Create(...)` factory and report malformed input via a dedicated `*Errors` catalog of `static readonly Error` fields; `ArgumentNullException.ThrowIfNull` is used only for true null-reference programming errors.
- Boundary discipline (`ai/context/active-decisions.md`, `ai/context/known-pitfalls.md`, Wave 5 plan §5): BCs reference `AIX.SharedKernel` only; cross-BC integration is contracts-only and a reviewed decision; "no premature abstraction" — do not add ports/seams/contracts without a concrete consumer. The boundary-test pattern guards these invariants.

**Constraints for this change:** The **proposal phase introduces no code and no project/solution edits**. When the slice is **applied** (separately), scope stays **pure Security-layer domain only** — `TenantId`, `WorkspaceId`, the access-context type, and new `SecurityErrors` entries in `AIX.Security` `Domain/`, plus tests (and a `SecurityBoundaryTests` extension) in the existing `AIX.Security.Tests`. No `Infrastructure/`, no `Contracts/`, no `Events/`, no runtime path: no tenant provisioning/registry/persistence/settings/billing/quotas, no tenant resolution from header/hostname/subdomain/claims/tokens/config, no authentication, no roles/permissions/authorization, no search/discoverability/matching.

## Goals / Non-Goals

**Goals:**

- Model strongly-typed **`TenantId`** and **`WorkspaceId`** in `AIX.Security` `Domain/`, consistent with the repo's `StronglyTypedId<Guid>` precedent (`New()` factory; `Guid.Empty` rejected).
- Model a pure **access context** value object that binds an acting `SecurityPrincipal` to a tenant/workspace boundary (`TenantId` + `WorkspaceId`), representing **where a principal acts**.
- Validate **structural invariants** at construction via `Result`/`Result<T>` + the existing dedicated **`SecurityErrors`** catalog (non-null principal, non-empty tenant, non-empty workspace).
- Lock in the **boundary decisions** so apply cannot drift: model location (existing `AIX.Security` `Domain/`), `AIX.SharedKernel`-only references, no new project, no contracts, no cross-BC reference.
- Decide explicitly that **authorization, tenancy resolution, provisioning, persistence, authentication, and runtime are excluded**, and that the model represents *where* a principal acts, not *how* the boundary is resolved.

**Non-Goals:**

- No code or `backend/AIX.sln` edits in the **proposal phase**.
- No tenant/workspace provisioning, registry, settings, billing, quotas, or persistence.
- No tenant resolution from HTTP header, hostname, subdomain, claim, token, or configuration.
- No authorization policy, roles, permissions, or claims transformation (slice-029).
- No authentication, tokens, claims, credentials, JWT, OAuth, OIDC, SSO, or identity-provider integration.
- No search discoverability, runtime search, matching/evaluation, or coupling to `AIX.Search` / `AIX.Search.Contracts` (slice-030; slice-026 stays deferred).
- No persistence, EF Core, repositories, APIs/controllers, MediatR, DI, middleware, or UI.
- No new project (no duplicate `AIX.Security`, no `AIX.Security.Domain`, no `AIX.Security.Contracts`).

## Decisions

### 1. Extend the **existing** `AIX.Security` project; no new project

The model is added to the **existing** `backend/src/AIX.Security/` assembly under its `Domain/` folder (namespace `AIX.Security.Domain`), alongside the slice-027 principal types. No new project of any kind is created.

**Rationale:** The backlog and Wave 5 plan are explicit: Wave 5 work **must extend** the existing `AIX.Security`; creating a duplicate `AIX.Security`, an `AIX.Security.Domain`, or an `AIX.Security.Contracts` would fragment the BC and violate the stated guardrail. slice-027 already established this placement.

**Alternative considered (rejected):** A separate `AIX.Security.Domain` project. Rejected — the user's guardrails forbid it, and the codebase places a BC's domain types directly in the BC assembly's `Domain/` folder.

### 2. Identities: strongly-typed `TenantId` and `WorkspaceId : StronglyTypedId<Guid>`

Introduce `public sealed record TenantId(Guid Value) : StronglyTypedId<Guid>(Value)` and `public sealed record WorkspaceId(Guid Value) : StronglyTypedId<Guid>(Value)`, each with a static `New() => new(Guid.NewGuid())`, mirroring `PrincipalId` / `DocumentId` / `SavedSearchId`. A `Guid.Empty` value is rejected as a malformed identity at context construction (see Decision 4).

**Rationale:** Strongly-typed IDs are the established convention and prevent primitive-obsession / id-mixups (a `TenantId` and a `WorkspaceId` must not be interchangeable, even though both wrap a `Guid`). Using the same `StronglyTypedId<Guid>` base keeps the model consistent and serialization-friendly later without committing to persistence now.

**Alternative considered (rejected):** A bare `Guid` for tenant/workspace — inconsistent with the codebase and loses type safety. **Alternative (rejected):** a single combined `TenantWorkspaceId` — collapses two distinct concepts and prevents independent validation/use.

### 3. Access context is a `ValueObject` binding a principal to a tenant/workspace boundary

Model the access context (e.g. `AccessContext`) as a `ValueObject` carrying an acting `SecurityPrincipal`, a `TenantId`, and a `WorkspaceId`, exposed read-only. It composes the existing `SecurityPrincipal` (slice-027) **without modifying it**.

**Rationale:** The context is defined entirely by its values (principal + tenant + workspace) and has no identity of its own — exactly what `ValueObject` models in this codebase. Naming it `AccessContext` (over `SecurityContext`) avoids confusion with .NET's `System.Security.SecurityContext`/`ClaimsPrincipal` machinery and keeps the intent ("the boundary in which access decisions will *later* be evaluated") explicit. The final type name (`AccessContext` vs. `SecurityContext`) is cosmetic and settled at apply; `AccessContext` is the chosen default.

**Alternative considered (rejected):** An `Entity` with its own id. Rejected — the context has no independent lifecycle/identity; it is a composition of existing identities. **Alternative (rejected):** naming it `SecurityContext`. Rejected as the default to avoid collision with BCL/ASP.NET security types, though it remains an acceptable apply-time rename if preferred.

### 4. The access context is constructed via a `Result<AccessContext>` factory that validates structural invariants only

The context has a private constructor + static `Result<AccessContext> Create(SecurityPrincipal principal, TenantId tenantId, WorkspaceId workspaceId)` (exact parameter shape finalized at apply; the validated invariants are fixed):

- **Principal**: non-null — a genuinely null reference is a programming error (`ArgumentNullException.ThrowIfNull`).
- **Tenant**: non-null and **not `Guid.Empty`** — a `Guid.Empty` `TenantId` is malformed → failed `Result` (`SecurityErrors.TenantIdRequired`).
- **Workspace**: non-null and **not `Guid.Empty`** — a `Guid.Empty` `WorkspaceId` is malformed → failed `Result` (`SecurityErrors.WorkspaceIdRequired`).

On success the factory returns `Result<AccessContext>.Success(context)` exposing read-only `Principal`, `TenantId`, and `WorkspaceId`. Validation asserts **structural well-formedness only**.

**Rationale:** Mirrors the proven `SecurityPrincipal.Create` / `SavedSearch.Create` style (private ctor + `Result<T>` factory + dedicated `*Errors`; `Result` for expected-invalid input, exceptions only for programming errors). It enforces the slice's whole point — a context must combine a valid acting principal with a valid tenant/workspace boundary.

**Alternative considered (rejected):** Throw exceptions for invalid tenant/workspace. Rejected — expected-invalid input is reported via `Result`, per project precedent. **Alternative (rejected):** accept a not-yet-validated `SecurityPrincipal` shape (raw ids). Rejected — the context binds an already-validated `SecurityPrincipal`, reusing slice-027's guarantees.

### 5. Extend the existing dedicated `SecurityErrors` catalog; no other catalog is touched

Add `static readonly Error` fields to the existing `SecurityErrors` (`AIX.Security` `Domain/`) for malformed boundary input — e.g. `TenantIdRequired` = `Security.Tenant.Id.Required`, `WorkspaceIdRequired` = `Security.Workspace.Id.Required`, and (if a null principal is reported as a domain error rather than thrown) `PrincipalRequired` = `Security.AccessContext.Principal.Required`. Codes follow the `Context.Concept.Field.Problem` style already used by `SecurityErrors` and `SavedSearchErrors`.

**Rationale:** Security owns its error catalog; extending the existing `SecurityErrors` keeps all Security errors self-contained and consistent and does **not** extend `SearchCriteriaErrors`, `SavedSearchErrors`, `DocumentErrors`, or any other catalog. Final field names/codes are indicative and finalized at apply.

### 6. The model is pure: no resolution, no authorization, no clock, no events

The access context carries **only** principal + tenant + workspace. It does **not** resolve or infer the boundary from HTTP headers, hostnames, subdomains, claims, tokens, or configuration; it does **not** make an authorization decision; it does **not** provision/register/configure tenants or workspaces; it carries **no** roles/permissions/policy/billing/quota/settings data; it takes **no `IClock`**, carries **no timestamps**, emits **no `DomainEvent`s**, and nothing is added under `AIX.Security/Events/`.

**Rationale:** The model answers **"where is this principal acting?"**, not "how was the boundary determined?" or "is this action allowed?". Tenant resolution is an inbound-adapter/runtime concern (slice-031+), authorization is slice-029. There is no persistence/runtime/dispatcher in slice-028, so timestamps and events would be premature surface area with no consumer (the same "no premature abstraction" reasoning that deferred events in slices 025/027).

**Alternative considered (rejected):** Add a `ResolvedFrom`/`TenantSlug`/`CreatedAt` now. Rejected — slugs/hostnames are resolution concerns, and timestamps are persistence/audit concerns; all are out of scope and would couple the pure boundary model to deferred concerns.

### 7. **No `AIX.Security.Contracts`** this slice (no concrete cross-BC consumer)

This slice introduces **no** contract project and **no** passive contract type. The tenant/workspace boundary stays internal to `AIX.Security`.

**Rationale:** A contract is justified only by a **concrete cross-BC consumer**. slice-028 has none — no other BC consumes a tenant/workspace boundary in this slice (discoverability, the first cross-BC Security↔Search touchpoint, is slice-030 and is deferred). Adding a contract now is premature abstraction and is explicitly discouraged by the user's guardrails and the Wave 5 plan.

**Alternative considered (rejected):** Pre-emptively add `AIX.Security.Contracts.AccessContextRef` for later slices. Rejected — speculative, unconsumed, and against the stated guardrails.

### 8. Boundary protections (regression guards): `AIX.SharedKernel`-only, no cross-BC references

`AIX.Security` continues to reference **`AIX.SharedKernel` only**; this slice adds **no new project references** and MUST NOT reference `AIX.Documents`, `AIX.Documents.Contracts`, `AIX.Metadata`, `AIX.Metadata.Contracts`, `AIX.Search`, or `AIX.Search.Contracts`. The apply slice **extends the existing `SecurityBoundaryTests`** to include `TenantId`, `WorkspaceId`, and the access-context type in its assembly/namespace assertions, re-asserting that the new types live in the `AIX.Security` assembly under `AIX.Security.Domain` and that the assembly references `AIX.SharedKernel` only.

**Rationale:** These are the load-bearing isolation invariants for the modular monolith. Extending the existing boundary test (rather than adding a parallel one) keeps the guard in one place and prevents accidental cross-BC coupling as later Wave 5 slices land.

### 9. Domain-first, no runtime exposure

No tenant-resolution path, persistence, API/UI, DI, middleware, or runtime. The model is a pure domain type only.

**Rationale:** Wave 5 is domain/application-first by decision; slice-028 deliberately ships no runtime so later waves can build adapters (tenant resolution, authorization guard) over a stable, tested boundary model.

## Risks / Trade-offs

| Risk | Mitigation |
|------|------------|
| Scope creep into tenant resolution (HTTP header/hostname/subdomain/claims/tokens/config) during apply | Decision 6 fixes the model to principal + tenant + workspace only; spec scenarios forbid resolution; tasks forbid `Infrastructure/`/resolution code. The model represents *where*, not *how the boundary was determined* |
| Scope creep into authorization (roles/permissions/policy/allow-deny) | Decision 6: no role/permission/policy data, no decision method; spec states authorization is deferred to slice-029 |
| Scope creep into provisioning/persistence (registry/store/settings/billing/quotas) | Decision 6 + out-of-scope list: no provisioning/registry/persistence/settings/billing/quotas; no existence verification |
| Creating a duplicate or extra project (`AIX.Security` dup, `AIX.Security.Domain`, `AIX.Security.Contracts`) | Decisions 1 & 7: extend the existing project's `Domain/` folder; no contract without a concrete consumer; boundary test asserts the types live in the `AIX.Security` assembly |
| Accidental cross-BC reference from `AIX.Security` (esp. to `AIX.Search`) | Decision 8 + extending `SecurityBoundaryTests`; `AIX.SharedKernel`-only references; no new references added |
| `TenantId`/`WorkspaceId` interchangeable due to both wrapping `Guid` | Decision 2: distinct strongly-typed records prevent mix-ups at compile time |
| `Guid.Empty` tenant/workspace slipping through | Decision 4: `Create` rejects `Guid.Empty` → `SecurityErrors.TenantIdRequired` / `WorkspaceIdRequired`; `New()` always generates a non-empty id |
| Premature timestamps/events with no consumer | Decision 6: no `IClock`, no timestamps, no domain events, nothing under `Events/` (same discipline as slices 025/027) |
| Naming collision with BCL `SecurityContext` | Decision 3: default name `AccessContext`; `SecurityContext` remains an acceptable apply-time rename |

## Migration Plan

Not applicable for the proposal. When the slice is **applied** (separately, after approval):

1. Add `TenantId` and `WorkspaceId` (`sealed record … : StronglyTypedId<Guid>` with `New()`) to `backend/src/AIX.Security/Domain/`, referencing `AIX.SharedKernel` only.
2. Extend the existing `SecurityErrors` catalog (`Domain/`) with malformed-boundary errors (`TenantIdRequired`, `WorkspaceIdRequired`, and `PrincipalRequired` if a null principal is reported as a domain error).
3. Add the access-context model (`AccessContext`, `Domain/`): `ValueObject`, private ctor + static `Result<AccessContext> Create(SecurityPrincipal, TenantId, WorkspaceId)` validating non-null principal + non-empty tenant + non-empty workspace; read-only `Principal`/`TenantId`/`WorkspaceId`; no clock/timestamps/events; no resolution/authorization; no `Infrastructure/`, no `Contracts/`, no new project references.
4. Add slice-028 tests to the **existing** `backend/tests/AIX.Security.Tests` project: `TenantId`/`WorkspaceId` identity tests (`New()` non-empty/distinct), access-context factory validation (valid input succeeds; `Guid.Empty` tenant fails; `Guid.Empty` workspace fails; null principal is a programming error/handled per Decision 4–5), and **extend `SecurityBoundaryTests`** to include the new types in its assembly/namespace + `AIX.SharedKernel`-only assertions.
5. Run local `dotnet restore/build/test` on `backend/AIX.sln` (developer-run); confirm no regression elsewhere and that `AIX.Security` still references `AIX.SharedKernel` only.
6. Update control docs (`ai/backlog/mvp/index.md`, `ai/tasks/current-task.md`, `ai/context/current-state.md`, `ai/context/memory.md`) and hand off to slice-029 (authorization policy foundation) — confirm slice-021 and slice-026 remain deferred and are not pulled forward.

## Open Questions

- **None blocking.** The identities (`TenantId`/`WorkspaceId : StronglyTypedId<Guid>`), the access-context representation (`ValueObject` binding `SecurityPrincipal` + `TenantId` + `WorkspaceId`), the validated invariants (non-null principal, non-empty tenant, non-empty workspace), the `Result`/`SecurityErrors` style, and the boundary/no-contract decisions are all fixed by the decisions above.
- **Cosmetic only:** final type/member naming (`AccessContext` vs. `SecurityContext`, `TenantId`/`WorkspaceId`, `SecurityErrors.*` codes/messages), whether a null acting principal is reported via `Result` (`PrincipalRequired`) or treated as a thrown programming error, and the exact factory parameter order — none affect the model intent or observable behavior and are settled at apply.
