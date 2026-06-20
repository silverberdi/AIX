## Context

Wave 4 is the **Search MVP Domain Foundation**, delivered **domain-first** in the `AIX.Search` bounded context (planning decision 2026-06-19, `ai/context/active-decisions.md`). slice-022 is **complete and archived**: it established the `AIX.Search` BC intent and added the passive `AIX.Search.Contracts` project with the immutable `SearchDocument` projection and `SearchDocumentGroupValueInstance`. slice-023 is the next domain-first step: model the **structured search criteria** a caller can express against that discoverable shape — as pure domain value objects — without executing, matching, or persisting anything.

**Current state (relevant facts):**

- The `AIX.Search` domain assembly exists at `backend/src/AIX.Search/` (folders `Domain/`, `Application/`, `Contracts/`, `Events/`, `Infrastructure/`, plus `AssemblyReference.cs`) and references **`AIX.SharedKernel` only**. It currently contains no domain types — `Domain/` holds only `.gitkeep`.
- An `AIX.Search.Tests` project **already exists** at `backend/tests/AIX.Search.Tests/` (references `AIX.Search`; xUnit/FluentAssertions/NSubstitute; currently a placeholder test). slice-023 tests are added **here** — no new/duplicate tests project is created.
- `AIX.SharedKernel.Primitives` provides the validation primitives this slice will reuse: `Result`, `Result<T>`, and `Error(string Code, string Message)` (`backend/src/AIX.SharedKernel/Primitives/Result.cs`), plus `StronglyTypedId<TValue>`.
- `SearchDocument` (slice-022, `AIX.Search.Contracts`) carries: `DocumentId : Guid`, `DocumentTypeId : Guid`, `DocumentTypeVersionId : Guid`, `State : string`, `StandaloneValues : IReadOnlyDictionary<string, string?>` (keyed by keyword code), and `GroupValues : IReadOnlyList<SearchDocumentGroupValueInstance>` (each with `GroupCode`, optional `InstanceKey`, and keyword-code-keyed `Values`).
- The established domain validation style: private constructor + static factory returning `Result<T>`, with domain errors collected in a static `*Errors` catalog (e.g. `DocumentErrors`); `ArgumentNullException.ThrowIfNull` for true programming errors; defensive copies of incoming collections; read-only exposed collections.
- Boundary invariants (`ai/context/active-decisions.md`, `ai/context/architecture-map.md`): BCs reference `AIX.SharedKernel` only; cross-BC integration via contracts/events, not BC-to-BC project references; `AIX.Documents` production must not reference `AIX.Metadata`; `AIX.Documents.Contracts` must stay passive.

**Constraints for this change:** The **proposal phase introduces no code and no project/solution edits**. When the slice is **applied** (separately), the apply phase **may add the criteria value objects to the `AIX.Search` domain assembly** and add slice-023 tests to the **existing** `backend/tests/AIX.Search.Tests` project (which already exists and references `AIX.Search`) — scope stays **domain-only** throughout, with no persistence/EF/API/UI/MediatR/search-infra/indexing/storage/authorization, and no matching/execution. The artifacts here fix the model's shape and validation intent so the apply step stays within scope.

## Goals / Non-Goals

**Goals:**

- Model **structured search criteria** as pure, immutable domain value objects inside the `AIX.Search` bounded context, expressing *what to look for* across the six facets the `SearchDocument` projection exposes (document identity, document type identity, document type version identity, lifecycle state, standalone keyword values, grouped keyword values).
- Provide a **criteria root** value object that composes the individual criterion value objects into one structured query intent (an implicit AND of supplied filters), including a well-defined **empty / unconstrained** form.
- Define **construction-time validation** for malformed criteria via `Result`/`Result<T>` + a domain `Error` catalog, with no exceptions for expected-invalid input and no matching/execution.
- Keep criteria **independent of query execution** and **shape-compatible** with `SearchDocument` (same facets, contract-level primitives) **without** embedding, extending, or adding behavior to `SearchDocument` / `AIX.Search.Contracts`.
- Lock in **boundary decisions** so the apply slice cannot drift: where the model lives (`AIX.Search` domain), what it may reference (`AIX.SharedKernel` only), and what it must never reference.

**Non-Goals:**

