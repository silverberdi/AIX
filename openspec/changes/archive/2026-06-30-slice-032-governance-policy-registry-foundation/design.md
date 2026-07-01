## Context

Wave 6 is the **Governance MVP**, delivered **domain-first** by extending the **existing** `AIX.Governance` bounded context (`ai/planning/wave-6-governance-mvp.md`, dated 2026-06-30). Waves 0–5 are closed; Wave 5 Security / Runtime Foundation is complete (PASS WITH NOTES). slice-032 is the **lowest-dependency** Wave 6 building block: a stable declarative policy registry that every later Wave 6 slice (retention definitions 033, audit events 034, document-type scope binding 035, application ports 036) builds on.

**Current state (relevant facts):**

- `backend/src/AIX.Governance/` **already exists** as a placeholder: it references **`AIX.SharedKernel` only**, contains `AssemblyReference.cs` (`public static class AssemblyReference;` in namespace `AIX.Governance`), and has no domain types yet. slice-032 **extends this project** — it does **not** create a duplicate `AIX.Governance` or an `AIX.Governance.Contracts`.
- `backend/tests/AIX.Governance.Tests/` **already exists**, references `AIX.Governance`, and contains only `GovernancePlaceholderTests` (asserts the assembly name). slice-032 tests are added **here** — no new test project.
- `AIX.SharedKernel.Primitives` provides `Result`, `Result<T>`, `Error`, `StronglyTypedId<TValue>`, `Entity<TId>`, and `ValueObject`. Established conventions: strongly-typed IDs are `sealed record XId(Guid Value) : StronglyTypedId<Guid>` with `New()`; domain models use private ctor + static `Result<T> Create(...)` + dedicated `*Errors` catalog; `ArgumentNullException.ThrowIfNull` only for programming errors; closed sets use plain C# `enum`s.
- Policy-engine canon (`docs/domain/policy-engine-canon.md`): policies are **declarative, typed, reusable, auditable, versionable** — **not executable code**. Policy types include `RETENTION`, `IMMUTABILITY`, `OCR`, `SEARCH_VISIBILITY`, `VERSIONING`, `SECURITY`, `FILE_REQUIREMENT`. Policy states: `DRAFT`, `ACTIVE`, `DISABLED`, `ARCHIVED`. Only `ACTIVE` policies may be assigned to new document types (enforcement deferred to slice-035).
- Boundary discipline (Wave 4/5 precedent): BCs reference `AIX.SharedKernel` only unless a reviewed contract consumer exists; boundary tests (`SecurityBoundaryTests`, `SavedSearchBoundaryTests`) guard forbidden references.

**Constraints for this change:** The **proposal phase introduces no code**. When applied, scope stays **pure Governance domain only** — registry foundation types in `AIX.Governance/Domain/`, tests in the existing test project. No persistence, execution, ports, APIs, events, or cross-BC references.

## Goals / Non-Goals

**Goals:**

- Model a pure **`GovernancePolicy`** aggregate in `AIX.Governance` `Domain/` representing a **declarative policy definition** — identity, code, name, type, and lifecycle state.
- Provide **`GovernancePolicyId`** (`StronglyTypedId<Guid>` with `New()`), **`GovernancePolicyType`** (canon-aligned enum, at minimum `Retention`), and **`GovernancePolicyState`** (`Draft` / `Active` / `Disabled` / `Archived`).
- Validate **structural invariants** at construction via `Result`/`Result<T>` + dedicated **`GovernanceErrors`** (non-empty identity, meaningful code/name, defined type/state).
- Lock boundary decisions: extend existing `AIX.Governance`, `AIX.SharedKernel`-only references, no contracts, no cross-BC coupling, boundary regression test.
- Answer the slice design questions explicitly (see Decisions 1–7).

**Non-Goals:**

- No code or `backend/AIX.sln` edits in the **proposal phase**.
- No policy execution, evaluation, assignment, disposition, legal-hold enforcement, rule engine, OPA/Casbin, or policy DSL.
- No retention definition details (slice-033), audit events (034), scope binding (035), application ports (036).
- No persistence, EF Core, repositories, APIs, MediatR, DI, UI, domain events, event bus, outbox.
- No state-transition methods, global code uniqueness, tenant overrides, versioning fields, or timestamps.
- No changes to `AIX.Documents`, `AIX.Metadata`, `AIX.Search`, `AIX.Security`, or any `*.Contracts` project.
- No `AIX.Governance.Contracts` (no concrete cross-BC consumer).

## Decisions

### 1. `GovernancePolicy` is an `Entity<GovernancePolicyId>` — not a `ValueObject`

`GovernancePolicy` derives from `Entity<GovernancePolicyId>` with read-only `Id`, `Code`, `Name`, `Type`, and `State`.

