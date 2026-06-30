# Current Execution State

Last updated: 2026-06-29 (**Wave 5 in progress — Security / Runtime Foundation.** slice-030 (search discoverability policy) **Done** — implemented + verified; **pending sync/archive/commit**. slice-027/028/029 also **Done** — pending sync/archive/commit. Verification: full solution **386 passed / 0 failed**, `openspec validate --all` **12 passed / 0 failed**. Next: slice-031 (runtime application boundary). Wave 4 Search MVP Domain Foundation remains **CLOSED** — slices 022–025 Done/synced/archived/committed; **Wave 4 Domain Review PASS**. slice-021 + slice-026 deferred). Refresh after each slice completes or health changes.

## Wave 0 progress

| Slice | Status |
|-------|--------|
| slice-001-document-aggregate | **Done** |
| slice-002-sharedkernel-primitives | **Done** |
| slice-003-document-state-transitions | **Done** |
| slice-004-document-files | **Done** |
| **Wave 0 Domain Review** | **Done** — `docs/reviews/wave-0-domain-review.md` |

Wave 0 is complete.

## Wave 1 progress

| Slice | Status |
|-------|--------|
| slice-005-document-type-aggregate | **Done** |
| slice-006-document-type-versioning | **Done** |
| slice-007-keyword-registry | **Done** |
| slice-008-keyword-groups | **Done** |
| slice-009-keyword-validation | **Done** |
| **Wave 1 Domain Review** | **Done** — `docs/reviews/wave-1-domain-review.md` |

Wave 1 is complete.

## Wave 2 progress

| Slice | Status |
|-------|--------|
| slice-010-field-schema-model | **Done** |
| slice-011-version-schema-composition | **Done** |
| slice-012-version-keyword-group-assignment | **Done** |
| slice-013-layout-schema-model | **Done** |
| slice-014-renderer-contract-preparation | **Done** |
| slice-015-schema-validation-integration | **Done** |
| **Wave 2 Domain Review** | **Done** — `docs/reviews/wave-2-domain-review.md` (2026-05-23) — **PASS** |

Wave 2 is **complete**.

## Wave 3 progress

| Slice | Status |
|-------|--------|
| slice-016-capture-metadata-contracts | **Done** |
| slice-017-document-metadata-attachment | **Done** |
| slice-018-capture-validation-port | **Done** |
| slice-019-document-completion-readiness | **Done** |
| slice-020-complete-with-capture-enforcement | **Done** |
| slice-021-capture-context-contract | **Deferred / Optional** (does not block Wave 3 closure) |
| **Wave 3 Domain Review** | **Done** — `docs/reviews/wave-3-domain-review.md` (2026-06-18) — **PASS** |

**Wave 3 Capture MVP core is complete through slices 016–020.** Slice 021 is deferred/optional and becomes necessary only before API/UI renderer or capture-context read-model work — it does not block Wave 3 closure.

Backlog: `ai/backlog/mvp/wave-3-capture/`

## Wave 4 progress (CLOSED)

| Slice | Status |
|-------|--------|
| slice-022-search-bc-scaffold-projection-contract | **Done** (synced/archived/committed) |
| slice-023-structured-query-criteria-model | **Done** (synced/archived/committed) |
| slice-024-search-projection-builder | **Done** (synced/archived/committed) |
| slice-025-saved-search-aggregate | **Done** (synced/archived/committed) |
| slice-026-search-match-evaluation-policy | **Deferred / Optional** (not pulled forward) |
| **Wave 4 Domain Review** | **Done** — `docs/reviews/wave-4-search-domain-review.md` (2026-06-26) — **PASS** |

**Wave 4 Search MVP Domain Foundation is complete.** All core slices 022–025 are **Done — synced, archived, and committed**: passive `SearchDocument` projection contract (slice-022), structured `SearchCriteria` query-intent model (slice-023), pure `SearchProjectionBuilder` + `SearchProjectionSource` mapping (slice-024), and pure `SavedSearch` aggregate + `SavedSearchId` + `SavedSearchErrors` (slice-025). `AIX.Search` references **`AIX.SharedKernel` + `AIX.Search.Contracts` only**; `AIX.Search.Contracts` is passive and not reverse-coupled. **Final validation: Build succeeded; full solution 320 passed / 0 failed; `openspec validate` 8 passed / 0 failed; working tree clean after commits.** No persistence/EF/APIs/UI/MediatR/indexing/authorization/matching entered Wave 4. slice-026 (match/evaluation) and slice-021 (capture context contract) remain **deferred** and are not pulled forward. Backlog: `ai/backlog/mvp/index.md`.

## Wave 5 progress (in progress)

| Slice | Status |
|-------|--------|
| slice-027-security-principal-model | **Done** (implemented + verified; synced; pending archive/commit) |
| slice-028-tenant-workspace-boundary | **Done** (implemented + verified; pending sync/archive/commit) |
| slice-029-authorization-policy-foundation | **Done** (implemented + verified; pending sync/archive/commit) |
| slice-030-search-discoverability-policy | **Done** (implemented + verified; pending sync/archive/commit) |
| slice-031-runtime-application-boundary | Candidate (planned; not yet authored) — **next** |

**Wave 5 = Security / Runtime Foundation** (roadmap anchor **Authorization MVP**). Planning doc: `ai/planning/wave-5-security-runtime-foundation.md`. **Runtime search must not be exposed before Security exists.** slice-027 (principal model), slice-028 (tenant/workspace boundary), slice-029 (authorization policy foundation), and slice-030 (search discoverability policy) have **extended** the existing `backend/src/AIX.Security/` project; later Wave 5 slices continue to **extend this same project** — do **not** create a duplicate `AIX.Security` project, and do **not** add `AIX.Security.Contracts` unless a concrete cross-BC consumer is justified and approved. slice-030 added the first approved contract-only cross-BC reference (`AIX.Security` → `AIX.Search.Contracts`, passive/read-only). Recommended order: 027 → 028 → 029 → 030 → 031. Next: prepare the **slice-031-runtime-application-boundary** OpenSpec proposal. slice-021 + slice-026 remain deferred / optional and are not pulled forward.

