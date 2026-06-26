# Current Task

## Before you start

Load operational memory (read in order):

1. `ai/context/memory.md`
2. `ai/context/current-state.md`
3. `ai/context/active-decisions.md`
4. `ai/context/known-pitfalls.md`

Then continue with this file.

## Current task

**Wave 4 — slice-025 (Saved Search aggregate) Done locally (build/tests confirmed: 320 passed / 0 failed); pending OpenSpec sync/archive. slice-024 already build/tests-confirmed.**

Wave 3 — Capture MVP core is **complete and reviewed**: slices 016–020 are Done and the **Wave 3 Domain Review** is **PASS** (2026-06-18, `docs/reviews/wave-3-domain-review.md`). **slice-022** and **slice-023** are **Done (synced/archived)**. **slice-024 (Search projection builder, pure) is Done locally** (2026-06-22, build/tests confirmed): a Search-owned input model (`SearchProjectionSource` + `SearchProjectionGroupValueInstance`) and a dedicated `SearchProjectionErrors` catalog were added to `backend/src/AIX.Search/Domain/`, plus an infallible `Application/SearchProjectionBuilder` mapping an already-valid input into `AIX.Search.Contracts.SearchDocument` (pure, deterministic, order-preserving, defensive copies; no I/O/matching/scoring). The one new production reference is intra-BC — `AIX.Search` → `AIX.Search.Contracts` — so `AIX.Search` references **`AIX.SharedKernel` + `AIX.Search.Contracts` only** with **no** `AIX.Documents`/`AIX.Documents.Contracts`/`AIX.Metadata`/`AIX.Metadata.Contracts` production references. Slice-024 tests (validation, mapping, purity/immutability, updated boundary test, and a test-only cross-BC adapter) were added to the **existing** `backend/tests/AIX.Search.Tests` project. **Local build/tests confirmed: Build succeeded; full solution tests 288 passed / 0 failed** (build retains the known pre-existing `AIX.Metadata` CS8629 warnings, unrelated to slice-024); `openspec validate slice-024-search-projection-builder` passed and `openspec validate` passed (**7 passed / 0 failed**). **Done locally — pending OpenSpec sync/archive.**

- Active change: `openspec/changes/slice-024-search-projection-builder/`
- OpenSpec config: `openspec/config.yaml`
- Backlog registry: `ai/backlog/mvp/index.md`

### slice-025 Done locally (2026-06-25 — build/tests confirmed)

**slice-025 — Saved Search aggregate** has been implemented in the existing `AIX.Search` domain assembly (`backend/src/AIX.Search/Domain/`): `SavedSearchId` (`StronglyTypedId<Guid>` + `New()`), a dedicated `SavedSearchErrors` catalog (`NameRequired`/`NameTooLong`/`DescriptionTooLong`), and the `SavedSearch` aggregate root (`Entity<SavedSearchId>`; private ctor + static `Result<SavedSearch> Create(...)`; read-only `Name`/`Description`/`Criteria`; invariant-guarded `Rename`/`Revise`/`Describe` returning `Result`, leaving state unchanged on failure; no public setters). Validation is well-formedness only (name required/trimmed/≤200; description optional/trimmed/≤1000 with whitespace-only → `null`; `ArgumentNullException.ThrowIfNull` for null criteria; `SearchCriteria.Empty` accepted). The aggregate contains a slice-023 `SearchCriteria` by composition and carries **no** timestamps/clock/events, ownership/tenant/permissions, or persistence/I/O/matching. **No new project references** — `AIX.Search` references `AIX.SharedKernel` + `AIX.Search.Contracts` only; the aggregate does not couple to `SearchDocument`/`AIX.Search.Contracts`; slice-023 criteria + slice-024 `SearchProjectionBuilder` are unchanged. Tests added to the existing `backend/tests/AIX.Search.Tests` project (`SavedSearchTests`, `SavedSearchBoundaryTests`).

**Verified locally (2026-06-25):** `cd backend && dotnet restore AIX.sln && dotnet build AIX.sln && dotnet test AIX.sln --verbosity normal` — **Build succeeded; full solution tests 320 passed / 0 failed** (known pre-existing `AIX.Metadata` CS8629 warnings remain, unrelated to slice-025; FluentAssertions license notice is informational); `openspec validate slice-025-saved-search-aggregate` passed and `openspec validate` passed (**8 passed / 0 failed**). SavedSearch implementation + tests reviewed; no production/test changes required.

### Next step

1. Finalize **slice-025** via `/opsx-sync` (slice-025), then `/opsx-archive`, then `openspec validate`, then commit. (If slice-024 is still pending sync/archive, finalize it first.)
2. Hand off to **slice-026 — Search match / evaluation policy (Optional / Deferred)**. Confirm **slice-021 and slice-026 remain deferred** and are not pulled forward.

### Wave 4 planning decision (recorded 2026-06-19 — not started)

