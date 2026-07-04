# Current Task

## Before you start

Load operational memory (read in order):

1. `ai/context/memory.md`
2. `ai/context/current-state.md`
3. `ai/context/active-decisions.md`
4. `ai/context/known-pitfalls.md`

Then continue with this file.

## Current task

**Wave 7 planning accepted. Next step: prepare Wave 7 execution handoff and then begin slice-037 OpenSpec proposal in a new execution conversation. Wave 7 implementation has not started.**

Wave 6 — Governance MVP is **complete and CLOSED** (reviewed: `docs/reviews/wave-6-governance-mvp-review.md`, commit 2d62e1e). All slices 032–036 are **Done — synced, archived, and committed** (commits 6d86ec7, 9d9d37e, e78ffa2, 3fe3097, 4056277). **slice-036 is the last Wave 6 slice.**

**Post-Wave 6 cleanup complete and CLOSED** (`docs/reviews/post-wave-6-technical-debt-review.md`, commit 126084d). Completed debt:
- FluentAssertions/Xceed licensing notice addressed by downgrading test projects to FluentAssertions v7 (commit bb752b0).
- `AIX.Metadata` CS8629 warnings addressed by explicit failed-result error extraction (commit 6ec385c).
- Control-doc alignment (commit bce6346).

**Final validation:** full solution **516 passed / 0 failed**; OpenSpec **18 passed / 0 failed**; working tree clean. slice-021 and slice-026 remain **Deferred / Optional** and are not pulled forward; runtime search stays blocked until explicitly planned. No new features are currently active.

**slice-036 — Governance application ports: DONE (synced/archived/committed; commit 4056277).** New `Application/` folder in the **existing** `AIX.Governance` BC (`AIX.Governance.Application`): `IGovernancePolicyResolver` (`IReadOnlyCollection<GovernancePolicyId> Resolve(GovernanceScopeReference)` — policy identities only, sync) + `EmptyGovernancePolicyResolver` (stateless; returns empty collection for every scope); `IGovernanceAuditEventRecorder` (`void Record(GovernanceAuditEvent)` — recording intent only, sync) + `NoOpGovernanceAuditEventRecorder` (stateless no-op). **No** `IGovernanceScopeBindingReader` or repository/store port. Domain types and factories (slice-032–035) unchanged; no audit emission from domain factories. `AIX.Governance` still references **`AIX.SharedKernel` only**; no new project; no `AIX.Governance.Contracts`. Tests added to existing `AIX.Governance.Tests`: `EmptyGovernancePolicyResolverTests`, `NoOpGovernanceAuditEventRecorderTests`, `GovernanceApplicationPortSurfaceTests`; `GovernanceBoundaryTests` extended. Canonical spec at `openspec/specs/governance-application-ports/spec.md`; archived to `openspec/changes/archive/2026-07-03-slice-036-governance-application-ports/`.

### Next step

**Prepare Wave 7 execution handoff**, then begin **slice-037 OpenSpec proposal** in a new execution conversation. Wave 7 — Operational UX Foundation is **planned but not started** (`ai/planning/wave-7-operational-ux-foundation.md`, commit a8bba93). Candidate bounded context: `AIX.Operational` (subject to approval in slice-037 proposal). Candidate slices 037–041 are **planned only** — do not mark any as Done; do not implement code without an approved OpenSpec proposal. slice-041 is **optional / last**. **slice-021 and slice-026 remain Deferred / Optional and are not pulled forward.** Runtime search stays blocked until explicitly planned. No persistence, EF Core, APIs, MediatR, DI, Infrastructure, UI, runtime execution, background jobs, queue processors, event bus/outbox, governance runtime, retention execution, audit persistence, or cross-BC domain references in Wave 7.

### Wave 7 status (PLANNED — not started)

| Slice | Status |
|-------|--------|
| slice-037-operational-workspace-model | **Planned** |
| slice-038-operational-widget-definition-model | **Planned** |
| slice-039-operational-queue-model | **Planned** |
| slice-040-bulk-operation-intent-model | **Planned** |
| slice-041-operational-ux-application-ports | **Optional / Planned last** |

Planning doc: `ai/planning/wave-7-operational-ux-foundation.md`. Backlog registry: `ai/backlog/mvp/index.md`. Planned folder: `ai/backlog/mvp/wave-7-operational-ux/` (not yet created).