**Rationale:** Identity and lifecycle state are central to a policy registry. Policies are distinguished by stable identity over time (the same policy id persists as state evolves in later slices). This mirrors `SecurityPrincipal : Entity<PrincipalId>`, `SavedSearch : Entity<SavedSearchId>`, and `DocumentType : Entity<DocumentTypeId>`. The registry foundation is about *registering* identifiable policy definitions, not comparing interchangeable value snapshots.

**Alternative considered (rejected):** `ValueObject` — appropriate when all fields define equality and there is no persistent identity. Rejected because policy identity and lifecycle are first-class registry concerns; later slices (033 retention definitions, 035 scope binding) reference policies by id.

### 2. `GovernancePolicyType` is a plain `enum` with canon-aligned members; MVP requires `Retention`

Model as a plain C# `enum` (e.g. `GovernancePolicyType { Retention, Immutability, Ocr, SearchVisibility, Versioning, Security, FileRequirement }`) in `AIX.Governance` `Domain/`. At minimum **`Retention`** must be a defined member and testable; additional canon types are included as vocabulary placeholders without definition slices.

**Rationale:** Policy types are a small, closed, mutually-exclusive set per the policy-engine canon. The repo models such sets with plain enums (`PrincipalType`, `DocumentState`). An open value object or stringly-typed type would invite DSL/rule-engine drift and weaken structural validation. Enumerating canon types now avoids a breaking enum extension later when slice-033 adds retention definitions.

**Alternative considered (rejected):** Open string/code value object for extensibility — rejected; canon defines a finite vocabulary and the slice guardrails forbid DSL extensibility. **Alternative (rejected):** Only `Retention` in the enum — rejected; Wave 6 plan explicitly allows enumerating additional types in the registry vocabulary without full definition slices.

### 3. Initial state is **explicit** — no default-to-`Draft` factory overload

`Create(GovernancePolicyId id, string code, string name, GovernancePolicyType type, GovernancePolicyState state)` requires the caller to supply the initial state. There is no factory overload that silently defaults to `Draft`.

**Rationale:** A registry foundation must represent policies in any lifecycle state (e.g. importing an already-`Active` base template, or modeling an `Archived` policy reference for later binding tests in slice-035). Defaulting to `Draft` would hide state semantics and complicate tests that need non-draft states without adding transition methods. Explicit state keeps the model honest and avoids premature lifecycle behavior.

**Alternative considered (rejected):** Default initial state to `Draft` — convenient for "create new policy" flows but those flows belong to a persistence/application layer not present in this slice; explicit state is clearer for a pure definition model.

### 4. **No state transitions** in this slice

`GovernancePolicy` exposes no `Activate()`, `Disable()`, `Archive()`, or similar methods. State is set only at construction.

**Rationale:** Lifecycle *transitions* require invariants (e.g. "only Active policies assignable") and often persistence/audit — both deferred. This slice establishes the state vocabulary and validated snapshot only. Transition methods would imply mutable lifecycle behavior without consumers and risk pulling slice-035 assignment rules forward.

**Alternative considered (rejected):** Include `Activate()` with "only from Draft" validation — premature; assignment rules and audit of transitions are later-slice concerns.

### 5. **No global code uniqueness** — structural code validation only

`Create` validates that `code` is non-null, non-whitespace, and trimmed to a meaningful value. It does **not** enforce uniqueness across a registry, tenant, or global scope.

**Rationale:** Uniqueness is a registry/persistence concern requiring a store or in-memory registry aggregate not in scope. Enforcing uniqueness in a single aggregate factory without a registry would be misleading (two `Create` calls with the same code would both succeed). Structural validation matches the slice requirement and `SavedSearch`/`DocumentType` name/code patterns.

**Alternative considered (rejected):** In-memory static registry for uniqueness — would be a hidden persistence layer and out of scope.

### 6. Public surface: expose definition fields only; exclude execution and infrastructure concerns

**Exposed (read-only after construction):**

- `Id` (`GovernancePolicyId`)
- `Code` (`string`, trimmed)
- `Name` (`string`, trimmed)
- `Type` (`GovernancePolicyType`)
- `State` (`GovernancePolicyState`)
- Static `Result<GovernancePolicy> Create(GovernancePolicyId id, string code, string name, GovernancePolicyType type, GovernancePolicyState state)`

**Absent (must not appear on the type or in this slice):**

- Evaluation/execution methods (`Evaluate`, `Apply`, `Assign`, `Resolve`, `Compute`, etc.)
- Retention-specific fields (duration, trigger, tier) — slice-033
- Version number, effective dates, tenant override, base-template immutability flags
- `IClock`, timestamps, audit metadata, domain events
- Persistence hooks, repositories, EF attributes, serialization adapters
- References to `Document`, `DocumentType`, `SearchDocument`, `SecurityPrincipal`, or any cross-BC type
- State transition methods

**Rationale:** The registry foundation defines *what a policy definition is*, not *what it does*. Keeping the surface minimal prevents scope creep into retention execution or assignment binding.

