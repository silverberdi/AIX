# AIX MVP Slice Registry

| Slice | Wave | Status | Dependencies |
|---|---|---|---|
| slice-001-document-aggregate | Wave 0 | Done | none |
| slice-002-sharedkernel-primitives | Wave 0 | Done | none |
| slice-003-document-state-transitions | Wave 0 | Done | slice-001 |
| slice-004-document-files | Wave 0 | Done | slice-001 |
| slice-005-document-type-aggregate | Wave 1 | Done | slice-001 |
| slice-006-document-type-versioning | Wave 1 | Done | slice-005 |
| slice-007-keyword-registry | Wave 1 | Done | slice-005 |
| slice-008-keyword-groups | Wave 1 | Done | slice-007 |
| slice-009-keyword-validation | Wave 1 | Done | slice-007, slice-008 |
| slice-010-field-schema-model | Wave 2 | Done | slice-007, slice-009 |
| slice-011-version-schema-composition | Wave 2 | Done | slice-006, slice-010 |
| slice-012-version-keyword-group-assignment | Wave 2 | Done | slice-008, slice-011 |
| slice-013-layout-schema-model | Wave 2 | Done | slice-011, slice-012 |
| slice-014-renderer-contract-preparation | Wave 2 | Done | slice-013 |
| slice-015-schema-validation-integration | Wave 2 | Done | slice-009, slice-012, slice-014 |
| slice-016-capture-metadata-contracts | Wave 3 | Done | slice-015 |
| slice-017-document-metadata-attachment | Wave 3 | Done | slice-016 |
| slice-018-capture-validation-port | Wave 3 | Done | slice-016, slice-017, slice-015 |
| slice-019-document-completion-readiness | Wave 3 | Done | slice-004, slice-017, slice-018 |
| slice-020-complete-with-capture-enforcement | Wave 3 | Done | slice-019 |
| slice-021-capture-context-contract | Wave 3 | Deferred / Optional (does not block Wave 3 closure) | slice-014, slice-016 |
| slice-022-search-bc-scaffold-projection-contract | Wave 4 | Done (synced/archived/committed) | slice-016, slice-014 |
| slice-023-structured-query-criteria-model | Wave 4 | Done (synced/archived/committed) | slice-022 |
| slice-024-search-projection-builder | Wave 4 | Done (synced/archived/committed) | slice-022, slice-014, slice-017 |
| slice-025-saved-search-aggregate | Wave 4 | Done (synced/archived/committed) | slice-023 |
| slice-026-search-match-evaluation-policy | Wave 4 | Deferred / Optional (does not block Wave 4 closure; not pulled forward) | slice-023, slice-024 |
| slice-027-security-principal-model | Wave 5 | Done (synced/archived/committed) | none (extends existing `AIX.Security`) |
| slice-028-tenant-workspace-boundary | Wave 5 | Done (synced/archived/committed) | slice-027 |
| slice-029-authorization-policy-foundation | Wave 5 | Done (synced/archived/committed) | slice-027, slice-028 |
| slice-030-search-discoverability-policy | Wave 5 | Done (synced/archived/committed) | slice-029, Wave 4 contracts |
| slice-031-runtime-authorization-boundary | Wave 5 | Done (synced/archived/committed) — **narrowed** to the authorization-evaluation seam | slice-027, slice-028, slice-029, slice-030 |
| slice-032-governance-policy-registry-foundation | Wave 6 | Done (synced/archived/committed) | none (extends existing `AIX.Governance`) |
| slice-033-retention-policy-definitions | Wave 6 | Done (synced/archived; pending commit) | slice-032 |

## Wave folders

| Wave | Folder |
|------|--------|
| Wave 0 — Foundation | `ai/backlog/mvp/wave-0-foundation/` |
| Wave 1 — Document Type System | `ai/backlog/mvp/wave-1-document-type-system/` |
| Wave 2 — Metadata & Layouts | `ai/backlog/mvp/wave-2-metadata-layouts/` |
| Wave 3 — Capture MVP | `ai/backlog/mvp/wave-3-capture/` |
| Wave 4 — Search MVP (Domain Foundation) | `ai/backlog/mvp/wave-4-search/` *(closed; slice files were not authored — slices tracked via OpenSpec changes/archive)* |
| Wave 5 — Security / Runtime Foundation (Authorization MVP) | `ai/backlog/mvp/wave-5-security/` *(planned; see `ai/planning/wave-5-security-runtime-foundation.md`)* |