---

**Wave 5 — Security / Runtime Foundation (Authorization MVP) is COMPLETE and CLOSED.** slices 027–031 are DONE — synced, archived, and committed.

**slice-031 — Runtime authorization boundary: DONE (synced/archived/committed; implemented + verified 2026-06-30).** The **last** Wave 5 slice, **deliberately narrowed** from the original three-port sketch to the single **authorization-evaluation seam**: the current-principal accessor and the search-discoverability *filter* port (and all runtime adapters) are **deferred**. Added to the **existing** `AIX.Security` BC: (1) `AuthorizationRequest : ValueObject` in `Domain/` composing the slice-028 `AccessContext` + slice-029 `AuthorizationAction` + `AuthorizationResource` via static `Create(...)` (`ArgumentNullException.ThrowIfNull` per part; value equality over the three; no new validation/`Result`/`SecurityErrors`); (2) application port `IAuthorizationEvaluator` in a new `Application/` folder (namespace `AIX.Security.Application`) — single pure `AuthorizationDecision Evaluate(AuthorizationRequest request)`, contract separated from policy computation; (3) one pure, deterministic `DenyByDefaultAuthorizationEvaluator : IAuthorizationEvaluator` (stateless, no ctor deps) whose `Evaluate` `ArgumentNullException.ThrowIfNull`s the request and returns `AuthorizationDecision.Deny(request.Context, request.Action, request.Resource, SecurityErrors.AuthorizationDenied)` for **every** request (deny-by-default, never fail-open; reuses the existing `SecurityErrors.AuthorizationDenied` — no new error). **No new production reference** — `AIX.Security` stays **`AIX.SharedKernel` + `AIX.Search.Contracts` only**; no new project; no `Infrastructure/`/`Contracts/`/`Events/`; no DI/transport; no I/O/clock/timestamps; **no bridge to `SearchDiscoverabilityPolicy`** (it is unchanged). Tests added/updated in the **existing** `AIX.Security.Tests` (no new project reference): `AuthorizationRequestTests` (composes/round-trips the three parts; equal parts → equal/unequal; null parts throw), `DenyByDefaultAuthorizationEvaluatorTests` (always denies with `SecurityErrors.AuthorizationDenied` carrying the request parts; never allows; null request throws; equal requests → equal decisions; stateless/deterministic), reframed `AuthorizationSurfaceTests` (now asserts `IAuthorizationEvaluator` is the **only** authorization port and exposes only `Evaluate(AuthorizationRequest) → AuthorizationDecision` with no forbidden member; the `AuthorizationAction`/`AuthorizationResource`/`AuthorizationDecision` surface assertions unchanged), and `SecurityBoundaryTests` extended to include `AuthorizationRequest` (Domain) + `IAuthorizationEvaluator`/`DenyByDefaultAuthorizationEvaluator` (Application). One assertion in `SearchDiscoverabilityPolicyTests` dropped its now-obsolete "no `Authorization` interface in the assembly" clause (that invariant is now owned by the reframed `AuthorizationSurfaceTests`); the `SearchDiscoverabilityPolicy` production type and its other tests are unchanged. **Verification (2026-06-30): full solution 401 passed / 0 failed; `openspec validate slice-031-runtime-authorization-boundary` passed; `openspec validate --all` 13 passed / 0 failed.** Synced, archived, and committed.

