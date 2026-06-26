# Wave 4 Domain Review — Search MVP Domain Foundation

**Date:** 2026-06-26  
**Scope:** Slices 022–025 (Search BC scaffold + passive projection contract, structured query criteria model, pure projection builder, saved-search aggregate). Slice 026 (optional / deferred search match / evaluation policy) assessed for defer/continue only — not implemented.  
**Reviewer role:** Architectural / domain review (no implementation; no production code, tests, or OpenSpec specs modified)

---

## Executive summary

Wave 4 established the **Search** bounded context as a pure, isolated domain foundation. The work delivered four cohesive, side-effect-free pieces:

- **slice-022** — a passive `AIX.Search.Contracts` package defining the discoverable projection shape (`SearchDocument`, `SearchDocumentGroupValueInstance`) using contract-level primitives only.
- **slice-023** — the structured `SearchCriteria` query-intent model in `AIX.Search.Domain` (a deduplicated AND-composition of per-facet `ISearchCriterion` filters, with a well-defined unconstrained/empty form).
- **slice-024** — a pure, deterministic `SearchProjectionBuilder` plus the Search-owned `SearchProjectionSource` input model, mapping source input into a `SearchDocument` by faithful structural copy.
- **slice-025** — the pure `SavedSearch` aggregate (`SavedSearchId`, `SavedSearchErrors`) capturing reusable, named search intent by composing the slice-023 criteria model.

The boundary is **healthy**: the `AIX.Search` production assembly references only `AIX.SharedKernel` + `AIX.Search.Contracts`. There is **no production reference** to `AIX.Documents`, `AIX.Documents.Contracts`, `AIX.Metadata`, or `AIX.Metadata.Contracts`. `AIX.Search.Contracts` is dependency-free and passive (no project references, no behavior), and the `SavedSearch` aggregate does not embed or expose the `SearchDocument` projection transport — both enforced by the slice-025 boundary tests.

Final validation after slice-025: full solution **320 passed / 0 failed** (`dotnet test AIX.sln`); OpenSpec **8 passed / 0 failed** (`openspec validate --specs`); working tree clean after commit.

**Verdict: PASS.** The Wave 4 Search domain foundation is complete enough to move forward. No Wave 4 rework is required. Slice 026 is correctly classified as **optional / deferred** and must not be pulled forward.

---

## 1. Bounded-context isolation review

### Evaluation

| Area | Assessment |
|------|------------|
| `AIX.Search` production references | **Correct** — only `AIX.SharedKernel` + `AIX.Search.Contracts` (`AIX.Search.csproj`) |
| `AIX.Search` → `AIX.Documents` / `AIX.Documents.Contracts` | **Absent** — no project reference, asserted by `SavedSearchBoundaryTests` |
| `AIX.Search` → `AIX.Metadata` / `AIX.Metadata.Contracts` | **Absent** — no project reference, asserted by `SavedSearchBoundaryTests` |
| `AIX.Search.Contracts` references | **Zero project references** — dependency-free DTO surface (`AIX.Search.Contracts.csproj`) |
| `AIX.Search.Contracts` passivity | **Passive** — `SearchDocument` / `SearchDocumentGroupValueInstance` carry data only, no behavior/ports/query/matching |
| `SavedSearch` ↔ `SearchDocument` coupling | **None** — aggregate does not reference/embed/expose `AIX.Search.Contracts`, asserted by `saved_search_does_not_couple_to_the_projection_contract` |
| `AIX.Documents.Contracts` reverse-coupling | **Absent** — no reference back to `AIX.Search` (inherited Documents-side passivity preserved) |

### Findings

- `AIX.Search.csproj` declares exactly two project references — `AIX.SharedKernel` and `AIX.Search.Contracts`:

```9:12:backend/src/AIX.Search/AIX.Search.csproj
  <ItemGroup>
    <ProjectReference Include="..\AIX.SharedKernel\AIX.SharedKernel.csproj" />
    <ProjectReference Include="..\AIX.Search.Contracts\AIX.Search.Contracts.csproj" />
  </ItemGroup>
```

- The isolation is not merely declared but **regression-guarded** by reflection tests over the live assembly graph:

```22:35:backend/tests/AIX.Search.Tests/SavedSearchBoundaryTests.cs
    public void search_still_references_sharedkernel_and_search_contracts_only()
    {
        var assembly = typeof(SavedSearch).Assembly;
        var referencedNames = assembly.GetReferencedAssemblies().Select(a => a.Name).ToList();

        assembly.GetName().Name.Should().Be("AIX.Search");
        referencedNames.Should().Contain("AIX.SharedKernel");
        referencedNames.Should().Contain("AIX.Search.Contracts");
        referencedNames.Should().NotContain("AIX.Documents");
        referencedNames.Should().NotContain("AIX.Documents.Contracts");
        referencedNames.Should().NotContain("AIX.Metadata");
        referencedNames.Should().NotContain("AIX.Metadata.Contracts");
    }
```

- `AIX.Search.Contracts.csproj` has **no `<ItemGroup>` project references at all** — it is a dependency-free, data-only contract package. `SearchDocument` builds its shape from `Guid` / `string` / dictionaries and `SearchDocumentGroupValueInstance`, embedding no other BC's contract types.

### Boundary verdict

**Healthy.** The Search BC is cleanly isolated: production code depends only on SharedKernel and its own passive contracts, the contract package is dependency-free, and the saved-search aggregate is decoupled from the projection transport. All claims are enforced by tests, not just convention.

---

## 2. Search model completeness review

### Evaluation

| Piece | Role | Verdict |
|-------|------|---------|
| `SearchDocument` (+ `SearchDocumentGroupValueInstance`) | Discoverable projection shape of a completed document | **Complete & passive** |
| `SearchCriteria` (+ `ISearchCriterion` facets) | Structured query intent (AND-composition; unconstrained form) | **Complete & pure** |
| `SearchProjectionBuilder` (+ `SearchProjectionSource`) | Maps Search-owned source input into `SearchDocument` | **Complete, pure, deterministic** |
| `SavedSearch` (+ `SavedSearchId`, `SavedSearchErrors`) | Reusable, named search intent | **Complete & pure** |

### Findings

- **`SearchDocument` defines the discoverable projection shape.** It carries document/type/version identities, optional descriptors (`DocumentTypeCode`, `VersionNumber`, `SchemaBindingKey`), lifecycle `State`, and indexed standalone + grouped values. Construction wraps collections in read-only/defensive copies, so the projection is immutable once built and exposes no behavior.

- **`SearchCriteria` defines structured query intent.** It is an immutable, order-preserving, deduplicated composition of per-facet `ISearchCriterion` filters (document identity, type, type-version, lifecycle state, standalone keyword, grouped keyword), interpreted as an implicit logical AND. The empty composition (`SearchCriteria.Empty` / `IsUnconstrained`) is a *well-defined* "match all discoverable documents" intent, not a malformed state:

```15:21:backend/src/AIX.Search/Domain/SearchCriteria.cs
    /// <summary>True when no filters are present (the unconstrained criteria set).</summary>
    public bool IsUnconstrained => Criteria.Count == 0;

    /// <summary>The well-defined empty / unconstrained criteria set.</summary>
    public static SearchCriteria Empty { get; } = new(new List<ISearchCriterion>().AsReadOnly());
```

- **`SearchProjectionBuilder` maps Search-owned source into `SearchDocument`.** It is a `static` total function performing a faithful structural copy: identities/state map straight through, optional descriptors map when present, standalone/grouped values are copied preserving order and nulls (no merge/dedup/normalize), and the input is never mutated. Because validation lives at the `SearchProjectionSource` factory, the builder is total and returns a `SearchDocument` rather than a `Result`. Given equal input it yields an equal `SearchDocument`.

- **`SavedSearch` captures reusable named search intent.** It is an `Entity<SavedSearchId>` holding a required/trimmed/bounded `Name` (max 200), an optional/normalized/bounded `Description` (max 1000, whitespace-only → `null`), and a contained `SearchCriteria` by composition. Construction and all mutators (`Rename`, `Revise`, `Describe`) validate well-formedness and return `Result`, reporting malformed input via the dedicated `SavedSearchErrors` catalog rather than throwing for expected-invalid input:

```37:60:backend/src/AIX.Search/Domain/SavedSearch.cs
    public static Result<SavedSearch> Create(string name, string? description, SearchCriteria criteria)
    {
        ArgumentNullException.ThrowIfNull(criteria);

        var nameResult = NormalizeName(name);
        if (!nameResult.IsSuccess)
        {
            return Result<SavedSearch>.Failure(nameResult.Error!.Value);
        }

        var descriptionResult = NormalizeDescription(description);
        if (!descriptionResult.IsSuccess)
        {
            return Result<SavedSearch>.Failure(descriptionResult.Error!.Value);
        }

        var savedSearch = new SavedSearch(
            SavedSearchId.New(),
            nameResult.Value!,
            descriptionResult.Value,
            criteria);

        return Result<SavedSearch>.Success(savedSearch);
    }
```

