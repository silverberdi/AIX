# Current Execution State

Last updated: 2026-07-04 (**Wave 7 in progress — slice-037 synced/archived/committed (commit 76bf3a6); slice-038 synced/archived pending commit.** Wave 6 complete and CLOSED. **`AIX.Operational`** extended with widget definition model; references **`AIX.SharedKernel` only**; no `AIX.Operational.Contracts`. Full solution **595 passed / 0 failed**; `AIX.Operational.Tests` **79 passed / 0 failed**; post-archive OpenSpec **20 passed / 0 failed** (no active change). Canonical spec at `openspec/specs/operational-widget-definition-model/spec.md`. Archived change at `openspec/changes/archive/2026-07-04-slice-038-operational-widget-definition-model/`. slice-021 + slice-026 deferred). **Current focus:** slice-038 pending commit — do not start slice-039 until slice-038 is closed. Refresh after each slice completes or health changes.

## Wave 6 progress (complete and CLOSED — reviewed)

| Slice | Status |
|-------|--------|
| slice-032-governance-policy-registry-foundation | **Done** (synced/archived/committed; commit 6d86ec7) |
| slice-033-retention-policy-definitions | **Done** (synced/archived/committed; commit 9d9d37e) |
| slice-034-audit-event-model | **Done** (synced/archived/committed; commit e78ffa2) |
| slice-035-document-type-governance-scope-binding | **Done** (synced/archived/committed; commit 3fe3097) |
| slice-036-governance-application-ports | **Done** (synced/archived/committed; commit 4056277) — **last Wave 6 slice** |
| **Wave 6 Governance MVP Review** | **Done** — `docs/reviews/wave-6-governance-mvp-review.md` (commit 2d62e1e) |

**Wave 6 = Governance MVP** (`ai/planning/wave-6-governance-mvp.md`) — **complete and CLOSED**. Extends the **existing** `backend/src/AIX.Governance/` placeholder — do **not** duplicate it; **no `AIX.Governance.Contracts`**. `AIX.Governance` references **`AIX.SharedKernel` only** (no cross-BC domain or contract references). slice-032 delivers the pure declarative policy registry; slice-033 adds retention policy definition details; slice-034 adds the pure audit event model (`GovernanceAuditEvent` + supporting types); slice-035 adds document-type governance scope binding (`GovernanceScopeBinding` + opaque `GovernanceScopeReference`); slice-036 adds application ports (`IGovernancePolicyResolver`, `IGovernanceAuditEventRecorder`, `EmptyGovernancePolicyResolver`, `NoOpGovernanceAuditEventRecorder`). No execution, persistence, APIs, messaging, or tier movement in these slices. **slice-036 is the last Wave 6 slice.** **Post-Wave 6 cleanup complete and CLOSED** (`docs/reviews/post-wave-6-technical-debt-review.md`, commit 126084d). **Wave 7 is in progress** — see Wave 7 progress below. slice-021 + slice-026 remain deferred.

## Wave 7 progress (IN PROGRESS — slice-037 synced/archived/committed)

| Slice | Status |
|-------|--------|
| slice-037-operational-workspace-model | **Done** (synced/archived/committed; commit 76bf3a6) |
| slice-038-operational-widget-definition-model | **Synced/archived** (pending commit) |
| slice-039-operational-queue-model | **Planned** — do not start |
| slice-040-bulk-operation-intent-model | **Planned** |
| slice-041-operational-ux-application-ports | **Optional / Planned last** |

**Wave 7 = Operational UX Foundation** (`ai/planning/wave-7-operational-ux-foundation.md`, commit a8bba93) — **in progress.** Domain/application-first foundation wave — **not UI/runtime implementation.** **`AIX.Operational`** bounded context **created** by slice-037 and **extended** by slice-038 (`backend/src/AIX.Operational/`, references **`AIX.SharedKernel` only**; no `AIX.Operational.Contracts`). Pure domain: workspace types (slice-037) plus widget definition types (slice-038): `OperationalWidgetDefinition`, `OperationalWidgetId`, `OperationalWidgetTitle`, `OperationalWidgetType`, opaque `OperationalWidgetConfiguration`, extended `OperationalErrors`. Tests: `AIX.Operational.Tests` (**79 passed / 0 failed**). slice-037 canonical spec: `openspec/specs/operational-workspace-model/spec.md`. slice-038 canonical spec: `openspec/specs/operational-widget-definition-model/spec.md`. slice-038 archived at `openspec/changes/archive/2026-07-04-slice-038-operational-widget-definition-model/` (no active change). Slices 039–041 **planned only** — no implementation without approved OpenSpec proposal. slice-041 optional/last. Explicitly excluded: persistence, EF Core, APIs, MediatR, DI, Infrastructure, UI, runtime execution, runtime search, matching/scoring/ranking/evaluation, background jobs, queue processors, event bus/outbox, governance runtime, retention execution, audit persistence, cross-BC domain references. slice-021 and slice-026 remain **Deferred / Optional**. Runtime search blocked until explicitly planned.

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

## Wave 5 progress (CLOSED)

| Slice | Status |
|-------|--------|
| slice-027-security-principal-model | **Done** (synced/archived/committed) |
| slice-028-tenant-workspace-boundary | **Done** (synced/archived/committed) |
| slice-029-authorization-policy-foundation | **Done** (synced/archived/committed) |
| slice-030-search-discoverability-policy | **Done** (synced/archived/committed) |
| slice-031-runtime-authorization-boundary | **Done** (synced/archived/committed) — **last Wave 5 slice; narrowed** to the authorization-evaluation seam |

