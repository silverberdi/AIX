## Why

Wave 4 is the **Search MVP Domain Foundation**: model how completed documents become discoverable through structured, metadata-driven search, delivered **domain-first** (planning decision 2026-06-19 — `ai/context/active-decisions.md`, `ai/backlog/mvp/index.md`). The discoverable *shape* of a document (`SearchDocument`, slice-022), the *query intent* (`SearchCriteria` and its per-facet criteria, slice-023), and a pure *projection builder* (`SearchProjectionBuilder`, slice-024) now all exist and are complete/archived. What is still missing is a way to **name and retain a reusable search definition** — a user's structured query intent captured once so it can be referred to again later. This change delivers **slice-025 — Saved Search aggregate** (`ai/backlog/mvp/index.md`): a pure domain aggregate that captures a named, reusable search definition built on the existing slice-023 `SearchCriteria` model, before any runtime/search exposure (which depends on Security, Wave 5) exists.

## What Changes

- Establish a **Saved Search aggregate root** as a pure domain type inside the `AIX.Search` bounded context (the `AIX.Search` domain assembly), representing a **reusable, named search definition**. It expresses *a query a caller wants to keep*; it does **not** execute, match, score, rank, persist, or expose anything.
- Give the aggregate a **strongly-typed identity** (`SavedSearchId`, following the established `StronglyTypedId<Guid>` convention used by `DocumentId`, `DocumentTypeId`, etc.) so a saved search is identifiable and (later) referenceable.
- Have the aggregate **contain a slice-023 `SearchCriteria` instance directly** (composition), so the saved definition reuses the existing structured criteria model rather than re-modeling filters. An **empty / unconstrained** `SearchCriteria` (`SearchCriteria.Empty`) is a valid saved definition ("match all discoverable documents").
- Define the **minimum MVP fields**: identity, a required **name**, an optional **description**, and the contained **criteria**. Add **construction-time validation** for name/description well-formedness (non-empty/non-whitespace name with a bounded length; optional bounded description) via the established `Result`/`Result<T>` + dedicated `*Errors` catalog style.
- Provide **invariant-guarded behavior** for editing a reusable definition: pure, `Result`-returning operations to **rename**, **revise the contained criteria**, and **change the description**, each re-enforcing the same well-formedness invariants. No behavior performs I/O, matching, or execution.
- Keep the aggregate **pure domain/application only** and **decoupled from the projection transport**: it references the same `AIX.Search.Domain` criteria model and `AIX.SharedKernel` primitives (`Result`, `Error`, `StronglyTypedId`, `Entity`); it does **not** reference, embed, or add behavior to `AIX.Search.Contracts` / `SearchDocument`, and it does **not** change `SearchProjectionBuilder` or the criteria model.
- Preserve existing boundaries (no regressions):
  - `AIX.Search` continues to reference **`AIX.SharedKernel` + `AIX.Search.Contracts` only** (the slice-024 intra-BC allowance); this slice adds **no new project references**.
  - `AIX.Search` MUST NOT reference `AIX.Documents`, `AIX.Documents.Contracts`, `AIX.Metadata`, or `AIX.Metadata.Contracts`.
  - `AIX.Search.Contracts` / `SearchDocument` remain **passive** and **unchanged**; `AIX.Documents.Contracts` remains **passive** and **not reverse-coupled**.

**Proposal vs. apply:** This proposal phase introduces **no code and no project/solution edits**. When the slice is **applied** (separately, after approval), the apply phase **may add the Saved Search aggregate, its identity type, and a dedicated errors catalog to the `AIX.Search` domain assembly** (`Domain/` folder) and add slice-025 tests to the **existing** `backend/tests/AIX.Search.Tests` project. Scope stays **pure Search-layer domain only** throughout — no `Infrastructure/` code and no runtime path.

**Out of scope** (for both the proposal and the eventual apply):

