## Why

Wave 5 is the **Security / Runtime Foundation** (Authorization MVP — "enable secure multi-user operation"; `ai/planning/wave-5-security-runtime-foundation.md`, `ai/backlog/mvp/index.md`). Per `docs/roadmap/aix-capability-dependencies.md`, **Search & Retrieval depends on Security**, and **runtime search must not be exposed before Security exists** — Wave 4 deliberately shipped the Search domain model only. Every Wave 5 concept that follows (tenant/workspace boundary, authorization policy, search discoverability, runtime ports) is meaningless without a stable answer to **"who is acting?"**. This change delivers **slice-027 — Security principal model** (`ai/backlog/mvp/index.md`): the lowest-dependency Wave 5 building block — a pure `SecurityPrincipal` domain concept with a strongly-typed `PrincipalId` identity and a principal type — modeled **before** any authentication, persistence, or runtime exists.

## What Changes

- Extend the **existing** `AIX.Security` bounded context (`backend/src/AIX.Security/`, currently a placeholder referencing `AIX.SharedKernel` only) with a pure domain model for **security principals**. **No new project is created** — neither a duplicate `AIX.Security` nor an `AIX.Security.Domain`, and **no `AIX.Security.Contracts`** (this slice has no concrete cross-BC passive-contract consumer; see design Decision 8).
- Introduce a **strongly-typed identity** `PrincipalId` following the established `StronglyTypedId<Guid>` convention (mirroring `DocumentId`, `UserId`, `SavedSearchId`), with a `New()` factory.
- Introduce a **principal type** with at least **`User`** and **`Service`** members, expressing *the kind of actor* (a human user vs. a non-human service identity) without describing *how it authenticated*.
- Introduce a **`SecurityPrincipal`** domain model that carries a valid `PrincipalId` and a valid principal type, constructed through a static `Result<SecurityPrincipal>` factory that validates structural invariants (non-empty identity, defined principal type) and reports malformed input as a failed `Result`.
- Add a dedicated **`SecurityErrors`** catalog for malformed principal input (e.g. `PrincipalIdRequired`, `PrincipalTypeUnknown`), consistent with the established `*Errors` style (`SavedSearchErrors`, `DocumentErrors`) — and **not** extending any other context's catalog.
- Add **unit tests** to the **existing** `backend/tests/AIX.Security.Tests` project (alongside the placeholder test), covering factory validation, identity behavior, principal-type coverage, and a boundary/regression test that `AIX.Security` references `AIX.SharedKernel` only.

**Proposal vs. apply:** This proposal phase introduces **no code and no project/solution edits**. When the slice is **applied** (separately, after approval), the apply phase **adds `PrincipalId`, the principal-type definition, `SecurityPrincipal`, and `SecurityErrors` to the existing `AIX.Security` project's `Domain/` folder**, and adds slice-027 tests to the **existing** `AIX.Security.Tests` project. Scope stays **pure Security-layer domain only** throughout — no `Infrastructure/`, no `Contracts/`, no runtime path.

**Out of scope** (for both the proposal and the eventual apply):

- **Authentication** of any kind: tokens, claims, passwords, credentials, JWT, OAuth, OIDC, SSO, identity-provider integration, or user-directory sync. The model represents *who is acting*, never *how they authenticated*.
- **Authorization policy**, roles, permissions storage, claims transformation, or any allow/deny decision (deferred to slice-029).
- **Tenant / workspace** modeling and access context (deferred to slice-028).
- **Search discoverability**, runtime search, search match/evaluation, or any coupling to `AIX.Search` / `AIX.Search.Contracts` (deferred to slice-030; slice-026 stays Optional/Deferred and is not pulled forward).
- **Persistence, EF Core, repositories, APIs/controllers, MediatR, DI, middleware, UI**, or any infrastructure.
- No changes to `AIX.Search`, `AIX.Search.Contracts`, `SearchDocument`, `SearchCriteria`, `SavedSearch`, `AIX.Documents`, `AIX.Documents.Contracts`, `AIX.Metadata`, or `AIX.Metadata.Contracts`. **No cross-BC references.**

## Capabilities

### New Capabilities

- `security-principal-model`: A pure domain model in the `AIX.Security` bounded context representing a security principal — *who is acting* — as a strongly-typed `PrincipalId` identity plus a principal type (at least `User` and `Service`), constructed through a `Result`-returning factory that validates structural invariants (valid identity, valid type) and reports malformed input via a dedicated `SecurityErrors` catalog, independent of authentication, tokens, claims, persistence, tenancy, roles, permissions, search, and runtime exposure.

### Modified Capabilities

- _(none — no existing `openspec/specs/` capability changes behavior. The principal model is a net-new capability in a previously-placeholder bounded context; it does not alter the Search or Documents specs.)_

## Impact

| Area | Impact |
|------|--------|
| **Slice** | slice-027-security-principal-model (Wave 5) — `ai/backlog/mvp/index.md`, `ai/planning/wave-5-security-runtime-foundation.md`; dependencies: none (extends the existing `AIX.Security`) |
| **Bounded contexts** | Extends the **existing** `AIX.Security` BC with a pure domain model; **domain-only** (no `Infrastructure/`, no `Contracts/`, no runtime). No new projects |
| **Apply-phase projects** | `PrincipalId` + principal-type + `SecurityPrincipal` + `SecurityErrors` added to `AIX.Security` `Domain/`; slice-027 tests added to the **existing** `backend/tests/AIX.Security.Tests` project. No code in the proposal phase |
| **Production references** | `AIX.Security` → `AIX.SharedKernel` **only** (unchanged); **no new references**. `AIX.Security` MUST NOT reference `AIX.Documents`, `AIX.Metadata`, `AIX.Search`, or any `*.Contracts` |
| **Identity** | New strongly-typed `PrincipalId : StronglyTypedId<Guid>` with a `New()` factory, matching the `DocumentId` / `SavedSearchId` precedent |
| **Principal type** | New principal-type definition with at least `User` and `Service`, expressing actor kind only (no auth-provider/credential semantics) |
| **Validation** | Malformed principal input reported via a **dedicated `SecurityErrors`** catalog (`Result`/`Error`); no other context's `*Errors` catalog is extended |
| **Out of scope / deferred** | Authentication & identity providers (no later slice owns auth yet); tenant/workspace (028); authorization/roles/permissions (029); search discoverability (030); runtime ports (031); persistence/APIs/MediatR/DI/UI (later waves); slice-026 stays Optional/Deferred |
| **This change** | Proposal artifacts only (`proposal.md`, `design.md`, `tasks.md`, `spec.md`). No build/test/code impact until applied |