### 7. Boundary tests prevent cross-BC coupling and premature execution

Add `GovernanceBoundaryTests` (mirroring `SecurityBoundaryTests`) asserting:

1. **Type placement:** `GovernancePolicy`, `GovernancePolicyId`, `GovernancePolicyType`, `GovernancePolicyState`, and `GovernanceErrors` live in the `AIX.Governance` assembly under `AIX.Governance.Domain`.
2. **Reference isolation:** `AIX.Governance` references **`AIX.SharedKernel` only** — not `AIX.Documents`, `AIX.Documents.Contracts`, `AIX.Metadata`, `AIX.Metadata.Contracts`, `AIX.Search`, `AIX.Search.Contracts`, `AIX.Security`, or `AIX.Security.Contracts`.
3. **No execution surface:** boundary tests should explicitly guard against public methods on `GovernancePolicy` with forbidden governance/runtime behavior names such as `Evaluate`, `Execute`, `Apply`, `Assign`, `Resolve`, `Compute`, `Activate`, `Disable`, or `Archive`, instead of asserting an overly strict full public-method list that would fail because of inherited `Entity` / `object` members.

Add factory/validation tests covering all `GovernanceErrors` paths. Keep existing `GovernancePlaceholderTests` unless superseded (retain alongside boundary tests).

**Rationale:** Wave 4/5 established forbidden-reference tests as load-bearing isolation guards. Governance is especially prone to scope creep (retention execution, document-type coupling). Tests encode the "declarative only" invariant at the assembly boundary.

### 8. Dedicated `GovernanceErrors` catalog; no other catalog extended

Add `public static class GovernanceErrors` with entries such as:

- `PolicyIdRequired` (`Governance.Policy.Id.Required`)
- `PolicyCodeRequired` (`Governance.Policy.Code.Required`)
- `PolicyNameRequired` (`Governance.Policy.Name.Required`)
- `PolicyTypeUnknown` (`Governance.Policy.Type.Unknown`)
- `PolicyStateUnknown` (`Governance.Policy.State.Unknown`)

**Rationale:** Each BC owns its error catalog (`SecurityErrors`, `SavedSearchErrors`). Governance errors stay self-contained.

### 9. Extend existing `AIX.Governance`; no new project or contracts

Same rationale as Wave 5 slice-027 Decision 1/8: placeholder BC must be extended, not duplicated; no contract without a concrete cross-BC consumer.

### 10. Code and name normalization: trim whitespace; reject empty/whitespace-only

Follow `SavedSearch` name normalization: `string.IsNullOrWhiteSpace` → failed `Result`; success path trims. No max-length constraint in this slice unless canon requires it (optional apply-time constant if aligned with `SavedSearch.MaxNameLength` pattern — not blocking).

## Risks / Trade-offs

| Risk | Mitigation |
|------|------------|
| Scope creep into policy execution or retention evaluation | Decisions 6 & 7: no execution methods; spec scenarios forbid evaluation; tasks forbid retention fields and evaluators |
| Scope creep into rule engine / DSL / OPA | Decision 2: closed enum vocabulary; policies are data only |
| Accidental cross-BC reference (Documents, Metadata, Search, Security) | Decision 7 + forbidden-reference boundary test; `AIX.SharedKernel`-only references |
| Pulling slice-033/035 forward (retention details, assignment rules) | Decisions 4 & 6: no retention fields, no assignment, no Active-only enforcement at bind time |
| Creating duplicate project or premature `AIX.Governance.Contracts` | Decision 9: extend existing assembly only |
| `Guid.Empty` identity or undefined enum values treated as valid | Factory validates non-empty id + `Enum.IsDefined` for type and state → `GovernanceErrors` |
| Enum with only `Retention` blocks later policy types | Decision 2: full canon enum vocabulary; definition slices deferred |
| Premature state transitions or lifecycle methods | Decision 4: state set at construction only |

## Migration Plan

Not applicable for the proposal. When the slice is **applied** (separately, after approval):

1. Add `GovernancePolicyId`, `GovernancePolicyType`, `GovernancePolicyState`, `GovernanceErrors`, and `GovernancePolicy` to `backend/src/AIX.Governance/Domain/`.
2. Add slice-032 tests to `backend/tests/AIX.Governance.Tests/`: identity behavior, factory validation (all error paths), type/state coverage, boundary/forbidden-reference test.
3. Developer runs local `dotnet restore/build/test` on `backend/AIX.sln`.
4. Update control docs and hand off to slice-033 (retention policy definitions); confirm slice-021 and slice-026 remain deferred.

## Open Questions

- **None blocking.** Entity vs. value object, enum vs. open type, explicit state, no transitions, no uniqueness, public surface, and boundary-test strategy are fixed by Decisions 1–7.
- **Cosmetic only:** exact enum member naming (`Ocr` vs `OcrPolicy`), optional max code/name length constants, and exact error message wording — settled at apply without changing model intent.