- No code or `backend/AIX.sln` edits in the **proposal phase** (value-object/tests creation happens at apply time, domain-only).
- No query **execution**, matching, scoring, ranking, analyzers/tokenization, or evaluation engine (matching against `SearchDocument` is slice-026, Optional/Deferred).
- No **projection builder/mapper** (slice-024), **Saved Search aggregate** (slice-025; no naming/persistence/events for criteria), or **match/evaluation policy** (slice-026).
- No persistence, EF Core, repositories, HTTP APIs, UI, MediatR, search infrastructure, full-text indexing, storage, or authorization/permission filtering.
- No changes to `AIX.Search.Contracts` / `SearchDocument`, `AIX.Documents`, `AIX.Metadata`, or `AIX.Documents.Contracts`.

## Decisions

### 1. Criteria live in the `AIX.Search` **domain** assembly (not contracts)

The criteria value objects are **pure domain types** placed in the existing `AIX.Search` domain assembly (e.g. under `backend/src/AIX.Search/Domain/`), not in `AIX.Search.Contracts`. They reference **`AIX.SharedKernel` only** (for `Result`/`Error`).

**Rationale:** Search criteria are domain behavior/policy inputs (with validation invariants), not a passive transport contract. `AIX.Search.Contracts` must remain a passive DTO surface (slice-022 decision and its passive-contract tests); putting validating value objects there would violate that. The domain assembly already references `AIX.SharedKernel` only, matching the existing `AIX.Documents.Domain` value-object precedent (`DocumentId`, `DocumentCapturedMetadata`, `DocumentCaptureReadiness`).

**Alternative considered (rejected):** Put criteria in `AIX.Search.Contracts`. Rejected — adds behavior/validation to a project asserted to be passive; breaks the slice-022 boundary tests and the contracts/domain separation.

### 2. Criteria are **shape-compatible** with `SearchDocument`, decoupled from it

Each criterion targets the same facet `SearchDocument` exposes, using the **same contract-level primitives** (`Guid` for identities, `string` for state / keyword codes / group codes / values). Criteria do **not** reference `AIX.Search.Contracts`, do **not** embed or wrap `SearchDocument`, and do **not** add any behavior to `SearchDocument`.

**Rationale:** Keeps `SearchDocument` passive (its slice-022 invariant) while ensuring a later matcher (slice-026) can evaluate a criterion against a projection field-for-field. Decoupling avoids a domain→contracts dependency and keeps each side independently testable. Whether the matcher takes a dependency direction (criteria reading a projection) is deferred to slice-026; slice-023 fixes only the criteria shape.

**Alternative considered (rejected):** Have criteria hold/extend `SearchDocument` or live alongside it in contracts. Rejected — couples the query model to the projection transport and risks making the projection behavior-rich.

### 3. Criterion value objects — one per facet, validated via `Result<T>`

Define an immutable value object per facet, each constructed through a static factory returning `Result<T>` (private constructor; `Error` on malformed input). Indicative shape (final names finalized at apply time):

| Facet | Criterion value object | Carries (contract-level primitives) | Compatible `SearchDocument` field |
|-------|------------------------|--------------------------------------|-----------------------------------|
| Document identity | `DocumentIdentityCriterion` | one or more `Guid` document ids | `DocumentId` |
| Document type identity | `DocumentTypeCriterion` | a `Guid` document type id (one or more) | `DocumentTypeId` |
| Document type version identity | `DocumentTypeVersionCriterion` | a `Guid` document type version id (one or more) | `DocumentTypeVersionId` |
| Lifecycle state | `LifecycleStateCriterion` | one or more non-empty `string` state values | `State` |
| Standalone keyword value | `StandaloneKeywordCriterion` | non-empty keyword code + expected `string?` value | `StandaloneValues[keywordCode]` |
| Grouped keyword value | `GroupedKeywordCriterion` | non-empty group code + non-empty keyword code + expected `string?` value | `GroupValues[*].Values[keywordCode]` |

Each value object exposes its data through read-only members and takes **defensive copies** of any incoming collections. Equality is value-based (records / value semantics) so duplicate criteria can be deduplicated by the root.

**Rationale:** Mirrors the proven `AIX.Documents.Domain` style (factory + `Result<T>` + `*Errors`). One value object per facet keeps each filter's invariants local and the model extensible without a god-object.