- No persistence, EF Core, repositories, HTTP APIs, UI, MediatR, search infrastructure, full-text indexing, storage, or authorization/permission filtering.
- No query **execution**, matching, scoring, ranking, analyzer/tokenization, or evaluation engine — **result evaluation / matching is slice-026 (Optional / Deferred)** and is not implemented here.
- No **ownership, tenant, user context, sharing, scheduling, notifications, or permissions** — these are deferred to **Security / Wave 5** (no runtime search exposure before Security exists).
- No **created/updated audit timestamps**, no `IClock` dependency, and no **domain-event emission/dispatch** (nothing added under `AIX.Search/Events/`). Although the Wave 4 backlog note for slice-025 mentioned "with events", slice-025 **intentionally defers** saved-search domain events until a persistence/runtime/dispatch consumer exists (Wave 5+) — a conscious decision following the no-premature-abstraction rule (see design Decision 8).
- No changes to `AIX.Search.Contracts` / `SearchDocument`, the slice-023 criteria model / `SearchCriteriaErrors`, the slice-024 `SearchProjectionBuilder` / `SearchProjectionSource` / `SearchProjectionErrors`, `AIX.Documents`, `AIX.Metadata`, or `AIX.Documents.Contracts`.
- Do **not** pull slice-021 forward. Do **not** pull slice-026 forward. Do **not** modify production code or tests during the proposal.

## Capabilities

### New Capabilities

- `saved-search-aggregate`: A pure domain aggregate root in the `AIX.Search` bounded context that captures a reusable, named search definition — a strongly-typed identity, a validated name, an optional description, and a contained slice-023 `SearchCriteria` (including the empty/unconstrained form) — with construction-time validation and invariant-guarded rename/revise/describe behavior, independent of persistence, query execution, matching, ownership, and runtime exposure, and without coupling to or modifying the `SearchDocument` projection.

### Modified Capabilities

- _(none — no existing `openspec/specs/` capability changes behavior. `search-criteria-model` (slice-023), `search-projection-builder` (slice-024), and `search-projection-contract` (slice-022) are unchanged; the Saved Search aggregate is a net-new, separate capability that **reuses** the criteria model without altering it.)_

## Impact

| Area | Impact |
|------|--------|
| **Slice** | slice-025-saved-search-aggregate (Wave 4) — `ai/backlog/mvp/index.md`; depends on slice-023 (criteria model) |
| **Bounded contexts** | Adds a pure domain aggregate inside the existing `AIX.Search` domain assembly; **domain-only inside `AIX.Search`** (no `Infrastructure/`, no runtime) |
| **Apply-phase projects** | Aggregate + `SavedSearchId` + `SavedSearchErrors` added to `AIX.Search` `Domain/`; slice-025 tests added to the **existing** `backend/tests/AIX.Search.Tests` project. No code in the proposal phase |
| **Production references** | `AIX.Search` → `AIX.SharedKernel` + `AIX.Search.Contracts` (unchanged); **no new references**. `AIX.Search` MUST NOT reference `AIX.Documents`, `AIX.Documents.Contracts`, `AIX.Metadata`, or `AIX.Metadata.Contracts` |
| **Criteria reuse** | The aggregate **contains** a slice-023 `SearchCriteria` (composition); the criteria model and `SearchCriteriaErrors` are **unchanged** |
| **Identity** | New strongly-typed `SavedSearchId : StronglyTypedId<Guid>` with a `New()` factory, matching the `DocumentId` precedent |
| **Validation** | Malformed name/description reported via a **dedicated `SavedSearchErrors`** catalog (`Result`/`Error`); `SearchCriteriaErrors` and `SearchProjectionErrors` are left unchanged and owned by their slices |
| **Projection contract** | The aggregate does **not** reference, embed, or modify `SearchDocument`; `AIX.Search.Contracts` stays passive and unchanged; `SearchProjectionBuilder` is unchanged |
| **Deferred** | Result evaluation / matching (026); audit timestamps + domain events (until a persistence/dispatch consumer exists); ownership/tenant/user/sharing/permissions deferred to Security/Wave 5 — no runtime search exposure before Security exists; slice-021 stays deferred |
| **This change** | Proposal artifacts only (`proposal.md`, `design.md`, `tasks.md`, `spec.md`). No build/test/code impact until applied |