**Wave 5 = Security / Runtime Foundation** (roadmap anchor **Authorization MVP**) — **complete and CLOSED**; slices 027–031 are **synced, archived, and committed** and the working tree is clean. Planning doc: `ai/planning/wave-5-security-runtime-foundation.md`. **Runtime search must not be exposed before Security exists** (it remains blocked until explicitly planned). slice-027 (principal model), slice-028 (tenant/workspace boundary), slice-029 (authorization policy foundation), slice-030 (search discoverability policy), and slice-031 (runtime authorization boundary) **extended** the existing `backend/src/AIX.Security/` project — do **not** create a duplicate `AIX.Security` project, and do **not** add `AIX.Security.Contracts` unless a concrete cross-BC consumer is justified and approved. slice-030 added the only contract-only cross-BC reference (`AIX.Security` → `AIX.Search.Contracts`, passive/read-only); slice-031 added **no new reference** and introduced the first `AIX.Security.Application` layer (port + pure deny-by-default evaluator). **slice-031 was narrowed** to the authorization-evaluation seam: the current-principal accessor and search-discoverability *filter* ports (and all runtime adapters) are **deferred**. **slice-031 is the last Wave 5 slice.** Future work should begin from the next planned wave/slice (not ad-hoc implementation). slice-021 + slice-026 remain deferred / optional and are not pulled forward.

## Backend health

| Check | Status |
|-------|--------|
| .NET 9 solution (`backend/AIX.sln`) | Builds |
| Full solution tests | **550 passed / 0 failed** — slice-037 adds `AIX.Operational.Tests` (34 tests). OpenSpec **19 passed / 0 failed** (no active change) |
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
| `AIX.Security` (domain + application) | Builds — slice-027 security principal model (`Domain/`: `PrincipalId`, `PrincipalType`, `SecurityErrors`, `SecurityPrincipal`) + slice-028 tenant/workspace boundary (`Domain/`: `TenantId`, `WorkspaceId`, `AccessContext`) + slice-029 authorization decision surface (`Domain/`: `AuthorizationAction`, `AuthorizationResource`, `AuthorizationDecision`) + slice-030 search discoverability policy (`Domain/`: `SearchDiscoverabilityPolicy`; `SecurityErrors` extended with `SearchDocumentNotDiscoverable`) + slice-031 runtime authorization boundary (`Domain/`: `AuthorizationRequest`; new `Application/`: `IAuthorizationEvaluator` port + pure `DenyByDefaultAuthorizationEvaluator`); references **`AIX.SharedKernel` + `AIX.Search.Contracts` only** (the slice-030 contract-only bridge; slice-031 added **no** new reference; no `AIX.Search` domain / Documents / Metadata refs); no new project; the only application port is `IAuthorizationEvaluator` (no current-principal-accessor / discoverability-filter port — deferred) |
| `AIX.Security.Tests` | slice-027 tests (`PrincipalIdTests`, `SecurityPrincipalTests`, `SecurityBoundaryTests`) + slice-028 tests (`TenantIdTests`, `WorkspaceIdTests`, `AccessContextTests`) + slice-029 tests (`AuthorizationActionTests`, `AuthorizationResourceTests`, `AuthorizationDecisionTests`, `AuthorizationSurfaceTests`) + slice-030 tests (`SearchDiscoverabilityPolicyTests`) + slice-031 tests (`AuthorizationRequestTests`, `DenyByDefaultAuthorizationEvaluatorTests`; `AuthorizationSurfaceTests` reframed for the `IAuthorizationEvaluator` port surface; `SecurityBoundaryTests` extended for the new `Domain`/`Application` types; one obsolete "no `Authorization` interface" clause dropped from `SearchDiscoverabilityPolicyTests`); test-only `AIX.Search.Contracts` reference (slice-030); `SecurityPlaceholderTests` retained — **passing** in full-solution run (`AIX.Security.Tests` = 82) |
| `AIX.Governance` (domain + application) | Builds — slices 032–036: policy registry, retention definitions, audit event model, scope binding (`Domain/`), and application ports (`Application/`: `IGovernancePolicyResolver`, `EmptyGovernancePolicyResolver`, `IGovernanceAuditEventRecorder`, `NoOpGovernanceAuditEventRecorder`); references **`AIX.SharedKernel` only** (no cross-BC domain or contract references) |
| `AIX.Governance.Tests` | slices 032–036 tests — **passing** in full-solution run (`AIX.Governance.Tests` = 116) |
| `AIX.Operational` (domain only) | Builds — slice-037: pure operational workspace model (`Domain/`: `OperationalWorkspace`, `OperationalWorkspaceId`, `OperationalWorkspaceName`, `OperationalWorkspacePurpose`, `OperationalWorkspaceScope`, `OperationalErrors`); references **`AIX.SharedKernel` only**; no `Application/`/`Infrastructure/`/`Contracts/`; no cross-BC references |
| `AIX.Operational.Tests` | slice-037 tests — **34 passed / 0 failed** (`OperationalWorkspaceIdTests`, value-object tests, `OperationalWorkspaceTests`, `OperationalBoundaryTests`); references `AIX.Operational` + test packages only |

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

Wave 7 — Operational UX Foundation is **in progress**. slice-037 — operational workspace model — is **Done — synced/archived/committed (commit 76bf3a6)**. **`AIX.Operational`** created with pure domain model; references **`AIX.SharedKernel` only**; no `AIX.Operational.Contracts`. slice-038 — operational widget definition model — is **Synced/archived — pending commit**. Canonical specs at `openspec/specs/operational-workspace-model/spec.md` and `openspec/specs/operational-widget-definition-model/spec.md`. Archived change at `openspec/changes/archive/2026-07-04-slice-038-operational-widget-definition-model/`. **Verified:** full solution **595 passed / 0 failed**; `AIX.Operational.Tests` **79 passed / 0 failed**; post-archive `openspec validate --all` **20 passed / 0 failed** (no active change).

**Next:** git commit for slice-038. Do not start slice-039 until slice-038 is committed. No `/opsx:apply` for slice-039 yet.

slice-021 and slice-026 remain **Deferred / Optional**; runtime search stays blocked until explicitly planned. No persistence, APIs, UI, or runtime execution in Wave 7 domain slices.

