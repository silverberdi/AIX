# Current Execution State

Last updated: 2026-06-25 (Wave 4 — slice-022/023 synced/archived; slice-024 projection builder Done locally (build/tests confirmed: 288 passed / 0 failed), pending OpenSpec sync/archive; slice-025 Saved Search aggregate Done locally (build/tests confirmed: 320 passed / 0 failed), pending OpenSpec sync/archive; core 016–020 closed; slice 021 deferred). Refresh after each slice completes or health changes.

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

## Wave 4 progress

| Slice | Status |
|-------|--------|
| slice-022-search-bc-scaffold-projection-contract | **Done** (synced/archived) |
| slice-023-structured-query-criteria-model | **Done** (synced/archived) |
| slice-024-search-projection-builder | **Done locally** (build/tests confirmed) — pending OpenSpec sync/archive |
| slice-025-saved-search-aggregate | **Done locally** (build/tests confirmed: 320 passed / 0 failed) — pending OpenSpec sync/archive |
| slice-026-search-match-evaluation-policy | Planned (Optional / Deferred) |

**slice-022** adds a separate passive `AIX.Search.Contracts` project (+ `AIX.Search.Contracts.Tests`) to `backend/AIX.sln` with the immutable `SearchDocument` projection. **Local build/tests confirmed** (full solution **227 passed / 0 failed**); **Done — synced/archived**. **slice-023** adds the pure structured **search criteria model** to the existing `AIX.Search` domain assembly (`ISearchCriterion` + six per-facet criteria + `SearchCriteriaErrors` + `SearchCriteria` root) plus slice-023 tests in the existing `AIX.Search.Tests` project; **Done — build/tests confirmed (full solution 265 passed / 0 failed), synced/archived** (see slice-023 summary). **slice-024** adds the pure **search projection builder** to the existing `AIX.Search` assembly (Search-owned `SearchProjectionSource`/`SearchProjectionGroupValueInstance` input model + dedicated `SearchProjectionErrors` in `Domain/`, infallible `Application/SearchProjectionBuilder` → `SearchDocument`) plus the one new intra-BC reference `AIX.Search` → `AIX.Search.Contracts`, and slice-024 tests in the existing `AIX.Search.Tests` project; **Done locally — build/tests confirmed (full solution 288 passed / 0 failed)**, pending OpenSpec sync/archive (see slice-024 summary). Backlog: `ai/backlog/mvp/index.md`.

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

**Wave 4 — slice-025 (Saved Search aggregate) Done locally (build/tests confirmed: 320 passed / 0 failed); pending OpenSpec sync/archive. slice-024 already build/tests-confirmed.** Wave 3 Capture MVP core (016–020) is closed and reviewed (**PASS**). slice-022 (Search BC scaffold + search projection contract) and slice-023 (structured query / search criteria model) are **Done (synced/archived)**. slice-024 (search projection builder, pure) is **Done locally and verified** (2026-06-22): full solution **288 passed / 0 failed**, pending OpenSpec sync/archive. slice-025 (Saved Search aggregate, pure) is **Done locally and verified** (2026-06-25): `SavedSearchId` + `SavedSearchErrors` + the `SavedSearch` aggregate added to `AIX.Search/Domain/`, with `SavedSearchTests`/`SavedSearchBoundaryTests` in the existing `AIX.Search.Tests` — **Build succeeded; full solution 320 passed / 0 failed**; `openspec validate slice-025-saved-search-aggregate` passed and `openspec validate` passed (**8 passed / 0 failed**). Next: finalize slice-024 then slice-025 via `/opsx-sync`, `/opsx-archive`, `openspec validate`, then commit. Slice 021 and slice-026 remain **deferred / optional** and are not pulled forward. See `ai/tasks/current-task.md`.

**Wave 4 planning decision recorded (2026-06-19):** Wave 4 = **Search MVP Domain Foundation** — **domain-first**, new **`AIX.Search`** BC + passive search contracts + pure domain/search modeling. **No** persistence, EF Core, APIs, UI, MediatR, search infrastructure, full-text indexing, storage, or authorization filtering. **Authorization filtering deferred to Wave 5; no runtime search exposure before security exists.** Candidate slices **022–025** (+ optional/deferred **026**) noted in `ai/backlog/mvp/index.md`; slice files **not yet authored**. Slice 021 stays deferred. Details: `ai/context/active-decisions.md`.

