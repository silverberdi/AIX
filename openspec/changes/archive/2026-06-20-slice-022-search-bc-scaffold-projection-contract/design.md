## Context

Wave 3 (Capture MVP core, slices 016–020) is complete and reviewed (**PASS**, `docs/reviews/wave-3-domain-review.md`). The Wave 4 planning decision (2026-06-19, `ai/context/active-decisions.md`) establishes Wave 4 as the **Search MVP Domain Foundation**, delivered **domain-first** in a new **`AIX.Search`** bounded context. slice-022 is the first Wave 4 slice: it establishes the Search BC intent and a **passive search projection contract** describing the discoverable shape of a completed document.

**Current state (relevant facts):**

- A skeleton `AIX.Search` project already exists under `backend/src/AIX.Search/` (folders `Domain/`, `Application/`, `Contracts/`, `Events/`, `Infrastructure/`, plus `AssemblyReference.cs`), referencing **`AIX.SharedKernel` only**. It currently contains no Search types.
- `AIX.Documents.Contracts` is a passive, **zero-project-reference** contracts assembly (`CapturedMetadataPayload`, `CapturedMetadataGroupInstance`, `CaptureValidationResult`, `CaptureValidationError`). It mirrors `VersionMetadataPayload` shape: standalone keyword values keyed by keyword code, plus repeatable group instances (group code, optional instance key, keyword-code-keyed values).
- `AIX.Metadata.Contracts` exposes renderer/schema DTOs (e.g. `DocumentSchemaContract`: `DocumentTypeId`, `DocumentTypeCode`, `DocumentTypeName`, `DocumentTypeVersionId`, `VersionNumber`, `SchemaBindingKey`, fields/groups/layout) with no `AIX.SharedKernel` dependency.
- Existing boundary rules (`ai/context/active-decisions.md`, `ai/context/architecture-map.md`): BCs reference `AIX.SharedKernel` only; cross-BC integration via contracts/events, not BC-to-BC project references; `AIX.Documents` production must not reference `AIX.Metadata`; `AIX.Documents.Contracts` must stay passive.

**Constraints for this change:** The **proposal phase introduces no code and no project/solution edits**. When the slice is **applied** (separately), the apply phase **may create/update the `AIX.Search.Contracts` project and its passive DTOs** (plus a tests project) — scope stays **domain/contracts-only** throughout, with no persistence/EF/API/UI/MediatR/search-infra/indexing/storage/authorization. The artifacts here define intent and contract shape so the apply step can implement them within scope.

## Goals / Non-Goals

**Goals:**

- Record the **`AIX.Search` bounded-context intent**: Search owns the model of how completed documents become discoverable; domain-first; consumes other contexts only via approved read-only contracts.
- Specify the **passive `SearchDocument` projection contract** shape at the contract level: document identity, document type/version identity, document state, and indexed metadata/keyword values (standalone + grouped).
- Lock in **boundary decisions** so a later apply slice cannot drift: where the projection contract lives (`AIX.Search.Contracts`), what it may reference, and what it must never reference.
- Define **allowed cross-BC inputs** (approved read-only contracts only) and the rationale for keeping the projection passive.
- Enumerate **deferred work** (query model, projection builder, Saved Search, match policy, authorization filtering) so scope stays tight.

**Non-Goals:**

- No code or `backend/AIX.sln` edits in the **proposal phase** (project/DTO creation happens in the apply phase, contracts-only).
- No structured query / criteria model (slice-023), no projection builder/mapper (slice-024), no Saved Search aggregate (slice-025), no match/evaluation policy (slice-026).
- No persistence, EF Core, repositories, HTTP APIs, UI, MediatR, search infrastructure, full-text indexing, storage, or authorization/permission filtering.
- No query execution, ranking, scoring, or analyzer/tokenization concerns.
- No changes to `AIX.Documents`, `AIX.Metadata`, or `AIX.Documents.Contracts`.

## Decisions

### 1. Search BC intent — domain-first, contract-driven inputs

`AIX.Search` owns the **discoverability model** for completed documents. It is delivered domain-first: passive contracts and (in later slices) pure policies/aggregates, with **no runtime exposure** until Security exists (Wave 5). Search receives the data it needs to build projections only through **approved, read-only cross-BC contracts**; it never reaches into another context's domain.

**Rationale:** Matches the Wave 4 planning decision and the established cross-BC integration rule (contracts/events, not BC project references). Keeps Search loosely coupled and testable in isolation.