**Wave 5 complete and CLOSED — Security / Runtime Foundation (Authorization MVP).** All five slices (027–031) are **Done — synced, archived, and committed**. **slice-031 — runtime authorization boundary** is the **last** Wave 5 slice. It was **deliberately narrowed** to the single **authorization-evaluation seam**: a pure `AuthorizationRequest` value object in `Domain/` (composes the slice-028 `AccessContext` + slice-029 `AuthorizationAction` + `AuthorizationResource`), an `IAuthorizationEvaluator` application port in a new `Application/` folder (`AuthorizationDecision Evaluate(AuthorizationRequest)`), and one pure, deterministic `DenyByDefaultAuthorizationEvaluator` that denies **every** request with the existing `SecurityErrors.AuthorizationDenied` (deny-by-default, never fail-open). **No new production reference** (`AIX.Security` stays **`AIX.SharedKernel` + `AIX.Search.Contracts` only**); no new project; no `Infrastructure/`/`Contracts/`/`Events/`/DI/transport; no bridge to `SearchDiscoverabilityPolicy`. The **current-principal accessor** and **search-discoverability filter** ports (and all runtime adapters/host/transport/DI wiring) are **deferred**. Verification (2026-06-30): full solution **401 passed / 0 failed**; `openspec validate --all` **13 passed / 0 failed**. Wave 4 Search MVP Domain Foundation remains fully **CLOSED** (slices 022–025 Done/synced/archived/committed; Wave 4 Domain Review PASS). **Do NOT create a duplicate `AIX.Security` project; do NOT add `AIX.Security.Contracts` unless a concrete cross-BC consumer is justified and approved.** See `ai/tasks/current-task.md`.

## Slice 031 summary (Done — synced/archived/committed)