## Slice 025 summary (Done locally — build/tests confirmed; pending OpenSpec sync/archive)

- Pure **Saved Search aggregate** added to the **existing** `AIX.Search` domain assembly (`backend/src/AIX.Search/Domain/`). **No new project references** — `AIX.Search` still references **`AIX.SharedKernel` + `AIX.Search.Contracts` only** (no `AIX.Documents`/`AIX.Documents.Contracts`/`AIX.Metadata`/`AIX.Metadata.Contracts` production refs).
- `SavedSearchId` — `sealed record SavedSearchId(Guid Value) : StronglyTypedId<Guid>(Value)` with a static `New()`, mirroring `DocumentId`.
- `SavedSearchErrors` — dedicated static catalog (`Search.SavedSearch.Name.Required`, `Search.SavedSearch.Name.TooLong`, `Search.SavedSearch.Description.TooLong`). `SearchCriteriaErrors`/`SearchProjectionErrors` left unchanged and slice-owned.
- `SavedSearch : Entity<SavedSearchId>` — private ctor + static `Result<SavedSearch> Create(string name, string? description, SearchCriteria criteria)`; read-only `Name` (`string`), `Description` (`string?`), `Criteria` (slice-023 `SearchCriteria` by composition); **no public setters**. `Create` validates well-formedness only: name required/non-whitespace/trimmed/≤`MaxNameLength` (200); description optional, trimmed, whitespace-only normalized to `null`, ≤`MaxDescriptionLength` (1000); `ArgumentNullException.ThrowIfNull` for null `SearchCriteria` (programming error); accepts `SearchCriteria.Empty`.
- Invariant-guarded mutators returning `Result`: `Rename(string newName)`, `Revise(SearchCriteria newCriteria)` (null-guard, accepts `Empty`), `Describe(string? newDescription)`. Each re-applies the construction rules and **leaves the aggregate unchanged on failure**. Pure — no I/O, no clock/timestamps, no domain events, no ownership/tenant/permissions, no matching/scoring/ranking/execution. The aggregate does **not** reference/embed `SearchDocument`/`AIX.Search.Contracts`; the slice-023 criteria model and slice-024 `SearchProjectionBuilder` are unchanged.
- Tests added to the **existing** `backend/tests/AIX.Search.Tests` project (no new project): `SavedSearchTests` (factory validation: valid succeeds, missing/blank/over-long name, over-long description, blank-description-normalized, null-criteria-throws, trimming; criteria containment incl. `Empty`; identity: `New()` distinct, equal attributes still distinct, identity stable across rename/revise/describe; mutating behavior: success updates state, invalid fails and leaves state unchanged, null `Revise` throws and leaves criteria unchanged) and `SavedSearchBoundaryTests` (aggregate lives in `AIX.Search.Domain`; references `AIX.SharedKernel` + `AIX.Search.Contracts` only; aggregate members do not couple to `AIX.Search.Contracts`).
- **Verification status (confirmed 2026-06-25):** full `dotnet restore/build/test AIX.sln` — **Build succeeded; full solution tests 320 passed / 0 failed** (build retains the known pre-existing `AIX.Metadata` CS8629 warnings, unrelated to slice-025; the FluentAssertions license notice is informational only); `openspec validate slice-025-saved-search-aggregate` passed and `openspec validate` passed (**8 passed / 0 failed**). SavedSearch implementation + tests reviewed; no production/test changes required. **No project references changed.** **Done locally — pending OpenSpec sync/archive.**

## Slice 024 summary (Done locally — build/tests confirmed; pending OpenSpec sync/archive)

