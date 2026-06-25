## Why

Wave 4 is the **Search MVP Domain Foundation**: model how completed documents become discoverable through structured, metadata-driven search, delivered **domain-first** (planning decision 2026-06-19 — `ai/context/active-decisions.md`, `ai/backlog/mvp/index.md`). slice-022 is **complete and archived** (the passive `AIX.Search.Contracts` project with the immutable `SearchDocument` projection and `SearchDocumentGroupValueInstance`), and slice-023 is **complete and archived** (the structured search criteria domain model inside `AIX.Search`). The discoverable *shape* of a document and the *query intent* now exist, but nothing yet **produces** a `SearchDocument` from real document/capture data. This change delivers **slice-024 — Search projection builder (pure)** (`ai/backlog/mvp/index.md`): a pure, deterministic builder that maps already-available completed-document and schema data into a `SearchDocument` projection, before any Saved Search aggregate (slice-025) or match/evaluation policy (slice-026).

## What Changes

- Establish a **pure, deterministic search projection builder** inside the `AIX.Search` bounded context that produces an `AIX.Search.Contracts.SearchDocument` from already-available, already-completed document/capture data plus already-available schema/read-model identity data. It performs **no I/O, no storage/indexing, no query execution, no matching/scoring/ranking, and no mutation** of its inputs.
- Define a **Search-owned input model** (immutable value object / input DTO) that the builder consumes. The builder takes its inputs through this Search-owned abstraction rather than by referencing the `AIX.Documents` or `AIX.Metadata` **domain** projects, and (per the existing boundary tests) without a **production** reference to `AIX.Documents.Contracts` / `AIX.Metadata.Contracts`.
- Define the **mapping rules** from input data into the projection:
  - Document identity, document type identity, and document type version identity map straight through to the corresponding required `SearchDocument` fields.
  - Standalone captured keyword values (keyword-code → value) map into `SearchDocument.StandaloneValues`.
  - Grouped captured keyword values (group code, optional instance key, keyword-code → value) map into `SearchDocument.GroupValues` as `SearchDocumentGroupValueInstance` entries.
  - Optional schema descriptors (`DocumentTypeCode`, `VersionNumber`, `SchemaBindingKey`) map through when present and are left absent (null) when missing — missing optional descriptors are **not** errors.
- Decide **completed-only handling**: the input model represents an **already-completed/discoverable** document by contract (a caller precondition upstream of Search, established by slice-020). The builder maps the lifecycle state through and does **not** re-interpret or hard-code another bounded context's lifecycle vocabulary.
- Decide **validation placement**: well-formedness validation (required identities present and non-empty, non-empty state) lives at the **input value object's factory** (returning `Result`/`Result<T>` with a domain `Error` from a **dedicated `SearchProjectionErrors` catalog**, separate from slice-023's `SearchCriteriaErrors`), mirroring the slice-023 style; the builder itself stays a pure, infallible mapping over an already-valid input.
- Apply the **slice-018 test-only adapter discipline** to input *acquisition*: tests construct the Search-owned input from data shaped like `AIX.Documents.Contracts` (`CapturedMetadataPayload` / `CapturedMetadataGroupInstance`) and `AIX.Metadata.Contracts` (`DocumentSchemaContract`) via a **test-only** mapping, proving cross-BC compatibility without any production cross-BC reference. Only the **`AIX.Search.Tests`** project may add these **test-only** references (`AIX.Search.Contracts`, `AIX.Documents.Contracts`, `AIX.Metadata.Contracts`) — strictly for boundary tests and the test-only adapter, never the `AIX.Documents` / `AIX.Metadata` **domain** projects. A production source **port** is deferred until a runtime/store consumer exists (Wave 5+).
- **Relax one intra-BC boundary rule** so the builder can emit the projection: `AIX.Search` may reference its **own** passive `AIX.Search.Contracts` project. The forbidden references are unchanged — `AIX.Search` still MUST NOT reference `AIX.Documents`, `AIX.Documents.Contracts`, `AIX.Metadata`, or `AIX.Metadata.Contracts`.
- Preserve existing boundaries (no regressions):
  - `AIX.Search` MUST NOT reference the `AIX.Documents` or `AIX.Metadata` domain projects, nor `AIX.Documents.Contracts` / `AIX.Metadata.Contracts` in production.
  - `AIX.Search.Contracts` remains **passive** (no behavior, no ports added; `SearchDocument` is unchanged).
  - `AIX.Documents.Contracts` remains **passive** and is **not reverse-coupled** (no `AIX.Search` reference added).

