## Context

Wave 4 is the **Search MVP Domain Foundation**, delivered **domain-first** in the `AIX.Search` bounded context (planning decision 2026-06-19, `ai/context/active-decisions.md`). Three Wave 4 slices are complete and archived:

- **slice-022** added the passive `AIX.Search.Contracts` project with the immutable `SearchDocument` projection and `SearchDocumentGroupValueInstance`.
- **slice-023** added the structured search **criteria model** inside `AIX.Search` `Domain/`: an `ISearchCriterion` marker, six per-facet criteria (`DocumentIdentityCriterion`, `DocumentTypeCriterion`, `DocumentTypeVersionCriterion`, `LifecycleStateCriterion`, `StandaloneKeywordCriterion`, `GroupedKeywordCriterion`), a `SearchCriteriaErrors` catalog, and a `SearchCriteria` root that composes already-valid criteria as an implicit AND, deduplicates equivalents, and exposes a well-defined `SearchCriteria.Empty` (unconstrained) form.
- **slice-024** added the pure `SearchProjectionBuilder` (+ `SearchProjectionSource`, `SearchProjectionGroupValueInstance`, `SearchProjectionErrors`) and the intra-BC `AIX.Search` → `AIX.Search.Contracts` reference.

slice-025 adds the next domain-first step: a **Saved Search aggregate** — a named, reusable definition that captures a `SearchCriteria` so the same query intent can be referred to again. It executes nothing.

**Current state (relevant facts):**

- The `AIX.Search` assembly (`backend/src/AIX.Search/`) has internal folders (`Domain/`, `Application/`, `Infrastructure/`, `Contracts/`, `Events/`) and references **`AIX.SharedKernel` + `AIX.Search.Contracts` only** (the slice-024 allowance). It already contains the slice-023 criteria model and the slice-024 projection builder in `Domain/` and `Application/`.
- `SearchCriteria` (`AIX.Search.Domain`) is an immutable root: `IReadOnlyList<ISearchCriterion> Criteria`, `bool IsUnconstrained`, a static `SearchCriteria.Empty`, `Create(IEnumerable<ISearchCriterion>)` / `Create(params ISearchCriterion[])` factories, and value-based equality (set semantics).
- `AIX.SharedKernel.Primitives` provides `Result`, `Result<T>`, `Error(string Code, string Message)`, `StronglyTypedId<TValue>` (an abstract `record`), `Entity<TId>` (`Id` with `protected init`), `IClock`/`SystemClock`, and `DomainEvent`/`CorrelationId`.
- Established conventions: strongly-typed IDs are `sealed record XId(Guid Value) : StronglyTypedId<Guid>` with a static `New()` (e.g. `DocumentId`). Aggregates derive from `Entity<TId>` with a private constructor + static `Result<T>` factory and a dedicated `*Errors` catalog (e.g. `Document` / `DocumentErrors`). The `Document` aggregate also records in-aggregate `DomainEvent`s (using `IClock` for `OccurredOn`) exposed via a read-only `DomainEvents` list — but those events are **collected**, not dispatched (no MediatR in the domain).
- An `AIX.Search.Tests` project already exists (`backend/tests/AIX.Search.Tests/`) with the slice-023/024 tests and boundary tests. slice-025 tests are added **here** — no new tests project.
- Boundary invariants (`ai/context/active-decisions.md`, `ai/context/known-pitfalls.md`): BCs reference `AIX.SharedKernel` (and, for Search, its own passive contracts) only; cross-BC integration via contracts/events, never BC-to-BC project references; `AIX.Documents` production must not reference `AIX.Metadata`; `AIX.Documents.Contracts` stays passive; "no premature abstraction" — do not add ports/seams without a concrete consumer.

**Constraints for this change:** The **proposal phase introduces no code and no project/solution edits**. When the slice is **applied** (separately), scope stays **pure Search-layer domain only** — the aggregate, its identity type, and a dedicated errors catalog in `AIX.Search` `Domain/`, plus tests in the existing `AIX.Search.Tests` project. No `Infrastructure/`, no runtime path: no persistence/EF/API/UI/MediatR/search-infra/indexing/storage/authorization, no query execution/matching/scoring/ranking, no ownership/tenant/permissions, no slice-021/slice-026 work. The artifacts here fix the aggregate's identity, fields, validation, behavior, and boundary decisions so the apply step cannot drift.