**Wave 4 = Search MVP Domain Foundation.** Decision recorded in `ai/context/active-decisions.md` and `ai/backlog/mvp/index.md`.

- Wave 4 stays **domain-first**: introduce a new **`AIX.Search`** bounded context + **passive search contracts**, plus pure domain/search modeling only.
- **Not** in Wave 4: persistence, EF Core, HTTP APIs, UI, MediatR, search infrastructure, full-text indexing, storage, or authorization filtering.
- **Objective:** model how completed documents become discoverable via structured, metadata-driven search (contracts + pure policies + Saved Search aggregate).
- **Candidate slices:** 022 (Search BC scaffold + projection contract), 023 (structured query/criteria model), 024 (pure search projection builder), 025 (Saved Search aggregate); **026 optional/deferred** (search match/evaluation policy). Slice files **not yet authored**.
- **Authorization filtering deferred to Wave 5**; **no runtime search exposure before security exists**.
- **Slice 021 remains deferred** and is not pulled forward by Wave 4.

This remains **planning only** — do not author Wave 4 slice files or start implementation before Wave 4 is explicitly greenlit through an OpenSpec proposal.

## Slice 021 — Deferred / Optional (not active work)

**slice-021-capture-context-contract** stays in the backlog as **deferred / optional**. It is **not** part of the core capture completion path (016–020) and does **not** block Wave 3 closure. It becomes necessary **only before** API/UI renderer slices or capture-context read-model work begin. Do not implement, start, or delete it now.

- Slice file (kept): `ai/backlog/mvp/wave-3-capture/slice-021-capture-context-contract.md`

## Wave 3 status (closed)

| Slice | Status |
|-------|--------|
| slice-016-capture-metadata-contracts | **Done** |
| slice-017-document-metadata-attachment | **Done** |
| slice-018-capture-validation-port | **Done** |
| slice-019-document-completion-readiness | **Done** |
| slice-020-complete-with-capture-enforcement | **Done** |
| slice-021-capture-context-contract | **Deferred / Optional** (does not block closure) |
| **Wave 3 Domain Review** | **Done — PASS** (`docs/reviews/wave-3-domain-review.md`) |

## Execution rules

1. **Wave 4 is domain/contracts-first** — slice-022 delivers passive contracts only; no persistence, APIs, EF Core, MediatR, UI, search infra, indexing, storage, or authorization filtering.
2. **Read before edit** — memory files above, the domain review, and relevant `docs/`.
3. **No drift** — no query execution, projection builder, Saved Search, or match policy (those are slices 023–026).
4. **Do not implement or delete slice 021** — it remains deferred in the backlog.
5. **Minimal change** — stay within `AIX.Search.Contracts` (+ tests) for slice-022.

## Validation

Developer-run local verification for slice-022 — **confirmed 2026-06-20**:

```bash
cd backend && dotnet restore AIX.sln && dotnet build AIX.sln && dotnet test AIX.sln --verbosity normal
openspec validate slice-022-search-bc-scaffold-projection-contract
```

Result: **Build succeeded**; full solution tests **227 passed / 0 failed**; `openspec validate slice-022-search-bc-scaffold-projection-contract` passed and `openspec validate` passed (**5 passed / 0 failed**). (Baseline after slice-020 was 218 passed; slice-022 adds the `AIX.Search.Contracts.Tests` project.)

Developer-run local verification for slice-023 — **confirmed 2026-06-20**:

```bash
cd backend && dotnet restore AIX.sln && dotnet build AIX.sln && dotnet test AIX.sln --verbosity normal
openspec validate slice-023-structured-query-criteria-model
```

Result: **Build succeeded**; full solution tests **265 passed / 0 failed**; `openspec validate slice-023-structured-query-criteria-model` passed and `openspec validate` passed (**6 passed / 0 failed**). Build retains the **known pre-existing 12 CS8629 warnings in `AIX.Metadata`** (unrelated to slice-023). No changes to `AIX.Documents`/`AIX.Metadata` behavior or `SearchDocument` passivity. (Baseline after slice-022 was 227 passed; slice-023 adds the `AIX.Search.Tests` criteria-model tests.)

Developer-run local verification for slice-024 — **confirmed 2026-06-22**:

```bash
cd backend && dotnet restore AIX.sln && dotnet build AIX.sln && dotnet test AIX.sln --verbosity normal
openspec validate slice-024-search-projection-builder
```

Result: **Build succeeded**; full solution tests **288 passed / 0 failed**; `openspec validate slice-024-search-projection-builder` passed and `openspec validate` passed (**7 passed / 0 failed**). Build retains the **known pre-existing `AIX.Metadata` CS8629 warnings** (unrelated to slice-024). No changes to `AIX.Documents`/`AIX.Metadata` behavior or `SearchDocument` passivity; `AIX.Search` references `AIX.SharedKernel` + `AIX.Search.Contracts` only (no Documents/Metadata production references). (Baseline after slice-023 was 265 passed; slice-024 adds the `AIX.Search.Tests` projection-builder tests.)
