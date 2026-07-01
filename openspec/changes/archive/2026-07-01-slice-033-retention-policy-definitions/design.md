## Context

Wave 6 is the **Governance MVP**, delivered **domain-first** by extending the **existing** `AIX.Governance` bounded context (`ai/planning/wave-6-governance-mvp.md`). slice-032 is **complete** (synced/archived): it introduced `GovernancePolicy`, `GovernancePolicyId`, `GovernancePolicyType` (including `Retention`), `GovernancePolicyState`, and `GovernanceErrors` as a pure declarative policy registry with **no retention definition details**. slice-033 is the **second Wave 6 slice** and adds those details per `docs/domain/retention-and-disposition-canon.md`.

**Current state (relevant facts):**

- `backend/src/AIX.Governance/` references **`AIX.SharedKernel` only** and contains slice-032 domain types under `Domain/`.
- `backend/tests/AIX.Governance.Tests/` contains `GovernanceBoundaryTests`, factory validation tests, and `GovernancePlaceholderTests`.
- `AIX.SharedKernel.Primitives` provides `Result`, `Result<T>`, `Error`, `ValueObject`, `Entity<TId>`, and strongly-typed-id records. Established conventions: closed sets use plain C# `enum`s; validated primitives use `ValueObject` + private ctor + static `Result<T> Create(...)`; dedicated `*Errors` catalogs per BC.
- Retention canon defines duration, trigger, storage tier transitions (abstracted as Hot/Cool/Cold/Archive), immutability, and legal-hold compatibility — but **disposition execution**, **automatic physical deletion**, and **tier movement** are explicitly deferred.
- Boundary discipline (Wave 4/5/6 precedent): `GovernanceBoundaryTests` guards forbidden references and execution surface on `GovernancePolicy`.

**Constraints for this change:** The **proposal phase introduces no code**. When applied, scope stays **pure Governance domain only** — retention definition types in `AIX.Governance/Domain/`, tests in the existing test project. No persistence, execution, ports, APIs, events, clocks, or cross-BC references.

## Goals / Non-Goals

**Goals:**

- Model a pure **`RetentionPolicyDefinition`** in `AIX.Governance` `Domain/` representing declarative retention intent linked to a retention-typed governance policy.
- Provide validated **`RetentionDuration`**, **`RetentionTrigger`**, and **`StorageTierIntent`** types aligned with canon vocabulary.
- Store **immutability** and **legal-hold compatibility** as declarative boolean flags only.
- Validate **structural invariants** at construction via `Result`/`Result<T>` + extended **`GovernanceErrors`**.
- Reject retention definitions for non-`Retention` policy types.
- Extend **`GovernanceBoundaryTests`** to cover new types and forbid execution surface.
- Answer the slice design questions explicitly (see Decisions 1–7).

**Non-Goals:**

- No code or `backend/AIX.sln` edits in the **proposal phase**.
- No retention execution, expiry computation against real documents, disposition, legal-hold enforcement, tier movement, or scheduling.
- No document/document-type references; no Metadata, Search, or Security domain or contract references.
- No persistence, EF Core, repositories, APIs, MediatR, DI, UI, domain events, event bus, outbox, `IClock`.
- No changes to `GovernancePolicy` registry behavior (lifecycle transitions, code uniqueness, etc.).
- No audit events (034), scope binding (035), application ports (036).
- No `AIX.Governance.Contracts`.

## Decisions

### 1. `RetentionPolicyDefinition` links via **`GovernancePolicy`** (primary) and **`GovernancePolicyId` + `GovernancePolicyType`** (secondary)

Provide two factory entry points:

- **Primary:** `Create(GovernancePolicy policy, RetentionDuration duration, RetentionTrigger trigger, StorageTierIntent storageTierIntent, bool isImmutable, bool isLegalHoldCompatible)` — reads `policy.Id` and `policy.Type`, rejects when `policy.Type != Retention`.
- **Secondary:** `Create(GovernancePolicyId policyId, GovernancePolicyType policyType, …)` — for callers that hold id + type without a full policy instance; rejects undefined `policyType` → `PolicyTypeUnknown`; rejects defined but non-retention `policyType` → `RetentionPolicyTypeMismatch`; accepts `GovernancePolicyType.Retention`.

The model **stores `GovernancePolicyId` only** (not a nested `GovernancePolicy` reference) to keep the definition a lightweight extension keyed by policy identity.

**Rationale:** The primary overload makes the retention-type invariant obvious at call sites that already constructed a `GovernancePolicy`. The secondary overload supports future registry/persistence slices that may resolve policies by id without rehydrating the full aggregate. Storing only the id avoids embedding mutable registry state inside the definition value.

