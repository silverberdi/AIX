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
| slice-022-search-bc-scaffold-projection-contract | Wave 4 | Done (synced/archived) | slice-016, slice-014 |
| slice-023-structured-query-criteria-model | Wave 4 | Done (synced/archived) | slice-022 |
| slice-024-search-projection-builder | Wave 4 | Done locally (build/tests confirmed) — pending OpenSpec sync/archive | slice-022, slice-014, slice-017 |
| slice-025-saved-search-aggregate | Wave 4 | Done locally (build/tests confirmed) — pending OpenSpec sync/archive | slice-023 |
| slice-026-search-match-evaluation-policy | Wave 4 | Planned (Optional / Deferred) | slice-023, slice-024 |

## Wave folders

| Wave | Folder |
|------|--------|
| Wave 0 — Foundation | `ai/backlog/mvp/wave-0-foundation/` |
| Wave 1 — Document Type System | `ai/backlog/mvp/wave-1-document-type-system/` |
| Wave 2 — Metadata & Layouts | `ai/backlog/mvp/wave-2-metadata-layouts/` |
| Wave 3 — Capture MVP | `ai/backlog/mvp/wave-3-capture/` |
| Wave 4 — Search MVP (Domain Foundation) | `ai/backlog/mvp/wave-4-search/` *(folder + slice files not yet authored)* |

**Wave 3 notes:** Core Capture MVP is **complete** through slices 016–020 (Wave 3 Domain Review **PASS**, 2026-06-18 — `docs/reviews/wave-3-domain-review.md`). Slice 021 is **deferred / optional** and does **not** block Wave 3 closure; it becomes necessary only before API/UI renderer or capture-context read-model work.

**Wave 4 notes (in progress):** Wave 4 is the **Search MVP Domain Foundation** (`docs/roadmap/aix-mvp-sequencing.md` Wave 4 — Search MVP). **slice-022 is implemented** (2026-06-20): a separate passive `AIX.Search.Contracts` project (+ `AIX.Search.Contracts.Tests`) was added to `backend/AIX.sln` with the immutable `SearchDocument` projection (document identity, document type/version identity, state, indexed standalone + grouped keyword values) and `SearchDocumentGroupValueInstance`. It references no `AIX.Documents`/`AIX.Metadata`/`AIX.Search` domain projects and no `AIX.SharedKernel`. Forbidden-reference, no-behavioral-ports, immutability, and `AIX.Documents.Contracts` zero-reference-surface tests were added. **Local build/tests confirmed** (full solution **227 passed / 0 failed**) and `openspec validate` passed (**5 passed / 0 failed**); slice-022 is **Done locally — pending OpenSpec sync/archive**.

**slice-023 is Done locally** (2026-06-20, build/tests confirmed — pending OpenSpec sync/archive): pure structured **search criteria value objects** were added to the existing `AIX.Search` domain assembly (`backend/src/AIX.Search/Domain/`, references `AIX.SharedKernel` only). Adds an `ISearchCriterion` marker, six per-facet criteria (`DocumentIdentityCriterion`, `DocumentTypeCriterion`, `DocumentTypeVersionCriterion`, `LifecycleStateCriterion`, `StandaloneKeywordCriterion`, `GroupedKeywordCriterion`) with `Result<T>` factories, a `SearchCriteriaErrors` catalog, and a `SearchCriteria` root that composes already-valid criteria as an implicit AND, deduplicates equivalents, and supports an empty/unconstrained form (`SearchCriteria.Empty`). No matching/scoring/ranking/execution/persistence. Slice-023 tests were added to the **existing** `backend/tests/AIX.Search.Tests` project (malformed-input validation, root composition/dedup/empty, immutability, and boundary tests: contracts stay passive / `SearchDocument` unchanged, `AIX.Documents.Contracts` not reverse-coupled). **Local build/tests confirmed (2026-06-20): Build succeeded; full solution tests 265 passed / 0 failed** (build retains the known pre-existing 12 CS8629 warnings in `AIX.Metadata`, unrelated to slice-023); `openspec validate slice-023-structured-query-criteria-model` passed and `openspec validate` passed (**6 passed / 0 failed**).

**slice-024 is Done locally** (2026-06-22, build/tests confirmed — pending OpenSpec sync/archive): a pure, deterministic **search projection builder** was added to the existing `AIX.Search` assembly. `Domain/` gains a Search-owned input model — `SearchProjectionSource` (required `Guid` identities + non-empty lifecycle `State`, optional `DocumentTypeCode`/`VersionNumber`/`SchemaBindingKey`, optional standalone + grouped values; `Result<T>` factory validating well-formedness with defensive copies) and `SearchProjectionGroupValueInstance` — plus a dedicated `SearchProjectionErrors` catalog (`SearchCriteriaErrors` left unchanged). `Application/SearchProjectionBuilder` is an infallible static mapper from an already-valid `SearchProjectionSource` to `AIX.Search.Contracts.SearchDocument` (straight-through identities/state, optional descriptors mapped when present, order-preserving grouped values with no merge/dedup, defensive copies, no I/O/matching/scoring). The one new production reference is intra-BC: **`AIX.Search` → `AIX.Search.Contracts`**; `AIX.Search` still references **`AIX.SharedKernel` + `AIX.Search.Contracts` only** and has **no** `AIX.Documents`/`AIX.Documents.Contracts`/`AIX.Metadata`/`AIX.Metadata.Contracts` production references. Slice-024 tests were added to the **existing** `backend/tests/AIX.Search.Tests` project (validation, mapping incl. null values + grouped order, purity/immutability, an updated boundary test allowing `AIX.Search.Contracts` while keeping all cross-BC prohibitions, and a **test-only** adapter deriving the input from `AIX.Documents.Contracts` / `AIX.Metadata.Contracts`-shaped data — test project gained a test-only `AIX.Metadata.Contracts` reference). **Local build/tests confirmed (2026-06-22): Build succeeded; full solution tests 288 passed / 0 failed** (build retains the known pre-existing `AIX.Metadata` CS8629 warnings, unrelated to slice-024); `openspec validate slice-024-search-projection-builder` passed and `openspec validate` passed (**7 passed / 0 failed**). **Next: finalize slice-024 via `/opsx-sync`, `/opsx-archive`, `openspec validate`, then commit; then start slice-025.** slice-022 and slice-023 are already synced/archived. Slice-021 remains deferred and is not pulled forward.

