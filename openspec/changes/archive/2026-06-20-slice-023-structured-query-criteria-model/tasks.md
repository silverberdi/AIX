## 1. Confirm scope and boundaries

- [x] 1.1 Re-read the slice-023 proposal, design, and spec; confirm scope stays domain-only (the **proposal phase has no code**; the **apply phase may add criteria value objects to the `AIX.Search` domain assembly** + a tests project) and execution-free (no matching/scoring/ranking/persistence)
- [x] 1.2 Confirm allowed references: `AIX.Search` references `AIX.SharedKernel` only; the criteria model references no `AIX.Documents`/`AIX.Metadata` domains and does not reference `AIX.Search.Contracts`/`SearchDocument`
- [x] 1.3 Confirm regression guards: `AIX.Search.Contracts` stays passive (no behavior/query types added; `SearchDocument` unchanged); `AIX.Documents.Contracts` stays passive and is not reverse-coupled to `AIX.Search`; `AIX.Documents` production must not reference `AIX.Metadata`

## 2. Establish the criteria model location

- [x] 2.1 Confirm the `AIX.Search` domain assembly (`backend/src/AIX.Search/`) references `AIX.SharedKernel` only; place criteria value objects under `backend/src/AIX.Search/Domain/`
- [x] 2.2 Use the **existing** `backend/tests/AIX.Search.Tests` project (already in `backend/AIX.sln` and referencing `AIX.Search`; xUnit/FluentAssertions/NSubstitute) for slice-023 tests — do **not** create a new/duplicate tests project

## 3. Implement the per-facet criterion value objects

- [x] 3.1 Document-identity criterion: filter over one or more document identifiers (`Guid`), with defensive copy and value equality
- [x] 3.2 Document-type-identity criterion: filter over document type identifier(s) (`Guid`)
- [x] 3.3 Document-type-version-identity criterion: filter over bound document type version identifier(s) (`Guid`)
- [x] 3.4 Lifecycle-state criterion: filter over one or more non-empty state `string` values
- [x] 3.5 Standalone-keyword criterion: filter over a non-empty keyword code + expected `string?` value
- [x] 3.6 Grouped-keyword criterion: filter over a non-empty group code + non-empty keyword code + expected `string?` value
- [x] 3.7 Ensure each criterion is immutable (read-only members, defensive copies) and uses contract-level primitives consistent with the matching `SearchDocument` field — without referencing or extending `SearchDocument`

## 4. Implement criterion validation and the criteria root

- [x] 4.1 Add a `SearchCriteriaErrors` catalog and `Result<T>` factories at the **individual criterion** level; reject malformed input (empty/whitespace keyword/group codes, empty identity/value sets, `Guid.Empty` ids, empty/whitespace state) without throwing for expected-invalid input
- [x] 4.2 Implement the `SearchCriteria` root value object composing **already-valid** per-facet criteria as an implicit conjunction (AND)
- [x] 4.3 Deduplicate equivalent criteria in the root (rely on value equality); do **not** re-aggregate child-criterion validation errors and do **not** introduce a raw-input/builder object that accepts unvalidated child input
- [x] 4.4 Support a well-defined empty / unconstrained criteria set that is valid (not malformed); keep the root as simple composition, enforcing only root-level well-formedness where a genuine invariant exists (`ArgumentNullException.ThrowIfNull` for null criterion references)
- [x] 4.5 Ensure validation checks well-formedness only — no matching against any `SearchDocument` and no existence checks for codes/types/versions (no cross-BC lookup)

## 5. Tests

- [x] 5.1 Malformed-criteria validation tests at each **criterion factory** (failed `Result` + expected `Error`)
- [x] 5.2 Root composition tests — supplying valid criteria composes them as a conjunction and deduplicates equivalent criteria; empty / unconstrained criteria root constructs successfully
- [x] 5.3 Immutability tests — mutating caller input collections does not change a constructed criterion/root
- [x] 5.4 `search_references_sharedkernel_only` — assert `AIX.Search` references no `AIX.Documents`/`AIX.Metadata` domains and the criteria model does not reference `AIX.Search.Contracts`
- [x] 5.5 Assert `AIX.Search.Contracts` stays passive (`SearchDocument` unchanged) and `AIX.Documents.Contracts` gains no reference to `AIX.Search`

## 6. Verification (developer-run)

- [x] 6.1 Developer runs `cd backend && dotnet restore AIX.sln && dotnet build AIX.sln && dotnet test AIX.sln` locally; confirm build/tests pass with no changes to `AIX.Documents`/`AIX.Metadata` behavior or `SearchDocument` passivity — **confirmed 2026-06-20: Build succeeded; full solution tests 265 passed / 0 failed** (build retains the known pre-existing 12 CS8629 warnings in `AIX.Metadata`, unrelated to slice-023)
- [x] 6.2 Developer runs `openspec validate slice-023-structured-query-criteria-model` (and `--all` as desired); confirm valid — **confirmed: `openspec validate slice-023-structured-query-criteria-model` passed; `openspec validate` 6 passed / 0 failed**
- [x] 6.3 Do not mark the slice Done until the developer confirms a local build/tests pass — **confirmed locally (build/tests pass); pending OpenSpec sync/archive**

## 7. Control-doc updates and handoff

- [x] 7.1 Update `ai/backlog/mvp/index.md` (slice-023 status)
- [x] 7.2 Update `ai/tasks/current-task.md` (point at slice-024)
- [x] 7.3 Update `ai/context/current-state.md` (Wave 4 progress + slice-023 summary)
- [x] 7.4 Update `ai/context/memory.md` (slice-023 outcome and boundary notes)
- [x] 7.5 Hand off to slice-024 (search projection builder); confirm slice-021 remains deferred and is not pulled forward
