# Current Task

## Before you start

Load operational memory (read in order):

1. `ai/context/memory.md`
2. `ai/context/current-state.md`
3. `ai/context/active-decisions.md`
4. `ai/context/known-pitfalls.md`

Then continue with this file.

## Current task

**Wave 5 startup — Security / Runtime Foundation (Authorization MVP). Wave 4 Search MVP Domain Foundation is fully CLOSED.**

Wave 4 — the **Search MVP Domain Foundation** — is **fully closed**. All core slices **022–025** are **Done — synced, archived, and committed**:

- **slice-022** — passive `AIX.Search.Contracts` (`SearchDocument`, `SearchDocumentGroupValueInstance`).
- **slice-023** — structured `SearchCriteria` query-intent model in `AIX.Search.Domain`.
- **slice-024** — pure `SearchProjectionBuilder` + `SearchProjectionSource` mapping.
- **slice-025** — pure `SavedSearch` aggregate + `SavedSearchId` + `SavedSearchErrors`.

`AIX.Search` references **`AIX.SharedKernel` + `AIX.Search.Contracts` only** (no `AIX.Documents`/`AIX.Documents.Contracts`/`AIX.Metadata`/`AIX.Metadata.Contracts` production references); `AIX.Search.Contracts` is passive and not reverse-coupled.

**Final Wave 4 validation:** Build succeeded; **full solution tests 320 passed / 0 failed**; `openspec validate` **8 passed / 0 failed**; working tree clean after commits.

**Wave 4 Domain Review: PASS** — `docs/reviews/wave-4-search-domain-review.md`.

**slice-026 — Search match / evaluation policy** remains **Optional / Deferred** and **must not be pulled forward**. **slice-021** remains **Deferred / Optional**.

- Wave 5 planning: `ai/planning/wave-5-security-runtime-foundation.md`
- OpenSpec config: `openspec/config.yaml`
- Backlog registry: `ai/backlog/mvp/index.md`

### Next step (Wave 5 startup)

Wave 5 planning document exists: `ai/planning/wave-5-security-runtime-foundation.md`

1. **Inspect the existing `AIX.Security` project** — `backend/src/AIX.Security/` already exists as a **placeholder** (references `AIX.SharedKernel` only; `AssemblyReference.cs`; placeholder `AIX.Security.Tests/SecurityPlaceholderTests`). Wave 5 work **extends this existing project**. **Do NOT create a duplicate `AIX.Security` project.**
2. **Prepare the slice-027-security-principal-model OpenSpec proposal** (pure `SecurityPrincipal` + `PrincipalId` + `SecurityErrors` in the existing `AIX.Security`). **Do NOT add `AIX.Security.Contracts` unless a concrete cross-BC consumer is justified and approved.** Do **not** start implementation before the proposal is greenlit.

### Wave 5 planning decision (Security / Runtime Foundation)

**Wave 5 = Security / Runtime Foundation**, roadmap anchor **Authorization MVP** ("enable secure multi-user operation"). Per `docs/roadmap/aix-capability-dependencies.md`, **Search & Retrieval depends on Security**, and **runtime search must not be exposed before Security exists**. Wave 5 builds the minimum Security/Runtime **domain + application** foundation so later waves (persistence, APIs, runtime search) can build on an enforceable access model.

- Stays **domain-first**: extend the existing **`AIX.Security`** bounded context; pure domain + application abstractions only.
- **Candidate slices (planned; not yet authored):** 027 (security principal model), 028 (tenant/workspace boundary), 029 (authorization policy foundation), 030 (search discoverability policy), 031 (runtime application boundary — ports only). **Recommended order: 027 → 028 → 029 → 030 → 031.**
- **Guardrails (preserved):** no APIs, no EF Core, no persistence, no UI, no MediatR, no runtime search, no matching/evaluation; **slice-026 stays deferred**; no cross-BC domain references (contracts-only links are reviewed decisions; slice-030 reads the passive `AIX.Search.Contracts.SearchDocument` only); contracts remain passive; **no duplicate `AIX.Security` project**; **no `AIX.Security.Contracts`** unless a concrete cross-BC consumer is justified and approved.

This remains **planning only** — do not author Wave 5 slice files or start implementation before slice-027 is explicitly greenlit through an OpenSpec proposal.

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

## Wave 4 status (CLOSED)

| Slice | Status |
|-------|--------|
| slice-022-search-bc-scaffold-projection-contract | **Done** (synced/archived/committed) |
| slice-023-structured-query-criteria-model | **Done** (synced/archived/committed) |
| slice-024-search-projection-builder | **Done** (synced/archived/committed) |
| slice-025-saved-search-aggregate | **Done** (synced/archived/committed) |
| slice-026-search-match-evaluation-policy | **Deferred / Optional** (not pulled forward) |
| **Wave 4 Domain Review** | **Done — PASS** (`docs/reviews/wave-4-search-domain-review.md`) |

## Execution rules

1. **Wave 5 is domain/application-first** — extend the existing `AIX.Security` BC with pure domain + application abstractions only; **no APIs, EF Core, persistence, MediatR, UI, runtime search, or matching/evaluation**.
2. **Read before edit** — memory files above, the Wave 4 domain review, the Wave 5 planning doc, and relevant `docs/`.
3. **No drift** — no runtime search exposure, no matching/scoring/ranking/evaluation, and **slice-026 stays deferred**.
4. **Do not implement or delete slice 021 or slice 026** — both remain deferred in the backlog.
5. **No duplicate projects** — `AIX.Security` already exists; extend it. Do **not** add `AIX.Security.Contracts` unless a concrete cross-BC consumer is justified and approved.
6. **Planning only until greenlit** — author the slice-027 OpenSpec proposal before any implementation.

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