**Wave 3 notes:** Core Capture MVP is **complete** through slices 016–020 (Wave 3 Domain Review **PASS**, 2026-06-18 — `docs/reviews/wave-3-domain-review.md`). Slice 021 is **deferred / optional** and does **not** block Wave 3 closure; it becomes necessary only before API/UI renderer or capture-context read-model work.

**Wave 4 notes (CLOSED):** Wave 4 — the **Search MVP Domain Foundation** (`docs/roadmap/aix-mvp-sequencing.md` Wave 4 — Search MVP) — is **fully closed**. All core slices **022–025** are **Done — synced, archived, and committed**. Delivered **domain-first** in the `AIX.Search` bounded context: a passive `SearchDocument` projection contract (slice-022), the structured `SearchCriteria` query-intent model (slice-023), the pure `SearchProjectionBuilder` + `SearchProjectionSource` mapping (slice-024), and the pure `SavedSearch` aggregate + `SavedSearchId` + `SavedSearchErrors` (slice-025). `AIX.Search` references **`AIX.SharedKernel` + `AIX.Search.Contracts` only** (no `AIX.Documents`/`AIX.Documents.Contracts`/`AIX.Metadata`/`AIX.Metadata.Contracts` production references); `AIX.Search.Contracts` stays passive and is not reverse-coupled. **No** persistence, EF Core, HTTP APIs, UI, MediatR, search infrastructure, full-text indexing, storage, authorization filtering, or matching/scoring/ranking/evaluation entered Wave 4.

**Final Wave 4 validation:** Build succeeded; **full solution tests 320 passed / 0 failed**; `openspec validate` **8 passed / 0 failed**; working tree clean after commits.

**Wave 4 Domain Review:** **PASS** — `docs/reviews/wave-4-search-domain-review.md`. Boundaries intact and test-guarded, model complete/cohesive, all out-of-scope concerns correctly deferred; foundation complete enough to move forward with slice-026 deferred.

**slice-026 — Search match / evaluation policy:** remains **Optional / Deferred** and **must not be pulled forward**. Matching/scoring/ranking/evaluation belongs to a later, explicitly-scheduled slice.

**slice-021 — Capture context contract:** remains **Deferred / Optional**; not pulled forward.

---

## Wave 5 — Security / Runtime Foundation (planning)

**Planning document exists:** `ai/planning/wave-5-security-runtime-foundation.md`

**Roadmap anchor:** Wave 5 — Authorization MVP (`docs/roadmap/aix-mvp-sequencing.md`) — "Enable secure multi-user operation." Per `docs/roadmap/aix-capability-dependencies.md`, **Search & Retrieval depends on Security**; **runtime search must not be exposed before Security exists**. Wave 5 builds the minimum Security/Runtime **domain + application** foundation so later waves (persistence, APIs, runtime search) can build on an enforceable access model.

**Existing project (do NOT duplicate):** `backend/src/AIX.Security/` already exists as a **placeholder** (references `AIX.SharedKernel` only; contains `AssemblyReference.cs`), with `backend/tests/AIX.Security.Tests/` (placeholder `SecurityPlaceholderTests`). slice-027 and later Wave 5 work **must extend this existing project** — do **not** create a duplicate `AIX.Security` project. Do **not** add an `AIX.Security.Contracts` project unless a concrete cross-BC contract consumer is justified and approved.