**slice-030 — Search discoverability policy: DONE (synced/archived/committed; implemented + verified 2026-06-29).** Pure `SearchDiscoverabilityPolicy` (`public static class`) in the **existing** `AIX.Security` domain assembly with a single pure `AuthorizationDecision Evaluate(AccessContext context, AIX.Search.Contracts.SearchDocument document)`: `ArgumentNullException.ThrowIfNull` on both inputs; builds the canonical `search.discover` `AuthorizationAction` (via slice-029 `AuthorizationAction.Create`) and an opaque-string `AuthorizationResource` (`AuthorizationResource.Create("search.document", document.DocumentId.ToString("D"))`); applies a pure, deterministic **structural** discoverability gate — non-empty lifecycle `State` → `AuthorizationDecision.Allow(context, action, resource)`; null/empty/whitespace `State` → explicit `AuthorizationDecision.Deny(context, action, resource, SecurityErrors.SearchDocumentNotDiscoverable)` (deny-with-reason, never a silent miss). `SecurityErrors` **extended** with `SearchDocumentNotDiscoverable` (`Security.Search.Document.NotDiscoverable`). **First explicit contract-only Security↔Search bridge:** the single new production reference `AIX.Security` → `AIX.Search.Contracts` (read-only, passive); `AIX.Security` now references **`AIX.SharedKernel` + `AIX.Search.Contracts` only** and still **NOT** `AIX.Search` (domain)/`AIX.Documents`/`AIX.Documents.Contracts`/`AIX.Metadata`/`AIX.Metadata.Contracts`. **Discoverability only** — no general authorization, no `SearchCriteria`/matching/scoring/ranking/paging/execution, no repository/index/DB/cache/external access, no role/permission/claims storage or transformation, no authentication, no tenant/workspace resolution, no existence checks, no `IClock`/timestamps/domain events, **no application port/discoverability-filter interface** (deferred to slice-031), no mutation of the projection; semantic visibility (tenant/workspace/role) explicitly deferred until the projection/runtime carries that data. No new project; no duplicate `AIX.Security`/`AIX.Security.Domain`/`AIX.Security.Contracts`; no `Contracts/`/`Infrastructure/`/`Events/`. Tests added to existing `AIX.Security.Tests` (`SearchDiscoverabilityPolicyTests` — allow/deny/programming-error/determinism/no-mutation/surface-no-leak; `AIX.Search.Contracts` test-project reference added so tests can build `SearchDocument` inputs; `SecurityBoundaryTests` extended to include `SearchDiscoverabilityPolicy` and renamed to `security_references_sharedkernel_and_search_contracts_only`). **Verification (2026-06-29): build succeeded; full solution 386 passed / 0 failed; `openspec validate slice-030-search-discoverability-policy` passed; `openspec validate --all` 12 passed / 0 failed.** Synced, archived, and committed.

**slice-029 — Authorization policy foundation: DONE (synced/archived/committed; implemented + verified 2026-06-29).** Pure authorization **decision surface** in the **existing** `AIX.Security` domain assembly: `AuthorizationAction : ValueObject` (private ctor + static `Result<AuthorizationAction> Create(string code)`; trims and rejects null/empty/whitespace → `SecurityErrors.AuthorizationActionRequired`; equality over normalized `Code`); `AuthorizationResource : ValueObject` (private ctor + static `Result<AuthorizationResource> Create(string resourceType, string resourceId)`; trims both, rejects blank type → `AuthorizationResourceTypeRequired` and blank reference → `AuthorizationResourceIdRequired`; `ResourceId` is an opaque string with no cross-BC identity coupling; equality over `(ResourceType, ResourceId)`); and `AuthorizationDecision : ValueObject` (private ctor + read-only `Context` (`AccessContext`), `Action`, `Resource`, `IsAllowed` (`bool`), `DenialReason` (`Error?`); explicit `Allow(context, action, resource)` → allowed/no reason and `Deny(context, action, resource, Error reason)` → denied/with reason; `ArgumentNullException.ThrowIfNull` for null context/action/resource, and a default/empty `Error` reason to `Deny` throws; equality over `(Context, Action, Resource, IsAllowed, DenialReason)`; composes the slice-028 `AccessContext` unchanged). `SecurityErrors` **extended** with `AuthorizationActionRequired` (`Security.Authorization.Action.Required`), `AuthorizationResourceTypeRequired` (`Security.Authorization.Resource.Type.Required`), `AuthorizationResourceIdRequired` (`Security.Authorization.Resource.Id.Required`), and `AuthorizationDenied` (`Security.Authorization.Denied`). **Decision surface only — no evaluator/policy engine/DSL/RBAC, no application port or policy interface (deferred to slice-031), no role/permission storage, no claims transformation, no authentication, no tenant/workspace resolution, no existence checks, no clock/timestamps/events, no persistence/I/O/search.** `AIX.Security` still references **`AIX.SharedKernel` only**; no new project/references; no duplicate `AIX.Security`/`AIX.Security.Domain`/`AIX.Security.Contracts`. Tests added to existing `AIX.Security.Tests` (`AuthorizationActionTests`, `AuthorizationResourceTests`, `AuthorizationDecisionTests`, `AuthorizationSurfaceTests`; `SecurityBoundaryTests` extended to include the three new types). **Verification (2026-06-29): build succeeded; full solution 372 passed / 0 failed; `openspec validate slice-029-authorization-policy-foundation` passed; `openspec validate --all` 11 passed / 0 failed.** Synced, archived, and committed.

