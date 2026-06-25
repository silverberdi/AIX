## Context

Wave 4 is the **Search MVP Domain Foundation**, delivered **domain-first** in the `AIX.Search` bounded context (planning decision 2026-06-19, `ai/context/active-decisions.md`). Two Wave 4 slices are complete and archived:

- **slice-022** added the passive `AIX.Search.Contracts` project with the immutable `SearchDocument` projection and `SearchDocumentGroupValueInstance`.
- **slice-023** added the structured search criteria value objects inside the `AIX.Search` domain assembly.

slice-024 adds the missing piece between "captured document data" and "discoverable projection": a **pure projection builder** that maps already-available, already-completed document/capture data plus already-available schema identity into a `SearchDocument`.

**Current state (relevant facts):**

- `SearchDocument` (`AIX.Search.Contracts`) carries: `DocumentId : Guid`, `DocumentTypeId : Guid`, `DocumentTypeVersionId : Guid`, `State : string` (all required), plus optional descriptors `DocumentTypeCode : string?`, `VersionNumber : int?`, `SchemaBindingKey : string?`, and indexed values `StandaloneValues : IReadOnlyDictionary<string, string?>` (keyword-code-keyed) and `GroupValues : IReadOnlyList<SearchDocumentGroupValueInstance>` (each: `GroupCode`, optional `InstanceKey`, keyword-code-keyed `Values`). It is a passive, immutable DTO that takes defensive copies.
- The captured-metadata shape that real data arrives in is `AIX.Documents.Contracts.CapturedMetadataPayload` (`StandaloneValues` dict + `GroupInstances` list of `CapturedMetadataGroupInstance` with `GroupCode` / optional `InstanceKey` / `Values`). The schema identity shape is `AIX.Metadata.Contracts.DocumentSchemaContract` (`DocumentTypeId`, `DocumentTypeCode`, `DocumentTypeName`, `DocumentTypeVersionId`, `VersionNumber`, `SchemaBindingKey`, …). The `SearchDocument` field shape is deliberately compatible with both.
- The `AIX.Search` assembly is a **single project** with internal folders (`Domain/`, `Application/`, `Infrastructure/`, `Contracts/`, `Events/`) and references **`AIX.SharedKernel` only** today. Each BC in this repo is one assembly with these folders (`ai/context/architecture-map.md`); the repo explicitly avoids extra application assemblies ("Do not add a global `AIX.Application` project").
- The existing boundary test `SearchBoundaryTests.search_references_sharedkernel_only` (`backend/tests/AIX.Search.Tests/`) currently asserts `AIX.Search` references `AIX.SharedKernel` only and **not** `AIX.Search.Contracts`. The synced spec `openspec/specs/search-criteria-model/spec.md` encodes the same scenario.
- `AIX.Search.Tests` already references `AIX.Search.Contracts` and `AIX.Documents.Contracts` (the slice-022/023 boundary tests inspect those assemblies), so test-only adapters mapping from passive contracts are feasible. Adding a **test-only** `AIX.Metadata.Contracts` reference to `AIX.Search.Tests` (only if the test-only adapter needs `DocumentSchemaContract`) is permitted; the `AIX.Documents` / `AIX.Metadata` **domain** projects MUST NOT be referenced even in tests.
- Established domain style (`AIX.Documents.Domain`, slice-023): private constructor + static factory returning `Result<T>`, a static `*Errors` catalog, `ArgumentNullException.ThrowIfNull` for true programming errors, defensive copies of input collections, read-only exposed collections, value equality where it matters.

**Constraints for this change:** The **proposal phase introduces no code and no project/solution edits**. When the slice is **applied** (separately), scope stays **pure Search-layer only** — a Domain input value object plus an Application projection builder **inside `AIX.Search`**, with **no `Infrastructure/` code and no runtime path**: no persistence/EF/API/UI/MediatR/search-infra/indexing/storage/authorization, no query execution/matching/scoring/ranking, no Saved Search aggregate, no slice-021. The artifacts here fix the builder's shape, mapping rules, validation placement, and boundary decisions so the apply step cannot drift.

## Goals / Non-Goals

**Goals:**

