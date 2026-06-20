## 1. Confirm scope and boundaries

- [x] 1.1 Re-read the slice-022 proposal, design, and spec; confirm scope stays domain/contracts-only (the **proposal phase has no code**; the **apply phase may create/update `AIX.Search.Contracts` and its passive DTOs**)
- [x] 1.2 Confirm allowed references: `AIX.Search.Contracts` references no `AIX.Documents`/`AIX.Metadata`/`AIX.Search` domain projects and prefers contract-level primitives (no `AIX.SharedKernel` unless a primitive is justified)
- [x] 1.3 Confirm regression guards: `AIX.Documents` production must not reference `AIX.Metadata`; `AIX.Documents.Contracts` stays passive and is not reverse-coupled to `AIX.Search`

## 2. Create/update the AIX.Search.Contracts project

- [x] 2.1 Create (or update) `backend/src/AIX.Search.Contracts/AIX.Search.Contracts.csproj` (`net9.0`, no `AIX.Documents`/`AIX.Metadata`/`AIX.Search` domain references, no `AIX.SharedKernel`)
- [x] 2.2 Add `AIX.Search.Contracts` to `backend/AIX.sln`
- [x] 2.3 Create `backend/tests/AIX.Search.Contracts.Tests/AIX.Search.Contracts.Tests.csproj` (references `AIX.Search.Contracts` + xUnit/FluentAssertions) and add it to `backend/AIX.sln`

## 3. Implement the passive SearchDocument projection DTOs

- [x] 3.1 Define the passive, immutable `SearchDocument` projection (record/init-only) carrying document identity
- [x] 3.2 Carry document type identity and bound document type version identity (version-aware projection) using contract-level primitives
- [x] 3.3 Carry the document's discoverable lifecycle state (e.g. completed)
- [x] 3.4 Carry indexed standalone keyword values keyed by keyword code (read-only collection, defensive copy)
- [x] 3.5 Carry indexed grouped keyword values as supporting DTO group instances (group code, optional instance key, keyword-code-keyed values; read-only, defensive copy)
- [x] 3.6 Ensure the projection owns its own field shape (no embedding/re-export of other BCs' contract types) and exposes no behavior, ports, query, or matching logic

## 4. Boundary and passive-contract tests

- [x] 4.1 `search_contracts_project_has_no_forbidden_references` — assert `AIX.Search.Contracts` references no `AIX.Documents`/`AIX.Metadata`/`AIX.Search` domain assemblies (and no `AIX.SharedKernel` unless justified)
- [x] 4.2 `search_contracts_define_no_behavioral_ports` — assert no behavioral ports/validators/query types are exported from `AIX.Search.Contracts`
- [x] 4.3 Projection immutability test — mutating caller input collections does not change a constructed `SearchDocument`'s exposed values
- [x] 4.4 Assert `AIX.Documents.Contracts` zero-reference surface is unchanged and gains no reference to `AIX.Search`

## 5. Verification (developer-run)

- [x] 5.1 Developer runs `cd backend && dotnet restore AIX.sln && dotnet build AIX.sln && dotnet test AIX.sln` locally; confirm build/tests pass with no changes to `AIX.Documents`/`AIX.Metadata` behavior — **confirmed 2026-06-20: build succeeded, full solution 227 passed / 0 failed**
- [x] 5.2 Developer runs `openspec validate slice-022-search-bc-scaffold-projection-contract` (and `--all` as desired); confirm valid — **confirmed: change valid; `openspec validate` 5 passed / 0 failed**
- [x] 5.3 Do not mark the slice Done until the developer confirms a local build/tests pass — **confirmed; slice-022 Done locally, pending OpenSpec sync/archive**

## 6. Control-doc updates and handoff

- [x] 6.1 Update `ai/backlog/mvp/index.md` (slice-022 status)
- [x] 6.2 Update `ai/tasks/current-task.md` (point at slice-023)
- [x] 6.3 Update `ai/context/current-state.md` (Wave 4 progress + slice-022 summary)
- [x] 6.4 Update `ai/context/memory.md` (slice-022 outcome and boundary notes)
- [x] 6.5 Hand off to slice-023 (structured query / search criteria model); confirm slice-021 remains deferred and is not pulled forward
