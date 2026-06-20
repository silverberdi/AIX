## Why

Wave 4 is the **Search MVP Domain Foundation**: model how completed documents become discoverable through structured, metadata-driven search, delivered **domain-first** (planning decision 2026-06-19 — `ai/context/active-decisions.md`, `ai/backlog/mvp/index.md`). slice-022 is **complete and archived**: it added the passive `AIX.Search.Contracts` project with the immutable `SearchDocument` projection (document identity, document type/version identity, state, indexed standalone + grouped keyword values) and `SearchDocumentGroupValueInstance`. With the discoverable *shape* of a document now fixed, the next domain-first step is to model **what a caller can ask for** — a structured set of search criteria — before any builder (slice-024), Saved Search aggregate (slice-025), or match/evaluation policy (slice-026) can exist. This change delivers **slice-023 — Structured query / search criteria model** (`ai/backlog/mvp/index.md`).

## What Changes

- Establish a **structured search criteria model** as **pure domain value objects inside the `AIX.Search` bounded context** (the `AIX.Search` domain assembly, which references `AIX.SharedKernel` only). The model expresses *what to look for*; it does **not** execute, match, score, or rank anything.
- Define value objects that let a caller express filters over the discoverable facets that the `SearchDocument` projection already carries:
  - **Document identity** (filter by one or more document identifiers),
  - **Document type identity** (filter by document type identifier),
  - **Document type version identity** (filter by bound version identifier),
  - **Document lifecycle state** (filter by the discoverable state, e.g. `Completed`),
  - **Standalone keyword values** (filter by keyword code + value),
  - **Grouped keyword values** (filter by group code + keyword code + value).
- Provide a **criteria root** value object that **composes already-valid** criterion value objects into a single structured query intent (an implicit conjunction of the supplied filters), **deduplicates equivalent criteria**, and can represent an empty/unconstrained criteria set. The root performs simple composition plus any root-level well-formedness checks; it does **not** re-aggregate child-criterion validation errors.
- Add **validation rules for malformed criteria** at the **individual criterion factory** level (e.g. empty/whitespace keyword or group codes, empty identifier sets, malformed individual criterion inputs), returning a `Result`/`Result<T>` with a domain `Error` rather than throwing — mirroring the established domain validation style (`Result`, `Error`, `*Errors` catalog). Each child criterion is therefore already valid by the time it is composed into the root. **No matching or execution** is implemented.
- Keep the criteria model **independent from query execution** and **compatible with the `SearchDocument` projection** (slice-022) without making `SearchDocument` behavior-rich: criteria reference the same facets using **contract-level primitives** (`Guid`, `string`) and do **not** embed, extend, or add behavior to `SearchDocument` or `AIX.Search.Contracts`.
- Preserve existing boundaries (no regressions):
  - `AIX.Search` MUST NOT reference the `AIX.Documents` or `AIX.Metadata` domain projects; it references `AIX.SharedKernel` only.
  - `AIX.Search.Contracts` remains **passive** (no behavior, no query types added).
  - `AIX.Documents.Contracts` remains **passive** and is **not reverse-coupled** (no `AIX.Search` reference added).

**Proposal vs. apply:** This proposal phase introduces **no code and no project/solution edits**. When the slice is **applied** (separately, after approval), the apply phase **may add the criteria value objects (plus a tests project) to the `AIX.Search` domain assembly** and to `backend/AIX.sln`. Scope stays **domain-only** throughout — no persistence, EF Core, APIs, UI, MediatR, search infrastructure, indexing, storage, or authorization filtering.

**Out of scope** (for both the proposal and the eventual apply):

- No query **execution**, matching, scoring, ranking, analyzer/tokenization, or evaluation engine (matching against a `SearchDocument` is slice-026, Optional/Deferred).
- No **search projection builder / mapper** (slice-024).
- No **Saved Search aggregate** (slice-025) — no naming, persistence, or events for criteria here.
- No **match / evaluation policy** (slice-026).
- No persistence, EF Core, repositories, HTTP APIs, UI, MediatR, search infrastructure, full-text indexing, storage, or authorization/permission filtering.
- No changes to `AIX.Search.Contracts` / `SearchDocument`, `AIX.Documents`, `AIX.Metadata`, or `AIX.Documents.Contracts`.
- Do **not** pull slice-021 forward. Do **not** modify production code or tests during the proposal.

## Capabilities

### New Capabilities

- `search-criteria-model`: Pure domain value objects in the `AIX.Search` bounded context that express a structured search query as a composition of optional filters over document identity, document type identity, document type version identity, lifecycle state, standalone keyword values, and grouped keyword values — with construction-time validation of malformed criteria, independent of query execution, and shape-compatible with the slice-022 `SearchDocument` projection without coupling to or adding behavior to it.

### Modified Capabilities

- _(none — no existing `openspec/specs/` capability changes behavior. `search-projection-contract` (slice-022) is unchanged; the criteria model is a net-new, separate capability. Existing capture specs are unaffected.)_

## Impact

| Area | Impact |
|------|--------|
| **Slice** | slice-023-structured-query-criteria-model (Wave 4, second slice) — `ai/backlog/mvp/index.md`; depends on slice-022 |
| **Bounded contexts** | Adds a pure domain criteria model inside the existing `AIX.Search` domain assembly; domain-only |
| **Apply-phase projects** | Criteria value objects added to the `AIX.Search` domain assembly at apply time; slice-023 tests added to the **existing** `backend/tests/AIX.Search.Tests` project (no new/duplicate tests project). No code in the proposal phase |
| **References** | `AIX.Search` references `AIX.SharedKernel` only (for `Result`/`Error`); MUST NOT reference `AIX.Documents`/`AIX.Metadata` domains; does not reference `AIX.Search.Contracts`/`SearchDocument` |
| **Projection compatibility** | Criteria target the same facets as `SearchDocument` using contract-level primitives, without embedding or adding behavior to `SearchDocument` (kept passive) |
| **Validation** | Malformed-criteria validation via `Result`/`Error` (no exceptions for expected invalid input); no matching/execution |
| **Boundary protections** | `AIX.Search` → no `AIX.Documents`/`AIX.Metadata` references; `AIX.Search.Contracts` stays passive; `AIX.Documents.Contracts` stays passive, not reverse-coupled |
| **Deferred** | Projection builder (024), Saved Search (025), match policy (026); authorization filtering deferred to Wave 5 — no runtime search exposure before Security exists |
| **This change** | Proposal artifacts only (`proposal.md`, `design.md`, `tasks.md`, `spec.md`). No build/test/code impact until applied |