- Define a **pure, deterministic** projection builder in `AIX.Search` that maps a Search-owned input model into an `AIX.Search.Contracts.SearchDocument`, with **no I/O, no mutation, no storage/indexing, no query/matching**.
- Define the **Search-owned input model** (immutable value object) the builder consumes, so the builder avoids any production reference to `AIX.Documents` / `AIX.Metadata` (domain **or** contracts).
- Fix the **mapping rules** for identities, lifecycle state, optional schema descriptors, and standalone + grouped keyword values.
- Decide **completed-only handling** and **missing-optional-descriptor handling** explicitly.
- Decide **where validation lives** (input value-object factory vs. builder) and keep the builder infallible over already-valid input.
- Lock in the **boundary decisions**: builder location, the one allowed new reference (`AIX.Search` → `AIX.Search.Contracts`), and the unchanged cross-BC prohibitions; preserve the slice-018 **test-only adapter** discipline for cross-BC input acquisition.

**Non-Goals:**

- No code or `backend/AIX.sln` edits in the **proposal phase**.
- No query execution, matching, scoring, ranking, analyzers/tokenization, or evaluation engine (slice-026, Optional/Deferred).
- No Saved Search aggregate (slice-025); no persistence, EF Core, repositories, HTTP APIs, UI, MediatR, search infrastructure, indexing, storage, or authorization filtering.
- No **production** source port/adapter reaching into `AIX.Documents` / `AIX.Metadata`; cross-BC input acquisition stays **test-only** this slice.
- No metadata-**semantic** validation; no changes to `SearchDocument`, `AIX.Documents`, `AIX.Metadata`, or `AIX.Documents.Contracts`.

## Decisions

### 1. Builder lives in the `AIX.Search` assembly (application layer), not a new project

The projection builder is added to the **existing `AIX.Search` assembly**, in the `Application/` folder (a pure application/mapping service, e.g. `SearchProjectionBuilder`); its Search-owned input model is a value object in `Domain/`. No new assembly is created.

**Rationale:** Each BC in this repo is a **single assembly** with internal `Domain/`/`Application/` folders, and the architecture map explicitly forbids a separate global application project. A projection builder maps a (validated) domain-side input into a transport projection — an application-layer concern — so the `Application/` folder is the natural home while keeping the value object (which carries invariants) in `Domain/`.

**Alternative considered (rejected):** Create a dedicated `AIX.Search.Application` assembly so the `AIX.Search` domain assembly could stay "SharedKernel only." Rejected — it contradicts the established single-assembly-per-BC convention and the "no extra application project" rule, adding structure (and a tests project) for a single pure mapper.

**Alternative considered (rejected):** Put the builder in `AIX.Search.Contracts`. Rejected — that project is asserted passive (no behavioral types; the slice-022 test forbids `Service`/`Validator`/`Query`/`Matcher`/`Criteria` names); adding a builder would break its passivity.

### 2. Allowed reference relaxed: `AIX.Search` → its own `AIX.Search.Contracts`

To emit `SearchDocument`, the `AIX.Search` assembly gains a project reference to its **own** passive `AIX.Search.Contracts`. The `SearchBoundaryTests.search_references_sharedkernel_only` test and the synced `search-criteria-model` "bounded-context isolation" requirement are updated to permit `AIX.Search.Contracts` while keeping **all cross-BC prohibitions** (`AIX.Documents`, `AIX.Documents.Contracts`, `AIX.Metadata`, `AIX.Metadata.Contracts`).

**Rationale:** A bounded context's domain/application code depending on its **own** passive contracts to produce them is a normal, isolation-preserving forward dependency. slice-023 forbade it only because the *criteria model* had no need for it; the *builder's* whole purpose is to produce the projection contract. The user's stated isolation constraints prohibit only Documents/Metadata references and require contracts stay passive — neither is violated. The criteria value objects themselves remain decoupled from `SearchDocument` by convention.

**Alternative considered (rejected):** Keep the assembly "SharedKernel only" and have the builder return a non-contract type. Rejected — the deliverable is a `SearchDocument` (the slice-022 contract); inventing a parallel projection type would fragment the model.

### 3. Search-owned input model — no production cross-BC reference