**slice-025 is Done locally** (build/tests confirmed — pending OpenSpec sync/archive): a pure **Saved Search aggregate** was added to the existing `AIX.Search` domain assembly (`backend/src/AIX.Search/Domain/`). Adds `SavedSearchId` (`sealed record … : StronglyTypedId<Guid>` with `New()`, mirroring `DocumentId`), a dedicated `SavedSearchErrors` catalog (`NameRequired`, `NameTooLong`, `DescriptionTooLong`; `SearchCriteriaErrors`/`SearchProjectionErrors` left unchanged), and the `SavedSearch` aggregate root (`Entity<SavedSearchId>`; private ctor + static `Result<SavedSearch> Create(...)`; `Name`/`Description`/`Criteria` with no public setters). `Create` validates well-formedness only — required/trimmed/≤200 name; optional/trimmed/≤1000 description with whitespace-only normalized to `null`; `ArgumentNullException.ThrowIfNull` for null `SearchCriteria` (programming error); accepts `SearchCriteria.Empty`. Invariant-guarded `Rename`/`Revise`/`Describe` return `Result`, re-apply the construction rules, and leave the aggregate unchanged on failure. The aggregate contains a slice-023 `SearchCriteria` by composition; it carries **no** timestamps/clock/domain events, **no** ownership/tenant/permission data, and performs **no** persistence/I/O/matching/scoring/ranking/execution. **No new project references** — `AIX.Search` still references **`AIX.SharedKernel` + `AIX.Search.Contracts` only** (no `AIX.Documents`/`AIX.Documents.Contracts`/`AIX.Metadata`/`AIX.Metadata.Contracts`); the aggregate does **not** reference/embed `SearchDocument`/`AIX.Search.Contracts`; the slice-023 criteria model and slice-024 `SearchProjectionBuilder` are unchanged. Slice-025 tests were added to the **existing** `backend/tests/AIX.Search.Tests` project (`SavedSearchTests`: factory validation, criteria containment incl. `Empty`, identity, mutating-behavior incl. failure-leaves-state-unchanged; `SavedSearchBoundaryTests`: aggregate location + references + no projection-contract coupling). **Verified locally (2026-06-25): Build succeeded; full solution tests 320 passed / 0 failed** (known pre-existing `AIX.Metadata` CS8629 warnings remain, unrelated to slice-025; FluentAssertions license notice is informational); `openspec validate slice-025-saved-search-aggregate` passed and `openspec validate` passed (**8 passed / 0 failed**). SavedSearch implementation + tests reviewed; no production/test changes required. **Next: finalize slice-025 via `/opsx-sync`, `/opsx-archive`, `openspec validate`, then commit.** slice-021 and slice-026 remain deferred and are not pulled forward.

**Objective:** Establish the Search MVP domain foundation — model how completed documents become discoverable via structured, metadata-driven search — delivered **domain-first** in a new **`AIX.Search`** bounded context (passive contracts + pure policies + a Saved Search aggregate). **No** persistence, EF Core, HTTP APIs, UI, MediatR, search infrastructure, full-text indexing, storage, or authorization filtering.

**Candidate slices (not yet authored; subject to confirmation):**

- **slice-022 — Search BC scaffold + search projection contract:** new `AIX.Search` + `AIX.Search.Contracts`; passive `SearchDocument`/projection DTO (identity, document type/version, state, indexed keyword/field values) consuming `AIX.Documents.Contracts` / `AIX.Metadata.Contracts` read-only.
- **slice-023 — Structured query / search criteria model:** domain value objects for structured queries (filter by document type, version, state, keyword/field values, ranges) with validation; no execution engine.
- **slice-024 — Search projection builder (pure):** pure mapper from a Search-owned input model into a `SearchDocument`, with a **test-only** adapter for cross-BC contract-shaped data (slice-018 pattern); no production source port and no store.
- **slice-025 — Saved Search aggregate:** named, reusable query definitions with validation and events; pure domain.
- **slice-026 — Search match / evaluation policy (Optional / Deferred):** pure in-memory matching of a query against projections (analogous to `DocumentCaptureReadiness`); validates the model in tests without persistence.

**Deferred / guardrails for Wave 4:**

- **Authorization filtering is deferred to Wave 5** (Authorization MVP). Search depends on Security per the capability dependency map; **no runtime search exposure before security exists** — Wave 4 delivers the model only.
- Persistence, indexing, query execution, HTTP search API, and search UI are **out of scope** and deferred to later, explicitly-scoped infra/UI work.
- **Slice 021 remains deferred** and is not pulled forward by Wave 4.

Next focus: author the first Wave 4 OpenSpec proposal only after confirming the Wave 4 objective and scope.