**slice-027 — Security principal model (DONE; implemented + verified 2026-06-28):** pure `SecurityPrincipal` (`Entity<PrincipalId>`, private ctor + static `Result<SecurityPrincipal> Create(PrincipalId, PrincipalType)`) + strongly-typed `PrincipalId` (`StronglyTypedId<Guid>` + `New()`) + `PrincipalType` enum (`User`/`Service`) + dedicated `SecurityErrors` catalog (`Security.Principal.Id.Required`, `Security.Principal.Type.Unknown`), all in the **existing** `AIX.Security` domain assembly. Validates structural well-formedness only (non-empty identity, defined type); no authentication/tokens/claims/JWT/OAuth/OIDC/identity-provider, no roles/permissions/authorization, no tenant/workspace, no timestamps/clock/events, no persistence/I/O/search. `AIX.Security` still references **`AIX.SharedKernel` only**; no new project/references; no duplicate `AIX.Security`/`AIX.Security.Domain`/`AIX.Security.Contracts` project. Tests added to existing `AIX.Security.Tests` (`PrincipalIdTests`, `SecurityPrincipalTests`, `SecurityBoundaryTests`). **Verified: full solution 331 passed / 0 failed; `openspec validate` 10 passed / 0 failed; delta specs synced to `openspec/specs/security-principal-model/spec.md`.** Done — synced, archived, and committed.

**slice-028 — Tenant / workspace boundary (DONE; implemented + verified 2026-06-29):** strongly-typed `TenantId` and `WorkspaceId` (`StronglyTypedId<Guid>` + `New()`) + a pure `AccessContext` value object binding an acting `SecurityPrincipal` to a `TenantId` + `WorkspaceId` boundary via a static `Result<AccessContext> Create(...)` that validates structural invariants only (non-empty tenant/workspace; null principal/tenant/workspace references throw). New `SecurityErrors` entries (`Security.Tenant.Id.Required`, `Security.Workspace.Id.Required`). All in the **existing** `AIX.Security` domain assembly (still references **`AIX.SharedKernel` only**; no new project/references). Represents *where* a principal acts, not *how* the boundary was resolved: no tenant resolution, no authorization, no provisioning/persistence, no clock/timestamps/events. Tests added to existing `AIX.Security.Tests` (`TenantIdTests`, `WorkspaceIdTests`, `AccessContextTests`; `SecurityBoundaryTests` extended). **Verified: full solution 344 passed / 0 failed; `openspec validate --all` 10 passed / 0 failed.** Done — synced, archived, and committed.

**slice-029 — Authorization policy foundation (DONE; implemented + verified 2026-06-29):** pure authorization decision surface in the **existing** `AIX.Security` domain assembly — `AuthorizationAction` (`ValueObject` over a validated, non-empty action code), `AuthorizationResource` (`ValueObject` over a validated, non-empty resource type + opaque resource reference, no cross-BC identity coupling), and `AuthorizationDecision` (`ValueObject` composing the slice-028 `AccessContext` + action + resource + `IsAllowed` + `Error? DenialReason`, built via explicit `Allow(...)` / `Deny(..., Error reason)` factories that make "allowed-with-reason"/"denied-without-reason" unrepresentable). Descriptors validate structural well-formedness only via `Result`-returning factories; `SecurityErrors` extended with `Security.Authorization.Action.Required`, `Security.Authorization.Resource.Type.Required`, `Security.Authorization.Resource.Id.Required`, and the default denial reason `Security.Authorization.Denied`. **Decision surface only — no evaluator/policy engine/DSL/RBAC, no application port or policy interface (deferred to slice-031), no role/permission storage, no claims transformation, no authentication, no tenant/workspace resolution, no existence checks, no clock/timestamps/events, no persistence/I/O/search.** `AIX.Security` still references **`AIX.SharedKernel` only**; no new project/references. Tests added to existing `AIX.Security.Tests` (`AuthorizationActionTests`, `AuthorizationResourceTests`, `AuthorizationDecisionTests`, `AuthorizationSurfaceTests`; `SecurityBoundaryTests` extended to include the three new types). **Verified: full solution 372 passed / 0 failed; `openspec validate --all` 11 passed / 0 failed.** Done — synced, archived, and committed.

