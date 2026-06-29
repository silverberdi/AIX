## Why

Wave 5 is the **Security / Runtime Foundation** (Authorization MVP — "enable secure multi-user operation"; `ai/planning/wave-5-security-runtime-foundation.md`, `ai/backlog/mvp/index.md`). slice-027 delivered a stable answer to **"who is acting?"** (`SecurityPrincipal` + `PrincipalId` + `PrincipalType` + `SecurityErrors`, now implemented, synced, archived, and committed). Every later Wave 5 concept — authorization policy (029), search discoverability (030), runtime ports (031) — must evaluate decisions **inside an isolation boundary**: which tenant and workspace a principal is acting in. This change delivers **slice-028 — Tenant / workspace boundary** (`ai/backlog/mvp/index.md`): the minimal, pure domain model of **where a principal acts** — strongly-typed `TenantId` / `WorkspaceId` identities plus an access context that binds an acting `SecurityPrincipal` to a tenant/workspace boundary — modeled **before** any provisioning, persistence, tenant resolution, or authorization exists.

## What Changes

- Extend the **existing** `AIX.Security` bounded context (`backend/src/AIX.Security/`, which currently references `AIX.SharedKernel` only and holds the slice-027 principal model) with a pure domain model for the **tenant/workspace isolation boundary**. **No new project is created** — neither a duplicate `AIX.Security`, an `AIX.Security.Domain`, nor an `AIX.Security.Contracts` (this slice has no concrete cross-BC passive-contract consumer; see design Decision 7).
- Introduce **strongly-typed identities** `TenantId` and `WorkspaceId`, each following the established `StronglyTypedId<Guid>` convention (mirroring `PrincipalId`, `SavedSearchId`, `DocumentId`), each with a `New()` factory and each rejecting `Guid.Empty` as malformed.
- Introduce an **access context** value object (e.g. `AccessContext`) that combines an acting `SecurityPrincipal` with a tenant/workspace boundary (`TenantId` + `WorkspaceId`), constructed through a static `Result<AccessContext>` factory that validates structural invariants only (non-null principal, valid tenant, valid workspace). It represents **where a principal acts**, not how tenancy is resolved.
- Extend the **existing** dedicated `SecurityErrors` catalog with malformed tenant/workspace/context errors (e.g. `TenantIdRequired`, `WorkspaceIdRequired`, `PrincipalRequired`), consistent with the established `Context.Concept.Field.Problem` code style — and **not** extending any other context's catalog.
- Add **unit tests** to the **existing** `backend/tests/AIX.Security.Tests` project covering identity behavior (`New()` non-empty/distinct, `Guid.Empty` rejection), access-context factory validation, and **extend the existing `SecurityBoundaryTests`** to assert the new types live in the `AIX.Security` assembly under `AIX.Security.Domain` and that `AIX.Security` still references `AIX.SharedKernel` only.

**Proposal vs. apply:** This proposal phase introduces **no code and no project/solution edits**. When the slice is **applied** (separately, after approval), the apply phase **adds `TenantId`, `WorkspaceId`, the access-context type, and the new `SecurityErrors` entries to the existing `AIX.Security` project's `Domain/` folder**, and adds slice-028 tests (plus the boundary-test extension) to the **existing** `AIX.Security.Tests` project. Scope stays **pure Security-layer domain only** throughout — no `Infrastructure/`, no `Contracts/`, no runtime path.

**Out of scope** (for both the proposal and the eventual apply):