- Pure, deterministic **search projection builder** added to the **existing** `AIX.Search` assembly. The one new production reference is intra-BC: **`AIX.Search` → `AIX.Search.Contracts`**; `AIX.Search` now references **`AIX.SharedKernel` + `AIX.Search.Contracts` only**, with **no** `AIX.Documents`/`AIX.Documents.Contracts`/`AIX.Metadata`/`AIX.Metadata.Contracts` production references.
- `Domain/` adds a Search-owned input model: `SearchProjectionSource` (required `Guid` `DocumentId`/`DocumentTypeId`/`DocumentTypeVersionId` + non-empty/non-whitespace `State`; optional `DocumentTypeCode`/`VersionNumber`/`SchemaBindingKey`; optional standalone `IReadOnlyDictionary<string,string?>` + grouped values) via a private ctor + static `Result<SearchProjectionSource>` factory that validates well-formedness (non-`Guid.Empty` identities, non-empty state), takes defensive copies, and allows null optional descriptors; and `SearchProjectionGroupValueInstance` (group code + optional instance key + keyword-code-keyed values, defensive copy). Contract-level primitives only.
- A dedicated **`SearchProjectionErrors`** catalog (`Search.Projection.DocumentId.Required` / `.DocumentTypeId.Required` / `.DocumentTypeVersionId.Required` / `.LifecycleState.Required`) for malformed projection input; slice-023's `SearchCriteriaErrors` is **left unchanged** and stays owned by the criteria model.
- `Application/SearchProjectionBuilder` is an **infallible** static mapper (`Build(SearchProjectionSource) → SearchDocument`) over an already-valid input: straight-through identities/state, optional descriptors mapped when present (absent = null, never an error), standalone values copied preserving null values, grouped values mapped to `SearchDocumentGroupValueInstance` **preserving input order with no merge/dedup/normalize**, defensive copies throughout, never mutates input. No I/O/persistence/indexing/query/matching/scoring/ranking; deterministic (equal input → equal projection). Completion is treated as a **caller precondition** — the builder does not interpret lifecycle vocabulary.
- Tests added to the **existing** `backend/tests/AIX.Search.Tests` project (no new project): input validation against `SearchProjectionErrors`, mapping (identities/state pass-through, optional descriptors present/absent, standalone incl. null values, grouped order/no-merge), purity/immutability (identical input → equal projection; mutating caller collections after construct/build does not affect the result), and a **test-only adapter** deriving the Search-owned input from `AIX.Documents.Contracts` (`CapturedMetadataPayload`/`CapturedMetadataGroupInstance`) and `AIX.Metadata.Contracts` (`DocumentSchemaContract`)-shaped data (slice-018 discipline). The boundary test was renamed/updated to `search_references_sharedkernel_and_search_contracts_only` (asserts `AIX.SharedKernel` + `AIX.Search.Contracts` present; Documents/Documents.Contracts/Metadata/Metadata.Contracts forbidden) and the slice-024 domain types + builder location were added to the domain/application-location assertions. The test project gained a **test-only** `AIX.Metadata.Contracts` reference (joining existing test-only `AIX.Search.Contracts` + `AIX.Documents.Contracts`).
- **Verification status (confirmed 2026-06-22):** full `dotnet restore/build/test AIX.sln` — **Build succeeded; full solution tests 288 passed / 0 failed** (build retains the known pre-existing `AIX.Metadata` CS8629 warnings, unrelated to slice-024); `openspec validate slice-024-search-projection-builder` passed and `openspec validate` passed (**7 passed / 0 failed**). No changes to `AIX.Search.Contracts`/`SearchDocument` passivity, `AIX.Documents.Contracts` zero-`AIX.Search` reference surface, or the `AIX.Documents` → no-`AIX.Metadata` invariant. **Done locally — pending OpenSpec sync/archive.**

## Slice 023 summary (Done locally — build/tests confirmed; pending OpenSpec sync/archive)