**slice-030 — Search discoverability policy (DONE; implemented + verified 2026-06-29):** pure `SearchDiscoverabilityPolicy` (`public static class`) in the **existing** `AIX.Security` domain assembly exposing a single pure `AuthorizationDecision Evaluate(AccessContext, AIX.Search.Contracts.SearchDocument)`. It `ArgumentNullException.ThrowIfNull`s both inputs (programming errors), builds the canonical `search.discover` `AuthorizationAction` and an opaque-string `AuthorizationResource` (type `search.document`, reference = `DocumentId.ToString("D")`), and applies a pure/deterministic **structural** discoverability gate: a projection is discoverable only when its lifecycle `State` is non-empty → `AuthorizationDecision.Allow`; null/empty/whitespace `State` → explicit `AuthorizationDecision.Deny(..., SecurityErrors.SearchDocumentNotDiscoverable)` (never a silent miss). `SecurityErrors` extended with `SearchDocumentNotDiscoverable` (`Security.Search.Document.NotDiscoverable`). **First explicit contract-only Security↔Search bridge:** `AIX.Security` now references **`AIX.SharedKernel` + `AIX.Search.Contracts` only** (read-only/passive; still NOT `AIX.Search` domain, `AIX.Documents`/`AIX.Documents.Contracts`, `AIX.Metadata`/`AIX.Metadata.Contracts`). No semantic visibility (tenant/workspace/role) — deferred until the projection/runtime carries that data; **no application port/discoverability-filter interface** (deferred to slice-031); no `SearchCriteria`/matching/scoring/ranking/paging/execution; no repository/index/DB/external access; no clock/timestamps/events; no mutation of the projection. Tests added to existing `AIX.Security.Tests` (`SearchDiscoverabilityPolicyTests`; `AIX.Search.Contracts` test ref; `SecurityBoundaryTests` extended/renamed to `security_references_sharedkernel_and_search_contracts_only`). **Verified: full solution 386 passed / 0 failed; `openspec validate --all` 12 passed / 0 failed.** Done — synced, archived, and committed.

**slice-031 — Runtime authorization boundary (DONE; synced/archived/committed; implemented + verified 2026-06-30):** the **last** Wave 5 slice, **deliberately narrowed** from the original three-port sketch to the single **authorization-evaluation seam**. Adds, to the **existing** `AIX.Security` BC: a pure `AuthorizationRequest` value object in `Domain/` (composes the slice-028 `AccessContext` + slice-029 `AuthorizationAction` + `AuthorizationResource`; static `Create(...)` with `ArgumentNullException.ThrowIfNull` per part; value equality; no new validation/`Result`/`SecurityErrors`), an application port `IAuthorizationEvaluator` in a new `Application/` folder (`AuthorizationDecision Evaluate(AuthorizationRequest)` — contract separated from policy computation), and one pure, deterministic `DenyByDefaultAuthorizationEvaluator : IAuthorizationEvaluator` that denies **every** request with the existing `SecurityErrors.AuthorizationDenied` (deny-by-default, never fail-open). **No new production reference** — `AIX.Security` stays `AIX.SharedKernel` + `AIX.Search.Contracts` only; no new project; no `Infrastructure/`/`Contracts/`/`Events/`; no DI/transport; no bridge to `SearchDiscoverabilityPolicy`. **Deferred:** the current-principal accessor and the search-discoverability *filter* port (and all runtime adapters). Tests added/updated in the **existing** `AIX.Security.Tests` (`AuthorizationRequestTests`, `DenyByDefaultAuthorizationEvaluatorTests`, port-surface tests; `AuthorizationSurfaceTests` reframed so `IAuthorizationEvaluator` is the only authorization port and carries no forbidden member; `SecurityBoundaryTests` extended for the new `Domain`/`Application` types; one assertion in `SearchDiscoverabilityPolicyTests` dropped its now-obsolete "no `Authorization` interface" clause, which is owned by the reframed surface test). **Verified: full solution 401 passed / 0 failed; `openspec validate --all` 13 passed / 0 failed.** Done — synced, archived, and committed.

**Recommended order:** 027 → 028 → 029 → 030 → 031. **Wave 5 is complete and CLOSED (slices 027–031 synced, archived, and committed; working tree clean).**

**Deferred / guardrails for Wave 5 (preserved):**

