## Context

Wave 6 Governance MVP (`ai/planning/wave-6-governance-mvp.md`) extends the existing `AIX.Governance` bounded context with pure domain models. slice-032 delivered `GovernancePolicy` registry entries; slice-033 added `RetentionPolicyDefinition`; slice-034 added `GovernanceAuditEvent` (including `GovernanceScopeBindingCreated` in the event vocabulary as forward-looking evidence type). slice-035 introduces the scope-binding association model — the governance-side answer to "which policy applies to this document-type scope?" — without persistence, resolution, or cross-bounded-context coupling.

Document types live in `AIX.Metadata` (`DocumentType`, `DocumentTypeId`). Governance must express type-level policy scope without importing Metadata domain types, mutating the `DocumentType` aggregate, or creating compile-time coupling that would drag retention/audit logic into Metadata or Documents. The binding model therefore uses a governance-owned opaque `GovernanceScopeReference`, not `DocumentTypeId`.

The existing Governance assembly references `AIX.SharedKernel` only. Patterns from prior slices apply: sealed types, private constructors, static `Create` factories returning `Result<T>`, `ArgumentNullException.ThrowIfNull` for null programming errors, `GovernanceErrors` for structural failures, and `GovernanceBoundaryTests` for isolation.

## Goals / Non-Goals

**Goals:**

- Model a pure association between one `GovernancePolicyId` and one opaque document-type scope reference.
- Keep scope opaque within Governance — no `DocumentTypeId`, `Document`, `Metadata`, or Search types.
- Validate structural well-formedness only via `Result<T>`.
- Extend boundary tests to prevent persistence, messaging, and cross-BC coupling.
- Prepare slice-036 application ports (`IGovernancePolicyResolver`) with a domain shape they can resolve against.

**Non-Goals:**

- Persistence, EF Core, repositories, APIs, MediatR, DI, UI.
- Policy execution, retention evaluation, disposition, authorization.
- Audit event emission (even though `GovernanceScopeBindingCreated` exists in slice-034 vocabulary).
- Policy existence checks, document-type existence checks, or scope resolution.
- Binding lifecycle state (`IsEnabled`, `Active`/`Disabled`) — deferred until a slice needs enable/disable semantics.
- Application ports (`IGovernancePolicyResolver`, `IAuditEventRecorder`) — deferred to slice-036.
- Cross-BC domain or contract references.

## Decisions

### 1. `GovernanceScopeReference` is an opaque value object, not `DocumentTypeId`

**Decision:** Introduce `GovernanceScopeReference` as a sealed `ValueObject` wrapping a validated non-empty trimmed `string`. It represents document-type scope from Governance's perspective without referencing `AIX.Metadata.Domain.DocumentTypeId` or any external type.

**Rationale:** Bounded-context isolation is a hard constraint. Metadata owns document-type identity and lifecycle; Governance owns policy applicability. An opaque reference lets adapters (slice-036+, persistence, APIs) map between `DocumentTypeId` and `GovernanceScopeReference` at the application/infrastructure boundary without compile-time domain coupling. This mirrors `GovernanceAuditActorReference` and `GovernanceAuditTargetReference` from slice-034.

**Alternative considered:** Reference `DocumentTypeId` from `AIX.Metadata` — rejected; violates Wave 6 guardrails and would couple Governance to Metadata domain evolution.

**Alternative considered:** Strongly-typed `GovernanceDocumentTypeId` wrapping `Guid` — rejected for this slice; opaque string is sufficient for MVP scope keys (callers may supply metadata type codes or serialized ids as strings). A future slice can introduce a typed wrapper if mapping rules stabilize.

### 2. Why existence checks are deferred

**Decision:** `GovernanceScopeBinding.Create` validates only structural well-formedness: non-empty binding id, non-empty policy id, well-formed scope reference. It does **not** verify that the policy exists in a registry, that the scope maps to a real document type, or that the policy type matches the binding intent.

**Rationale:** Consistent with slice-032/033/034 — the domain factory has no repository, no cross-BC lookup, and no runtime context. Existence, uniqueness (one binding per policy+scope), and "only Active policies may bind" rules belong to application services (slice-036) and persistence layers that can query registries and enforce canon rules with supplied context.

### 3. `GovernanceScopeBinding` is an `Entity`, not a `ValueObject`

**Decision:** Model `GovernanceScopeBinding` as `Entity<GovernanceScopeBindingId>` with its own strongly-typed identity (`GovernanceScopeBindingId`), separate from `GovernancePolicyId` and `GovernanceScopeReference`.

**Rationale:**

- A binding is a first-class registry entry with its own lifecycle identity — analogous to `GovernancePolicy` as an entity with registry semantics.
- The tuple `(PolicyId, ScopeReference)` may not be unique over time (re-bind after removal, versioning, or replacement). A distinct binding id supports future persistence, audit correlation, and idempotent upsert without conflating binding identity with policy or scope identity.
- `RetentionPolicyDefinition` is a `ValueObject` because it is definition data keyed by policy id — a composite snapshot without independent registry identity. A scope binding is an association record that will be stored, listed, and potentially revoked independently.

**Alternative considered:** `ValueObject` keyed by `(PolicyId, ScopeReference)` — rejected because it implies immutability of the association identity and complicates future binding lifecycle (disable, replace, history).