## Goals / Non-Goals

**Goals:**

- Model a **Saved Search aggregate root** in `AIX.Search` `Domain/` that captures a **reusable, named search definition** built on the slice-023 `SearchCriteria` model.
- Give it a **strongly-typed identity** (`SavedSearchId`) consistent with the repo's `StronglyTypedId<Guid>` precedent.
- Fix the **minimum MVP fields** (identity, name, optional description, contained criteria) and their **construction-time validation** via `Result`/`Result<T>` + a dedicated `SavedSearchErrors` catalog.
- Define **invariant-guarded, pure behavior** for editing the definition (rename, revise criteria, change description) that re-enforces the same invariants and performs no I/O/execution.
- Decide explicitly: **empty criteria allowed**, **timestamps deferred**, **domain events deferred**, **ownership/tenant/permissions deferred to Security/Wave 5**.
- Lock in the **boundary decisions** so apply cannot drift: aggregate location, no new references, criteria reused by composition, projection contract left passive/unchanged.

**Non-Goals:**

- No code or `backend/AIX.sln` edits in the **proposal phase**.
- No persistence, EF Core, repositories, HTTP APIs, UI, MediatR, search infrastructure, indexing, storage, or authorization filtering.
- No query **execution**, matching, scoring, ranking, or evaluation engine — **result evaluation is slice-026 (Optional / Deferred)**.
- No ownership/tenant/user context, sharing, scheduling, notifications, or permissions (deferred to Security/Wave 5).
- No changes to `SearchCriteria` / `SearchCriteriaErrors`, `SearchProjectionBuilder` / `SearchProjectionSource` / `SearchProjectionErrors`, `SearchDocument` / `AIX.Search.Contracts`, `AIX.Documents`, `AIX.Metadata`, or `AIX.Documents.Contracts`.

## Decisions

### 1. Saved Search is an **aggregate root**, not a value object

`SavedSearch` is modeled as an **aggregate root** deriving from `AIX.SharedKernel.Primitives.Entity<SavedSearchId>`, placed in `backend/src/AIX.Search/Domain/`. It has a **stable identity** independent of its attribute values, owns its contained `SearchCriteria`, and is the consistency boundary for name/description/criteria invariants.

**Rationale:** A saved search is something a user *keeps and refers back to*: two saved searches with the same name and criteria are still **distinct** saved searches, and a saved search remains "the same one" after it is renamed or its criteria are revised. That is identity-bearing entity behavior, not value-object (interchangeable-by-value) behavior. The backlog names it the "Saved Search aggregate" and the repo's aggregate precedent is `Document : Entity<DocumentId>`.

**Alternative considered (rejected):** Model it as an immutable value object (a record compared by value). Rejected — value equality would make two identically-named definitions indistinguishable and would make "rename" produce a *different* object rather than the same saved search changed; it also contradicts the aggregate framing.

### 2. Identity: strongly-typed `SavedSearchId : StronglyTypedId<Guid>`

Introduce `public sealed record SavedSearchId(Guid Value) : StronglyTypedId<Guid>(Value)` with a static `SavedSearchId New() => new(Guid.NewGuid())`, mirroring `DocumentId`. The factory generates the identity (`New()`); the aggregate rejects a `Guid.Empty` identity if one is ever supplied.

**Rationale:** Strongly-typed IDs are the established project convention (`DocumentId`, `DocumentTypeId`, `DocumentTypeVersionId`, `UserId`, …) and prevent primitive-obsession / id-mixups. Using the same `StronglyTypedId<Guid>` base keeps the model consistent and (later) persistence/serialization-friendly without committing to persistence now.

**Alternative considered (rejected):** A bare `Guid` identity. Rejected — inconsistent with the codebase and loses type safety. **Alternative (rejected):** a human-readable slug/string id — premature (a presentation/uniqueness concern) and unnecessary for the domain model.

### 3. The aggregate **contains** a `SearchCriteria` directly (composition)

`SavedSearch` holds a `SearchCriteria` instance by value/composition (`public SearchCriteria Criteria { get; private set; }`), not a reference-by-id to some external criteria store.

