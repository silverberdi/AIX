## Why

Wave 5 is the **Security / Runtime Foundation** (Authorization MVP — "enable secure multi-user operation"; `ai/planning/wave-5-security-runtime-foundation.md`, `ai/backlog/mvp/index.md`). slice-027 answered **"who is acting?"** (`SecurityPrincipal` + `PrincipalId` + `PrincipalType` + `SecurityErrors`) and slice-028 answered **"where do they act?"** (`TenantId` + `WorkspaceId` + `AccessContext`) — both complete, synced, archived, and committed. The next building block is the question every later Wave 5 concept (discoverability 030, runtime ports 031) must lean on: **"can principal P perform action A on resource R inside access context C?"** This change delivers **slice-029 — Authorization policy foundation** (`ai/backlog/mvp/index.md`): the minimal, pure domain model of an **explicit allow/deny authorization decision surface**, modeled **before** any role/permission storage, policy engine, claims transformation, persistence, or runtime wiring exists.

## What Changes

- Extend the **existing** `AIX.Security` bounded context (`backend/src/AIX.Security/`, which currently references `AIX.SharedKernel` only and holds the slice-027 principal model and the slice-028 tenant/workspace boundary) with a pure domain model for the **authorization decision surface**. **No new project is created** — neither a duplicate `AIX.Security`, an `AIX.Security.Domain`, nor an `AIX.Security.Contracts` (this slice has no concrete cross-BC passive-contract consumer; see design Decision 8).
- Introduce an **action descriptor** value object (`AuthorizationAction`) wrapping a well-formed, non-empty action code, constructed through a static `Result<AuthorizationAction>` factory that validates structural well-formedness only.
- Introduce a **resource descriptor** value object (`AuthorizationResource`) wrapping a well-formed, non-empty resource type plus a non-empty resource reference/id (as opaque strings, with no coupling to any other bounded context's identity types), constructed through a static `Result<AuthorizationResource>` factory that validates structural well-formedness only.
- Introduce an **authorization decision** value object (`AuthorizationDecision`) that explicitly represents **Allow** or **Deny** and is tied to an `AccessContext` (slice-028), an `AuthorizationAction`, and an `AuthorizationResource`. A **denied** decision SHALL carry a denial reason (a domain `Error`); an **allowed** decision carries none. Constructed through explicit `Allow(...)` / `Deny(...)` factories over already-valid parts.
- Extend the **existing** dedicated `SecurityErrors` catalog with malformed-input errors for the action/resource descriptors and a default denial reason (e.g. `AuthorizationActionRequired`, `AuthorizationResourceTypeRequired`, `AuthorizationResourceIdRequired`, `AuthorizationDenied`), consistent with the established `Context.Concept.Field.Problem` code style — and **not** extending any other context's catalog.
- Add **unit tests** to the **existing** `backend/tests/AIX.Security.Tests` project covering action/resource descriptor factory validation, allow/deny decision construction (deny carries a reason, allow does not; each decision carries its context/action/resource), and **extend the existing `SecurityBoundaryTests`** to assert the new types live in the `AIX.Security` assembly under `AIX.Security.Domain` and that `AIX.Security` still references `AIX.SharedKernel` only.

**Proposal vs. apply:** This proposal phase introduces **no code and no project/solution edits**. When the slice is **applied** (separately, after approval), the apply phase **adds `AuthorizationAction`, `AuthorizationResource`, `AuthorizationDecision`, and the new `SecurityErrors` entries to the existing `AIX.Security` project's `Domain/` folder**, and adds slice-029 tests (plus the boundary-test extension) to the **existing** `AIX.Security.Tests` project. Scope stays **pure Security-layer domain only** throughout — no `Infrastructure/`, no `Contracts/`, no `Events/`, no runtime path, and **no application port/policy interface** (deferred to slice-031; see design Decision 6).

**Out of scope** (for both the proposal and the eventual apply):

- **A rule/policy evaluator** of any kind: no policy engine, no policy DSL, no rule engine, no external policy engine (OPA, Casbin), no role-based-access-control system, no matching/evaluation logic that *decides* allow/deny. This slice defines the decision **surface** (vocabulary + outcome), not an evaluator.
- **An application port or policy interface** (e.g. `IAuthorizationPolicy`, authorization guard, current-principal accessor). Runtime application ports are deferred to **slice-031**; introducing one here would imply DI/runtime wiring with no consumer (design Decision 6).
- **Role / permission persistence or storage**, role stores, permission stores, or any catalog/registry of roles or permissions; **no claims transformation**; **no claims/roles/permissions mapping**.
- **Authentication**: tokens, claims, passwords, credentials, JWT, OAuth, OIDC, SSO, or identity-provider / user-directory integration.
- **Tenant / workspace provisioning, registry, settings, billing, quotas, or persistence**; no existence verification that a principal/tenant/workspace/resource exists in any store.
- **Search discoverability**, runtime search, search matching/evaluation/scoring/ranking, or any coupling to `AIX.Search` / `AIX.Search.Contracts` / `SearchDocument` / `SearchCriteria` / `SavedSearch` (deferred to slice-030; slice-026 stays Optional/Deferred and is not pulled forward).
- **Persistence, EF Core, repositories, APIs/controllers, MediatR, DI, middleware, UI**, or any infrastructure.
- No changes to `AIX.Search`, `AIX.Search.Contracts`, `SearchDocument`, `SearchCriteria`, `SavedSearch`, `AIX.Documents`, `AIX.Documents.Contracts`, `AIX.Metadata`, or `AIX.Metadata.Contracts`. **No cross-BC references.**

## Capabilities

### New Capabilities

- `authorization-policy-foundation`: A pure domain model in the `AIX.Security` bounded context representing the **authorization decision surface** — an `AuthorizationAction` descriptor (well-formed, non-empty action code), an `AuthorizationResource` descriptor (well-formed, non-empty resource type + non-empty resource reference, as opaque strings), and an `AuthorizationDecision` value object that explicitly represents Allow or Deny tied to an `AccessContext` + action + resource, where a denied decision carries a domain `Error` reason and an allowed decision carries none. Descriptors validate structural well-formedness only via `Result`-returning factories and report malformed input through the dedicated `SecurityErrors` catalog. The model is pure and deterministic — independent of role/permission storage, policy engines, claims transformation, authentication, persistence, runtime wiring, and search.

### Modified Capabilities

- _(none — no existing `openspec/specs/` capability changes behavior. The authorization decision surface is a net-new capability in the `AIX.Security` BC; it does not alter the `security-principal-model`, `tenant-workspace-boundary`, Search, or Documents specs. It composes the existing `AccessContext` without changing it.)_

## Impact

| Area | Impact |
|------|--------|
| **Slice** | slice-029-authorization-policy-foundation (Wave 5) — `ai/backlog/mvp/index.md`, `ai/planning/wave-5-security-runtime-foundation.md`; dependencies: slice-027, slice-028 (extends the existing `AIX.Security`) |
| **Bounded contexts** | Extends the **existing** `AIX.Security` BC with a pure domain model; **domain-only** (no `Infrastructure/`, no `Contracts/`, no runtime). No new projects |
| **Apply-phase projects** | `AuthorizationAction` + `AuthorizationResource` + `AuthorizationDecision` + new `SecurityErrors` entries added to `AIX.Security` `Domain/`; slice-029 tests added (and `SecurityBoundaryTests` extended) in the **existing** `backend/tests/AIX.Security.Tests` project. No code in the proposal phase |
| **Production references** | `AIX.Security` → `AIX.SharedKernel` **only** (unchanged); **no new references**. `AIX.Security` MUST NOT reference `AIX.Documents`, `AIX.Metadata`, `AIX.Search`, or any `*.Contracts` |
| **Action descriptor** | New `AuthorizationAction` value object wrapping a well-formed, non-empty action code; `Result`-returning factory; structural validation only |
| **Resource descriptor** | New `AuthorizationResource` value object wrapping a non-empty resource type + non-empty resource reference (opaque strings, no cross-BC identity coupling); `Result`-returning factory; structural validation only |
| **Decision** | New `AuthorizationDecision` value object explicitly representing Allow or Deny, tied to an `AccessContext` + action + resource; a denied decision carries a domain `Error` reason, an allowed decision carries none |
| **Validation** | Malformed action/resource input reported via the **existing dedicated `SecurityErrors`** catalog (`Result`/`Error`); a default denial reason added to the same catalog; no other context's `*Errors` catalog is extended |
| **Out of scope / deferred** | Policy/rule engine, policy DSL, OPA/Casbin, RBAC system; application port / policy interface (031); role/permission storage; claims transformation; authentication; provisioning/persistence; search discoverability (030); runtime search; matching/scoring/ranking; slice-026 stays Optional/Deferred |
| **This change** | Proposal artifacts only (`proposal.md`, `design.md`, `tasks.md`, `spec.md`). No build/test/code impact until applied |