- Pure structured **search criteria model** added to the **existing** `AIX.Search` domain assembly under `backend/src/AIX.Search/Domain/` (references `AIX.SharedKernel` only; **no** `AIX.Documents`/`AIX.Metadata` domain refs, **no** `AIX.Search.Contracts`/`SearchDocument` reference). Expresses query intent only — no execution/matching/scoring/ranking/persistence.
- Types added: `ISearchCriterion` (marker, value-equality contract); per-facet criteria with private ctor + static `Result<T>` factory and value equality — `DocumentIdentityCriterion`, `DocumentTypeCriterion`, `DocumentTypeVersionCriterion` (each over a set of `Guid`, order-independent equality, reject empty set / `Guid.Empty`), `LifecycleStateCriterion` (set of non-empty `string` states), `StandaloneKeywordCriterion` (non-empty keyword code + `string?` expected value), `GroupedKeywordCriterion` (non-empty group code + non-empty keyword code + `string?` expected value). Identity/state sets are deduplicated and exposed as `ReadOnlyCollection` over defensive copies.
- `SearchCriteriaErrors` static catalog (e.g. `Search.DocumentIdentity.Required`/`.Empty`, `Search.LifecycleState.Required`/`.Empty`, `Search.Keyword.CodeRequired`, `Search.GroupedKeyword.GroupCodeRequired`). Malformed input returns a failed `Result` (no throw); well-formedness only — no `SearchDocument` matching, no code/type/version existence checks.
- `SearchCriteria` root value object: composes **already-valid** criteria as an implicit conjunction (AND), deduplicates equivalents (value equality), order-preserving; `SearchCriteria.Empty` + `IsUnconstrained` represent the valid no-filter set; `Create(IEnumerable<ISearchCriterion>)`/`Create(params …)` use `ArgumentNullException.ThrowIfNull` for null references; does **not** re-aggregate child validation and introduces no unvalidated-input builder. Exposed `Criteria` is `ReadOnlyCollection`.
- Tests added to the **existing** `backend/tests/AIX.Search.Tests` project (no new/duplicate test project): malformed-input validation per criterion factory, root composition/dedup/empty-unconstrained, immutability (caller-collection isolation + cast-mutation rejection), and boundary tests — `search_references_sharedkernel_only`, criteria types live in `AIX.Search.Domain`, `AIX.Search.Contracts` stays passive / `SearchDocument` unchanged, `AIX.Documents.Contracts` not reverse-coupled. The test project gained `AIX.Search.Contracts` + `AIX.Documents.Contracts` project references (test-only) for the boundary assertions.
- **Verification status (confirmed 2026-06-20):** full `dotnet restore/build/test AIX.sln` — **Build succeeded; full solution tests 265 passed / 0 failed** (build retains the known pre-existing 12 CS8629 warnings in `AIX.Metadata`, unrelated to slice-023); `openspec validate slice-023-structured-query-criteria-model` passed and `openspec validate` passed (**6 passed / 0 failed**). No changes to `AIX.Documents`/`AIX.Metadata` behavior or `SearchDocument` passivity. **Done locally — pending OpenSpec sync/archive.**

## Slice 022 summary (Done locally — pending OpenSpec sync/archive)

- New separate **passive `AIX.Search.Contracts`** project (`backend/src/AIX.Search.Contracts/`, `net9.0`) added to `backend/AIX.sln` under the `src` solution folder. **No** `AIX.Documents`/`AIX.Metadata`/`AIX.Search` domain references and **no** `AIX.SharedKernel` — contract-level primitives only (`Guid`, `string`/`string?`, `int?`, read-only collections).
- Immutable `SearchDocument` projection: `DocumentId`, `DocumentTypeId`, `DocumentTypeVersionId` (version-aware), `State`, optional `DocumentTypeCode`/`VersionNumber`/`SchemaBindingKey`, `StandaloneValues` (keyword-code-keyed), and `GroupValues` (list of `SearchDocumentGroupValueInstance`). Collections exposed as truly read-only `ReadOnlyDictionary`/`ReadOnlyCollection` wrappers over defensive copies (cannot be mutated via caller input or via a cast to `IDictionary`/`IList`); owns its own field shape (no embedding/re-export of other BCs' contract types); exposes no behavior, ports, query, or matching logic.
- Supporting `SearchDocumentGroupValueInstance` record: `GroupCode`, optional `InstanceKey`, keyword-code-keyed `Values` (defensive copy) — mirrors `CapturedMetadataGroupInstance` shape without referencing it.
- New **`AIX.Search.Contracts.Tests`** project added to `backend/AIX.sln` (references `AIX.Search.Contracts` + `AIX.Documents.Contracts` for the regression assertion). Tests: forbidden-reference, no-behavioral-ports, projection immutability (mutating caller inputs does not change the projection), cast-mutation rejection (exposed collections throw when mutated via a cast), and `AIX.Documents.Contracts` zero-reference surface unchanged / not reverse-coupled to `AIX.Search`.
- Boundaries preserved: `AIX.Documents` production still does not reference `AIX.Metadata`; `AIX.Documents.Contracts` unchanged and passive. **Local verification confirmed (2026-06-20):** `dotnet build AIX.sln` succeeded and `dotnet test AIX.sln --verbosity normal` reported full solution **227 passed / 0 failed**; `openspec validate slice-022-search-bc-scaffold-projection-contract` passed and `openspec validate` passed (**5 passed / 0 failed**). Next: `/opsx-sync`, `/opsx-archive`, `openspec validate`, then commit.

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