**Alternative considered (rejected):** Require full `GovernancePolicy` only — rejected because slice-035 binding and future persistence paths may supply id + type without a policy object. **Alternative (rejected):** Store the full `GovernancePolicy` — rejected; duplicates registry data and couples definition equality to policy name/code changes.

### 2. **`RetentionDuration` is a positive integer day count** (`ValueObject`) for MVP

Model as `RetentionDuration : ValueObject` wrapping a single `int TotalDays` with `Result<RetentionDuration> Create(int totalDays)` rejecting zero and negative values.

**Rationale:** Days are unambiguous without calendar logic or `IClock`. Months/years introduce variable-length periods and require date arithmetic that belongs in execution slices. The canon names "retention duration" without mandating multi-unit modeling at definition time.

**Alternative considered (rejected):** Structured duration with separate day/month/year fields — rejected for MVP; adds validation complexity (e.g. "1 year + 400 days") without a consumer. **Alternative (rejected):** `TimeSpan` — rejected; allows sub-day precision and negative spans that are harder to express as governance intent.

### 3. **`RetentionTrigger` is a plain `enum`** with document-agnostic lifecycle anchors

Model as `enum RetentionTrigger { Creation, Completion, LastModification }` (exact member names settled at apply).

**Rationale:** Triggers must describe *when the retention clock starts* without referencing `Document`, `DocumentState`, or Documents BC types. These three anchors cover the common DMS lifecycle events (created, finalized/completed, last touched) and map cleanly to future document execution without importing document types now. Closed enum matches `GovernancePolicyType` / `GovernancePolicyState` patterns.

**Alternative considered (rejected):** Document-specific triggers (`OnCapture`, `OnArchive`) — rejected; couples vocabulary to Capture/Documents semantics prematurely. **Alternative (rejected):** Open string trigger codes — rejected; weakens structural validation and invites DSL drift.

### 4. **`StorageTierIntent` is a plain `enum`** with canon-aligned members

Model as `enum StorageTierIntent { Hot, Cool, Cold, Archive }` per `docs/domain/retention-and-disposition-canon.md`.

**Rationale:** Storage tiers are a small, closed, mutually-exclusive abstract vocabulary. Enum validation via `Enum.IsDefined` matches existing governance enums. "Intent" in the name signals declarative target tier, not movement execution.

**Alternative considered (rejected):** String tier codes — rejected; canon defines a fixed set. **Alternative (rejected):** Tier transition rules/graph on the definition — rejected; transitions are execution/persistence concerns.

### 5. **Immutability and legal-hold compatibility are simple `bool` properties**

Expose `IsImmutable` and `IsLegalHoldCompatible` as read-only booleans on `RetentionPolicyDefinition`, supplied explicitly at construction (no defaulting).

**Rationale:** For MVP definition modeling, these are declarative capability flags per the retention canon. Boolean flags are sufficient; value objects would add ceremony without structural validation beyond true/false. Explicit supply matches slice-032's explicit-state pattern.

**Alternative considered (rejected):** Separate `ImmutabilityIntent` / `LegalHoldCompatibility` value objects — rejected; no additional invariants to enforce beyond presence of a bool.

### 6. **Validations in this slice vs. deferred slices**

**In scope (structural well-formedness):**

- Policy type must be `Retention` (via policy or explicit type argument).
- `GovernancePolicyId` non-empty when supplied via secondary factory (`Guid.Empty` rejected).
- `RetentionDuration` positive (> 0 days).
- `RetentionTrigger` and `StorageTierIntent` must be defined enum members.
- `GovernancePolicyType` must be defined when using secondary factory.

**Deferred (future runtime/persistence/disposition slices):**

- Policy exists in a registry or database.
- Policy is `Active` before assignment (slice-035).
- Expiry date computation from trigger + duration against a real document timestamp.
- Tier transition feasibility, storage provider capability checks.
- Legal-hold conflict resolution at enforcement time.
- Disposition workflow eligibility.
- Cross-field rules (e.g. "Archive tier requires minimum duration") unless canon mandates — not required for MVP.

### 7. **Boundary tests prevent coupling and execution creep**

Extend `GovernanceBoundaryTests`:

1. **Type placement:** `RetentionPolicyDefinition`, `RetentionDuration`, `RetentionTrigger`, `StorageTierIntent`, and new `GovernanceErrors` entries live in `AIX.Governance` under `AIX.Governance.Domain`.
2. **Reference isolation:** unchanged — `AIX.SharedKernel` only.
3. **No execution surface on `RetentionPolicyDefinition`:** guard against public methods with domain-specific forbidden names on declared members — `Evaluate`, `Execute`, `Apply`, `Compute`, `Schedule`, `Disposition`, `DisposeContent`, `Destroy`, `Delete`, `DeleteContent`, `Enforce`, `Move`, `MoveTier`, `Transition`, `TransitionTier`, `Expire` — so the type exposes no execution, scheduling, disposition, legal-hold enforcement, expiry computation, deletion, or storage tier movement behavior (avoid generic .NET lifecycle names such as `Dispose`; same declared-member pattern as `GovernancePolicy`).
4. **No forbidden type references:** reflection-based check that retention types do not reference namespaces from `AIX.Documents`, `AIX.Metadata`, `AIX.Search`, or `AIX.Security` (optional strengthen beyond project-reference test).

Add factory/validation tests covering all new `GovernanceErrors` paths, type-mismatch rejection, and happy-path creation from a retention `GovernancePolicy`.

**Rationale:** Retention is the highest-risk area for scope creep into execution. Tests encode "definition only" at the assembly boundary, consistent with slice-032.

### 8. **`RetentionPolicyDefinition` is a `ValueObject`**, not an `Entity`

Derive from `ValueObject` with read-only properties: `PolicyId`, `Duration`, `Trigger`, `StorageTierIntent`, `IsImmutable`, `IsLegalHoldCompatible`.

**Rationale:** The definition has no identity separate from the policy it extends; equality is value-based over all fields. This mirrors how declarative "payload" types are modeled elsewhere and keeps the registry aggregate (`GovernancePolicy`) as the identity bearer.

**Alternative considered (rejected):** `Entity<GovernancePolicyId>` with 1:1 id — rejected; duplicates identity semantics already on `GovernancePolicy` and implies a separate lifecycle without persistence need.

### 9. Extend **`GovernanceErrors` only**; new entries follow existing naming

Add entries such as:

- `RetentionPolicyTypeMismatch` (`Governance.Retention.PolicyTypeMismatch`)
- `RetentionDurationInvalid` (`Governance.Retention.Duration.Invalid`)
- `RetentionTriggerUnknown` (`Governance.Retention.Trigger.Unknown`)
- `StorageTierIntentUnknown` (`Governance.Retention.StorageTierIntent.Unknown`)

Reuse `PolicyIdRequired` from slice-032 when secondary factory receives empty id.

**Rationale:** Single BC catalog; consistent with slice-032 Decision 8.

### 10. Extend existing `AIX.Governance`; no new projects or contracts

Same rationale as slice-032 Decision 9.

## Risks / Trade-offs

| Risk | Mitigation |
|------|------------|
| Accidental retention execution or expiry computation | Decisions 6 & 7: no clocks, no document inputs, no execution methods; spec scenarios forbid computation |
| Scope creep into disposition or tier movement | Decision 4: tier as intent enum only; forbidden method names in boundary tests |
| Cross-BC coupling to Documents/Metadata | Decision 7 + existing forbidden-reference test; document-agnostic trigger enum |
| Pulling slice-035 assignment rules forward | No Active-state enforcement on definitions; registry existence not checked |
| Day-only duration too coarse for future calendar rules | Document as MVP trade-off; execution slices can convert days or extend the value object later |
| Trigger vocabulary incomplete for all document lifecycles | Closed enum extensible with new members; no stringly-typed escape hatch |
| Duplicate `AIX.Governance` or premature contracts | Decision 10 |

## Migration Plan

Not applicable for the proposal. When the slice is **applied** (separately, after approval):

1. Add `RetentionDuration`, `RetentionTrigger`, `StorageTierIntent`, `RetentionPolicyDefinition`, and `GovernanceErrors` extensions to `backend/src/AIX.Governance/Domain/`.
2. Add slice-033 tests to `backend/tests/AIX.Governance.Tests/`: duration/trigger/tier validation, type-mismatch rejection, happy paths (both factory overloads), extended boundary tests.
3. Developer runs local `dotnet restore/build/test` on `backend/AIX.sln`.
4. Update control docs and hand off to slice-034 (audit event model); confirm slice-021 and slice-026 remain deferred.

## Open Questions

- **None blocking.** Composition strategy, duration model, trigger/tier enums, boolean flags, validation split, and boundary-test strategy are fixed by Decisions 1–7.
- **Cosmetic only:** exact enum member names (`LastModification` vs `LastActivity`), property naming (`IsImmutable` vs `RequiresImmutability`), and exact error message wording — settled at apply without changing model intent.