**Alternative considered (rejected):** A single flat "filter bag" of string→string. Rejected — loses identity typing, group/instance structure, and per-facet validation; the structured shape mirrors `CapturedMetadataPayload`/`SearchDocument`.

**Note on operators:** slice-023 models **equality / membership** filtering only (a value equals an expected value, or an identity is in a supplied set). **Ranges, comparison operators, partial/text match, and boolean OR/NOT composition are out of scope** for this slice (they belong to a later, explicitly-scoped extension) to keep the first criteria model minimal and execution-agnostic.

### 4. Criteria root — simple composition of already-valid criteria

A `SearchCriteria` root value object **composes already-valid** per-facet criteria into a single structured query intent, interpreted as an **implicit conjunction (AND)** of the supplied filters. Because each child criterion is produced by its own `Result<T>` factory (Decision 3), the child criteria handed to the root are **already valid** — the root does **not** re-run or aggregate child-criterion validation. The root:

- **composes** the supplied criteria into one structured intent (implicit AND),
- **deduplicates equivalent criteria** (relying on value equality from Decision 3),
- supports a well-defined **empty / unconstrained** instance (no filters), and
- validates only **root-level well-formedness** where applicable (e.g. a null criterion reference is a programming error via `ArgumentNullException.ThrowIfNull`).

For this slice the root is kept as **simple composition**: if no root-level invariant can fail, the root may expose a plain constructor / factory rather than a `Result<SearchCriteria>`; a `Result`-returning factory is used only if a genuine root-level well-formedness rule exists. This slice does **not** introduce a raw-input or builder object that would accept unvalidated child input and aggregate errors.

**Rationale:** A single root gives later slices (Saved Search 025, matcher 026) one cohesive value to carry/evaluate. Keeping validation at the criterion factory (Decision 3) avoids a second, redundant validation layer and an unvalidated-input builder. Empty criteria is a legitimate "match all discoverable documents" intent and must be representable without being treated as malformed. AND-only composition matches the minimal, execution-agnostic scope (see Decision 3 note).

**Alternative considered (rejected):** A raw-input builder/root that accepts unvalidated child input and aggregates child validation errors. Rejected for this slice — it duplicates the criterion-factory validation and adds an unvalidated-input surface; child criteria are validated at their own factories instead.

**Alternative considered (rejected):** Model arbitrary boolean expression trees (AND/OR/NOT) now. Rejected — premature for the MVP domain foundation and overlaps query-execution concerns; deferred.

### 5. Validation rules (malformed criteria) — `Result`/`Error`, no execution

Validation occurs at the **individual criterion factory** and returns failures as `Error` values (no throwing for expected-invalid input; `ArgumentNullException.ThrowIfNull` only for null references that are programming errors). Representative rules (final catalog finalized at apply time, e.g. a `SearchCriteriaErrors` catalog):

- Keyword codes and group codes MUST be non-null and non-whitespace.
- Identity criteria MUST contain at least one identifier and reject empty/`Guid.Empty` identifiers.
- Membership/value sets MUST NOT be empty when the criterion's purpose is to constrain (an empty set is rejected rather than silently matching everything).
- State values MUST be non-empty/non-whitespace strings.

The `SearchCriteria` root (Decision 4) composes **already-valid** criteria; it does **not** re-aggregate child-criterion validation errors. It deduplicates equivalent criteria rather than rejecting them and only enforces root-level well-formedness where a genuine root invariant exists.

Validation asserts only **well-formedness** of the criteria — it does **not** evaluate criteria against any `SearchDocument` and does **not** verify that referenced codes/types exist (no cross-BC lookup).

**Rationale:** Matches the engineering principle of failing fast on malformed input via `Result` while keeping the model pure and execution-free. No registry/metadata validation keeps `AIX.Search` decoupled from `AIX.Metadata`.

### 6. Boundary protections (regression guards)

- `AIX.Search` **MUST NOT** reference `AIX.Documents` or `AIX.Metadata` domain projects; it references **`AIX.SharedKernel` only**.
- The criteria model **MUST NOT** reference `AIX.Search.Contracts` / `SearchDocument`, and **MUST NOT** add behavior to `SearchDocument` (its slice-022 passivity is unchanged).
- `AIX.Documents.Contracts` **MUST remain passive** and **MUST NOT be reverse-coupled** (no `AIX.Search` reference added).