**slice-028 — Tenant / workspace boundary: DONE (synced/archived/committed; implemented + verified 2026-06-29).** Strongly-typed `TenantId` and `WorkspaceId` (`sealed record … : StronglyTypedId<Guid>` + `New()`), plus a pure `AccessContext : ValueObject` binding an acting `SecurityPrincipal` to a `TenantId` + `WorkspaceId` boundary via a private ctor + static `Result<AccessContext> Create(SecurityPrincipal, TenantId, WorkspaceId)` that validates structural invariants only (reject `Guid.Empty` tenant → `SecurityErrors.TenantIdRequired`; reject `Guid.Empty` workspace → `SecurityErrors.WorkspaceIdRequired`; `ArgumentNullException.ThrowIfNull` for genuinely null principal/tenant/workspace references). New `SecurityErrors` entries `TenantIdRequired` (`Security.Tenant.Id.Required`) and `WorkspaceIdRequired` (`Security.Workspace.Id.Required`). All in the **existing** `AIX.Security` domain assembly — still references **`AIX.SharedKernel` only**; no new project/references; no duplicate `AIX.Security`/`AIX.Security.Domain`/`AIX.Security.Contracts`. Represents *where* a principal acts, not *how* the boundary is resolved: no tenant/workspace resolution from header/hostname/subdomain/claims/tokens/config, no authorization/roles/permissions, no provisioning/registry/persistence/settings/billing/quotas, no clock/timestamps/events, no existence checks. Tests added to existing `AIX.Security.Tests` (`TenantIdTests`, `WorkspaceIdTests`, `AccessContextTests`; `SecurityBoundaryTests` extended to include the new types). **Verification (2026-06-29): build succeeded; full solution 344 passed / 0 failed; `openspec validate slice-028-tenant-workspace-boundary` passed; `openspec validate --all` 10 passed / 0 failed.** Synced, archived, and committed.

**slice-027 — Security principal model: DONE (synced/archived/committed; implemented + verified 2026-06-28; delta specs synced).** Pure `SecurityPrincipal` (`Entity<PrincipalId>`; private ctor + static `Result<SecurityPrincipal> Create(PrincipalId, PrincipalType)`), strongly-typed `PrincipalId` (`StronglyTypedId<Guid>` + `New()`), `PrincipalType` enum (`User`/`Service`), and a dedicated `SecurityErrors` catalog (`Security.Principal.Id.Required`, `Security.Principal.Type.Unknown`) — all in the **existing** `AIX.Security` domain assembly. Validates structural well-formedness only (non-empty identity, defined type via `Enum.IsDefined`; `ArgumentNullException.ThrowIfNull` for a genuinely null identity reference). No authentication/tokens/claims/JWT/OAuth/OIDC/identity-provider; no roles/permissions/authorization; no tenant/workspace/access context; no clock/timestamps/events; no persistence/I/O/search. `AIX.Security` still references **`AIX.SharedKernel` only** — no new project/references, no duplicate `AIX.Security`/`AIX.Security.Domain`/`AIX.Security.Contracts` project. Tests added to existing `AIX.Security.Tests` (`PrincipalIdTests`, `SecurityPrincipalTests`, `SecurityBoundaryTests`; `SecurityPlaceholderTests` retained). **Verification (2026-06-28): restore + build succeeded; full solution 331 passed / 0 failed; `openspec validate slice-027-security-principal-model` passed; `openspec validate` 10 passed / 0 failed.** Delta specs synced to `openspec/specs/security-principal-model/spec.md`.

### Next step (Wave 5 closed)

**slice-031 is the last Wave 5 slice and is DONE — synced, archived, and committed.** Wave 5 — Security / Runtime Foundation is **complete and CLOSED**: slices 027–031 are all synced, archived, and committed, and the working tree is clean. **Future work should begin from the next planned wave/slice (do not resume ad-hoc implementation).** The **deferred** Wave 5 ports — current-principal accessor and search-discoverability *filter* — plus all concrete runtime adapters/host/transport/DI wiring remain available for a later, explicitly-approved slice/wave; they were intentionally not pulled into slice-031. **Runtime search stays blocked until explicitly planned. slice-021 and slice-026 remain Deferred / Optional and are not pulled forward.**

