## Why

Wave 4 is the **Search MVP Domain Foundation**: model how completed documents become discoverable through structured, metadata-driven search, **domain-first** (planning decision recorded 2026-06-19 — `ai/context/active-decisions.md`, `ai/backlog/mvp/index.md`). This change delivers **slice-022 — Search BC scaffold + search projection contract**, the first Wave 4 slice (`ai/backlog/mvp/index.md`). Before any query model (slice-023), projection builder (slice-024), or Saved Search aggregate (slice-025) can exist, the new `AIX.Search` bounded context needs an explicit intent and a **passive search projection contract** that describes the discoverable shape of a completed document — defined once, at the contract level, without coupling Search to other bounded contexts' domains.

## What Changes

- Establish the **`AIX.Search` bounded-context intent**: Search owns the model of how completed documents are made discoverable. It is domain-first and consumes other contexts only through approved, read-only contracts.
- **Decision (made now, not deferred):** the search projection contract lives in a **separate, passive `AIX.Search.Contracts` project** — a dedicated contracts assembly under the `AIX.Search` bounded context, following the `AIX.Documents.Contracts` / `AIX.Metadata.Contracts` precedent. `SearchDocument` and its supporting projection DTOs are defined there.
- Define a **passive `SearchDocument` projection contract** describing a discoverable document shape. The projection carries:
  - **Document identity** (the document identifier),
  - **Document type / version identity** (document type identity and the bound version identity),
  - **Document state** (the discoverable lifecycle state, e.g. completed),
  - **Indexed metadata / keyword values** (standalone keyword values and grouped keyword values that make a document findable).
- Define the projection types as **immutable, passive DTOs** (no behavior, no ports, no query execution). Prefer **contract-level primitives** (e.g. `Guid`, `string`, read-only collections); do **not** reference `AIX.SharedKernel` unless a specific primitive is justified (and `AIX.Search.Contracts` currently needs none).
- Clarify **allowed cross-BC inputs**: the `SearchDocument` projection is **compatible with data derived from approved read-only contracts** (e.g. `AIX.Documents.Contracts`, `AIX.Metadata.Contracts`); it does not itself depend on or embed those contract types. `AIX.Search.Contracts` MUST NOT depend on `AIX.Documents`, `AIX.Metadata`, or `AIX.Search` **domain** projects.
- Protect existing boundaries (no regressions):
  - `AIX.Search.Contracts` MUST NOT reference `AIX.Documents`, `AIX.Metadata`, or `AIX.Search` domain projects directly.
  - `AIX.Documents` production MUST NOT reference `AIX.Metadata`.
  - `AIX.Documents.Contracts` MUST remain passive and MUST NOT be reverse-coupled (no Search reference added to it; its zero-reference surface is unchanged).

**Proposal vs. apply:** This proposal phase introduces **no code and no project/solution edits**. When the slice is **applied** (separately, after approval), the apply phase **may create or update the `AIX.Search.Contracts` project** and its passive DTOs and add the `AIX.Search.Contracts.Tests` project. Scope remains **domain/contracts-only** throughout.

**Out of scope** (for both the proposal and the eventual apply):

- No persistence, EF Core, APIs, UI, MediatR, search infrastructure, full-text indexing, storage, or authorization filtering.
- No query execution and no structured query / criteria model (slice-023).
- No search projection builder / mapper (slice-024).
- No Saved Search aggregate (slice-025) and no match/evaluation policy (slice-026).
- Do **not** pull slice-021 forward. Do **not** modify production code or tests during the proposal.

## Capabilities

### New Capabilities

- `search-projection-contract`: Establishes the `AIX.Search` bounded-context intent and a passive, immutable `SearchDocument` projection contract (document identity, document type/version identity, document state, indexed metadata/keyword values), defined in a separate passive `AIX.Search.Contracts` project, that is compatible with data derived from approved read-only cross-BC contracts and that preserves existing bounded-context isolation.

### Modified Capabilities

- _(none — no existing `openspec/specs/` capability changes behavior; Search is a net-new bounded context. Existing capture specs are unaffected.)_

## Impact

| Area | Impact |
|------|--------|
| **Slice** | slice-022-search-bc-scaffold-projection-contract (Wave 4, first slice) — `ai/backlog/mvp/index.md` |
| **Bounded contexts** | Establishes `AIX.Search` intent + a separate passive `AIX.Search.Contracts` project for the search projection; contracts/domain-only |
| **Apply-phase projects** | `AIX.Search.Contracts` (+ `AIX.Search.Contracts.Tests`) created/updated at apply time; added to `backend/AIX.sln`. No code in the proposal phase |
| **Boundary protections** | `AIX.Search.Contracts` → no `AIX.Documents`/`AIX.Metadata`/`AIX.Search` domain references; `AIX.Documents` → no `AIX.Metadata`; `AIX.Documents.Contracts` stays passive, not reverse-coupled |
| **Allowed cross-BC inputs** | Projection is compatible with data derived from approved read-only contracts (`AIX.Documents.Contracts`, `AIX.Metadata.Contracts`); domain coupling, if ever needed, deferred behind test-only adapters (slice-018 pattern) in later slices |
| **Primitives** | Contract-level primitives preferred (`Guid`/`string`/read-only collections); no `AIX.SharedKernel` reference unless a primitive is justified |
| **Deferred** | Query model (023), projection builder (024), Saved Search (025), match policy (026); authorization filtering deferred to Wave 5 — no runtime search exposure before Security exists |
| **This change** | Proposal artifacts only (`proposal.md`, `design.md`, `tasks.md`, `spec.md`). No build/test/code impact until applied |