### Model verdict

**Complete for a domain foundation.** The four pieces form a coherent, non-overlapping model: a passive *output shape* (`SearchDocument`), a structured *query intent* (`SearchCriteria`), a pure *projection mapping* (`SearchProjectionBuilder`), and a reusable *saved definition* (`SavedSearch`). Each is pure, immutable/encapsulated, and reuses rather than re-models its neighbors (the aggregate composes criteria; it does not duplicate filters).

---

## 3. Deferred-concerns review

### Evaluation

| Concern | Present in Wave 4 domain work? |
|---------|-------------------------------|
| Persistence / repositories | **No** |
| EF Core | **No** |
| HTTP APIs / controllers | **No** |
| UI / Angular / PrimeNG / Avalon | **No** |
| MediatR / application handlers | **No** (`Application/` holds only the pure `SearchProjectionBuilder`) |
| Indexing / storage / search infrastructure | **No** |
| Authorization / discoverability filtering | **No** |
| Matching / scoring / ranking / evaluation | **No** |
| Ownership / tenant / permission model | **No** |
| `SavedSearch` timestamps or domain events | **No** (no `IClock`, no created/updated fields, no event emission) |
| Slice 026 (match / evaluation policy) | **Deferred — not implemented** |

### Findings

- The `SearchProjectionBuilder` lives under `AIX.Search/Application/` but is a `static` pure function with no handler/mediator/port machinery — there is no MediatR, no application service surface, and no I/O.
- `SavedSearch` is explicitly free of runtime concerns: it carries no timestamps, takes no clock, emits no domain events, and models no owner/tenant/permission data. `Revise(...)` simply replaces the contained criteria; nothing is evaluated.
- `SearchCriteria` and `SearchProjectionBuilder` documentation and behavior both confirm **no execution, matching, scoring, ranking, or persistence** — these are intent/shape/mapping only.
- No persistence, EF Core, indexing, storage, or transport types appear anywhere in `AIX.Search` or `AIX.Search.Contracts`.

### Deferred-concerns verdict

**Clean.** No persistence, infrastructure, transport, UI, authorization, matching, ownership, or eventing leaked into the Wave 4 domain foundation. Deferral boundaries match the slice intents.

---

## 4. Risks / follow-up (all non-blocking)

1. **Runtime search must not be exposed before Security / Wave 5.** The current model is intent + shape + pure mapping only. No query-execution or runtime search path exists, and none should be introduced until the Security wave defines discoverability/authorization filtering. Exposing a runtime search before then would risk leaking non-discoverable documents.
2. **`SavedSearch` ownership and permissions must arrive only with Security.** The aggregate deliberately models no owner/tenant/creator/sharing/permission data. These should be added in an explicitly-scoped Security/Wave 5 slice, not retrofitted ad hoc.
3. **Search evaluation / matching belongs to a later explicit slice.** Matching/scoring/ranking/evaluation of `SearchCriteria` against documents is the responsibility of slice 026 (optional / deferred) or a successor — keep it out of the domain foundation until explicitly scheduled.
4. **Persistence / indexing must be designed separately.** Saving and indexing `SavedSearch` / `SearchDocument` (and any associated timestamps or domain events) is a separate, deliberately-deferred design concern; do not let it drift into the pure domain types.
5. **`SearchDocument` passivity should remain guarded.** The contract package is currently dependency-free and behavior-free. Any future change that adds a project reference or behavior to `AIX.Search.Contracts` should be treated as an explicit, reviewed decision so the projection transport stays passive.

### Architectural concerns requiring immediate attention

**None.** Proceed to the next wave. Slice 026 may remain deferred until matching/evaluation is explicitly scheduled.

---

## 5. Validation at review time

```bash
cd backend && dotnet build AIX.sln    # build succeeded
cd backend && dotnet test AIX.sln     # 320 passed / 0 failed
openspec validate --specs             # 8 passed / 0 failed
git status                            # working tree clean after commit
```

OpenSpec specs validated (8):

- `spec/capture-completion-rules`
- `spec/capture-contracts`
- `spec/capture-metadata-attachment`
- `spec/capture-metadata-validation`
- `spec/saved-search-aggregate`
- `spec/search-criteria-model`
- `spec/search-projection-builder`
- `spec/search-projection-contract`

Boundary checks:

- `AIX.Search.csproj` references only `AIX.SharedKernel` + `AIX.Search.Contracts`.
- `AIX.Search.Contracts.csproj` has zero project references (passive, dependency-free).
- `SavedSearchBoundaryTests` assert the assembly graph excludes `AIX.Documents` / `AIX.Documents.Contracts` / `AIX.Metadata` / `AIX.Metadata.Contracts`, and that `SavedSearch` does not couple to `AIX.Search.Contracts`.

---

## 6. Final verdict

| Dimension | Verdict |
|-----------|---------|
| Bounded-context isolation | **Healthy** — Search references only SharedKernel + its own contracts; no Documents/Metadata coupling |
| `AIX.Search.Contracts` passivity | **Passive & dependency-free** |
| Search model completeness | **Complete** — projection shape, query intent, pure mapping, saved definition all present and cohesive |
| Deferred concerns | **Clean** — no persistence/EF/API/UI/MediatR/indexing/authz/matching/ownership/events |
| Purity & determinism | **Sound** — pure builder, immutable criteria, `Result`-returning aggregate, no clock/events |
| Slice 026 | **Optional / deferred** — not pulled forward |

### Review verdict

**PASS — Wave 4 Search domain review complete.** The Search MVP Domain Foundation (slices 022–025) is sound, boundaries are intact and test-guarded, the model is complete and cohesive, and all out-of-scope concerns remain correctly deferred.

**The Wave 4 domain foundation is complete enough to move forward, with slice 026 deferred.** No Wave 4 domain rework is required. Runtime search, matching/evaluation, persistence/indexing, and `SavedSearch` ownership/permissions are deferred to later, explicitly-scoped slices (Security/Wave 5 and the slice-026 match policy).

### Explicit answers to review questions

| Question | Answer |
|----------|--------|
| Does `AIX.Search` reference only `AIX.SharedKernel` + `AIX.Search.Contracts`? | **Yes.** Verified via `.csproj` and boundary tests. |
| Any production reference to Documents/Metadata (domain or contracts)? | **No.** Asserted by `SavedSearchBoundaryTests`. |
| Is `AIX.Search.Contracts` still passive? | **Yes.** Zero project references; data-only `SearchDocument` / `SearchDocumentGroupValueInstance`. |
| Is `AIX.Documents.Contracts` still passive and not reverse-coupled? | **Yes.** No reference back to `AIX.Search`. |
| Does `SearchDocument` define the discoverable projection shape? | **Yes.** Identities, descriptors, state, standalone + grouped values. |
| Does `SearchCriteria` define structured query intent? | **Yes.** AND-composition of facet criteria with a well-defined unconstrained form. |
| Does `SearchProjectionBuilder` map Search-owned source into `SearchDocument`? | **Yes.** Pure, total, deterministic structural copy. |
| Does `SavedSearch` capture reusable named search intent? | **Yes.** Validated name/description + contained criteria, invariant-guarded. |
| Did persistence/EF/API/UI/MediatR/indexing/authz/matching/ownership/events leak in? | **No.** All deferred. |
| Should slice 026 be pulled forward? | **No — defer.** Matching/evaluation is a later explicit slice. |

---

## Appendix: Review inputs

Code and documents reviewed:

- `backend/src/AIX.Search.Contracts/*` (`SearchDocument`, `SearchDocumentGroupValueInstance`), `AIX.Search.Contracts.csproj`
- `backend/src/AIX.Search/Domain/*` (`SearchCriteria`, `ISearchCriterion` + facet criteria, `SearchCriteriaErrors`, `SearchProjectionSource`, `SearchProjectionGroupValueInstance`, `SearchProjectionErrors`, `SavedSearch`, `SavedSearchId`, `SavedSearchErrors`)
- `backend/src/AIX.Search/Application/SearchProjectionBuilder.cs`, `backend/src/AIX.Search/AIX.Search.csproj`
- `backend/tests/AIX.Search.Tests/*` (`SavedSearchTests`, `SavedSearchBoundaryTests`)
- `openspec/specs/saved-search-aggregate/spec.md`, `openspec/specs/search-criteria-model/spec.md`, `openspec/specs/search-projection-builder/spec.md`, `openspec/specs/search-projection-contract/spec.md`
- `docs/reviews/wave-3-domain-review.md` (format reference)

Validation:

```bash
cd backend && dotnet build AIX.sln    # build succeeded
cd backend && dotnet test AIX.sln     # 320 passed / 0 failed
openspec validate --specs             # 8 passed / 0 failed
```