**Alternative considered:** No separate binding id — use composite key only — rejected; persistence and audit evidence benefit from a stable binding identity (`GovernanceScopeBindingCreated` in slice-034 anticipates binding-scoped evidence).

### 4. No `IsEnabled` or binding state in this slice

**Decision:** `GovernanceScopeBinding` exposes `BindingId`, `PolicyId`, and `ScopeReference` only. No `IsEnabled`, `State`, or effective-date fields.

**Rationale:** Adding lifecycle state without persistence, transitions, or application rules would be speculative. Canon rules like "only Active policies may be assigned" require policy state context supplied at bind time or resolved via application layer — not modeled as binding state in this slice. A future slice can add binding lifecycle when persistence and ports exist.

### 5. Why this slice does not emit audit events

**Decision:** `GovernanceScopeBinding.Create` constructs the binding only. It does not instantiate `GovernanceAuditEvent`, call factories for `GovernanceScopeBindingCreated`, or imply runtime emission.

**Rationale:**

- slice-034 defined the audit **evidence shape** only — no emission pipeline, no `IAuditEventRecorder`, no domain events.
- Emitting audit records at binding creation would conflate domain construction with runtime evidence recording and require actor/target/timestamp context that the binding factory does not own.
- slice-036 will introduce `IAuditEventRecorder` as an intent port; the application layer will construct `GovernanceAuditEvent` with `GovernanceScopeBindingCreated` when a binding operation is recorded — keeping domain pure and testable.

**Note:** `GovernanceAuditEventType.GovernanceScopeBindingCreated` remains in the vocabulary as forward-looking contract; this slice does not use it.

### 6. Validation scope and `GovernanceErrors`

**Decision:** Validate:

- Non-empty `GovernanceScopeBindingId` (reject `Guid.Empty`) → `ScopeBindingIdRequired`.
- Non-empty `GovernancePolicyId` (reject `Guid.Empty`) → reuse `PolicyIdRequired`.
- Well-formed `GovernanceScopeReference` via its factory (reject null/blank/whitespace) → `ScopeReferenceRequired`.

Does **not** validate: policy existence, policy type, policy lifecycle state, scope resolution, duplicate bindings, or authorization.

**New errors:**

- `ScopeBindingIdRequired` (`Governance.ScopeBinding.Id.Required`)
- `ScopeReferenceRequired` (`Governance.ScopeBinding.ScopeReference.Required`)

### 7. Boundary test strategy

**Decision:** Extend `GovernanceBoundaryTests` to:

- Register new scope-binding types in the domain assembly/namespace assertion.
- Assert `AIX.Governance` still references `AIX.SharedKernel` only.
- Forbid public members suggesting persistence, messaging, or runtime (`Save`, `Publish`, `Emit`, `Resolve`, `Execute`, `Persist`, etc.).
- Traverse referenced types from scope-binding types and assert no `AIX.Documents`, `AIX.Metadata`, `AIX.Search`, or `AIX.Security` namespace prefixes.

### Type layout (implementation sketch)

```
Domain/
  GovernanceScopeBindingId.cs    // StronglyTypedId<Guid> + New()
  GovernanceScopeReference.cs    // ValueObject, opaque trimmed string
  GovernanceScopeBinding.cs      // Entity<GovernanceScopeBindingId>, static Create → Result<T>
  GovernanceErrors.cs            // extended with ScopeBinding.* entries
```

### What remains deferred to slice-036 (governance application ports)

| Concern | slice-036 port / layer |
|--------|-------------------------|
| Resolve applicable policies for a scope | `IGovernancePolicyResolver` |
| Record binding-change audit evidence | `IAuditEventRecorder` (constructs `GovernanceAuditEvent` with `GovernanceScopeBindingCreated`) |
| Enforce "only Active policies" at bind time | Application service using supplied `GovernancePolicy` state |
| Map `DocumentTypeId` ↔ `GovernanceScopeReference` | Adapter at application/infrastructure boundary |
| Persist bindings | Future infrastructure slice (not slice-036) |
| List/query bindings by scope | Resolver port + future persistence |

## Risks / Trade-offs

- **[Risk] Opaque scope reference allows inconsistent encoding** → Mitigation: application adapters own mapping conventions; Governance validates well-formedness only.
- **[Risk] Entity without lifecycle methods feels incomplete** → Mitigation: intentional; state transitions deferred until persistence and application rules exist.
- **[Risk] Duplicate bindings (same policy + scope) undetected** → Mitigation: uniqueness enforced in persistence/application layer; domain stays permissive like slice-032 code uniqueness.
- **[Risk] Confusion with slice-034 audit vocabulary** → Mitigation: design explicitly separates evidence shape (034) from binding model (035) and emission (036).
- **[Risk] Accidental Metadata reference** → Mitigation: boundary tests forbid cross-BC namespaces; no new project references.

## Migration Plan

Not applicable — pure additive domain types in an existing assembly. No database, API, or deployment changes.

## Open Questions

None blocking implementation. Binding lifecycle (`IsEnabled`, effective dates) and per-binding uniqueness rules are intentionally deferred until slice-036+ and persistence slices define operational requirements.