- **Tenant / workspace provisioning, registry, settings, billing, or quotas** — no creation, lifecycle, catalog, or configuration of tenants/workspaces.
- **Tenant / workspace persistence** — no EF Core, repositories, or store; and **no existence verification** that a tenant/workspace exists in any store.
- **Tenant resolution** — the model SHALL NOT resolve tenant/workspace from HTTP headers, hostnames, subdomains, claims, tokens, or configuration. It represents *where* a principal acts, not *how* that boundary was determined.
- **Authorization** of any kind: roles, permissions, authorization policies, claims transformation, or any allow/deny decision (deferred to slice-029). The model performs **no authorization decision**.
- **Authentication**: tokens, claims, passwords, credentials, JWT, OAuth, OIDC, SSO, or identity-provider integration.
- **Search discoverability**, runtime search, search matching/evaluation/scoring/ranking, or any coupling to `AIX.Search` / `AIX.Search.Contracts` (deferred to slice-030; slice-026 stays Optional/Deferred and is not pulled forward).
- **Persistence, EF Core, repositories, APIs/controllers, MediatR, DI, middleware, UI**, or any infrastructure.
- No changes to `AIX.Search`, `AIX.Search.Contracts`, `SearchDocument`, `SearchCriteria`, `SavedSearch`, `AIX.Documents`, `AIX.Documents.Contracts`, `AIX.Metadata`, or `AIX.Metadata.Contracts`. **No cross-BC references.**

## Capabilities

### New Capabilities

- `tenant-workspace-boundary`: A pure domain model in the `AIX.Security` bounded context representing the **isolation boundary in which a principal acts** — strongly-typed `TenantId` and `WorkspaceId` identities (each `StronglyTypedId<Guid>` with a `New()` factory, rejecting `Guid.Empty`) plus an access-context value object that binds an acting `SecurityPrincipal` to a tenant/workspace boundary through a `Result`-returning factory that validates structural invariants only (non-null principal, valid tenant, valid workspace) and reports malformed input via the dedicated `SecurityErrors` catalog — independent of provisioning, persistence, tenant resolution, authentication, authorization, and search.

### Modified Capabilities

- _(none — no existing `openspec/specs/` capability changes behavior. The tenant/workspace boundary is a net-new capability in the `AIX.Security` BC; it does not alter the `security-principal-model`, Search, or Documents specs. It composes the existing `SecurityPrincipal` without changing it.)_

## Impact

| Area | Impact |
|------|--------|
| **Slice** | slice-028-tenant-workspace-boundary (Wave 5) — `ai/backlog/mvp/index.md`, `ai/planning/wave-5-security-runtime-foundation.md`; dependency: slice-027 (extends the existing `AIX.Security`) |
| **Bounded contexts** | Extends the **existing** `AIX.Security` BC with a pure domain model; **domain-only** (no `Infrastructure/`, no `Contracts/`, no runtime). No new projects |
| **Apply-phase projects** | `TenantId` + `WorkspaceId` + access-context type + new `SecurityErrors` entries added to `AIX.Security` `Domain/`; slice-028 tests added (and `SecurityBoundaryTests` extended) in the **existing** `backend/tests/AIX.Security.Tests` project. No code in the proposal phase |
| **Production references** | `AIX.Security` → `AIX.SharedKernel` **only** (unchanged); **no new references**. `AIX.Security` MUST NOT reference `AIX.Documents`, `AIX.Metadata`, `AIX.Search`, or any `*.Contracts` |
| **Identity** | New strongly-typed `TenantId : StronglyTypedId<Guid>` and `WorkspaceId : StronglyTypedId<Guid>`, each with a `New()` factory, matching the `PrincipalId` / `SavedSearchId` precedent |
| **Access context** | New access-context value object binding an acting `SecurityPrincipal` to a `TenantId` + `WorkspaceId` boundary; represents *where* a principal acts, not *how* tenancy is resolved; performs no authorization and no existence check |
| **Validation** | Malformed tenant/workspace/context input reported via the **existing dedicated `SecurityErrors`** catalog (`Result`/`Error`); no other context's `*Errors` catalog is extended |
| **Out of scope / deferred** | Tenant/workspace provisioning, registry, persistence, settings, billing, quotas; tenant resolution from header/hostname/subdomain/claims/tokens/config; authorization/roles/permissions (029); authentication; search discoverability (030); runtime ports (031); slice-026 stays Optional/Deferred |
| **This change** | Proposal artifacts only (`proposal.md`, `design.md`, `tasks.md`, `spec.md`). No build/test/code impact until applied |