The builder consumes a **Search-owned input value object** (e.g. `SearchProjectionSource`) defined in `AIX.Search` `Domain/`, carrying contract-level primitives only:

| Input element | Type | Required? | Maps to `SearchDocument` field |
|---------------|------|-----------|-------------------------------|
| Document identity | `Guid` | required (non-empty) | `DocumentId` |
| Document type identity | `Guid` | required (non-empty) | `DocumentTypeId` |
| Document type version identity | `Guid` | required (non-empty) | `DocumentTypeVersionId` |
| Lifecycle state | `string` | required (non-empty/non-whitespace) | `State` |
| Document type code | `string?` | optional | `DocumentTypeCode` |
| Version number | `int?` | optional | `VersionNumber` |
| Schema binding key | `string?` | optional | `SchemaBindingKey` |
| Standalone values | `IReadOnlyDictionary<string, string?>` | optional (defaults empty) | `StandaloneValues` |
| Grouped values | `IReadOnlyList<…>` of (group code, optional instance key, keyword-code-keyed values) | optional (defaults empty) | `GroupValues` |

The grouped-value element is a Search-owned input type (e.g. `SearchProjectionGroupValueInstance`) mirroring `CapturedMetadataGroupInstance` / `SearchDocumentGroupValueInstance` in shape, using primitives only.

**Rationale:** Existing boundary tests forbid `AIX.Search` from referencing `AIX.Documents.Contracts` / `AIX.Metadata.Contracts` in production. A Search-owned input model keeps the builder pure and decoupled while the input shape stays deliberately **compatible** with `CapturedMetadataPayload` and `DocumentSchemaContract`, so a thin (test-only, or future production) adapter can fill it.

**Alternative considered (rejected):** Have the builder consume `AIX.Documents.Contracts` / `AIX.Metadata.Contracts` types directly. Rejected — it would add a production cross-BC reference that the slice-023 boundary test forbids and that the user's constraints disallow without a reviewed boundary change.

### 4. Mapping rules — pure structural copy, no merge, deterministic order

- Required identities and `State` map straight through.
- Optional descriptors (`DocumentTypeCode`, `VersionNumber`, `SchemaBindingKey`) map through when present; absent → left null (see Decision 6).
- `StandaloneValues` copies the keyword-code → value dictionary verbatim (defensive copy), preserving null values.
- Each grouped input instance maps to one `SearchDocumentGroupValueInstance` (group code, optional instance key, keyword-code-keyed values), preserving input **order** and **without merging or deduplicating** repeated group codes/instances.
- The builder takes/produces **defensive copies** and never mutates its input. Given identical input it always yields an equal `SearchDocument` (deterministic).

**Rationale:** The projection's field shape was designed (slice-022) to mirror the captured/grouped shape, so mapping is a faithful structural copy. Preserving order and not merging keeps the builder a transparent projection (a matcher/aggregator is a later, separate concern). Defensive copies match `SearchDocument`'s own constructor behavior and the domain style.

**Alternative considered (rejected):** Merge/normalize group instances or sort values. Rejected — that is evaluation/normalization policy (slice-026 territory) and would make the builder lossy and less predictable.

### 5. Validation lives at the input value-object factory; the builder is infallible

Well-formedness validation (required identities non-empty/non-`Guid.Empty`, state non-empty/non-whitespace; defensive copies of collections) lives at the **input value object's static factory**, returning `Result`/`Result<T>` with a domain `Error` from a **dedicated `SearchProjectionErrors` catalog** (mirroring slice-023's style). Projection-input errors are kept in `SearchProjectionErrors`; slice-023's `SearchCriteriaErrors` is **not** extended and remains owned by the criteria model. The **builder** then maps an **already-valid** input and returns a plain `SearchDocument` (no `Result`).

**Rationale:** Mirrors slice-023 (validate at the factory; compose/transform simply over already-valid values). Keeps the builder a pure, total function and avoids a redundant second validation layer. Validation asserts **well-formedness only** — it does **not** verify that codes/types/versions exist and does **not** evaluate anything.