---

### Wave 4 closure (reference)

Wave 4 — the **Search MVP Domain Foundation** — is **fully closed**. All core slices **022–025** are **Done — synced, archived, and committed**:

- **slice-022** — passive `AIX.Search.Contracts` (`SearchDocument`, `SearchDocumentGroupValueInstance`).
- **slice-023** — structured `SearchCriteria` query-intent model in `AIX.Search.Domain`.
- **slice-024** — pure `SearchProjectionBuilder` + `SearchProjectionSource` mapping.
- **slice-025** — pure `SavedSearch` aggregate + `SavedSearchId` + `SavedSearchErrors`.

`AIX.Search` references **`AIX.SharedKernel` + `AIX.Search.Contracts` only** (no `AIX.Documents`/`AIX.Documents.Contracts`/`AIX.Metadata`/`AIX.Metadata.Contracts` production references); `AIX.Search.Contracts` is passive and not reverse-coupled.

**Final Wave 4 validation:** Build succeeded; **full solution tests 320 passed / 0 failed**; `openspec validate` **8 passed / 0 failed**; working tree clean after commits.

**Wave 4 Domain Review: PASS** — `docs/reviews/wave-4-search-domain-review.md`.

**slice-026 — Search match / evaluation policy** remains **Optional / Deferred** and **must not be pulled forward**. **slice-021** remains **Deferred / Optional**.

- Wave 5 planning: `ai/planning/wave-5-security-runtime-foundation.md`
- OpenSpec config: `openspec/config.yaml`
- Backlog registry: `ai/backlog/mvp/index.md`

### Wave 5 reference (planning)

Wave 5 planning document exists: `ai/planning/wave-5-security-runtime-foundation.md`. The existing `backend/src/AIX.Security/` project (previously a placeholder) is now **extended** by slice-027 with the security principal model; later Wave 5 slices continue to **extend this same project**. **Do NOT create a duplicate `AIX.Security` project.** **Do NOT add `AIX.Security.Contracts` unless a concrete cross-BC consumer is justified and approved.**

### Wave 5 planning decision (Security / Runtime Foundation)

**Wave 5 = Security / Runtime Foundation**, roadmap anchor **Authorization MVP** ("enable secure multi-user operation"). Per `docs/roadmap/aix-capability-dependencies.md`, **Search & Retrieval depends on Security**, and **runtime search must not be exposed before Security exists**. Wave 5 builds the minimum Security/Runtime **domain + application** foundation so later waves (persistence, APIs, runtime search) can build on an enforceable access model.

- Stays **domain-first**: extend the existing **`AIX.Security`** bounded context; pure domain + application abstractions only.
- **Slices:** 027 (security principal model), 028 (tenant/workspace boundary), 029 (authorization policy foundation), 030 (search discoverability policy), and 031 (runtime authorization boundary — narrowed to the authorization-evaluation seam) are all **Done — synced, archived, and committed**. **Order delivered: 027 → 028 → 029 → 030 → 031.**
- **Guardrails (preserved):** no APIs, no EF Core, no persistence, no UI, no MediatR, no runtime search, no matching/evaluation; **slice-026 stays deferred**; no cross-BC domain references (contracts-only links are reviewed decisions; slice-030 reads the passive `AIX.Search.Contracts.SearchDocument` only); contracts remain passive; **no duplicate `AIX.Security` project**; **no `AIX.Security.Contracts`** unless a concrete cross-BC consumer is justified and approved.

All five Wave 5 slices (027–031) are now **Done — synced, archived, and committed**; Wave 5 is closed. Future work should begin from the next planned wave/slice — do not start implementation before it is explicitly greenlit through an OpenSpec proposal.

## Slice 021 — Deferred / Optional (not active work)

**slice-021-capture-context-contract** stays in the backlog as **deferred / optional**. It is **not** part of the core capture completion path (016–020) and does **not** block Wave 3 closure. It becomes necessary **only before** API/UI renderer slices or capture-context read-model work begin. Do not implement, start, or delete it now.