**Rationale:** `SearchCriteria` (slice-023) is already an immutable, self-validating root designed to be carried by later slices; composing it directly reuses that model verbatim (no re-modeling of filters) and keeps the saved definition self-contained. There is no separate criteria persistence to reference. This is exactly the "one cohesive value to carry/evaluate" that slice-023's design anticipated for slice-025.

**Alternative considered (rejected):** Re-flatten criteria into the aggregate (duplicate the per-facet model). Rejected — duplicates slice-023 and diverges over time. **Alternative (rejected):** reference criteria by an external id — there is no criteria store; premature.

### 4. Minimum MVP fields: identity, name, optional description, criteria

The aggregate carries exactly:

| Field | Type | Required? | Notes |
|-------|------|-----------|-------|
| Identity | `SavedSearchId` | required (generated) | Decision 2 |
| Name | `string` | **required** | non-empty/non-whitespace, trimmed, max 200 |
| Description | `string?` | optional | nullable; trimmed; whitespace-only normalized to `null`; max 1000 |
| Criteria | `SearchCriteria` | required (may be `Empty`) | Decision 3 / Decision 6 |

No other fields are introduced this slice.

**Rationale:** These are the minimum needed to express a *named, reusable* definition. Name is the human handle; description is a common, low-cost optional annotation; criteria is the actual reusable intent. Everything else (timestamps, ownership, sharing) is deferred (Decisions 7–8) as not yet justified.

### 5. Validation at the factory + a dedicated `SavedSearchErrors` catalog; behavior re-validates

Construction goes through a private constructor + static `Result<SavedSearch> Create(...)` factory that validates **well-formedness only**:

- **Name**: non-null, non-empty, non-whitespace; trimmed; rejected if it exceeds the maximum length of **200** chars.
- **Description**: optional — `null` allowed; trimmed; **whitespace-only normalized to `null`**; rejected if it exceeds the maximum length of **1000** chars.
- **Criteria**: non-null (`ArgumentNullException.ThrowIfNull` for a true null-reference programming error); any valid `SearchCriteria` (including `Empty`) is accepted.

Failures return `Result<SavedSearch>.Failure(error)` carrying a domain `Error` from a **dedicated `SavedSearchErrors`** catalog (e.g. `NameRequired`, `NameTooLong`, `DescriptionTooLong`). `SearchCriteriaErrors` and `SearchProjectionErrors` are **not** extended — each catalog stays owned by its slice. The mutating behaviors (Decision 6) re-run the same name/description validation and return `Result`.

**Rationale:** Mirrors the proven `Document` / `DocumentErrors` style (private ctor + `Result<T>` factory + `*Errors`, `ArgumentNullException.ThrowIfNull` only for programming errors). Validation asserts **structural well-formedness** only — it does **not** verify that referenced codes/types/ids exist and does **not** evaluate criteria. The bounds (name 200, description 1000) are fixed for this slice and guard against unbounded strings.

**Alternative considered (rejected):** Throw exceptions for invalid name/description. Rejected — expected-invalid input is reported via `Result`, per the engineering principles and slice-023/024 precedent. **Alternative (rejected):** extend `SearchCriteriaErrors`. Rejected — keeps catalogs slice-owned and avoids cross-coupling.

### 6. Invariant-guarded mutating behavior (pure, `Result`-returning) — included in this slice

`SavedSearch` is mutable **in this slice** through explicit, invariant-guarding operations only — no public setters. This is a fixed scope decision, not an open question:

- `Result Rename(string newName)` — re-validates the name rules and replaces `Name`.
- `Result Revise(SearchCriteria newCriteria)` — replaces the contained `Criteria` (null-guard; accepts `Empty`).
- `Result Describe(string? newDescription)` — re-applies the description rules (normalize/clear/bound).

Each is pure (no I/O), returns `Result`, re-applies the construction validation rules, and leaves the aggregate **unchanged on failure**.

**Rationale:** A *reusable* definition is naturally editable; modeling rename/revise/describe gives the aggregate real invariant-protecting behavior and concrete tests (the user explicitly asked "what tests prove invariants"). Keeping mutation behind methods (not setters) preserves the consistency boundary. These operations are pure domain behavior and introduce no infrastructure.

**Alternative considered (rejected):** Make the aggregate immutable (create-only) and defer all editing. Rejected — a saved search that can never be renamed/revised is an impoverished model, and the editing invariants are exactly what this domain slice should fix and test. The three mutators are therefore in scope for slice-025 and are **not** deferred.

