# Current Execution State

Last updated: 2026-06-26 (Wave 4 Search MVP Domain Foundation **CLOSED** — slices 022–025 Done/synced/archived/committed; **Wave 4 Domain Review PASS** `docs/reviews/wave-4-search-domain-review.md`; final validation 320 passed / 0 failed, OpenSpec 8 passed / 0 failed, working tree clean. Now **Wave 5 startup — Security / Runtime Foundation** planning `ai/planning/wave-5-security-runtime-foundation.md`; slice-021 + slice-026 deferred). Refresh after each slice completes or health changes.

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

## Wave 5 progress (planning)

| Slice | Status |
|-------|--------|
| slice-027-security-principal-model | Candidate (planned; not yet authored) |
| slice-028-tenant-workspace-boundary | Candidate (planned; not yet authored) |
| slice-029-authorization-policy-foundation | Candidate (planned; not yet authored) |
| slice-030-search-discoverability-policy | Candidate (planned; not yet authored) |
| slice-031-runtime-application-boundary | Candidate (planned; not yet authored) |

**Wave 5 = Security / Runtime Foundation** (roadmap anchor **Authorization MVP**). Planning doc: `ai/planning/wave-5-security-runtime-foundation.md`. **Runtime search must not be exposed before Security exists.** The existing `backend/src/AIX.Security/` is a **placeholder** (references `AIX.SharedKernel` only; `AssemblyReference.cs`; placeholder `AIX.Security.Tests`) — Wave 5 **extends this existing project**; do **not** create a duplicate `AIX.Security` project, and do **not** add `AIX.Security.Contracts` unless a concrete cross-BC consumer is justified and approved. Recommended order: 027 → 028 → 029 → 030 → 031. Wave 5 planning document exists: `ai/planning/wave-5-security-runtime-foundation.md`. Next: (1) inspect the existing `AIX.Security` project; (2) prepare slice-027-security-principal-model OpenSpec proposal.

## Backend health

| Check | Status |
|-------|--------|
| .NET 9 solution (`backend/AIX.sln`) | Builds |
| Full solution tests | **320 passed / 0 failed** — full `dotnet build AIX.sln` + `dotnet test AIX.sln` passed locally after slice-025 (was 288 after slice-024, 265 after slice-023, 227 after slice-022, 218 after slice-020). Build retains the known pre-existing CS8629 warnings in `AIX.Metadata` (unrelated to slice-025); the FluentAssertions license notice is informational |
| `AIX.Documents.Tests` | **59 passed / 0 failed** (49 prior + 10 completion-enforcement scenarios) |
| `AIX.SharedKernel.Tests` | **12/12** pass |
| `AIX.Metadata.Tests` | **129/129** pass |
| `AIX.Metadata.Contracts` | Builds (no SharedKernel dependency) |
| `AIX.Documents.Contracts` | Builds (no forbidden dependencies) |
| `AIX.Documents.Contracts.Tests` | **8/8** pass |
| `AIX.Search.Contracts` | Builds (no `AIX.Documents`/`AIX.Metadata`/`AIX.Search` domain refs, no `AIX.SharedKernel`) |
| `AIX.Search.Contracts.Tests` | Added (slice-022) — passing in full-solution run |
| `AIX.Search` (domain + application) | Builds — slice-023 criteria model + slice-024 projection builder/input model + slice-025 Saved Search aggregate (`SavedSearchId`/`SavedSearchErrors`/`SavedSearch`) added (`Domain/` + `Application/`); references **`AIX.SharedKernel` + `AIX.Search.Contracts` only** (no Documents/Metadata production refs) |
| `AIX.Search.Tests` | slice-023 + slice-024 + slice-025 tests added (criteria validation/composition; projection validation, mapping, purity/immutability, boundary test, test-only cross-BC adapter; saved-search factory/identity/mutation + `SavedSearchBoundaryTests`) — **passing** in full-solution run (**320 passed / 0 failed**); has test-only references to passive contracts (`AIX.Search.Contracts`, `AIX.Documents.Contracts`, `AIX.Metadata.Contracts`) as needed |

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

**Wave 5 startup — Security / Runtime Foundation (Authorization MVP). Wave 4 Search MVP Domain Foundation is fully CLOSED.** Wave 4 core slices 022–025 are **Done — synced, archived, and committed**; **Wave 4 Domain Review PASS** (`docs/reviews/wave-4-search-domain-review.md`); final validation **320 passed / 0 failed**, `openspec validate` **8 passed / 0 failed**, working tree clean. Wave 5 planning document exists: `ai/planning/wave-5-security-runtime-foundation.md`. Next: (1) inspect the existing `AIX.Security` project (placeholder: references `AIX.SharedKernel` only); (2) prepare the **slice-027-security-principal-model** OpenSpec proposal. **Do NOT create a duplicate `AIX.Security` project; do NOT add `AIX.Security.Contracts` unless a concrete cross-BC consumer is justified and approved.** slice-021 and slice-026 remain **deferred / optional** and are not pulled forward. See `ai/tasks/current-task.md`.

**Wave 5 planning decision (2026-06-26):** Wave 5 = **Security / Runtime Foundation**, roadmap anchor **Authorization MVP** ("secure multi-user operation"). **Domain/application-first**: extend the existing **`AIX.Security`** BC with pure principal/tenant/authorization/discoverability concepts + runtime ports (interfaces only). **No** APIs, EF Core, persistence, UI, MediatR, runtime search, or matching/evaluation; **slice-026 stays deferred**; no cross-BC domain references (slice-030 reads the passive `AIX.Search.Contracts.SearchDocument` only); contracts stay passive; **no duplicate `AIX.Security` project**; **no `AIX.Security.Contracts`** unless a concrete cross-BC consumer is justified and approved. **Runtime search must not be exposed before Security exists.** Candidate slices **027–031** (recommended order 027 → 028 → 029 → 030 → 031) noted in `ai/backlog/mvp/index.md`; slice files **not yet authored**. Details: `ai/planning/wave-5-security-runtime-foundation.md`.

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