**Alternative considered:** Let Search read `AIX.Documents.Domain` / `AIX.Metadata.Domain` directly to assemble projections. **Rejected** — violates BC isolation and the explicit Wave 4 guardrails; would couple Search to volatile domain internals.

### 2. Projection contract location — a separate, passive `AIX.Search.Contracts` project (decided)

The `SearchDocument` projection and its supporting projection types live in a **separate, passive `AIX.Search.Contracts` project** — a dedicated contracts assembly under the `AIX.Search` bounded context, following the `AIX.Documents.Contracts` / `AIX.Metadata.Contracts` precedent. This is **decided now**, not left as an apply-time open question. The apply phase creates/updates this project (and an `AIX.Search.Contracts.Tests` project) and adds them to `backend/AIX.sln`; the existing in-folder `AIX.Search/Contracts/` location is **not** used for the projection contract.

`AIX.Search.Contracts` MUST NOT reference `AIX.Documents`, `AIX.Metadata`, or `AIX.Search` domain projects. It prefers **contract-level primitives** and does **not** reference `AIX.SharedKernel` unless a specific primitive is justified (see Decision 3a); for slice-022 no such primitive is needed.

**Rationale:** A dedicated passive contracts assembly keeps the projection shape stable and shareable (later by a builder in slice-024 and a query/match model in 023/026) without dragging Search domain behavior along, and gives a clean assembly boundary for forbidden-reference tests (the slice-016 precedent). Separating contracts from the `AIX.Search` domain assembly mirrors how capture contracts were separated from `AIX.Documents.Domain`.

**Alternative considered (rejected):** Place the projection in the existing `AIX.Search/Contracts/` folder inside the `AIX.Search` domain assembly. Rejected — co-locating contracts with domain code muddies the dependency boundary and makes "contracts reference no domain" harder to assert at the assembly level.

**Alternative considered (rejected):** Place the projection inside `AIX.Search` domain. Rejected — the projection is a transport/shape concern consumed across slices; a passive contract keeps it dependency-minimal and reusable.

### 3. `SearchDocument` projection shape (contract-level)

The projection carries exactly the discoverability essentials for a completed document. The projection owns its own field shape; it is **compatible with data derived from** the listed read-only contracts but does **not** embed or directly consume those contract types:

| Element | Contract intent | Compatible source (read-only contract) |
|---------|-----------------|-----------------------------------------|
| **Document identity** | The document's stable identifier | Documents side (document id) |
| **Document type identity** | Document type id (+ code where useful) | `AIX.Metadata.Contracts` (`DocumentTypeId`, `DocumentTypeCode`) |
| **Document type version identity** | Bound version id (+ version number / binding key) | `AIX.Metadata.Contracts` (`DocumentTypeVersionId`, `VersionNumber`, `SchemaBindingKey`) |
| **Document state** | Discoverable lifecycle state (e.g. `Completed`) | Documents side (document state) |
| **Indexed standalone values** | Keyword-code-keyed values that make a document findable | shape compatible with `AIX.Documents.Contracts` `CapturedMetadataPayload.StandaloneValues` |
| **Indexed group values** | Repeatable group instances (group code, optional instance key, keyword-code-keyed values) | shape compatible with `AIX.Documents.Contracts` `CapturedMetadataGroupInstance` |

The projection types are **immutable passive DTOs** (record/init-only, read-only collections, defensive copies), with **no behavior, no ports, no query/filter logic**. A future mapper (slice-024) is responsible for translating approved read-only contract data into the projection; slice-022 only fixes the projection's own shape.

**Rationale:** Mirrors the proven passive-DTO style of `CapturedMetadataPayload` and `DocumentSchemaContract`. Owning its own shape (rather than re-exporting other contracts) keeps `AIX.Search.Contracts` free of cross-BC references. Carrying type/version identity makes projections version-aware (consistent with the schema-binding model) so later query/match slices can filter by type and version.

**Alternative considered:** A flat string→string property bag for all metadata. **Rejected** — loses group/instance structure that capture already models and that search filtering will need; structured shape mirrors `VersionMetadataPayload`/`CapturedMetadataPayload`.

### 3a. Primitives — contract-level only, no SharedKernel

The projection uses **contract-level primitives**: `Guid` for identities, `string`/`string?` for codes, names, state, and keyword values, and read-only collections (`IReadOnlyDictionary<string, string?>`, `IReadOnlyList<...>`) for indexed values. `AIX.Search.Contracts` does **not** reference `AIX.SharedKernel`.

**Rationale:** A passive cross-BC contract should stay dependency-minimal (the `AIX.Documents.Contracts` / `AIX.Metadata.Contracts` precedent — neither references `AIX.SharedKernel`). No SharedKernel primitive (e.g. `Error`, typed ids) is required to express the projection shape; introducing one would couple the contract surface without benefit.