- Slice file (kept): `ai/backlog/mvp/wave-3-capture/slice-021-capture-context-contract.md`

## Wave 3 status (closed)

| Slice | Status |
|-------|--------|
| slice-016-capture-metadata-contracts | **Done** |
| slice-017-document-metadata-attachment | **Done** |
| slice-018-capture-validation-port | **Done** |
| slice-019-document-completion-readiness | **Done** |
| slice-020-complete-with-capture-enforcement | **Done** |
| slice-021-capture-context-contract | **Deferred / Optional** (does not block closure) |
| **Wave 3 Domain Review** | **Done — PASS** (`docs/reviews/wave-3-domain-review.md`) |

## Wave 4 status (CLOSED)

| Slice | Status |
|-------|--------|
| slice-022-search-bc-scaffold-projection-contract | **Done** (synced/archived/committed) |
| slice-023-structured-query-criteria-model | **Done** (synced/archived/committed) |
| slice-024-search-projection-builder | **Done** (synced/archived/committed) |
| slice-025-saved-search-aggregate | **Done** (synced/archived/committed) |
| slice-026-search-match-evaluation-policy | **Deferred / Optional** (not pulled forward) |
| **Wave 4 Domain Review** | **Done — PASS** (`docs/reviews/wave-4-search-domain-review.md`) |

## Execution rules

1. **Wave 5 is domain/application-first** — extend the existing `AIX.Security` BC with pure domain + application abstractions only; **no APIs, EF Core, persistence, MediatR, UI, runtime search, or matching/evaluation**.
2. **Read before edit** — memory files above, the Wave 4 domain review, the Wave 5 planning doc, and relevant `docs/`.
3. **No drift** — no runtime search exposure, no matching/scoring/ranking/evaluation, and **slice-026 stays deferred**.
4. **Do not implement or delete slice 021 or slice 026** — both remain deferred in the backlog.
5. **No duplicate projects** — `AIX.Security` already exists; extend it. Do **not** add `AIX.Security.Contracts` unless a concrete cross-BC consumer is justified and approved.
6. **Planning only until greenlit** — Wave 5 is closed; author an OpenSpec proposal for the next wave/slice before any implementation.

## Validation

Developer-run local verification for slice-022 — **confirmed 2026-06-20**:

```bash
cd backend && dotnet restore AIX.sln && dotnet build AIX.sln && dotnet test AIX.sln --verbosity normal
openspec validate slice-022-search-bc-scaffold-projection-contract
```

Result: **Build succeeded**; full solution tests **227 passed / 0 failed**; `openspec validate slice-022-search-bc-scaffold-projection-contract` passed and `openspec validate` passed (**5 passed / 0 failed**). (Baseline after slice-020 was 218 passed; slice-022 adds the `AIX.Search.Contracts.Tests` project.)

Developer-run local verification for slice-023 — **confirmed 2026-06-20**:

```bash
cd backend && dotnet restore AIX.sln && dotnet build AIX.sln && dotnet test AIX.sln --verbosity normal
openspec validate slice-023-structured-query-criteria-model
```

Result: **Build succeeded**; full solution tests **265 passed / 0 failed**; `openspec validate slice-023-structured-query-criteria-model` passed and `openspec validate` passed (**6 passed / 0 failed**). No changes to `AIX.Documents`/`AIX.Metadata` behavior or `SearchDocument` passivity. (Baseline after slice-022 was 227 passed; slice-023 adds the `AIX.Search.Tests` criteria-model tests.)

Developer-run local verification for slice-024 — **confirmed 2026-06-22**:

```bash
cd backend && dotnet restore AIX.sln && dotnet build AIX.sln && dotnet test AIX.sln --verbosity normal
openspec validate slice-024-search-projection-builder
```

Result: **Build succeeded**; full solution tests **288 passed / 0 failed**; `openspec validate slice-024-search-projection-builder` passed and `openspec validate` passed (**7 passed / 0 failed**). No changes to `AIX.Documents`/`AIX.Metadata` behavior or `SearchDocument` passivity; `AIX.Search` references `AIX.SharedKernel` + `AIX.Search.Contracts` only (no Documents/Metadata production references). (Baseline after slice-023 was 265 passed; slice-024 adds the `AIX.Search.Tests` projection-builder tests.)