**Alternative considered (rejected):** Make the builder return `Result<SearchDocument>` and validate inside it. Rejected — duplicates validation and couples the pure mapping step to error handling; the value-object factory is the single validation seam.

### 6. Missing optional schema descriptors are mapped through as absent, not errors

`DocumentTypeCode`, `VersionNumber`, and `SchemaBindingKey` are **optional** on both the input model and `SearchDocument`. When the source lacks them, the builder leaves the corresponding projection fields null/absent; this is **never** a validation error. Only the four required fields (`DocumentId`, `DocumentTypeId`, `DocumentTypeVersionId`, `State`) are mandatory.

**Rationale:** `SearchDocument` already models these as optional descriptors (slice-022). A document may be discoverable with only its identities + state; the optional descriptors are convenience facets for later display/filtering and must not block projection.

### 7. Completed-only is a caller precondition; the builder does not interpret lifecycle semantics

The input model represents an **already-completed/discoverable** document by contract — completion is enforced **upstream** (slice-020 `Complete`-with-capture enforcement), not re-derived in Search. The builder maps the lifecycle `State` string straight through and does **not** hard-code or interpret another bounded context's lifecycle vocabulary (e.g. it does not special-case the literal `"Completed"`).

**Rationale:** Hard-coding a discoverable-state literal would couple `AIX.Search` to `AIX.Documents`' lifecycle vocabulary, undermining BC isolation, and would duplicate completion logic that already lives in Documents. Treating completion as an input precondition keeps Search decoupled and the builder pure. The value-object factory still rejects an **empty/whitespace** state as malformed (well-formedness, not semantics).

**Alternative considered (rejected):** Have the builder reject non-completed documents by inspecting the state string. Rejected — it imports Documents' lifecycle vocabulary into Search and re-implements a completion rule that is already enforced upstream; it also conflicts with "no metadata-semantic validation."

### 8. Cross-BC input acquisition stays behind a test-only adapter (slice-018 pattern); production source port deferred

The builder is invoked in tests via a **test-only** adapter/helper that builds the Search-owned input from data shaped like `AIX.Documents.Contracts.CapturedMetadataPayload` / `CapturedMetadataGroupInstance` and `AIX.Metadata.Contracts.DocumentSchemaContract`, demonstrating end-to-end compatibility **without any production cross-BC reference**. No production source **port** (e.g. `ISearchProjectionSource`) is introduced this slice.

**Rationale:** There is **no runtime/store consumer** in Wave 4 (no exposure before Security, Wave 5), so a production fetching port has no implementer and would be a broad abstraction without concrete pressure (`ai/context/known-pitfalls.md`). The slice-018 discipline (real cross-BC wiring stays test-only until needed) keeps `AIX.Search` clean now and defers the production seam to whichever later slice introduces a runtime source.

**Alternative considered (rejected):** Define a production `ISearchProjectionSource` port now. Rejected — premature abstraction with no implementer; revisit when a runtime/store consumer exists.

### 9. Boundary protections (regression guards)

- `AIX.Search` MAY reference `AIX.SharedKernel` and (new) `AIX.Search.Contracts`; it **MUST NOT** reference `AIX.Documents`, `AIX.Documents.Contracts`, `AIX.Metadata`, or `AIX.Metadata.Contracts` in production.
- `AIX.Search.Contracts` / `SearchDocument` remain **passive** and **unchanged** (no behavior/ports added).
- `AIX.Documents` production **MUST NOT** reference `AIX.Metadata` (unchanged invariant).
- `AIX.Documents.Contracts` remains **passive** and **MUST NOT** be reverse-coupled (no `AIX.Search` reference added).

**Rationale:** These are the load-bearing isolation invariants from `ai/context/active-decisions.md` / `ai/context/known-pitfalls.md`. The apply slice enforces them with the updated forbidden-reference test (slice-016/022/023 precedent), relaxing only the single intra-BC `AIX.Search.Contracts` allowance.

### 10. Domain-first, no runtime exposure

No query execution, matching, API/UI, persistence, or indexing. Authorization filtering is **deferred to Wave 5**; per the capability dependency map Search depends on Security, so **no runtime/queryable search path** is delivered in Wave 4 — only the model and now the pure builder.