- **No APIs, no EF Core, no persistence, no UI, no MediatR** unless explicitly approved.
- **No runtime search** and **no matching/scoring/ranking/evaluation** — and even with discoverability rules, execution itself stays deferred to a later, explicitly-scoped wave.
- **slice-026 stays Optional / Deferred** and is not pulled forward.
- **No cross-BC domain references.** `AIX.Security` must not reference `AIX.Documents`/`AIX.Metadata`/`AIX.Search` *domain* projects; any cross-BC link is contracts-only and a reviewed decision (slice-030 reads the passive `AIX.Search.Contracts.SearchDocument` shape only).
- **Contracts remain passive** and not reverse-coupled.
- **No duplicate `AIX.Security` project**; **no `AIX.Security.Contracts`** unless a concrete cross-BC consumer is justified and approved.

**Wave 6 notes (in progress):** Wave 6 — Governance MVP (`ai/planning/wave-6-governance-mvp.md`). The existing `backend/src/AIX.Governance/` placeholder is **extended** (not duplicated); `AIX.Governance` references **`AIX.SharedKernel` only**; no `AIX.Governance.Contracts`. slice-032 delivers the pure declarative policy registry foundation; slice-033 adds retention policy definition details. **Next:** slice-034 (audit event model).

**slice-032 — Governance policy registry foundation (DONE; synced/archived/committed; commit 6d86ec7):** pure `GovernancePolicy` (`Entity<GovernancePolicyId>`; private ctor + static `Result<GovernancePolicy> Create(...)` with explicit initial state) + `GovernancePolicyId` (`StronglyTypedId<Guid>` + `New()`) + canon-aligned `GovernancePolicyType` enum (incl. `Retention`) + `GovernancePolicyState` enum (`Draft`/`Active`/`Disabled`/`Archived`) + dedicated `GovernanceErrors` catalog — all in the **existing** `AIX.Governance` domain assembly. Validates structural well-formedness only; no execution/evaluation/persistence/lifecycle transitions/code uniqueness. Tests added to existing `AIX.Governance.Tests` (`GovernancePolicyIdTests`, `GovernancePolicyTests`, `GovernanceBoundaryTests`; `GovernancePlaceholderTests` retained). **Verified: full solution 424 passed / 0 failed; `AIX.Governance.Tests` 24 passed / 0 failed.** Canonical spec at `openspec/specs/governance-policy-registry/spec.md`. Archived to `openspec/changes/archive/2026-06-30-slice-032-governance-policy-registry-foundation/`. Post-archive: `openspec validate --all` **14 passed / 0 failed** (no active change). Done — synced, archived, and committed.

**slice-033 — Retention policy definitions (DONE; synced/archived 2026-07-01; pending commit):** pure `RetentionPolicyDefinition` (`ValueObject` storing `GovernancePolicyId` only) + `RetentionDuration` (`ValueObject`, positive `TotalDays`) + `RetentionTrigger` enum (`Creation`/`Completion`/`LastModification`) + `StorageTierIntent` enum (`Hot`/`Cool`/`Cold`/`Archive`) + `GovernanceErrors` extensions (`Governance.Retention.*`) — all in the **existing** `AIX.Governance` domain assembly. Primary factory from `GovernancePolicy`; secondary from `GovernancePolicyId` + `GovernancePolicyType`; rejects non-retention types, invalid duration, undefined trigger/tier/policy type, empty policy id. Declarative `IsImmutable` / `IsLegalHoldCompatible` flags only. **Pure/declarative** — no execution, expiry computation, disposition, tier movement, persistence, or cross-BC references. `AIX.Governance` still references **`AIX.SharedKernel` only**. Tests added to existing `AIX.Governance.Tests` (`RetentionDurationTests`, `RetentionPolicyDefinitionTests`; `GovernanceBoundaryTests` extended). **Verified: full solution 445 passed / 0 failed; `AIX.Governance.Tests` 45 passed / 0 failed; `openspec validate --all` 15 passed / 0 failed (no active change).** Canonical spec at `openspec/specs/retention-policy-definitions/spec.md`. Archived to `openspec/changes/archive/2026-07-01-slice-033-retention-policy-definitions/`.

**Next focus:** **slice-034 — audit event model** (Wave 6, 3rd slice). slice-021 and slice-026 remain **Deferred / Optional** and are not pulled forward. Runtime search stays blocked until explicitly planned.