Developer-run local verification for slice-027 — **confirmed 2026-06-28**:

```bash
cd backend && dotnet restore AIX.sln && dotnet build AIX.sln && dotnet test AIX.sln --verbosity normal
openspec validate slice-027-security-principal-model
openspec validate
```

Result: Restore succeeded; **Build succeeded**; full solution tests **331 passed / 0 failed**; `openspec validate slice-027-security-principal-model` passed and `openspec validate` passed (**10 passed / 0 failed**). `AIX.Security` references `AIX.SharedKernel` only (no new project references; no duplicate `AIX.Security`/`AIX.Security.Domain`/`AIX.Security.Contracts` project); `AIX.Search`/`AIX.Search.Contracts`/`SearchDocument`/`SearchCriteria`/`SavedSearch`, `AIX.Documents`, and `AIX.Metadata` unchanged. (Baseline after slice-025 was 320 passed; slice-027 adds the `AIX.Security.Tests` principal tests.)

Developer-run local verification for slice-028 — **confirmed 2026-06-29**:

```bash
cd backend && dotnet build AIX.sln && dotnet test AIX.sln --verbosity normal
openspec validate slice-028-tenant-workspace-boundary
openspec validate --all
```

Result: **Build succeeded**; full solution tests **344 passed / 0 failed**; `openspec validate slice-028-tenant-workspace-boundary` passed and `openspec validate --all` passed (**10 passed / 0 failed**). `AIX.Security` references `AIX.SharedKernel` only (no new project references; no duplicate `AIX.Security`/`AIX.Security.Domain`/`AIX.Security.Contracts` project); the slice-027 principal model and `AIX.Search`/`AIX.Search.Contracts`/`SearchDocument`/`SearchCriteria`/`SavedSearch`, `AIX.Documents`, and `AIX.Metadata` unchanged. (Baseline after slice-027 was 331 passed; slice-028 adds the `AIX.Security.Tests` `TenantId`/`WorkspaceId`/`AccessContext` tests — +13.)

Developer-run local verification for slice-029 — **confirmed 2026-06-29**:

```bash
cd backend && dotnet build AIX.sln && dotnet test AIX.sln --verbosity normal
openspec validate slice-029-authorization-policy-foundation
openspec validate --all
```

Result: **Build succeeded**; full solution tests **372 passed / 0 failed**; `openspec validate slice-029-authorization-policy-foundation` passed and `openspec validate --all` passed (**11 passed / 0 failed**). `AIX.Security` references `AIX.SharedKernel` only (no new project references; no duplicate `AIX.Security`/`AIX.Security.Domain`/`AIX.Security.Contracts` project; no application port/policy interface introduced); the slice-027 principal model, slice-028 boundary model, and `AIX.Search`/`AIX.Search.Contracts`/`SearchDocument`/`SearchCriteria`/`SavedSearch`, `AIX.Documents`, and `AIX.Metadata` unchanged. (Baseline after slice-028 was 344 passed; slice-029 adds the `AIX.Security.Tests` `AuthorizationAction`/`AuthorizationResource`/`AuthorizationDecision`/`AuthorizationSurface` tests — +28, `AIX.Security.Tests` = 53.)

Developer-run local verification for slice-030 — **confirmed 2026-06-29**:

```bash
cd backend && dotnet restore AIX.sln && dotnet build AIX.sln && dotnet test AIX.sln --verbosity normal
openspec validate slice-030-search-discoverability-policy
openspec validate --all
```

Result: Restore succeeded; **Build succeeded**; full solution tests **386 passed / 0 failed**; `openspec validate slice-030-search-discoverability-policy` passed and `openspec validate --all` passed (**12 passed / 0 failed**). `AIX.Security` now references **`AIX.SharedKernel` + `AIX.Search.Contracts` only** (the single new contract-only production reference; no `AIX.Search` domain / `AIX.Documents` / `AIX.Documents.Contracts` / `AIX.Metadata` / `AIX.Metadata.Contracts` reference; no duplicate `AIX.Security`/`AIX.Security.Domain`/`AIX.Security.Contracts` project; no application port/discoverability-filter interface introduced); the slice-027/028/029 models and `AIX.Search`/`AIX.Search.Contracts`/`SearchDocument`/`SearchCriteria`/`SearchProjectionBuilder`/`SavedSearch`, `AIX.Documents`, and `AIX.Metadata` unchanged and not reverse-coupled. (Baseline after slice-029 was 372 passed; slice-030 adds the `AIX.Security.Tests` `SearchDiscoverabilityPolicyTests` — +14, `AIX.Security.Tests` = 67.)

