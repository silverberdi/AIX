## 1. Identity and errors (`AIX.Search` Domain)

- [x] 1.1 Add a strongly-typed `SavedSearchId` in `backend/src/AIX.Search/Domain/` as `sealed record SavedSearchId(Guid Value) : StronglyTypedId<Guid>(Value)` with a static `New()` factory, mirroring `DocumentId`.
- [x] 1.2 Add a dedicated `SavedSearchErrors` catalog (`backend/src/AIX.Search/Domain/`) for malformed saved-search input (e.g. `NameRequired`, `NameTooLong`, `DescriptionTooLong`). Do NOT extend `SearchCriteriaErrors` or `SearchProjectionErrors` — those stay owned by slices 023/024.

## 2. Saved Search aggregate (`AIX.Search` Domain)

- [x] 2.1 Add the `SavedSearch` aggregate root in `backend/src/AIX.Search/Domain/` deriving from `Entity<SavedSearchId>`, with a private constructor and read-only exposure of `Name` (`string`), `Description` (`string?`), and `Criteria` (slice-023 `SearchCriteria`, contained by composition).
- [x] 2.2 Implement a static `Result<SavedSearch> Create(...)` factory validating well-formedness only: name non-empty/non-whitespace, trimmed, bounded length (proposed max 200); description optional with whitespace-only normalized to `null`, trimmed, bounded length (proposed max 1000); `ArgumentNullException.ThrowIfNull` for a null `SearchCriteria` (programming error). Accept any valid `SearchCriteria`, including `SearchCriteria.Empty`.
- [x] 2.3 Add invariant-guarded, pure mutating behavior returning `Result`: `Rename(string newName)`, `Revise(SearchCriteria newCriteria)`, and `Describe(string? newDescription)`, each re-applying the construction rules and leaving the aggregate unchanged on failure. No public setters.
- [x] 2.4 Keep the aggregate pure: no `IClock`, no created/updated timestamps, no domain-event emission, no `Infrastructure/` code, no I/O, no matching/scoring/ranking/execution, no ownership/tenant/permission data, and **no new project references** (criteria model is in the same assembly; only `AIX.SharedKernel` primitives are used).

## 3. Tests (existing `backend/tests/AIX.Search.Tests`)

- [x] 3.1 Add factory validation tests: valid name + criteria succeeds; null/empty/whitespace name fails with the expected `SavedSearchErrors` `Error`; over-long name and over-long description fail; null/whitespace description normalized to absent; `null` criteria is a programming error (throws).
- [x] 3.2 Add criteria-containment tests: the created aggregate exposes the supplied `SearchCriteria`; `SearchCriteria.Empty` (unconstrained) is accepted as a valid saved definition.
- [x] 3.3 Add identity tests: `SavedSearchId.New()` yields distinct ids; two saved searches with equal name/description/criteria are still distinct by identity; identity is unchanged after rename/revise/describe.
- [x] 3.4 Add mutating-behavior tests: `Rename`/`Revise`/`Describe` succeed with valid input and update the aggregate; invalid input returns a failed `Result` and leaves the aggregate unchanged (name/criteria/description retained).
- [x] 3.5 Add a boundary/regression test asserting: `AIX.Search` references `AIX.SharedKernel` + `AIX.Search.Contracts` only (no `AIX.Documents`/`AIX.Documents.Contracts`/`AIX.Metadata`/`AIX.Metadata.Contracts`); the `SavedSearch` aggregate does not reference/embed `SearchDocument`/`AIX.Search.Contracts`; `AIX.Search.Contracts`/`SearchDocument` remain passive and unchanged; `AIX.Documents.Contracts` is not reverse-coupled; and the slice-023 criteria model + slice-024 `SearchProjectionBuilder` are unchanged.

## 4. Verification (developer-run, local)

- [x] 4.1 Developer ran `cd backend && dotnet restore AIX.sln && dotnet build AIX.sln && dotnet test AIX.sln --verbosity normal` (2026-06-25): **build succeeded** and **full solution tests passed — 320 passed / 0 failed** (slice-025 adds the `AIX.Search.Tests` saved-search tests). The known pre-existing `AIX.Metadata` CS8629 warnings remain (unrelated to slice-025); the FluentAssertions license notice is informational only.
- [x] 4.2 Confirmed no regression to `SearchDocument` passivity, the `AIX.Documents.Contracts` zero-`AIX.Search` reference surface, the `AIX.Documents` → no-`AIX.Metadata` invariant, and that `SearchCriteria`/`SearchCriteriaErrors`/`SearchProjectionBuilder`/`SearchProjectionErrors` are unchanged. No project references were added.
- [x] 4.3 Ran `openspec validate slice-025-saved-search-aggregate` (passed) and `openspec validate` (**8 passed / 0 failed**).

## 5. Control docs and handoff

- [x] 5.1 Update `ai/backlog/mvp/index.md` (slice-025 status) and `ai/tasks/current-task.md` (current task + next step).
- [x] 5.2 Update `ai/context/current-state.md` and `ai/context/memory.md` with the `SavedSearch` aggregate, `SavedSearchId`, `SavedSearchErrors`, the deferred timestamps/events decision, and the unchanged boundaries.
- [x] 5.3 Hand off to slice-026 (Optional / Deferred search match / evaluation policy); confirm **slice-021 and slice-026 remain deferred** and are not pulled forward.
- [ ] 5.4 Run `/opsx-sync` then `/opsx-archive` for slice-025, then `openspec validate`, and commit (after the developer confirms local build/tests pass).