## Backend health

| Check | Status |
|-------|--------|
| .NET 9 solution (`backend/AIX.sln`) | Builds |
| Full solution tests | **386 passed / 0 failed** — full `dotnet build AIX.sln` + `dotnet test AIX.sln` passed locally after slice-030 (was 372 after slice-029, 344 after slice-028, 331 after slice-027, 320 after slice-025, 288 after slice-024, 265 after slice-023, 227 after slice-022, 218 after slice-020). Build retains the known pre-existing CS8629 warnings in `AIX.Metadata` (unrelated to slice-030); the FluentAssertions/Xceed license notice is informational |
| `AIX.Documents.Tests` | **59 passed / 0 failed** (49 prior + 10 completion-enforcement scenarios) |
| `AIX.SharedKernel.Tests` | **12/12** pass |
| `AIX.Metadata.Tests` | **129/129** pass |
| `AIX.Metadata.Contracts` | Builds (no SharedKernel dependency) |
| `AIX.Documents.Contracts` | Builds (no forbidden dependencies) |
| `AIX.Documents.Contracts.Tests` | **8/8** pass |
| `AIX.Search.Contracts` | Builds (no `AIX.Documents`/`AIX.Metadata`/`AIX.Search` domain refs, no `AIX.SharedKernel`) |
| `AIX.Search.Contracts.Tests` | Added (slice-022) — passing in full-solution run |
| `AIX.Search` (domain + application) | Builds — slice-023 criteria model + slice-024 projection builder/input model + slice-025 Saved Search aggregate (`SavedSearchId`/`SavedSearchErrors`/`SavedSearch`) added (`Domain/` + `Application/`); references **`AIX.SharedKernel` + `AIX.Search.Contracts` only** (no Documents/Metadata production refs) |
| `AIX.Search.Tests` | slice-023 + slice-024 + slice-025 tests added (criteria validation/composition; projection validation, mapping, purity/immutability, boundary test, test-only cross-BC adapter; saved-search factory/identity/mutation + `SavedSearchBoundaryTests`) — **passing** in full-solution run; has test-only references to passive contracts (`AIX.Search.Contracts`, `AIX.Documents.Contracts`, `AIX.Metadata.Contracts`) as needed |
| `AIX.Security` (domain) | Builds — slice-027 security principal model (`Domain/`: `PrincipalId`, `PrincipalType`, `SecurityErrors`, `SecurityPrincipal`) + slice-028 tenant/workspace boundary (`Domain/`: `TenantId`, `WorkspaceId`, `AccessContext`) + slice-029 authorization decision surface (`Domain/`: `AuthorizationAction`, `AuthorizationResource`, `AuthorizationDecision`) + slice-030 search discoverability policy (`Domain/`: `SearchDiscoverabilityPolicy`; `SecurityErrors` extended with `SearchDocumentNotDiscoverable`); references **`AIX.SharedKernel` + `AIX.Search.Contracts` only** (the slice-030 contract-only bridge; no `AIX.Search` domain / Documents / Metadata refs); no new project; no application port/discoverability-filter interface |
| `AIX.Security.Tests` | slice-027 tests (`PrincipalIdTests`, `SecurityPrincipalTests`, `SecurityBoundaryTests`) + slice-028 tests (`TenantIdTests`, `WorkspaceIdTests`, `AccessContextTests`) + slice-029 tests (`AuthorizationActionTests`, `AuthorizationResourceTests`, `AuthorizationDecisionTests`, `AuthorizationSurfaceTests`) + slice-030 tests (`SearchDiscoverabilityPolicyTests`; `SecurityBoundaryTests` extended to include `SearchDiscoverabilityPolicy` and renamed to `security_references_sharedkernel_and_search_contracts_only`; test-only `AIX.Search.Contracts` reference added); `SecurityPlaceholderTests` retained — **passing** in full-solution run (**386 passed / 0 failed**; `AIX.Security.Tests` = 67) |

Validation command:

```bash
cd backend && dotnet restore AIX.sln && dotnet build AIX.sln && dotnet test AIX.sln
```

## Frontend health

| Check | Status |
|-------|--------|
| Nx workspace | Exists |
| Angular 21 app | `apps/aix-ui` |
| Shared libs | `libs/shared-ui`, `libs/shared-core` |
| PrimeNG 21 | **Pending** — not installed yet |
| Avalon theme | **Pending** — not configured yet |

## Current focus

