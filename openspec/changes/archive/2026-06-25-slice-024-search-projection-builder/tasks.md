## 1. Search-owned input model (`AIX.Search` Domain)

- [x] 1.1 Add an immutable Search-owned projection input value object (e.g. `SearchProjectionSource`) in `backend/src/AIX.Search/Domain/`, using contract-level primitives only: required `Guid` document/type/version identities and a required `string` lifecycle state; optional `string? DocumentTypeCode`, `int? VersionNumber`, `string? SchemaBindingKey`; optional standalone values (`IReadOnlyDictionary<string, string?>`) and grouped values.
- [x] 1.2 Add a Search-owned grouped-value input element (e.g. `SearchProjectionGroupValueInstance`) mirroring the captured group-instance shape (group code, optional instance key, keyword-code-keyed values), with defensive copies.
- [x] 1.3 Implement a `Result<T>` static factory for the input value object: validate required identities present/non-`Guid.Empty`, state non-empty/non-whitespace; take defensive copies; allow optional descriptors to be null. Use `ArgumentNullException.ThrowIfNull` only for true null-reference programming errors.
- [x] 1.4 Add a dedicated `SearchProjectionErrors` catalog (`backend/src/AIX.Search/Domain/`) for malformed projection input. Do NOT add projection-input errors to `SearchCriteriaErrors` — that catalog stays owned by the slice-023 criteria model.

## 2. Pure projection builder (`AIX.Search` Application)

- [x] 2.1 Add `AIX.Search` → `AIX.Search.Contracts` project reference in `backend/src/AIX.Search/AIX.Search.csproj` (the only new reference; no `AIX.Documents`/`AIX.Documents.Contracts`/`AIX.Metadata`/`AIX.Metadata.Contracts`).
- [x] 2.2 Add a pure, deterministic `SearchProjectionBuilder` in `backend/src/AIX.Search/Application/` that maps an already-valid input value object into an `AIX.Search.Contracts.SearchDocument` (infallible; returns `SearchDocument`, not `Result`).
- [x] 2.3 Map identities and lifecycle state straight through; map optional descriptors through when present and leave absent when missing.
- [x] 2.4 Map standalone values into `StandaloneValues` (keyword-code-keyed, preserving null values) and grouped values into `GroupValues` as ordered `SearchDocumentGroupValueInstance` entries — preserve input order, no merge/dedup/normalize; take defensive copies and never mutate input.

## 3. Tests (existing `backend/tests/AIX.Search.Tests`)

- [x] 3.1 Add a **test-only** `AIX.Metadata.Contracts` project reference to `backend/tests/AIX.Search.Tests/AIX.Search.Tests.csproj` **only if** the test-only adapter needs `DocumentSchemaContract` (`AIX.Search.Contracts` and `AIX.Documents.Contracts` are already referenced). Do NOT add `AIX.Documents` or `AIX.Metadata` domain references.
- [x] 3.2 Update the boundary tests (`SearchBoundaryTests`) to assert: `AIX.Search` references `AIX.SharedKernel` + `AIX.Search.Contracts` **only**; `AIX.Search` does NOT reference `AIX.Documents` / `AIX.Documents.Contracts` / `AIX.Metadata` / `AIX.Metadata.Contracts`; `AIX.Search.Contracts` remains passive (data-only, no behavioral ports) with `SearchDocument` unchanged; and `AIX.Documents.Contracts` remains passive and is not reverse-coupled (gains no `AIX.Search` reference).
- [x] 3.3 Add input-validation tests: missing/empty/`Guid.Empty` required identities and empty/whitespace state return a failed `Result` carrying the expected `SearchProjectionErrors` `Error`; valid input succeeds.
- [x] 3.4 Add mapping tests: identities/state pass-through; standalone mapping (incl. null values); grouped mapping preserving order with no merge/dedup; optional descriptors present vs. absent.
- [x] 3.5 Add purity/immutability tests: identical input yields equal `SearchDocument`; mutating the caller's input collections after construction/build does not change the produced projection.
- [x] 3.6 Add a test-only adapter (slice-018 pattern) that derives the Search-owned input from `AIX.Documents.Contracts` (`CapturedMetadataPayload` / `CapturedMetadataGroupInstance`) and `AIX.Metadata.Contracts` (`DocumentSchemaContract`)-shaped data, and assert the builder produces the expected `SearchDocument` — proving compatibility without any production cross-BC reference.

## 4. Verification (developer-run, local)

- [x] 4.1 Developer ran `cd backend && dotnet restore AIX.sln && dotnet build AIX.sln && dotnet test AIX.sln --verbosity normal` (confirmed 2026-06-22): **Build succeeded; full solution tests 288 passed / 0 failed**. The known pre-existing `AIX.Metadata` CS8629 warnings remain (unrelated to slice-024).
- [x] 4.2 Confirmed no regression to `SearchDocument` passivity, `AIX.Documents.Contracts` zero-`AIX.Search` reference surface, and the `AIX.Documents` → no-`AIX.Metadata` invariant (boundary tests pass within the 288-passing run).
- [x] 4.3 Ran `openspec validate slice-024-search-projection-builder` (passed) and `openspec validate` (**7 passed / 0 failed**).

## 5. Control docs and handoff

- [x] 5.1 Updated `ai/backlog/mvp/index.md` (slice-024 status) and `ai/tasks/current-task.md` (current task + next step).
- [x] 5.2 Updated `ai/context/current-state.md` and `ai/context/memory.md` with the builder, the input model, and the relaxed `AIX.Search` → `AIX.Search.Contracts` boundary.
- [x] 5.3 Handed off to slice-025 (Saved Search aggregate); control docs state slice-025 is next and slice-021 remains deferred and is not pulled forward.
- [ ] 5.4 Run `/opsx-sync` then `/opsx-archive` for slice-024, then `openspec validate`, and commit (after developer confirms local build/tests pass).