**If a SharedKernel primitive were ever needed**, the slice would have to justify it explicitly against this rule; for slice-022 none is, so the reference is omitted.

### 4. Allowed cross-BC inputs — approved contracts only

The projection contract may be populated only from **approved read-only contracts**: `AIX.Documents.Contracts` (captured metadata shape) and `AIX.Metadata.Contracts` (type/version/schema identity). Any future need for domain coupling must go **behind a test-only adapter** (the slice-018 `ICaptureMetadataValidator` pattern) in a later slice — not in this one.

**Rationale:** Preserves BC isolation while giving Search the inputs it needs. The slice-018 pattern is the project's established escape hatch for domain coupling without production cross-BC references.

### 5. Boundary protections (regression guards)

- `AIX.Search.Contracts` **MUST NOT** reference `AIX.Documents`, `AIX.Metadata`, or `AIX.Search` **domain** projects. It prefers contract-level primitives and does not reference `AIX.SharedKernel` (Decision 3a).
- `AIX.Documents` production **MUST NOT** reference `AIX.Metadata` (unchanged invariant).
- `AIX.Documents.Contracts` **MUST remain passive** and **MUST NOT be reverse-coupled**: this slice adds no reference from `AIX.Documents.Contracts` to `AIX.Search`, and does not change its zero-reference surface.

**Rationale:** These are the load-bearing isolation invariants from `ai/context/active-decisions.md` and `ai/context/known-pitfalls.md`. The apply slice should enforce them with forbidden-reference tests (the slice-016 precedent).

### 6. Domain-first, no runtime exposure

No query execution, no API/UI, no persistence/indexing. Authorization filtering is **deferred to Wave 5** (Authorization MVP); per the capability dependency map, Search depends on Security, so **no runtime/queryable search path** is delivered in Wave 4 — only the model.

**Rationale:** Wave 4 planning decision; avoids shipping an unsecured search surface.

## Risks / Trade-offs

| Risk | Mitigation |
|------|------------|
| Scope creep into query/builder/Saved Search during apply | Spec scenarios constrain slice-022 to intent + passive projection contract; query model is explicitly slice-023+ |
| Accidental domain reference from `AIX.Search` to `AIX.Documents`/`AIX.Metadata` | Apply slice adds forbidden-reference tests (slice-016 pattern); design fixes allowed references explicitly |
| Reverse-coupling `AIX.Documents.Contracts` to Search | Explicit non-goal; apply slice asserts `AIX.Documents.Contracts` zero-reference surface is unchanged |
| Structural drift between projection and capture/metadata contracts | Projection mirrors `CapturedMetadataPayload` group/standalone shape and `DocumentSchemaContract` identity fields; document the mapping intent now |
| Existing `AIX.Search` skeleton tempts premature code | This change is proposal-only; no code/csproj edits until the slice is applied |
| Building authorization filtering early | Explicitly deferred to Wave 5; called out as a non-goal and pitfall |

## Migration Plan

Not applicable for the proposal. When the slice is **applied** (separately, after approval):

1. Create/update the passive `AIX.Search.Contracts` project (`net9.0`, no `AIX.Documents`/`AIX.Metadata`/`AIX.Search` domain references, no `AIX.SharedKernel`) and add it to `backend/AIX.sln`.
2. Implement the passive `SearchDocument` projection contract and supporting DTOs there (immutable, no behavior/ports).
3. Add an `AIX.Search.Contracts.Tests` project and forbidden-reference / passive-contract tests (slice-016 pattern); confirm `AIX.Documents.Contracts` surface is unchanged.
4. Run local `dotnet restore/build/test` on `backend/AIX.sln` (developer-run).
5. Update control docs (`ai/backlog/mvp/index.md`, `ai/tasks/current-task.md`, `ai/context/current-state.md`, `ai/context/memory.md`) and hand off to slice-023.

## Open Questions

- **Identity field surface in the projection** — exact inclusion of optional descriptors (e.g. `DocumentTypeCode`, `VersionNumber`, `SchemaBindingKey`) alongside the required ids. Cosmetic to the contract intent fixed here; finalized at apply time using contract-level primitives.
- **Document-side identity/state source contract** — whether document id + state arrive via `AIX.Documents.Contracts` (today metadata-focused) or a thin additional read-only contract feeding the future mapper (slice-024). To confirm during apply without reverse-coupling or domain references; does not affect the projection's own passive shape.