**Wave 5 in progress — Security / Runtime Foundation (Authorization MVP).** **slice-030 — search discoverability policy is Done** (implemented + verified; **pending sync/archive/commit**): the pure `SearchDiscoverabilityPolicy` (`public static class`) in the **existing** `AIX.Security` domain assembly maps an `AccessContext` + passive `AIX.Search.Contracts.SearchDocument` to an explicit slice-029 `AuthorizationDecision` (Allow when the projection's lifecycle `State` is non-empty; Deny with `SecurityErrors.SearchDocumentNotDiscoverable` otherwise — never a silent miss), via a canonical `search.discover` action and an opaque-string `search.document` resource. This adds the **first approved contract-only cross-BC reference**: `AIX.Security` → `AIX.Search.Contracts` (passive/read-only); `AIX.Security` now references **`AIX.SharedKernel` + `AIX.Search.Contracts` only`** (no `AIX.Search` domain / Documents / Metadata refs; no port/discoverability-filter interface; no matching/criteria/I/O/clock/events/mutation). **slice-027/028/029** are also Done (pending sync/archive/commit). Verification (2026-06-29): full solution **386 passed / 0 failed**; `openspec validate --all` **12 passed / 0 failed**; only known unrelated `AIX.Metadata` CS8629 warnings. **Next: prepare the slice-031 — runtime application boundary OpenSpec proposal** (port interfaces only). Wave 4 Search MVP Domain Foundation remains fully **CLOSED** (slices 022–025 Done/synced/archived/committed; Wave 4 Domain Review PASS). **Do NOT create a duplicate `AIX.Security` project; do NOT add `AIX.Security.Contracts` unless a concrete cross-BC consumer is justified and approved.** slice-021 and slice-026 remain **deferred / optional** and are not pulled forward. See `ai/tasks/current-task.md`.

**Wave 5 planning decision (2026-06-26):** Wave 5 = **Security / Runtime Foundation**, roadmap anchor **Authorization MVP** ("secure multi-user operation"). **Domain/application-first**: extend the existing **`AIX.Security`** BC with pure principal/tenant/authorization/discoverability concepts + runtime ports (interfaces only). **No** APIs, EF Core, persistence, UI, MediatR, runtime search, or matching/evaluation; **slice-026 stays deferred**; no cross-BC domain references (slice-030 reads the passive `AIX.Search.Contracts.SearchDocument` only); contracts stay passive; **no duplicate `AIX.Security` project**; **no `AIX.Security.Contracts`** unless a concrete cross-BC consumer is justified and approved. **Runtime search must not be exposed before Security exists.** Candidate slices **027–031** (recommended order 027 → 028 → 029 → 030 → 031) noted in `ai/backlog/mvp/index.md`; slice files **not yet authored**. Details: `ai/planning/wave-5-security-runtime-foundation.md`.

## Slice 030 summary (Done — implemented + verified; pending sync/archive/commit)

- Pure **search discoverability policy** added to the **existing** `AIX.Security` domain assembly (`backend/src/AIX.Security/Domain/`) with **one** new production reference — the first explicit, approved **contract-only Security↔Search bridge**: `AIX.Security` → `AIX.Search.Contracts` (passive, read-only). `AIX.Security` now references **`AIX.SharedKernel` + `AIX.Search.Contracts` only**; still **no** `AIX.Search` (domain), `AIX.Documents`/`AIX.Documents.Contracts`, `AIX.Metadata`/`AIX.Metadata.Contracts`. No duplicate `AIX.Security`/`AIX.Security.Domain`/`AIX.Security.Contracts` project; no `Contracts/`/`Infrastructure/`/`Events/`; **no application port/discoverability-filter interface** (deferred to slice-031).
- `SearchDiscoverabilityPolicy` — `public static class` exposing a single pure `AuthorizationDecision Evaluate(AccessContext context, AIX.Search.Contracts.SearchDocument document)`. `ArgumentNullException.ThrowIfNull` on both inputs (programming errors). Builds the canonical discoverability `AuthorizationAction` `search.discover` (via slice-029 `AuthorizationAction.Create`, success unwrapped) and an `AuthorizationResource` via `AuthorizationResource.Create("search.document", document.DocumentId.ToString("D"))` — **opaque strings** only, no cross-BC identity domain type.
- **Structural discoverability gate** (pure/deterministic, over data that exists today): non-empty lifecycle `State` → `AuthorizationDecision.Allow(context, action, resource)` (no denial reason); null/empty/whitespace `State` → explicit `AuthorizationDecision.Deny(context, action, resource, SecurityErrors.SearchDocumentNotDiscoverable)` (deny-with-reason, never a silent omission). The supplied `context` is carried onto the decision. No hard-coded `AIX.Search` lifecycle vocabulary value (e.g. `"Completed"`). **Semantic visibility** (tenant/workspace isolation, role/permission-based visibility) explicitly **deferred** until the projection/runtime carries that data.
- `SecurityErrors` **extended** with `SearchDocumentNotDiscoverable` (`Security.Search.Document.NotDiscoverable`, "Search document is not discoverable for the access context."); no other context's `*Errors` catalog touched.
- **Discoverability only, pure** — not general authorization, not search matching: no `SearchCriteria` inspection/parsing/evaluation; no ranking/scoring/paging/search execution; no repository/index/DB/cache/external access; no role/permission/claims storage or transformation; no authentication; no tenant/workspace resolution; no existence checks; no `IClock`/timestamps/domain events; no port/interface; **no mutation** of the `SearchDocument` (it stays passive; the contract is not reverse-coupled). Deterministic — equal inputs produce equal decisions.
- Tests added to the **existing** `backend/tests/AIX.Security.Tests` (no new project; a **test-only** `AIX.Search.Contracts` reference added so tests can build `SearchDocument` inputs): `SearchDiscoverabilityPolicyTests` (allow with no reason carrying context/`search.discover`/`search.document` resource = document id text; deny with `SearchDocumentNotDiscoverable` for null/empty/whitespace state; explicit-deny-not-null; null context/document throw; equal inputs → equal decisions; projection not mutated; surface/no-leak — only `Evaluate`, params exactly `(AccessContext, SearchDocument)` with no `SearchCriteria`, no match/score/rank/page/criteria/repository/index/store/persist member, no discoverability-filter/port interface in the assembly, references `AIX.Search.Contracts` and not `AIX.Search`). `SecurityBoundaryTests` **extended** to include `SearchDiscoverabilityPolicy` in the assembly/namespace assertion and the reference test **renamed** to `security_references_sharedkernel_and_search_contracts_only` (requires `AIX.SharedKernel` + `AIX.Search.Contracts`; forbids `AIX.Search`/`AIX.Documents`/`AIX.Documents.Contracts`/`AIX.Metadata`/`AIX.Metadata.Contracts`).
- **Verification status (confirmed 2026-06-29):** full `dotnet restore/build/test AIX.sln` — **Build succeeded; full solution tests 386 passed / 0 failed** (build retains the known pre-existing `AIX.Metadata` CS8629 warnings, unrelated to slice-030); `openspec validate slice-030-search-discoverability-policy` passed and `openspec validate --all` passed (**12 passed / 0 failed**). **One contract-only production reference added (`AIX.Security` → `AIX.Search.Contracts`); no application port/discoverability-filter interface introduced; `AIX.Search`/`AIX.Search.Contracts`/`SearchDocument`/`SearchCriteria`/`SearchProjectionBuilder`/`SavedSearch`, `AIX.Documents`, `AIX.Metadata` unchanged and not reverse-coupled.** **Pending sync + archive + commit.**

## Slice 029 summary (Done — implemented + verified; pending sync/archive/commit)

- Pure **authorization decision surface** added to the **existing** `AIX.Security` domain assembly (`backend/src/AIX.Security/Domain/`) with **no new project references** — `AIX.Security` still references **`AIX.SharedKernel` only** (no `AIX.Documents`/`AIX.Documents.Contracts`/`AIX.Metadata`/`AIX.Metadata.Contracts`/`AIX.Search`/`AIX.Search.Contracts`). No duplicate `AIX.Security`, `AIX.Security.Domain`, or `AIX.Security.Contracts` project; no `Contracts/`, no `Infrastructure/`, no `Events/`; **no application port/policy interface** (deferred to slice-031).
- `AuthorizationAction : ValueObject` — private ctor + read-only `Code` (`string`); static `Result<AuthorizationAction> Create(string code)` validates structural well-formedness only (trims; rejects null/empty/whitespace → `SecurityErrors.AuthorizationActionRequired`). Equality via `GetEqualityComponents` over the normalized `Code`. The action vocabulary is **open** (no enum of actions/roles/permissions).
- `AuthorizationResource : ValueObject` — private ctor + read-only `ResourceType` (`string`) and `ResourceId` (`string`, opaque reference); static `Result<AuthorizationResource> Create(string resourceType, string resourceId)` trims both and rejects blank type → `AuthorizationResourceTypeRequired`, blank reference → `AuthorizationResourceIdRequired`. `ResourceId` is treated as **opaque** — not parsed/interpreted and **not coupled** to any other BC's identity type (`DocumentId`/`SavedSearchId`/etc.). Equality over `(ResourceType, ResourceId)`.
- `AuthorizationDecision : ValueObject` — private ctor + read-only `Context` (`AccessContext`), `Action` (`AuthorizationAction`), `Resource` (`AuthorizationResource`), `IsAllowed` (`bool`), `DenialReason` (`Error?`); composes the slice-028 `AccessContext` **without modifying it**. Two explicit factories over already-valid parts: `Allow(context, action, resource)` → `IsAllowed == true`, `DenialReason == null`; `Deny(context, action, resource, Error reason)` → `IsAllowed == false`, `DenialReason == reason`. `ArgumentNullException.ThrowIfNull` for null context/action/resource (programming errors); a default/empty `Error` (empty `Code`) passed to `Deny` throws. The `Allow`/`Deny` pair makes "allowed-with-reason"/"denied-without-reason" unrepresentable. Equality over `(Context, Action, Resource, IsAllowed, DenialReason)`.
- `SecurityErrors` **extended** (not replaced) with `AuthorizationActionRequired` (`Security.Authorization.Action.Required`), `AuthorizationResourceTypeRequired` (`Security.Authorization.Resource.Type.Required`), `AuthorizationResourceIdRequired` (`Security.Authorization.Resource.Id.Required`), and a default denial reason `AuthorizationDenied` (`Security.Authorization.Denied`), following the `Context.Concept.Field.Problem` style. No other context's `*Errors` catalog touched.
- **Decision surface only, pure and deterministic** — no logic that decides allow vs. deny; no rule/policy engine, DSL, OPA/Casbin, or RBAC evaluation; no application port or policy interface (`IAuthorizationPolicy`, deferred to slice-031); no role/permission storage or lookup; no claims transformation; no authentication/tokens/claims/credentials; no tenant/workspace resolution; no existence checks; no `IClock`/timestamps/domain events (nothing under `Events/`); no persistence/I/O/search/discoverability. Equal inputs produce equal value objects.
- Tests added to the **existing** `backend/tests/AIX.Security.Tests` (no new project): `AuthorizationActionTests` (valid succeeds/carries code; null/empty/whitespace→`AuthorizationActionRequired`; trims; value equality), `AuthorizationResourceTests` (valid type+reference succeeds/carries each; blank type→`AuthorizationResourceTypeRequired`; blank reference→`AuthorizationResourceIdRequired`; trims both; value equality), `AuthorizationDecisionTests` (`Allow` allowed/no reason and carries parts; `Deny` denied/carries reason and parts; null context/action/resource throws; `Deny` with default `Error` throws; equal inputs equal by value), and `AuthorizationSurfaceTests` (public properties are exactly the declared members; no `Evaluate`/policy/rule/role/permission/claim/persistence/search members; no authorization/policy interface in the assembly). `SecurityBoundaryTests` **extended** to include `AuthorizationAction`/`AuthorizationResource`/`AuthorizationDecision` in its assembly/namespace assertions (still `AIX.Security` / `AIX.Security.Domain`, references `AIX.SharedKernel` only).
- **Verification status (confirmed 2026-06-29):** full `dotnet build/test AIX.sln` — **Build succeeded; full solution tests 372 passed / 0 failed** (build retains the known pre-existing `AIX.Metadata` CS8629 warnings, unrelated to slice-029); `openspec validate slice-029-authorization-policy-foundation` passed and `openspec validate --all` passed (**11 passed / 0 failed**). **No project references changed; no application port/policy interface introduced.** **Pending sync + archive + commit.**

## Slice 028 summary (Done — implemented + verified; pending sync/archive/commit)

- Pure **tenant/workspace isolation boundary** added to the **existing** `AIX.Security` domain assembly (`backend/src/AIX.Security/Domain/`) with **no new project references** — `AIX.Security` still references **`AIX.SharedKernel` only** (no `AIX.Documents`/`AIX.Documents.Contracts`/`AIX.Metadata`/`AIX.Metadata.Contracts`/`AIX.Search`/`AIX.Search.Contracts`). No duplicate `AIX.Security`, `AIX.Security.Domain`, or `AIX.Security.Contracts` project; no `Contracts/`, no `Infrastructure/`, no `Events/`.
- `TenantId` — `sealed record TenantId(Guid Value) : StronglyTypedId<Guid>(Value)` with a static `New()`. `WorkspaceId` — `sealed record WorkspaceId(Guid Value) : StronglyTypedId<Guid>(Value)` with a static `New()`. Distinct strongly-typed records so the two are **not interchangeable** even though both wrap a `Guid`.
- `SecurityErrors` **extended** (not replaced) with `TenantIdRequired` (`Security.Tenant.Id.Required`) and `WorkspaceIdRequired` (`Security.Workspace.Id.Required`), following the `Context.Concept.Field.Problem` style. No other context's `*Errors` catalog touched. A null principal is treated as a thrown programming error (no `PrincipalRequired` field added).
- `AccessContext : ValueObject` — private ctor + read-only `Principal` (`SecurityPrincipal`), `TenantId`, `WorkspaceId`; composes the slice-027 `SecurityPrincipal` **without modifying it**. Value equality via `GetEqualityComponents` over principal + tenant + workspace. Static `Result<AccessContext> Create(SecurityPrincipal principal, TenantId tenantId, WorkspaceId workspaceId)` validates **structural well-formedness only**: rejects `Guid.Empty` tenant → `SecurityErrors.TenantIdRequired`, rejects `Guid.Empty` workspace → `SecurityErrors.WorkspaceIdRequired`; `ArgumentNullException.ThrowIfNull` for a genuinely null principal/tenant/workspace reference (programming error). Returns the context on success.
- **Pure model** — represents *where* a principal acts, not *how* the boundary was determined: no tenant/workspace resolution from HTTP headers/hostnames/subdomains/claims/tokens/config; no authorization/roles/permissions/policy/allow-deny decision; no provisioning/registry/settings/billing/quotas; no authentication/tokens/claims/credentials; no `IClock`/timestamps/domain events; no persistence/I/O/existence checks/search/discoverability. These concerns are deferred to slices 029 (authorization), 030 (search discoverability), 031 (runtime ports).
- Tests added to the **existing** `backend/tests/AIX.Security.Tests` (no new project): `TenantIdTests` (`New()` non-empty/distinct, value equality, `TenantId`≠`WorkspaceId` types), `WorkspaceIdTests` (`New()` non-empty/distinct, value equality), `AccessContextTests` (factory validation: valid succeeds and carries each; `Guid.Empty` tenant→`TenantIdRequired`; `Guid.Empty` workspace→`WorkspaceIdRequired`; null principal throws; surface-only no-decision/no-resolution regression — public members are exactly `Principal`/`TenantId`/`WorkspaceId` with no authorize/resolve/exists/search members). `SecurityBoundaryTests` **extended** to include `TenantId`/`WorkspaceId`/`AccessContext` in its assembly/namespace assertions (still `AIX.Security` / `AIX.Security.Domain`, references `AIX.SharedKernel` only).
- **Verification status (confirmed 2026-06-29):** full `dotnet build/test AIX.sln` — **Build succeeded; full solution tests 344 passed / 0 failed** (build retains the known pre-existing `AIX.Metadata` CS8629 warnings, unrelated to slice-028); `openspec validate slice-028-tenant-workspace-boundary` passed and `openspec validate --all` passed (**10 passed / 0 failed**). **No project references changed.** **Pending sync + archive + commit.**

## Slice 027 summary (Done — implemented + verified; synced; pending archive/commit)

- Pure **security principal model** added to the **existing** `AIX.Security` domain assembly (`backend/src/AIX.Security/Domain/`) with **no new project references** — `AIX.Security` still references **`AIX.SharedKernel` only** (no `AIX.Documents`/`AIX.Documents.Contracts`/`AIX.Metadata`/`AIX.Metadata.Contracts`/`AIX.Search`/`AIX.Search.Contracts`). No duplicate `AIX.Security`, `AIX.Security.Domain`, or `AIX.Security.Contracts` project was created.
- `PrincipalId` — `sealed record PrincipalId(Guid Value) : StronglyTypedId<Guid>(Value)` with a static `New()`, mirroring `DocumentId`/`SavedSearchId`.
- `PrincipalType` — enum with `User` and `Service` members; expresses actor **kind** only (no authentication-mechanism/provider semantics).
- `SecurityErrors` — dedicated static catalog: `PrincipalIdRequired` (`Security.Principal.Id.Required`), `PrincipalTypeUnknown` (`Security.Principal.Type.Unknown`), following the `SavedSearchErrors` style. No other context's `*Errors` catalog was extended.
- `SecurityPrincipal : Entity<PrincipalId>` — private ctor + read-only `Id` (`PrincipalId`) and `Type` (`PrincipalType`); static `Result<SecurityPrincipal> Create(PrincipalId id, PrincipalType type)` validates **structural well-formedness only**: rejects `Guid.Empty` identity with `SecurityErrors.PrincipalIdRequired`, rejects undefined `PrincipalType` (`!Enum.IsDefined`) with `SecurityErrors.PrincipalTypeUnknown`; `ArgumentNullException.ThrowIfNull` only for a genuinely null identity reference (programming error). Returns the principal on success.
- **Pure model** — represents only *who is acting*, not how they authenticated: no tokens/claims/passwords/credentials/JWT/OAuth/OIDC/identity-provider/session; no roles/permissions/claims-transformation/authorization; no tenant/workspace/access-context; no `IClock`/timestamps/domain events (nothing under `Events/`); no `Infrastructure/`/`Contracts/`/I/O/persistence/search/discoverability. Validation performs no existence check and no authentication. These concerns are deferred to later, explicitly-scoped slices (028 tenant/workspace, 029 authorization, 030 search discoverability, 031 runtime ports).
- Tests added to the **existing** `backend/tests/AIX.Security.Tests` (no new project): `PrincipalIdTests` (`New()` non-empty + distinct; `StronglyTypedId<Guid>` equality), `SecurityPrincipalTests` (factory validation: valid succeeds; `Guid.Empty`→`PrincipalIdRequired`; undefined `PrincipalType` cast→`PrincipalTypeUnknown`; null reference throws; `User` and `Service` principals each carry their type), and `SecurityBoundaryTests` (types live in `AIX.Security` assembly under `AIX.Security.Domain`; `AIX.Security` references `AIX.SharedKernel` only — no Documents/Metadata/Search refs). `SecurityPlaceholderTests` retained.
- **Verification status (confirmed 2026-06-28):** full `dotnet restore/build/test AIX.sln` — **Build succeeded; full solution tests 331 passed / 0 failed** (build retains the known pre-existing `AIX.Metadata` CS8629 warnings, unrelated to slice-027; the FluentAssertions/Xceed license notice is informational only); `openspec validate slice-027-security-principal-model` passed and `openspec validate` passed (**10 passed / 0 failed**). Delta specs **synced** to `openspec/specs/security-principal-model/spec.md`. **No project references changed.** **Pending archive + commit.**

## Slice 025 summary (Done — synced/archived/committed)

- Pure **Saved Search aggregate** added to the **existing** `AIX.Search` domain assembly (`backend/src/AIX.Search/Domain/`). **No new project references** — `AIX.Search` still references **`AIX.SharedKernel` + `AIX.Search.Contracts` only** (no `AIX.Documents`/`AIX.Documents.Contracts`/`AIX.Metadata`/`AIX.Metadata.Contracts` production refs).
- `SavedSearchId` — `sealed record SavedSearchId(Guid Value) : StronglyTypedId<Guid>(Value)` with a static `New()`, mirroring `DocumentId`.
- `SavedSearchErrors` — dedicated static catalog (`Search.SavedSearch.Name.Required`, `Search.SavedSearch.Name.TooLong`, `Search.SavedSearch.Description.TooLong`). `SearchCriteriaErrors`/`SearchProjectionErrors` left unchanged and slice-owned.
- `SavedSearch : Entity<SavedSearchId>` — private ctor + static `Result<SavedSearch> Create(string name, string? description, SearchCriteria criteria)`; read-only `Name` (`string`), `Description` (`string?`), `Criteria` (slice-023 `SearchCriteria` by composition); **no public setters**. `Create` validates well-formedness only: name required/non-whitespace/trimmed/≤`MaxNameLength` (200); description optional, trimmed, whitespace-only normalized to `null`, ≤`MaxDescriptionLength` (1000); `ArgumentNullException.ThrowIfNull` for null `SearchCriteria` (programming error); accepts `SearchCriteria.Empty`.
- Invariant-guarded mutators returning `Result`: `Rename(string newName)`, `Revise(SearchCriteria newCriteria)` (null-guard, accepts `Empty`), `Describe(string? newDescription)`. Each re-applies the construction rules and **leaves the aggregate unchanged on failure**. Pure — no I/O, no clock/timestamps, no domain events, no ownership/tenant/permissions, no matching/scoring/ranking/execution. The aggregate does **not** reference/embed `SearchDocument`/`AIX.Search.Contracts`; the slice-023 criteria model and slice-024 `SearchProjectionBuilder` are unchanged.
- Tests added to the **existing** `backend/tests/AIX.Search.Tests` project (no new project): `SavedSearchTests` (factory validation: valid succeeds, missing/blank/over-long name, over-long description, blank-description-normalized, null-criteria-throws, trimming; criteria containment incl. `Empty`; identity: `New()` distinct, equal attributes still distinct, identity stable across rename/revise/describe; mutating behavior: success updates state, invalid fails and leaves state unchanged, null `Revise` throws and leaves criteria unchanged) and `SavedSearchBoundaryTests` (aggregate lives in `AIX.Search.Domain`; references `AIX.SharedKernel` + `AIX.Search.Contracts` only; aggregate members do not couple to `AIX.Search.Contracts`).
- **Verification status (confirmed 2026-06-25):** full `dotnet restore/build/test AIX.sln` — **Build succeeded; full solution tests 320 passed / 0 failed** (build retains the known pre-existing `AIX.Metadata` CS8629 warnings, unrelated to slice-025; the FluentAssertions license notice is informational only); `openspec validate slice-025-saved-search-aggregate` passed and `openspec validate` passed (**8 passed / 0 failed**). SavedSearch implementation + tests reviewed; no production/test changes required. **No project references changed.** **Done — synced, archived, and committed.**

## Slice 024 summary (Done — synced/archived/committed)

- Pure, deterministic **search projection builder** added to the **existing** `AIX.Search` assembly. The one new production reference is intra-BC: **`AIX.Search` → `AIX.Search.Contracts`**; `AIX.Search` now references **`AIX.SharedKernel` + `AIX.Search.Contracts` only**, with **no** `AIX.Documents`/`AIX.Documents.Contracts`/`AIX.Metadata`/`AIX.Metadata.Contracts` production references.
- `Domain/` adds a Search-owned input model: `SearchProjectionSource` (required `Guid` `DocumentId`/`DocumentTypeId`/`DocumentTypeVersionId` + non-empty/non-whitespace `State`; optional `DocumentTypeCode`/`VersionNumber`/`SchemaBindingKey`; optional standalone `IReadOnlyDictionary<string,string?>` + grouped values) via a private ctor + static `Result<SearchProjectionSource>` factory that validates well-formedness (non-`Guid.Empty` identities, non-empty state), takes defensive copies, and allows null optional descriptors; and `SearchProjectionGroupValueInstance` (group code + optional instance key + keyword-code-keyed values, defensive copy). Contract-level primitives only.
- A dedicated **`SearchProjectionErrors`** catalog (`Search.Projection.DocumentId.Required` / `.DocumentTypeId.Required` / `.DocumentTypeVersionId.Required` / `.LifecycleState.Required`) for malformed projection input; slice-023's `SearchCriteriaErrors` is **left unchanged** and stays owned by the criteria model.
- `Application/SearchProjectionBuilder` is an **infallible** static mapper (`Build(SearchProjectionSource) → SearchDocument`) over an already-valid input: straight-through identities/state, optional descriptors mapped when present (absent = null, never an error), standalone values copied preserving null values, grouped values mapped to `SearchDocumentGroupValueInstance` **preserving input order with no merge/dedup/normalize**, defensive copies throughout, never mutates input. No I/O/persistence/indexing/query/matching/scoring/ranking; deterministic (equal input → equal projection). Completion is treated as a **caller precondition** — the builder does not interpret lifecycle vocabulary.
- Tests added to the **existing** `backend/tests/AIX.Search.Tests` project (no new project): input validation against `SearchProjectionErrors`, mapping (identities/state pass-through, optional descriptors present/absent, standalone incl. null values, grouped order/no-merge), purity/immutability (identical input → equal projection; mutating caller collections after construct/build does not affect the result), and a **test-only adapter** deriving the Search-owned input from `AIX.Documents.Contracts` (`CapturedMetadataPayload`/`CapturedMetadataGroupInstance`) and `AIX.Metadata.Contracts` (`DocumentSchemaContract`)-shaped data (slice-018 discipline). The boundary test was renamed/updated to `search_references_sharedkernel_and_search_contracts_only` (asserts `AIX.SharedKernel` + `AIX.Search.Contracts` present; Documents/Documents.Contracts/Metadata/Metadata.Contracts forbidden) and the slice-024 domain types + builder location were added to the domain/application-location assertions. The test project gained a **test-only** `AIX.Metadata.Contracts` reference (joining existing test-only `AIX.Search.Contracts` + `AIX.Documents.Contracts`).
- **Verification status (confirmed 2026-06-22):** full `dotnet restore/build/test AIX.sln` — **Build succeeded; full solution tests 288 passed / 0 failed** (build retains the known pre-existing `AIX.Metadata` CS8629 warnings, unrelated to slice-024); `openspec validate slice-024-search-projection-builder` passed and `openspec validate` passed (**7 passed / 0 failed**). No changes to `AIX.Search.Contracts`/`SearchDocument` passivity, `AIX.Documents.Contracts` zero-`AIX.Search` reference surface, or the `AIX.Documents` → no-`AIX.Metadata` invariant. **Done — synced, archived, and committed.**

## Slice 023 summary (Done — synced/archived/committed)

- Pure structured **search criteria model** added to the **existing** `AIX.Search` domain assembly under `backend/src/AIX.Search/Domain/` (references `AIX.SharedKernel` only; **no** `AIX.Documents`/`AIX.Metadata` domain refs, **no** `AIX.Search.Contracts`/`SearchDocument` reference). Expresses query intent only — no execution/matching/scoring/ranking/persistence.
- Types added: `ISearchCriterion` (marker, value-equality contract); per-facet criteria with private ctor + static `Result<T>` factory and value equality — `DocumentIdentityCriterion`, `DocumentTypeCriterion`, `DocumentTypeVersionCriterion` (each over a set of `Guid`, order-independent equality, reject empty set / `Guid.Empty`), `LifecycleStateCriterion` (set of non-empty `string` states), `StandaloneKeywordCriterion` (non-empty keyword code + `string?` expected value), `GroupedKeywordCriterion` (non-empty group code + non-empty keyword code + `string?` expected value). Identity/state sets are deduplicated and exposed as `ReadOnlyCollection` over defensive copies.
- `SearchCriteriaErrors` static catalog (e.g. `Search.DocumentIdentity.Required`/`.Empty`, `Search.LifecycleState.Required`/`.Empty`, `Search.Keyword.CodeRequired`, `Search.GroupedKeyword.GroupCodeRequired`). Malformed input returns a failed `Result` (no throw); well-formedness only — no `SearchDocument` matching, no code/type/version existence checks.
- `SearchCriteria` root value object: composes **already-valid** criteria as an implicit conjunction (AND), deduplicates equivalents (value equality), order-preserving; `SearchCriteria.Empty` + `IsUnconstrained` represent the valid no-filter set; `Create(IEnumerable<ISearchCriterion>)`/`Create(params …)` use `ArgumentNullException.ThrowIfNull` for null references; does **not** re-aggregate child validation and introduces no unvalidated-input builder. Exposed `Criteria` is `ReadOnlyCollection`.
- Tests added to the **existing** `backend/tests/AIX.Search.Tests` project (no new/duplicate test project): malformed-input validation per criterion factory, root composition/dedup/empty-unconstrained, immutability (caller-collection isolation + cast-mutation rejection), and boundary tests — `search_references_sharedkernel_only`, criteria types live in `AIX.Search.Domain`, `AIX.Search.Contracts` stays passive / `SearchDocument` unchanged, `AIX.Documents.Contracts` not reverse-coupled. The test project gained `AIX.Search.Contracts` + `AIX.Documents.Contracts` project references (test-only) for the boundary assertions.
- **Verification status (confirmed 2026-06-20):** full `dotnet restore/build/test AIX.sln` — **Build succeeded; full solution tests 265 passed / 0 failed** (build retains the known pre-existing 12 CS8629 warnings in `AIX.Metadata`, unrelated to slice-023); `openspec validate slice-023-structured-query-criteria-model` passed and `openspec validate` passed (**6 passed / 0 failed**). No changes to `AIX.Documents`/`AIX.Metadata` behavior or `SearchDocument` passivity. **Done — synced, archived, and committed.**

## Slice 022 summary (Done — synced/archived/committed)

- New separate **passive `AIX.Search.Contracts`** project (`backend/src/AIX.Search.Contracts/`, `net9.0`) added to `backend/AIX.sln` under the `src` solution folder. **No** `AIX.Documents`/`AIX.Metadata`/`AIX.Search` domain references and **no** `AIX.SharedKernel` — contract-level primitives only (`Guid`, `string`/`string?`, `int?`, read-only collections).
- Immutable `SearchDocument` projection: `DocumentId`, `DocumentTypeId`, `DocumentTypeVersionId` (version-aware), `State`, optional `DocumentTypeCode`/`VersionNumber`/`SchemaBindingKey`, `StandaloneValues` (keyword-code-keyed), and `GroupValues` (list of `SearchDocumentGroupValueInstance`). Collections exposed as truly read-only `ReadOnlyDictionary`/`ReadOnlyCollection` wrappers over defensive copies (cannot be mutated via caller input or via a cast to `IDictionary`/`IList`); owns its own field shape (no embedding/re-export of other BCs' contract types); exposes no behavior, ports, query, or matching logic.
- Supporting `SearchDocumentGroupValueInstance` record: `GroupCode`, optional `InstanceKey`, keyword-code-keyed `Values` (defensive copy) — mirrors `CapturedMetadataGroupInstance` shape without referencing it.
- New **`AIX.Search.Contracts.Tests`** project added to `backend/AIX.sln` (references `AIX.Search.Contracts` + `AIX.Documents.Contracts` for the regression assertion). Tests: forbidden-reference, no-behavioral-ports, projection immutability (mutating caller inputs does not change the projection), cast-mutation rejection (exposed collections throw when mutated via a cast), and `AIX.Documents.Contracts` zero-reference surface unchanged / not reverse-coupled to `AIX.Search`.
- Boundaries preserved: `AIX.Documents` production still does not reference `AIX.Metadata`; `AIX.Documents.Contracts` unchanged and passive. **Local verification confirmed (2026-06-20):** `dotnet build AIX.sln` succeeded and `dotnet test AIX.sln --verbosity normal` reported full solution **227 passed / 0 failed**; `openspec validate slice-022-search-bc-scaffold-projection-contract` passed and `openspec validate` passed (**5 passed / 0 failed**). **Done — synced, archived, and committed.**

## Slice 020 summary (complete)

- `Document.Complete` signature changed to `Complete(ICaptureMetadataValidator validator, IClock clock)`; null-checks both. The `AlreadyComplete` guard runs **first** (validator not invoked / readiness not evaluated on a Complete document).
- On a Draft, `DocumentCaptureReadiness.Evaluate(this, validator)` is called; not-ready returns `Result.Failure(readiness.Reasons[0])` (deterministic first reason) with **no state change and no `DocumentCompleted` event**. Only a capture-ready Draft transitions to Complete and emits `DocumentCompleted` (prior events preserved).
- Readiness rules, `CaptureReadinessResult`, `DocumentErrors`, `AttachFile`, and `SetCapturedMetadata` unchanged (reuse only); post-Complete immutability (`CannotModifyWhenComplete`) preserved.
- Test helpers updated across `CompleteDocumentTests` / `AttachDocumentFileTests` / `CaptureDocumentMetadataTests` / `CaptureMetadataValidationTests` to build capture-ready documents and pass a validator; **10 completion-enforcement scenarios** added. `CaptureValidationContext` now exposes `CreateCaptureReadyDocument` / `SetValidMetadata` / `AttachPrimaryFile` / `AttachSupportingFile` helpers.
- No new project references; no `AIX.Documents` → `AIX.Metadata` production reference (verified: references only `AIX.Documents.Contracts` + `AIX.SharedKernel`); `AIX.Documents.Contracts` unchanged.
- **Validation (local):** `dotnet build AIX.sln` passed; `AIX.Documents.Tests` **59 passed / 0 failed**; full solution **218 passed / 0 failed**.

## Slice 019 summary (complete)

- Pure `DocumentCaptureReadiness.Evaluate(Document, ICaptureMetadataValidator)` policy (static class in **`AIX.Documents.Domain`**) returning new `CaptureReadinessResult` (`IsReady` + `IReadOnlyList<Error> Reasons`, with `Ready()` / `NotReady(params Error[])` factories; empty `Reasons` when ready).
- Readiness rules over in-memory state: captured metadata present (else `MetadataRequired`); else re-validated through the slice-018 port (invalid → `MetadataInvalid`); primary file attached (else `PrimaryFileRequired`). Reasons collected deterministically (metadata reason before primary-file reason); no early return.
- **Pure evaluation** — no aggregate mutation, no domain events; `Document.Complete` / `AttachFile` / `SetCapturedMetadata` unchanged from the slice-018 baseline (enforcement deferred to slice 020).
- New `DocumentErrors`: `MetadataRequired` (`Documents.Capture.MetadataRequired`), `MetadataInvalid` (`Documents.Capture.MetadataInvalid`), `PrimaryFileRequired` (`Documents.Capture.PrimaryFileRequired`).
- **8 readiness scenarios** added to `AIX.Documents.Tests` (ready, metadata missing/invalid, primary missing, only-supporting, no-files, deterministic-order, no-mutation), reusing `CaptureValidationContext` / `MetadataDelegatingCaptureMetadataValidator` plus a local failing-validator stub. No new project references; no `AIX.Documents` → `AIX.Metadata` production reference; `AIX.Documents.Contracts` unchanged.

## Slice 018 summary (complete)

- `ICaptureMetadataValidator` behavioral port defined in **`AIX.Documents.Domain`** (not in Contracts) — `Validate(DocumentTypeId, DocumentTypeVersionId, CapturedMetadataPayload)` → `CaptureValidationResult`.
- `SetCapturedMetadata(payload, validator, clock)` now **validates before storing** and returns `CaptureMetadataSetResult` (`Success` / `ValidationFailure` with multiple errors / `DomainFailure`).
- Complete guard runs **before** the validator (Complete documents never invoke validation); invalid payloads are rejected without mutating metadata or emitting events.
- All keyword/schema rules delegated to Metadata via a **test-only** adapter (`MetadataDelegatingCaptureMetadataValidator` → `DocumentType.ValidateMetadataAgainstVersion`); no `AIX.Documents` → `AIX.Metadata` production reference, no keyword logic duplicated in Documents.
- `AIX.Documents.Tests` now references `AIX.Metadata` (test adapter only); `AlwaysValidCaptureMetadataValidator` stub covers slice-017 regression tests.

## Blockers

- **None known**

## Deferred work (do not pull forward without a slice)

- PrimeNG 21 installation
- Avalon theme setup
- Persistence / repositories
- HTTP APIs and controllers beyond skeleton
- EF Core
- UI workflows and feature screens
- MediatR / application-handler pipeline
- Runtime search (execution path) — **must not be exposed before Security exists**
- Search matching/scoring/ranking/evaluation — **slice-026 stays deferred / optional**
- slice-021 capture context contract — deferred / optional
- A duplicate `AIX.Security` project — the existing placeholder must be extended, not duplicated
- `AIX.Security.Contracts` — not added unless a concrete cross-BC consumer is justified and approved