### 7. Audit timestamps are **deferred** (not domain data this slice)

No `CreatedAt` / `UpdatedAt` fields are added. The aggregate does **not** take an `IClock`.

**Rationale:** There is **no persistence and no runtime** in Wave 4, so created/updated timestamps would be **audit/persistence concerns with no consumer** — exactly the "no premature abstraction" pitfall. The user gated timestamps on "only if justified"; they are not justified yet. They are naturally introduced by whichever later slice adds persistence/runtime (Wave 5+), where an `IClock` already has meaning. (`Document.CreatedAt` exists because Documents has a creation/runtime path; Search does not, yet.)

**Alternative considered (rejected):** Add `CreatedAt`/`UpdatedAt` now via `IClock`. Rejected — premature audit data with no store/consumer; couples a pure model to a clock for no behavioral benefit.

### 8. Domain events are **deferred** — confirmed decision (no event emission this slice)

This slice **confirms** that `SavedSearch` emits **no** `DomainEvent`s, takes **no** `IClock`, and adds **nothing** under `AIX.Search/Events/`. This is a conscious architecture decision, not an open question.

**Rationale:** The `Document` aggregate records events, but those exist to be **dispatched** by a runtime/application path; Search has **no dispatcher, no MediatR, no runtime consumer** in Wave 4, and `DomainEvent.OccurredOn` would require an `IClock` that (per Decision 7) has no runtime meaning yet. Emitting events with no consumer is premature surface area — a direct application of the **no-premature-abstraction rule** (`ai/context/known-pitfalls.md`), mirroring slice-024's discipline of deferring a seam until a concrete consumer exists. Although the Wave 4 backlog note for slice-025 mentioned "with validation and events", slice-025 **intentionally defers** saved-search events until a persistence/runtime/dispatch consumer exists (Wave 5+); the aggregate's shape leaves room to add events then without breaking the model.

**Alternative considered (rejected):** Record `SavedSearchDefined` / `SavedSearchRenamed` / `SavedSearchCriteriaRevised` events now. Rejected for this slice — no dispatcher/consumer and a forced clock dependency; this is revisited only when a runtime/persistence path lands.

### 9. Ownership / tenant / user context / sharing / permissions are **deferred to Security / Wave 5**

The aggregate carries **no** owner, tenant, creator, ACL, visibility, or sharing fields, and enforces no authorization.

**Rationale:** Per the capability dependency map Search depends on **Security**, and Wave 4 explicitly delivers **no runtime search exposure before Security exists** (`ai/backlog/mvp/index.md`). Ownership/permissions are a Security/Wave 5 concern; modeling them now would either be unused placeholders or pull Wave 5 forward. The user's scope excludes them outright.

### 10. Decoupled from the projection transport; boundary protections (regression guards)

- `SavedSearch` references the slice-023 criteria model (same assembly) and `AIX.SharedKernel` primitives only. It does **not** reference, embed, wrap, or add behavior to `AIX.Search.Contracts` / `SearchDocument`, and does **not** touch `SearchProjectionBuilder`.
- `AIX.Search` continues to reference **`AIX.SharedKernel` + `AIX.Search.Contracts` only**; this slice adds **no new project references** and MUST NOT reference `AIX.Documents`, `AIX.Documents.Contracts`, `AIX.Metadata`, or `AIX.Metadata.Contracts`.
- `AIX.Search.Contracts` / `SearchDocument` remain **passive** and **unchanged**; `AIX.Documents` production MUST NOT reference `AIX.Metadata`; `AIX.Documents.Contracts` remains **passive** and **not reverse-coupled**.

**Rationale:** These are the load-bearing isolation invariants. A saved *query definition* belongs with the *query model* (criteria), not the *projection transport*; coupling them would risk making `SearchDocument` behavior-rich (its slice-022 passivity is unchanged). The apply slice re-asserts these with the existing boundary tests (slice-022/023/024 precedent), adding no new allowance.

### 11. Domain-first, no runtime exposure

No query execution, matching, API/UI, persistence, or indexing. Result evaluation/matching remains **slice-026 (Optional / Deferred)**.

