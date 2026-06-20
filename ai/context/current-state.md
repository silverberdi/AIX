# Current Execution State

Last updated: 2026-06-20 (Wave 4 — slice-022 Done locally; slice-023 criteria model Done locally (build/tests confirmed: 265 passed / 0 failed), pending OpenSpec sync/archive; core 016–020 closed; slice 021 deferred). Refresh after each slice completes or health changes.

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
| slice-022-search-bc-scaffold-projection-contract | **Done locally** (build/tests confirmed) — pending OpenSpec sync/archive |
| slice-023-structured-query-criteria-model | **Done locally** (build/tests confirmed) — pending OpenSpec sync/archive |
| slice-024-search-projection-builder | Planned (next) |
| slice-025-saved-search-aggregate | Planned |
| slice-026-search-match-evaluation-policy | Planned (Optional / Deferred) |

**slice-022** adds a separate passive `AIX.Search.Contracts` project (+ `AIX.Search.Contracts.Tests`) to `backend/AIX.sln` with the immutable `SearchDocument` projection. **Local build/tests confirmed** (full solution **227 passed / 0 failed**); Done locally, pending OpenSpec sync/archive. **slice-023** adds the pure structured **search criteria model** to the existing `AIX.Search` domain assembly (`ISearchCriterion` + six per-facet criteria + `SearchCriteriaErrors` + `SearchCriteria` root) plus slice-023 tests in the existing `AIX.Search.Tests` project; **Done locally — build/tests confirmed (full solution 265 passed / 0 failed)**, pending OpenSpec sync/archive (see slice-023 summary). Backlog: `ai/backlog/mvp/index.md`.

## Backend health

| Check | Status |
|-------|--------|
| .NET 9 solution (`backend/AIX.sln`) | Builds |
| Full solution tests | **265 passed / 0 failed** — full `dotnet build AIX.sln` + `dotnet test AIX.sln` passed locally after slice-023 (was 227 after slice-022, 218 after slice-020). Build retains the known pre-existing 12 CS8629 warnings in `AIX.Metadata` (unrelated to slice-023) |
| `AIX.Documents.Tests` | **59 passed / 0 failed** (49 prior + 10 completion-enforcement scenarios) |
| `AIX.SharedKernel.Tests` | **12/12** pass |
| `AIX.Metadata.Tests` | **129/129** pass |
| `AIX.Metadata.Contracts` | Builds (no SharedKernel dependency) |
| `AIX.Documents.Contracts` | Builds (no forbidden dependencies) |
| `AIX.Documents.Contracts.Tests` | **8/8** pass |
| `AIX.Search.Contracts` | Builds (no `AIX.Documents`/`AIX.Metadata`/`AIX.Search` domain refs, no `AIX.SharedKernel`) |
| `AIX.Search.Contracts.Tests` | Added (slice-022) — passing in full-solution run |
| `AIX.Search` (domain) | Builds — slice-023 criteria model added (`Domain/`, references `AIX.SharedKernel` only) |
| `AIX.Search.Tests` | slice-023 tests added (validation, composition/dedup, immutability, boundary) — **passing** in full-solution run (**265 passed / 0 failed**) |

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

**Wave 4 — slice-023 Done locally (build/tests confirmed); sync/archive, then start slice-024.** Wave 3 Capture MVP core (016–020) is closed and reviewed (**PASS**). slice-022 (Search BC scaffold + search projection contract) is **Done locally, pending OpenSpec sync/archive**. slice-023 (structured query / search criteria model) is **Done locally and verified** (2026-06-20): **build/tests confirmed** (full solution **265 passed / 0 failed**) and `openspec validate` passed (**6 passed / 0 failed**) — **Done locally, pending OpenSpec sync/archive** (`/opsx-sync`, `/opsx-archive`, `openspec validate`, then commit). Slice 021 remains in backlog as **deferred / optional** and is not pulled forward. See `ai/tasks/current-task.md`.

**Wave 4 planning decision recorded (2026-06-19):** Wave 4 = **Search MVP Domain Foundation** — **domain-first**, new **`AIX.Search`** BC + passive search contracts + pure domain/search modeling. **No** persistence, EF Core, APIs, UI, MediatR, search infrastructure, full-text indexing, storage, or authorization filtering. **Authorization filtering deferred to Wave 5; no runtime search exposure before security exists.** Candidate slices **022–025** (+ optional/deferred **026**) noted in `ai/backlog/mvp/index.md`; slice files **not yet authored**. Slice 021 stays deferred. Details: `ai/context/active-decisions.md`.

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