Developer-run local verification for slice-031 — **confirmed 2026-06-30**:

```bash
cd backend && dotnet restore AIX.sln && dotnet build AIX.sln && dotnet test AIX.sln --verbosity normal
openspec validate slice-031-runtime-authorization-boundary
openspec validate --all
```

Result: Restore succeeded; **Build succeeded**; full solution tests **401 passed / 0 failed**; `openspec validate slice-031-runtime-authorization-boundary` passed and `openspec validate --all` passed (**13 passed / 0 failed**). slice-031 was **narrowed** to the authorization-evaluation seam: added `AuthorizationRequest` (`Domain/`), the `IAuthorizationEvaluator` port and pure `DenyByDefaultAuthorizationEvaluator` (new `Application/`), with **no new production reference** (`AIX.Security` stays `AIX.SharedKernel` + `AIX.Search.Contracts` only); no new project; the only application port is `IAuthorizationEvaluator`; the current-principal accessor and discoverability-filter ports (and all runtime adapters) were **deferred**; `SearchDiscoverabilityPolicy`/`AuthorizationDecision`/`AccessContext`/`AuthorizationAction`/`AuthorizationResource`/`SecurityErrors` and Search/Documents/Metadata unchanged; no new `SecurityErrors` entry. (Baseline after slice-030 was 386 passed; slice-031 adds the `AIX.Security.Tests` request/evaluator/surface tests — `AIX.Security.Tests` = 82.)

Developer-run local verification for slice-032 — **confirmed 2026-06-30**:

```bash
cd backend && dotnet restore AIX.sln && dotnet build AIX.sln && dotnet test AIX.sln --verbosity normal
openspec validate slice-032-governance-policy-registry-foundation
openspec validate
openspec validate --all
```

Result: Restore succeeded; **Build succeeded**; full solution tests **424 passed / 0 failed**; `openspec validate slice-032-governance-policy-registry-foundation` passed; `openspec validate` passed (**15 passed / 0 failed**); `openspec validate --all` passed (**15 passed / 0 failed**). `AIX.Governance` references `AIX.SharedKernel` only (no new project references; no duplicate `AIX.Governance`/`AIX.Governance.Domain`/`AIX.Governance.Contracts` project); no cross-BC domain or contract references. Canonical spec at `openspec/specs/governance-policy-registry/spec.md`. (Baseline after slice-031 was 401 passed; slice-032 adds the `AIX.Governance.Tests` policy registry tests — `AIX.Governance.Tests` = 24.)

Post-archive validation — **confirmed 2026-06-30**:

```bash
openspec validate
openspec validate --all
```

Result: `openspec validate --all` **14 passed / 0 failed** (active change removed from validation output). Change archived to `openspec/changes/archive/2026-06-30-slice-032-governance-policy-registry-foundation/`. **Done — synced, archived, and committed (6d86ec7).**

Developer-run local verification for slice-034 — **confirmed 2026-07-02**:

```bash
cd backend && dotnet restore AIX.sln && dotnet build AIX.sln && dotnet test AIX.sln --verbosity normal
openspec validate --specs
openspec validate --all
```

Result: Restore succeeded; **Build succeeded**; full solution tests **480 passed / 0 failed**; `openspec validate --specs` passed (**16 passed / 0 failed**); `openspec validate --all` passed (**16 passed / 0 failed** — active change removed). `AIX.Governance` references `AIX.SharedKernel` only (no new project references; no duplicate `AIX.Governance`/`AIX.Governance.Domain`/`AIX.Governance.Contracts` project); no cross-BC domain or contract references; audit types expose no persistence/outbox/messaging members. (Baseline after slice-033 was 445 passed; slice-034 adds the `AIX.Governance.Tests` audit event tests — `AIX.Governance.Tests` = 80.) Canonical spec synced to `openspec/specs/audit-event-model/spec.md`. Change archived to `openspec/changes/archive/2026-07-02-slice-034-audit-event-model/`. **Done — synced, archived, and committed (e78ffa2).**