**Rationale:** Wave 4 planning decision; avoids shipping an unsecured search surface and keeps slice-025 a pure model.

## Risks / Trade-offs

| Risk | Mitigation |
|------|------------|
| Scope creep into persistence/runtime (timestamps, events, repository) during apply | Decisions 7–8 defer timestamps + events with rationale; spec scenarios constrain slice-025 to a pure, execution-free model; tasks forbid `Infrastructure/`/runtime code |
| Deferring events diverges from the backlog's "with events" note | Decision 8 is a confirmed decision recording the divergence with rationale (no dispatcher/consumer, forced clock; no-premature-abstraction rule); the model leaves room to add events later when a consumer exists |
| Adding behavior to / coupling with `SearchDocument` or `AIX.Search.Contracts` | Decision 10: aggregate reuses the criteria model only; apply re-asserts contracts stay passive/unchanged and `SearchProjectionBuilder` is untouched |
| Pulling ownership/permissions (Wave 5) forward | Decision 9: no owner/tenant/ACL fields; deferred to Security/Wave 5; spec states authorization is out of scope |
| Pulling matching (slice-026) forward | Decision 11: no evaluation; the aggregate stores intent only; spec forbids execution/matching |
| Accidental new cross-BC reference from `AIX.Search` | Decision 10 + existing boundary tests (slice-022/023/024) re-asserted; no new references added |
| Mutable aggregate weakens invariants | Decision 6: mutation only via `Result`-returning methods that re-validate; no public setters; failure leaves state unchanged |
| Unbounded name/description strings | Decision 5: bounded lengths validated at the factory and on every mutation |
| Extending the wrong errors catalog | Decision 5: a dedicated `SavedSearchErrors`; `SearchCriteriaErrors`/`SearchProjectionErrors` left unchanged |

## Migration Plan

Not applicable for the proposal. When the slice is **applied** (separately, after approval):

1. Add `SavedSearchId` (`sealed record … : StronglyTypedId<Guid>` with `New()`) and a dedicated `SavedSearchErrors` catalog to `backend/src/AIX.Search/Domain/`, referencing `AIX.SharedKernel` only.
2. Add the `SavedSearch` aggregate (`Entity<SavedSearchId>`; private ctor + static `Result<SavedSearch> Create(...)`; `Name`/`Description`/`Criteria` with read-only exposure; invariant-guarded `Rename` / `Revise` / `Describe` returning `Result`; defensive use of the already-immutable `SearchCriteria`). No new project references; no `Infrastructure/`; no events/timestamps/clock.
3. Add slice-025 tests to the **existing** `backend/tests/AIX.Search.Tests` project: factory validation (name required/whitespace/too-long; description null/whitespace-normalized/too-long), criteria containment (incl. `Empty` accepted), identity (`New()` distinct, identity-based behavior), mutating-behavior invariants (rename/revise/describe success + failure-leaves-state-unchanged), and a boundary/regression test asserting `AIX.Search` still references `AIX.SharedKernel` + `AIX.Search.Contracts` only (no Documents/Metadata), `AIX.Search.Contracts`/`SearchDocument` unchanged and passive, `AIX.Documents.Contracts` not reverse-coupled, and `SearchProjectionBuilder` / criteria model unchanged.
4. Run local `dotnet restore/build/test` on `backend/AIX.sln` (developer-run); confirm no regression to `SearchDocument` passivity, the `AIX.Documents.Contracts` zero-`AIX.Search` surface, and the `AIX.Documents` → no-`AIX.Metadata` invariant.
5. Update control docs (`ai/backlog/mvp/index.md`, `ai/tasks/current-task.md`, `ai/context/current-state.md`, `ai/context/memory.md`) and hand off to slice-026 (Optional / Deferred match policy) — confirm slice-021 and slice-026 remain deferred and are not pulled forward.

## Open Questions

- **None blocking.** The previously-open items are now **confirmed decisions**: domain events are deferred (Decision 8), the `Rename` / `Revise` / `Describe` mutators are **included** in this slice (Decision 6), and the name (max 200) / description (max 1000) length bounds are **fixed** (Decision 5).
- **Final type/method naming** of `SavedSearch`, `SavedSearchId`, `SavedSearchErrors`, and the mutator methods is the only remaining cosmetic detail — the indicative names above are expected to stand and do not affect the model intent.