- Pure **runtime authorization boundary** added to the **existing** `AIX.Security` assembly. **Deliberately narrowed** from the Wave 5 planning sketch (three ports + fakes) to the single **authorization-evaluation seam**; the current-principal accessor and the search-discoverability *filter* port (and all runtime adapters) are **deferred** to a later, explicitly-approved slice/wave. **No new production reference** — `AIX.Security` stays **`AIX.SharedKernel` + `AIX.Search.Contracts` only`** (no `AIX.Search` domain / Documents / Metadata refs); no new project (no duplicate `AIX.Security`/`AIX.Security.Domain`/`AIX.Security.Contracts`); no `Infrastructure/`/`Contracts/`/`Events/`; no DI/transport/host.
- `AuthorizationRequest : ValueObject` (`Domain/`, namespace `AIX.Security.Domain`) — read-only `Context` (`AccessContext`) / `Action` (`AuthorizationAction`) / `Resource` (`AuthorizationResource`); static `Create(AccessContext, AuthorizationAction, AuthorizationResource)` with `ArgumentNullException.ThrowIfNull` per part (programming error); value equality over the three components. Mirrors `AuthorizationDecision`'s shape (request in → decision out); composes the existing parts **without modifying them**; no new structural validation, no `Result`, no new `SecurityErrors` entry.
- `IAuthorizationEvaluator` (new `Application/` folder, namespace `AIX.Security.Application`) — single pure method `AuthorizationDecision Evaluate(AuthorizationRequest request)`. The boundary **contract** is separated from policy **computation**; future evaluators (RBAC, policy-backed) plug in behind the same port. No `Authenticate`/`Resolve`/`Role`/`Permission`/`Claim`/`Save`/`Load`/`Persist`/`Repository`/`Store`/`Search`/`Criteria`/`Rank`/`Score`/`Page`/`Filter` member; no HTTP/middleware/DI/transport concern.
- `DenyByDefaultAuthorizationEvaluator : IAuthorizationEvaluator` (`Application/`) — `public sealed class`, stateless, no ctor deps. `Evaluate` `ArgumentNullException.ThrowIfNull`s the request and returns `AuthorizationDecision.Deny(request.Context, request.Action, request.Resource, SecurityErrors.AuthorizationDenied)` for **every** request (deny-by-default, never fail-open). Reuses the **existing** `SecurityErrors.AuthorizationDenied` (no new error). Pure/deterministic — no I/O, no repository/DB/cache/index/external access, no role/permission/claims storage or transformation, no authentication, no tenant/workspace resolution, no existence checks, no `SearchCriteria`/match/rank/score/page/filter, no `IClock`/timestamps/events; **does not call/wrap/bridge `SearchDiscoverabilityPolicy`**.
- Tests added/updated in the **existing** `backend/tests/AIX.Security.Tests` (no new project reference): `AuthorizationRequestTests` (carries the three parts; equal parts → equal, any differing part → unequal; null context/action/resource throw), `DenyByDefaultAuthorizationEvaluatorTests` (always denies with `SecurityErrors.AuthorizationDenied` carrying the request's context/action/resource; never allows; null request throws; equal requests → equal decisions; stateless — fresh instance behaves identically, no ctor deps/fields). `AuthorizationSurfaceTests` **reframed**: `the_authorization_evaluator_is_the_only_authorization_port` (the only `*Authorization*`/`*Policy*` interface is `IAuthorizationEvaluator`), `authorization_evaluator_port_exposes_only_evaluate_request_to_decision` (single `Evaluate(AuthorizationRequest) → AuthorizationDecision`, no `SearchCriteria`/`SearchDocument` param), `authorization_evaluator_port_exposes_no_forbidden_member`; the `AuthorizationAction`/`AuthorizationResource`/`AuthorizationDecision` surface assertions unchanged. `SecurityBoundaryTests` **extended** — `AuthorizationRequest` added to the `AIX.Security.Domain` assertion; a new `the_authorization_seam_lives_in_the_security_application_layer` asserts `IAuthorizationEvaluator`/`DenyByDefaultAuthorizationEvaluator` live in `AIX.Security` under `AIX.Security.Application`. One assertion in `SearchDiscoverabilityPolicyTests` dropped its now-obsolete "no `Authorization` interface in the assembly" clause (kept Discoverability/Filter/Policy guards); that invariant is now owned by the reframed `AuthorizationSurfaceTests`. `SearchDiscoverabilityPolicy` production type and its other tests unchanged.
- **Verification status (confirmed 2026-06-30):** full `dotnet restore/build/test AIX.sln` — **Build succeeded; full solution tests 401 passed / 0 failed**; `openspec validate slice-031-runtime-authorization-boundary` passed and `openspec validate --all` passed (**13 passed / 0 failed**). **No new production reference; no new project; only application port is `IAuthorizationEvaluator`; current-principal-accessor & discoverability-filter ports and runtime adapters deferred; `SearchDiscoverabilityPolicy`/`AuthorizationDecision`/`AccessContext`/`AuthorizationAction`/`AuthorizationResource`/`SecurityErrors` and Search/Documents/Metadata unchanged.** (Baseline after slice-030 was 386 passed; slice-031 adds `AIX.Security.Tests` request/evaluator/surface tests — `AIX.Security.Tests` = 82.) **Done — synced, archived, and committed.**

**Wave 5 planning decision (2026-06-26):** Wave 5 = **Security / Runtime Foundation**, roadmap anchor **Authorization MVP** ("secure multi-user operation"). **Domain/application-first**: extend the existing **`AIX.Security`** BC with pure principal/tenant/authorization/discoverability concepts + runtime ports (interfaces only). **No** APIs, EF Core, persistence, UI, MediatR, runtime search, or matching/evaluation; **slice-026 stays deferred**; no cross-BC domain references (slice-030 reads the passive `AIX.Search.Contracts.SearchDocument` only); contracts stay passive; **no duplicate `AIX.Security` project**; **no `AIX.Security.Contracts`** unless a concrete cross-BC consumer is justified and approved. **Runtime search must not be exposed before Security exists.** Candidate slices **027–031** (recommended order 027 → 028 → 029 → 030 → 031) noted in `ai/backlog/mvp/index.md`; slice files **not yet authored**. Details: `ai/planning/wave-5-security-runtime-foundation.md`.

## Slice 030 summary (Done — synced/archived/committed)

- Pure **search discoverability policy** added to the **existing** `AIX.Security` domain assembly (`backend/src/AIX.Security/Domain/`) with **one** new production reference — the first explicit, approved **contract-only Security↔Search bridge**: `AIX.Security` → `AIX.Search.Contracts` (passive, read-only). `AIX.Security` now references **`AIX.SharedKernel` + `AIX.Search.Contracts` only**; still **no** `AIX.Search` (domain), `AIX.Documents`/`AIX.Documents.Contracts`, `AIX.Metadata`/`AIX.Metadata.Contracts`. No duplicate `AIX.Security`/`AIX.Security.Domain`/`AIX.Security.Contracts` project; no `Contracts/`/`Infrastructure/`/`Events/`; **no application port/discoverability-filter interface** (deferred to slice-031).
- `SearchDiscoverabilityPolicy` — `public static class` exposing a single pure `AuthorizationDecision Evaluate(AccessContext context, AIX.Search.Contracts.SearchDocument document)`. `ArgumentNullException.ThrowIfNull` on both inputs (programming errors). Builds the canonical discoverability `AuthorizationAction` `search.discover` (via slice-029 `AuthorizationAction.Create`, success unwrapped) and an `AuthorizationResource` via `AuthorizationResource.Create("search.document", document.DocumentId.ToString("D"))` — **opaque strings** only, no cross-BC identity domain type.
- **Structural discoverability gate** (pure/deterministic, over data that exists today): non-empty lifecycle `State` → `AuthorizationDecision.Allow(context, action, resource)` (no denial reason); null/empty/whitespace `State` → explicit `AuthorizationDecision.Deny(context, action, resource, SecurityErrors.SearchDocumentNotDiscoverable)` (deny-with-reason, never a silent omission). The supplied `context` is carried onto the decision. No hard-coded `AIX.Search` lifecycle vocabulary value (e.g. `"Completed"`). **Semantic visibility** (tenant/workspace isolation, role/permission-based visibility) explicitly **deferred** until the projection/runtime carries that data.
- `SecurityErrors` **extended** with `SearchDocumentNotDiscoverable` (`Security.Search.Document.NotDiscoverable`, "Search document is not discoverable for the access context."); no other context's `*Errors` catalog touched.
- **Discoverability only, pure** — not general authorization, not search matching: no `SearchCriteria` inspection/parsing/evaluation; no ranking/scoring/paging/search execution; no repository/index/DB/cache/external access; no role/permission/claims storage or transformation; no authentication; no tenant/workspace resolution; no existence checks; no `IClock`/timestamps/domain events; no port/interface; **no mutation** of the `SearchDocument` (it stays passive; the contract is not reverse-coupled). Deterministic — equal inputs produce equal decisions.
- Tests added to the **existing** `backend/tests/AIX.Security.Tests` (no new project; a **test-only** `AIX.Search.Contracts` reference added so tests can build `SearchDocument` inputs): `SearchDiscoverabilityPolicyTests` (allow with no reason carrying context/`search.discover`/`search.document` resource = document id text; deny with `SearchDocumentNotDiscoverable` for null/empty/whitespace state; explicit-deny-not-null; null context/document throw; equal inputs → equal decisions; projection not mutated; surface/no-leak — only `Evaluate`, params exactly `(AccessContext, SearchDocument)` with no `SearchCriteria`, no match/score/rank/page/criteria/repository/index/store/persist member, no discoverability-filter/port interface in the assembly, references `AIX.Search.Contracts` and not `AIX.Search`). `SecurityBoundaryTests` **extended** to include `SearchDiscoverabilityPolicy` in the assembly/namespace assertion and the reference test **renamed** to `security_references_sharedkernel_and_search_contracts_only` (requires `AIX.SharedKernel` + `AIX.Search.Contracts`; forbids `AIX.Search`/`AIX.Documents`/`AIX.Documents.Contracts`/`AIX.Metadata`/`AIX.Metadata.Contracts`).
- **Verification status (confirmed 2026-06-29):** full `dotnet restore/build/test AIX.sln` — **Build succeeded; full solution tests 386 passed / 0 failed**; `openspec validate slice-030-search-discoverability-policy` passed and `openspec validate --all` passed (**12 passed / 0 failed**). **One contract-only production reference added (`AIX.Security` → `AIX.Search.Contracts`); no application port/discoverability-filter interface introduced; `AIX.Search`/`AIX.Search.Contracts`/`SearchDocument`/`SearchCriteria`/`SearchProjectionBuilder`/`SavedSearch`, `AIX.Documents`, `AIX.Metadata` unchanged and not reverse-coupled.** **Done — synced, archived, and committed.**

## Slice 029 summary (Done — synced/archived/committed)

- Pure **authorization decision surface** added to the **existing** `AIX.Security` domain assembly (`backend/src/AIX.Security/Domain/`) with **no new project references** — `AIX.Security` still references **`AIX.SharedKernel` only** (no `AIX.Documents`/`AIX.Documents.Contracts`/`AIX.Metadata`/`AIX.Metadata.Contracts`/`AIX.Search`/`AIX.Search.Contracts`). No duplicate `AIX.Security`, `AIX.Security.Domain`, or `AIX.Security.Contracts` project; no `Contracts/`, no `Infrastructure/`, no `Events/`; **no application port/policy interface** (deferred to slice-031).
- `AuthorizationAction : ValueObject` — private ctor + read-only `Code` (`string`); static `Result<AuthorizationAction> Create(string code)` validates structural well-formedness only (trims; rejects null/empty/whitespace → `SecurityErrors.AuthorizationActionRequired`). Equality via `GetEqualityComponents` over the normalized `Code`. The action vocabulary is **open** (no enum of actions/roles/permissions).
- `AuthorizationResource : ValueObject` — private ctor + read-only `ResourceType` (`string`) and `ResourceId` (`string`, opaque reference); static `Result<AuthorizationResource> Create(string resourceType, string resourceId)` trims both and rejects blank type → `AuthorizationResourceTypeRequired`, blank reference → `AuthorizationResourceIdRequired`. `ResourceId` is treated as **opaque** — not parsed/interpreted and **not coupled** to any other BC's identity type (`DocumentId`/`SavedSearchId`/etc.). Equality over `(ResourceType, ResourceId)`.
- `AuthorizationDecision : ValueObject` — private ctor + read-only `Context` (`AccessContext`), `Action` (`AuthorizationAction`), `Resource` (`AuthorizationResource`), `IsAllowed` (`bool`), `DenialReason` (`Error?`); composes the slice-028 `AccessContext` **without modifying it**. Two explicit factories over already-valid parts: `Allow(context, action, resource)` → `IsAllowed == true`, `DenialReason == null`; `Deny(context, action, resource, Error reason)` → `IsAllowed == false`, `DenialReason == reason`. `ArgumentNullException.ThrowIfNull` for null context/action/resource (programming errors); a default/empty `Error` (empty `Code`) passed to `Deny` throws. The `Allow`/`Deny` pair makes "allowed-with-reason"/"denied-without-reason" unrepresentable. Equality over `(Context, Action, Resource, IsAllowed, DenialReason)`.
- `SecurityErrors` **extended** (not replaced) with `AuthorizationActionRequired` (`Security.Authorization.Action.Required`), `AuthorizationResourceTypeRequired` (`Security.Authorization.Resource.Type.Required`), `AuthorizationResourceIdRequired` (`Security.Authorization.Resource.Id.Required`), and a default denial reason `AuthorizationDenied` (`Security.Authorization.Denied`), following the `Context.Concept.Field.Problem` style. No other context's `*Errors` catalog touched.
- **Decision surface only, pure and deterministic** — no logic that decides allow vs. deny; no rule/policy engine, DSL, OPA/Casbin, or RBAC evaluation; no application port or policy interface (`IAuthorizationPolicy`, deferred to slice-031); no role/permission storage or lookup; no claims transformation; no authentication/tokens/claims/credentials; no tenant/workspace resolution; no existence checks; no `IClock`/timestamps/domain events (nothing under `Events/`); no persistence/I/O/search/discoverability. Equal inputs produce equal value objects.
- Tests added to the **existing** `backend/tests/AIX.Security.Tests` (no new project): `AuthorizationActionTests` (valid succeeds/carries code; null/empty/whitespace→`AuthorizationActionRequired`; trims; value equality), `AuthorizationResourceTests` (valid type+reference succeeds/carries each; blank type→`AuthorizationResourceTypeRequired`; blank reference→`AuthorizationResourceIdRequired`; trims both; value equality), `AuthorizationDecisionTests` (`Allow` allowed/no reason and carries parts; `Deny` denied/carries reason and parts; null context/action/resource throws; `Deny` with default `Error` throws; equal inputs equal by value), and `AuthorizationSurfaceTests` (public properties are exactly the declared members; no `Evaluate`/policy/rule/role/permission/claim/persistence/search members; no authorization/policy interface in the assembly). `SecurityBoundaryTests` **extended** to include `AuthorizationAction`/`AuthorizationResource`/`AuthorizationDecision` in its assembly/namespace assertions (still `AIX.Security` / `AIX.Security.Domain`, references `AIX.SharedKernel` only).
- **Verification status (confirmed 2026-06-29):** full `dotnet build/test AIX.sln` — **Build succeeded; full solution tests 372 passed / 0 failed**; `openspec validate slice-029-authorization-policy-foundation` passed and `openspec validate --all` passed (**11 passed / 0 failed**). **No project references changed; no application port/policy interface introduced.** **Done — synced, archived, and committed.**

## Slice 028 summary (Done — synced/archived/committed)

- Pure **tenant/workspace isolation boundary** added to the **existing** `AIX.Security` domain assembly (`backend/src/AIX.Security/Domain/`) with **no new project references** — `AIX.Security` still references **`AIX.SharedKernel` only** (no `AIX.Documents`/`AIX.Documents.Contracts`/`AIX.Metadata`/`AIX.Metadata.Contracts`/`AIX.Search`/`AIX.Search.Contracts`). No duplicate `AIX.Security`, `AIX.Security.Domain`, or `AIX.Security.Contracts` project; no `Contracts/`, no `Infrastructure/`, no `Events/`.
- `TenantId` — `sealed record TenantId(Guid Value) : StronglyTypedId<Guid>(Value)` with a static `New()`. `WorkspaceId` — `sealed record WorkspaceId(Guid Value) : StronglyTypedId<Guid>(Value)` with a static `New()`. Distinct strongly-typed records so the two are **not interchangeable** even though both wrap a `Guid`.
- `SecurityErrors` **extended** (not replaced) with `TenantIdRequired` (`Security.Tenant.Id.Required`) and `WorkspaceIdRequired` (`Security.Workspace.Id.Required`), following the `Context.Concept.Field.Problem` style. No other context's `*Errors` catalog touched. A null principal is treated as a thrown programming error (no `PrincipalRequired` field added).
- `AccessContext : ValueObject` — private ctor + read-only `Principal` (`SecurityPrincipal`), `TenantId`, `WorkspaceId`; composes the slice-027 `SecurityPrincipal` **without modifying it**. Value equality via `GetEqualityComponents` over principal + tenant + workspace. Static `Result<AccessContext> Create(SecurityPrincipal principal, TenantId tenantId, WorkspaceId workspaceId)` validates **structural well-formedness only**: rejects `Guid.Empty` tenant → `SecurityErrors.TenantIdRequired`, rejects `Guid.Empty` workspace → `SecurityErrors.WorkspaceIdRequired`; `ArgumentNullException.ThrowIfNull` for a genuinely null principal/tenant/workspace reference (programming error). Returns the context on success.
- **Pure model** — represents *where* a principal acts, not *how* the boundary was determined: no tenant/workspace resolution from HTTP headers/hostnames/subdomains/claims/tokens/config; no authorization/roles/permissions/policy/allow-deny decision; no provisioning/registry/settings/billing/quotas; no authentication/tokens/claims/credentials; no `IClock`/timestamps/domain events; no persistence/I/O/existence checks/search/discoverability. These concerns are deferred to slices 029 (authorization), 030 (search discoverability), 031 (runtime ports).
- Tests added to the **existing** `backend/tests/AIX.Security.Tests` (no new project): `TenantIdTests` (`New()` non-empty/distinct, value equality, `TenantId`≠`WorkspaceId` types), `WorkspaceIdTests` (`New()` non-empty/distinct, value equality), `AccessContextTests` (factory validation: valid succeeds and carries each; `Guid.Empty` tenant→`TenantIdRequired`; `Guid.Empty` workspace→`WorkspaceIdRequired`; null principal throws; surface-only no-decision/no-resolution regression — public members are exactly `Principal`/`TenantId`/`WorkspaceId` with no authorize/resolve/exists/search members). `SecurityBoundaryTests` **extended** to include `TenantId`/`WorkspaceId`/`AccessContext` in its assembly/namespace assertions (still `AIX.Security` / `AIX.Security.Domain`, references `AIX.SharedKernel` only).
- **Verification status (confirmed 2026-06-29):** full `dotnet build/test AIX.sln` — **Build succeeded; full solution tests 344 passed / 0 failed**; `openspec validate slice-028-tenant-workspace-boundary` passed and `openspec validate --all` passed (**10 passed / 0 failed**). **No project references changed.** **Done — synced, archived, and committed.**

## Slice 027 summary (Done — synced/archived/committed)

- Pure **security principal model** added to the **existing** `AIX.Security` domain assembly (`backend/src/AIX.Security/Domain/`) with **no new project references** — `AIX.Security` still references **`AIX.SharedKernel` only** (no `AIX.Documents`/`AIX.Documents.Contracts`/`AIX.Metadata`/`AIX.Metadata.Contracts`/`AIX.Search`/`AIX.Search.Contracts`). No duplicate `AIX.Security`, `AIX.Security.Domain`, or `AIX.Security.Contracts` project was created.
- `PrincipalId` — `sealed record PrincipalId(Guid Value) : StronglyTypedId<Guid>(Value)` with a static `New()`, mirroring `DocumentId`/`SavedSearchId`.
- `PrincipalType` — enum with `User` and `Service` members; expresses actor **kind** only (no authentication-mechanism/provider semantics).
- `SecurityErrors` — dedicated static catalog: `PrincipalIdRequired` (`Security.Principal.Id.Required`), `PrincipalTypeUnknown` (`Security.Principal.Type.Unknown`), following the `SavedSearchErrors` style. No other context's `*Errors` catalog was extended.
- `SecurityPrincipal : Entity<PrincipalId>` — private ctor + read-only `Id` (`PrincipalId`) and `Type` (`PrincipalType`); static `Result<SecurityPrincipal> Create(PrincipalId id, PrincipalType type)` validates **structural well-formedness only**: rejects `Guid.Empty` identity with `SecurityErrors.PrincipalIdRequired`, rejects undefined `PrincipalType` (`!Enum.IsDefined`) with `SecurityErrors.PrincipalTypeUnknown`; `ArgumentNullException.ThrowIfNull` only for a genuinely null identity reference (programming error). Returns the principal on success.
- **Pure model** — represents only *who is acting*, not how they authenticated: no tokens/claims/passwords/credentials/JWT/OAuth/OIDC/identity-provider/session; no roles/permissions/claims-transformation/authorization; no tenant/workspace/access-context; no `IClock`/timestamps/domain events (nothing under `Events/`); no `Infrastructure/`/`Contracts/`/I/O/persistence/search/discoverability. Validation performs no existence check and no authentication. These concerns are deferred to later, explicitly-scoped slices (028 tenant/workspace, 029 authorization, 030 search discoverability, 031 runtime ports).
- Tests added to the **existing** `backend/tests/AIX.Security.Tests` (no new project): `PrincipalIdTests` (`New()` non-empty + distinct; `StronglyTypedId<Guid>` equality), `SecurityPrincipalTests` (factory validation: valid succeeds; `Guid.Empty`→`PrincipalIdRequired`; undefined `PrincipalType` cast→`PrincipalTypeUnknown`; null reference throws; `User` and `Service` principals each carry their type), and `SecurityBoundaryTests` (types live in `AIX.Security` assembly under `AIX.Security.Domain`; `AIX.Security` references `AIX.SharedKernel` only — no Documents/Metadata/Search refs). `SecurityPlaceholderTests` retained.
- **Verification status (confirmed 2026-06-28):** full `dotnet restore/build/test AIX.sln` — **Build succeeded; full solution tests 331 passed / 0 failed**; `openspec validate slice-027-security-principal-model` passed and `openspec validate` passed (**10 passed / 0 failed**). Delta specs **synced** to `openspec/specs/security-principal-model/spec.md`. **No project references changed.** **Done — synced, archived, and committed.**

## Slice 025 summary (Done — synced/archived/committed)

- Pure **Saved Search aggregate** added to the **existing** `AIX.Search` domain assembly (`backend/src/AIX.Search/Domain/`). **No new project references** — `AIX.Search` still references **`AIX.SharedKernel` + `AIX.Search.Contracts` only** (no `AIX.Documents`/`AIX.Documents.Contracts`/`AIX.Metadata`/`AIX.Metadata.Contracts` production refs).
- `SavedSearchId` — `sealed record SavedSearchId(Guid Value) : StronglyTypedId<Guid>(Value)` with a static `New()`, mirroring `DocumentId`.
- `SavedSearchErrors` — dedicated static catalog (`Search.SavedSearch.Name.Required`, `Search.SavedSearch.Name.TooLong`, `Search.SavedSearch.Description.TooLong`). `SearchCriteriaErrors`/`SearchProjectionErrors` left unchanged and slice-owned.
- `SavedSearch : Entity<SavedSearchId>` — private ctor + static `Result<SavedSearch> Create(string name, string? description, SearchCriteria criteria)`; read-only `Name` (`string`), `Description` (`string?`), `Criteria` (slice-023 `SearchCriteria` by composition); **no public setters**. `Create` validates well-formedness only: name required/non-whitespace/trimmed/≤`MaxNameLength` (200); description optional, trimmed, whitespace-only normalized to `null`, ≤`MaxDescriptionLength` (1000); `ArgumentNullException.ThrowIfNull` for null `SearchCriteria` (programming error); accepts `SearchCriteria.Empty`.
- Invariant-guarded mutators returning `Result`: `Rename(string newName)`, `Revise(SearchCriteria newCriteria)` (null-guard, accepts `Empty`), `Describe(string? newDescription)`. Each re-applies the construction rules and **leaves the aggregate unchanged on failure**. Pure — no I/O, no clock/timestamps, no domain events, no ownership/tenant/permissions, no matching/scoring/ranking/execution. The aggregate does **not** reference/embed `SearchDocument`/`AIX.Search.Contracts`; the slice-023 criteria model and slice-024 `SearchProjectionBuilder` are unchanged.
- Tests added to the **existing** `backend/tests/AIX.Search.Tests` project (no new project): `SavedSearchTests` (factory validation: valid succeeds, missing/blank/over-long name, over-long description, blank-description-normalized, null-criteria-throws, trimming; criteria containment incl. `Empty`; identity: `New()` distinct, equal attributes still distinct, identity stable across rename/revise/describe; mutating behavior: success updates state, invalid fails and leaves state unchanged, null `Revise` throws and leaves criteria unchanged) and `SavedSearchBoundaryTests` (aggregate lives in `AIX.Search.Domain`; references `AIX.SharedKernel` + `AIX.Search.Contracts` only; aggregate members do not couple to `AIX.Search.Contracts`).
- **Verification status (confirmed 2026-06-25):** full `dotnet restore/build/test AIX.sln` — **Build succeeded; full solution tests 320 passed / 0 failed**; `openspec validate slice-025-saved-search-aggregate` passed and `openspec validate` passed (**8 passed / 0 failed**). SavedSearch implementation + tests reviewed; no production/test changes required. **No project references changed.** **Done — synced, archived, and committed.**

## Slice 024 summary (Done — synced/archived/committed)

- Pure, deterministic **search projection builder** added to the **existing** `AIX.Search` assembly. The one new production reference is intra-BC: **`AIX.Search` → `AIX.Search.Contracts`**; `AIX.Search` now references **`AIX.SharedKernel` + `AIX.Search.Contracts` only**, with **no** `AIX.Documents`/`AIX.Documents.Contracts`/`AIX.Metadata`/`AIX.Metadata.Contracts` production references.
- `Domain/` adds a Search-owned input model: `SearchProjectionSource` (required `Guid` `DocumentId`/`DocumentTypeId`/`DocumentTypeVersionId` + non-empty/non-whitespace `State`; optional `DocumentTypeCode`/`VersionNumber`/`SchemaBindingKey`; optional standalone `IReadOnlyDictionary<string,string?>` + grouped values) via a private ctor + static `Result<SearchProjectionSource>` factory that validates well-formedness (non-`Guid.Empty` identities, non-empty state), takes defensive copies, and allows null optional descriptors; and `SearchProjectionGroupValueInstance` (group code + optional instance key + keyword-code-keyed values, defensive copy). Contract-level primitives only.
- A dedicated **`SearchProjectionErrors`** catalog (`Search.Projection.DocumentId.Required` / `.DocumentTypeId.Required` / `.DocumentTypeVersionId.Required` / `.LifecycleState.Required`) for malformed projection input; slice-023's `SearchCriteriaErrors` is **left unchanged** and stays owned by the criteria model.
- `Application/SearchProjectionBuilder` is an **infallible** static mapper (`Build(SearchProjectionSource) → SearchDocument`) over an already-valid input: straight-through identities/state, optional descriptors mapped when present (absent = null, never an error), standalone values copied preserving null values, grouped values mapped to `SearchDocumentGroupValueInstance` **preserving input order with no merge/dedup/normalize**, defensive copies throughout, never mutates input. No I/O/persistence/indexing/query/matching/scoring/ranking; deterministic (equal input → equal projection). Completion is treated as a **caller precondition** — the builder does not interpret lifecycle vocabulary.
- Tests added to the **existing** `backend/tests/AIX.Search.Tests` project (no new project): input validation against `SearchProjectionErrors`, mapping (identities/state pass-through, optional descriptors present/absent, standalone incl. null values, grouped order/no-merge), purity/immutability (identical input → equal projection; mutating caller collections after construct/build does not affect the result), and a **test-only adapter** deriving the Search-owned input from `AIX.Documents.Contracts` (`CapturedMetadataPayload`/`CapturedMetadataGroupInstance`) and `AIX.Metadata.Contracts` (`DocumentSchemaContract`)-shaped data (slice-018 discipline). The boundary test was renamed/updated to `search_references_sharedkernel_and_search_contracts_only` (asserts `AIX.SharedKernel` + `AIX.Search.Contracts` present; Documents/Documents.Contracts/Metadata/Metadata.Contracts forbidden) and the slice-024 domain types + builder location were added to the domain/application-location assertions. The test project gained a **test-only** `AIX.Metadata.Contracts` reference (joining existing test-only `AIX.Search.Contracts` + `AIX.Documents.Contracts`).
- **Verification status (confirmed 2026-06-22):** full `dotnet restore/build/test AIX.sln` — **Build succeeded; full solution tests 288 passed / 0 failed**; `openspec validate slice-024-search-projection-builder` passed and `openspec validate` passed (**7 passed / 0 failed**). No changes to `AIX.Search.Contracts`/`SearchDocument` passivity, `AIX.Documents.Contracts` zero-`AIX.Search` reference surface, or the `AIX.Documents` → no-`AIX.Metadata` invariant. **Done — synced, archived, and committed.**

## Slice 023 summary (Done — synced/archived/committed)

- Pure structured **search criteria model** added to the **existing** `AIX.Search` domain assembly under `backend/src/AIX.Search/Domain/` (references `AIX.SharedKernel` only; **no** `AIX.Documents`/`AIX.Metadata` domain refs, **no** `AIX.Search.Contracts`/`SearchDocument` reference). Expresses query intent only — no execution/matching/scoring/ranking/persistence.
- Types added: `ISearchCriterion` (marker, value-equality contract); per-facet criteria with private ctor + static `Result<T>` factory and value equality — `DocumentIdentityCriterion`, `DocumentTypeCriterion`, `DocumentTypeVersionCriterion` (each over a set of `Guid`, order-independent equality, reject empty set / `Guid.Empty`), `LifecycleStateCriterion` (set of non-empty `string` states), `StandaloneKeywordCriterion` (non-empty keyword code + `string?` expected value), `GroupedKeywordCriterion` (non-empty group code + non-empty keyword code + `string?` expected value). Identity/state sets are deduplicated and exposed as `ReadOnlyCollection` over defensive copies.
- `SearchCriteriaErrors` static catalog (e.g. `Search.DocumentIdentity.Required`/`.Empty`, `Search.LifecycleState.Required`/`.Empty`, `Search.Keyword.CodeRequired`, `Search.GroupedKeyword.GroupCodeRequired`). Malformed input returns a failed `Result` (no throw); well-formedness only — no `SearchDocument` matching, no code/type/version existence checks.
- `SearchCriteria` root value object: composes **already-valid** criteria as an implicit conjunction (AND), deduplicates equivalents (value equality), order-preserving; `SearchCriteria.Empty` + `IsUnconstrained` represent the valid no-filter set; `Create(IEnumerable<ISearchCriterion>)`/`Create(params …)` use `ArgumentNullException.ThrowIfNull` for null references; does **not** re-aggregate child validation and introduces no unvalidated-input builder. Exposed `Criteria` is `ReadOnlyCollection`.
- Tests added to the **existing** `backend/tests/AIX.Search.Tests` project (no new/duplicate test project): malformed-input validation per criterion factory, root composition/dedup/empty-unconstrained, immutability (caller-collection isolation + cast-mutation rejection), and boundary tests — `search_references_sharedkernel_only`, criteria types live in `AIX.Search.Domain`, `AIX.Search.Contracts` stays passive / `SearchDocument` unchanged, `AIX.Documents.Contracts` not reverse-coupled. The test project gained `AIX.Search.Contracts` + `AIX.Documents.Contracts` project references (test-only) for the boundary assertions.
- **Verification status (confirmed 2026-06-20):** full `dotnet restore/build/test AIX.sln` — **Build succeeded; full solution tests 265 passed / 0 failed**; `openspec validate slice-023-structured-query-criteria-model` passed and `openspec validate` passed (**6 passed / 0 failed**). No changes to `AIX.Documents`/`AIX.Metadata` behavior or `SearchDocument` passivity. **Done — synced, archived, and committed.**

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
- Current-principal accessor (`ICurrentPrincipalAccessor`) and search-discoverability *filter* port — **deferred** from slice-031 (which was narrowed to the authorization-evaluation seam); not pulled forward without an explicit slice
- Concrete `IAuthorizationEvaluator` runtime adapters / host / transport / DI wiring, and any real (RBAC/policy-backed) evaluator beyond the pure deny-by-default baseline — deferred to a later, explicitly-approved wave