**Rationale:** Wave 4 planning decision; avoids shipping an unsecured search surface.

## Risks / Trade-offs

| Risk | Mitigation |
|------|------------|
| Relaxing the `AIX.Search` reference rule invites a future cross-BC reference | The updated boundary test still explicitly forbids `AIX.Documents`/`AIX.Documents.Contracts`/`AIX.Metadata`/`AIX.Metadata.Contracts`; only `AIX.Search.Contracts` is added |
| Scope creep into matching/aggregation during apply | Spec scenarios constrain the builder to a pure, order-preserving structural map; merging/matching/scoring is explicitly slice-026 |
| Builder importing another BC's lifecycle vocabulary | Decision 7: completion is a caller precondition; the builder maps `State` through and never special-cases literals |
| Adding behavior to `SearchDocument` or `AIX.Search.Contracts` | Builder lives in `AIX.Search`; `AIX.Search.Contracts` stays passive; apply re-asserts the passivity test |
| Drift between the Search-owned input model and the capture/schema contracts | Decision 3 maps each input field to its `CapturedMetadataPayload` / `DocumentSchemaContract` and `SearchDocument` counterpart; a test-only adapter exercises real contract shapes |
| Premature production source port | Decision 8: deferred; only a test-only adapter is added now |
| Reverse-coupling `AIX.Documents.Contracts` to Search | Explicit non-goal; apply re-asserts its zero-`AIX.Search` reference surface |

## Migration Plan

Not applicable for the proposal. When the slice is **applied** (separately, after approval):

1. Add the Search-owned input value object(s) to `AIX.Search` `Domain/` (`Result<T>` factory + a new dedicated `SearchProjectionErrors` catalog; defensive copies; required-field validation; optional descriptors nullable), referencing `AIX.SharedKernel` only for `Result`/`Error`. Do not extend slice-023's `SearchCriteriaErrors`.
2. Add the pure `SearchProjectionBuilder` to `AIX.Search` `Application/` (pure, deterministic, infallible map → `SearchDocument`); add the `AIX.Search` → `AIX.Search.Contracts` project reference.
3. Add slice-024 tests to the **existing** `backend/tests/AIX.Search.Tests` project (adding a **test-only** `AIX.Metadata.Contracts` reference only if the adapter needs `DocumentSchemaContract`): mapping tests (identities/state pass-through; standalone + grouped mapping with order preserved and no merge; optional descriptors present vs. absent), input-validation tests (missing/empty required fields → failed `Result` from `SearchProjectionErrors`), immutability/defensive-copy tests, a **test-only adapter** test deriving input from `AIX.Documents.Contracts` / `AIX.Metadata.Contracts`-shaped data, and the **updated** boundary test (`AIX.Search` references `AIX.SharedKernel` + `AIX.Search.Contracts` only; no `AIX.Documents` / `AIX.Documents.Contracts` / `AIX.Metadata` / `AIX.Metadata.Contracts`; `AIX.Search.Contracts` passive; `SearchDocument` and `AIX.Documents.Contracts` unchanged and not reverse-coupled).
4. Run local `dotnet restore/build/test` on `backend/AIX.sln` (developer-run); confirm `SearchDocument` passivity and `AIX.Documents.Contracts` surface are unchanged.
5. Update control docs (`ai/backlog/mvp/index.md`, `ai/tasks/current-task.md`, `ai/context/current-state.md`, `ai/context/memory.md`) and hand off to slice-025 (Saved Search aggregate); confirm slice-021 remains deferred.

## Open Questions

- **Final naming** of the input value object(s) and builder (`SearchProjectionSource` / `SearchProjectionGroupValueInstance` / `SearchProjectionBuilder`) and the `SearchProjectionErrors` entries — indicative here, finalized at apply time; cosmetic to the model intent (the dedicated, separate-from-`SearchCriteriaErrors` catalog decision stands).
- **Builder shape** — a static method vs. a stateless instance service. Both satisfy "pure/deterministic"; finalized at apply time consistent with the repo's existing pure-service style.
- **Input model placement** — `Domain/` (chosen, since it carries validation invariants) vs. `Application/` alongside the builder; finalized at apply time without affecting behavior.