**Rationale:** These are the load-bearing isolation invariants from `ai/context/active-decisions.md` / `ai/context/known-pitfalls.md`. The apply slice should enforce them with forbidden-reference tests (the slice-016/slice-022 precedent), adding `AIX.Search` to the asserted set.

### 7. Domain-first, no runtime exposure

No query execution, matching, API/UI, or persistence. Authorization filtering is **deferred to Wave 5**; per the capability dependency map Search depends on Security, so **no runtime/queryable search path** is delivered in Wave 4 — only the model.

**Rationale:** Wave 4 planning decision; avoids shipping an unsecured search surface.

## Risks / Trade-offs

| Risk | Mitigation |
|------|------------|
| Scope creep into matching/execution during apply | Spec scenarios constrain slice-023 to a validated, execution-free model; matching is explicitly slice-026 |
| Adding behavior to `SearchDocument` or coupling criteria to `AIX.Search.Contracts` | Criteria live in the domain assembly and reference contract-level primitives only; design forbids referencing/extending the projection; apply asserts `AIX.Search.Contracts` stays passive |
| Accidental domain reference from `AIX.Search` to `AIX.Documents`/`AIX.Metadata` | Apply slice adds forbidden-reference tests (slice-016/022 pattern); `AIX.Search` references `AIX.SharedKernel` only |
| Over-modeling operators (ranges/OR/NOT/text) too early | Decision 3/4 scope the first model to equality/membership + AND; richer operators deferred to a later explicit slice |
| Drift between criteria facets and the projection shape | Decision 2 table maps each criterion to its `SearchDocument` field using the same primitives; reviewed at apply time |
| Validation reaching into metadata to verify codes/types exist | Explicit non-goal — validation checks well-formedness only; no cross-BC lookup, preserving `AIX.Search` isolation |
| Reverse-coupling `AIX.Documents.Contracts` to Search | Explicit non-goal; apply asserts its zero-reference surface is unchanged |

## Migration Plan

Not applicable for the proposal. When the slice is **applied** (separately, after approval):

1. Add the pure criteria value objects to the `AIX.Search` domain assembly (`backend/src/AIX.Search/Domain/`), referencing `AIX.SharedKernel` only — no `AIX.Documents`/`AIX.Metadata`/`AIX.Search.Contracts` references.
2. Implement per-facet criterion value objects with `Result<T>` factories and a `SearchCriteriaErrors` catalog (immutable, defensive copies, value equality), plus the `SearchCriteria` root as simple composition of already-valid criteria (deduplication + empty/unconstrained support; root-level well-formedness only where a genuine invariant exists).
3. Add slice-023 tests to the **existing** `backend/tests/AIX.Search.Tests` project (do not create a new/duplicate tests project): malformed-criteria validation tests (at the criterion factory level), root composition + deduplication + empty/unconstrained tests, immutability tests, and a forbidden-reference test asserting `AIX.Search` references no `AIX.Documents`/`AIX.Metadata` domains and the criteria model does not reference `AIX.Search.Contracts`.
4. Run local `dotnet restore/build/test` on `backend/AIX.sln` (developer-run); confirm `AIX.Documents.Contracts` surface and `SearchDocument` passivity are unchanged.
5. Update control docs (`ai/backlog/mvp/index.md`, `ai/tasks/current-task.md`, `ai/context/current-state.md`, `ai/context/memory.md`) and hand off to slice-024 (projection builder); confirm slice-021 remains deferred.

## Open Questions

- **Final naming of criterion value objects and the errors catalog** — indicative names above (`SearchCriteria`, `*Criterion`, `SearchCriteriaErrors`) are finalized at apply time; cosmetic to the model intent fixed here.
- **Single-value vs. set semantics per identity facet** — whether each identity criterion accepts a single id or a set (membership) is finalized at apply time; the design assumes membership sets to keep filters expressive while staying equality-based.
- **Matcher dependency direction** — whether a future matcher (slice-026) lives with the criteria, the projection, or a separate policy, and which side it references, is deferred to slice-026; slice-023 fixes only the criteria shape and validation.