**Proposal vs. apply:** This proposal phase introduces **no code and no project/solution edits**. When the slice is **applied** (separately, after approval), the apply phase **may add the input value object and the builder to the `AIX.Search` assembly**, add a project reference from `AIX.Search` to `AIX.Search.Contracts`, update the boundary test accordingly, and add slice-024 tests to the **existing** `backend/tests/AIX.Search.Tests` project. Scope stays **pure Search-layer only** throughout — a Domain input value object plus an Application projection builder **inside `AIX.Search`**, with **no `Infrastructure/` code and no runtime path**: no persistence, EF Core, APIs, UI, MediatR, search infrastructure, full-text indexing, storage, authorization filtering, query execution, matching, scoring, ranking, Saved Search aggregate, or slice-021.

**Out of scope** (for both the proposal and the eventual apply):

- No persistence, EF Core, repositories, HTTP APIs, UI, MediatR, search infrastructure, full-text indexing, storage, or authorization/permission filtering.
- No query **execution**, matching, scoring, ranking, analyzer/tokenization, or evaluation engine (matching against a `SearchDocument` is slice-026, Optional/Deferred).
- No **Saved Search aggregate** (slice-025).
- No production source **port/adapter** that reaches into `AIX.Documents` / `AIX.Metadata` (domain or contracts); cross-BC input acquisition stays behind **test-only** adapters this slice.
- No changes to `AIX.Search.Contracts` / `SearchDocument`, `AIX.Documents`, `AIX.Metadata`, or `AIX.Documents.Contracts` shapes/behavior.
- No metadata-**semantic** validation (the builder maps already-validated/captured values; it does not re-validate them or verify codes/types exist).
- Do **not** pull slice-021 forward. Do **not** modify production code or tests during the proposal.

## Capabilities

### New Capabilities

- `search-projection-builder`: A pure, deterministic builder inside the `AIX.Search` bounded context that maps an already-completed document's identity, type/version identity, lifecycle state, and captured standalone + grouped keyword values (supplied through a Search-owned input model) into an `AIX.Search.Contracts.SearchDocument` projection — without I/O, mutation, storage/indexing, query execution, matching, scoring, ranking, or metadata-semantic re-validation, and without production references to other bounded contexts.

### Modified Capabilities

- `search-criteria-model`: Relax the **bounded-context isolation** requirement so the `AIX.Search` assembly MAY reference its **own** passive `AIX.Search.Contracts` project (required so the projection builder can emit `SearchDocument`). All cross-BC prohibitions are unchanged — `AIX.Search` still MUST NOT reference `AIX.Documents`, `AIX.Documents.Contracts`, `AIX.Metadata`, or `AIX.Metadata.Contracts`; the criteria value objects themselves remain decoupled from `SearchDocument`.

## Impact

| Area | Impact |
|------|--------|
| **Slice** | slice-024-search-projection-builder (Wave 4) — `ai/backlog/mvp/index.md`; depends on slice-022, slice-023 (and the schema shape from slice-014, capture shape from slice-016/017) |
| **Bounded contexts** | Adds a pure projection builder + Search-owned input model inside the existing `AIX.Search` assembly; **domain/application-only inside `AIX.Search`** (no `Infrastructure/`, no runtime) |
| **Apply-phase projects** | Builder + input value object added to `AIX.Search` (`Application/` + `Domain/` folders); `AIX.Search` gains a project reference to `AIX.Search.Contracts`; slice-024 tests added to the **existing** `backend/tests/AIX.Search.Tests` project. No code in the proposal phase |
| **Production references** | `AIX.Search` → `AIX.SharedKernel` + `AIX.Search.Contracts` **only** (new reference is intra-BC, forward); `AIX.Search` MUST NOT reference `AIX.Documents`, `AIX.Documents.Contracts`, `AIX.Metadata`, or `AIX.Metadata.Contracts` in production |
| **Test-only references** | `AIX.Search.Tests` may add **test-only** references to `AIX.Search.Contracts`, `AIX.Documents.Contracts`, and `AIX.Metadata.Contracts` — solely for boundary tests and the test-only adapter; it MUST NOT reference the `AIX.Documents` or `AIX.Metadata` domain projects |
| **Boundary test** | `SearchBoundaryTests.search_references_sharedkernel_only` updated to permit `AIX.Search.Contracts` while keeping all cross-BC prohibitions |
| **Cross-BC inputs** | Builder consumes a Search-owned input model; tests derive inputs from `AIX.Documents.Contracts` / `AIX.Metadata.Contracts`-shaped data via a **test-only** adapter (slice-018 pattern); production source port deferred |
| **Error catalog** | Malformed projection input reported via a **dedicated `SearchProjectionErrors`** catalog; slice-023's `SearchCriteriaErrors` is left unchanged and owned by the criteria model |
| **Passivity** | `AIX.Search.Contracts` / `SearchDocument` unchanged and still passive; `AIX.Documents.Contracts` unchanged and not reverse-coupled |
| **Deferred** | Saved Search (025), match policy (026); authorization filtering deferred to Wave 5 — no runtime search exposure before Security exists; slice-021 stays deferred |
| **This change** | Proposal artifacts only (`proposal.md`, `design.md`, `tasks.md`, `spec.md`). No build/test/code impact until applied |
