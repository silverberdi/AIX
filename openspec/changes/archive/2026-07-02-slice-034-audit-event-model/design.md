## Context

Wave 6 Governance MVP (`ai/planning/wave-6-governance-mvp.md`) extends the existing `AIX.Governance` bounded context with pure domain models. slice-032 delivered `GovernancePolicy` registry entries; slice-033 added `RetentionPolicyDefinition`. slice-034 introduces the audit-event evidence shape per `docs/domain/event-model-canon.md` without persistence, messaging, or runtime emission.

The existing Governance assembly references `AIX.SharedKernel` only. Patterns established in prior slices apply: sealed types, private constructors, static `Create` factories returning `Result<T>`, `ArgumentNullException.ThrowIfNull` for null programming errors, `GovernanceErrors` for structural failures, and `GovernanceBoundaryTests` for isolation.

## Goals / Non-Goals

**Goals:**

- Model governance audit events as immutable, structured domain evidence.
- Align field shape with the event-model canon (identity, type, actor, target/aggregate reference, occurred-at, optional correlation/causation, optional details).
- Keep actor and target references opaque within Governance — no `SecurityPrincipal`, `DocumentId`, or Metadata types.
- Validate structural well-formedness only via `Result<T>`.
- Extend boundary tests to prevent persistence, bus/outbox, and cross-BC coupling.

**Non-Goals:**

- Persistence, EF Core, repositories, append-only store.
- Event bus, outbox, domain events, message publishing, runtime emission.
- `IClock` or system time access in domain factories.
- Authorization evaluation, policy execution, retention execution.
- Application ports (`IAuditEventRecorder` deferred to slice-036).
- APIs, MediatR, DI, UI, serialization contracts.
- Cross-BC domain or contract references.

## Decisions

### 1. `GovernanceAuditEvent` is a `ValueObject`, not `Entity<GovernanceAuditEventId>`

**Decision:** Model `GovernanceAuditEvent` as a sealed `ValueObject` with `GovernanceAuditEventId` as a component property.

**Rationale:** Audit events are immutable evidence snapshots — append-only by intent, never mutated after creation. `GovernancePolicy` is an `Entity` because it represents a registry entry with lifecycle identity over time. Audit events do not transition state; the entire record (including its id) defines the evidence bundle. Value-object semantics match the canon ("immutable, structured") and mirror `RetentionPolicyDefinition`.

**Alternative considered:** `Entity<GovernanceAuditEventId>` — rejected because it implies mutable aggregate lifecycle, which audit records do not have in this slice.

### 2. Actor and target are small opaque value objects

**Decision:** Introduce `GovernanceAuditActorReference` and `GovernanceAuditTargetReference` as sealed `ValueObject` types wrapping a validated non-empty trimmed `string`. `GovernanceAuditEvent` exposes these types, not raw strings.

**Rationale:** Encapsulates "opaque but well-formed" in one place, consistent with `RetentionDuration`. Prevents accidental coupling to foreign strongly-typed ids at the property level while keeping caller flexibility (any opaque string: principal id, policy code, document-type reference, etc.).

**Alternative considered:** Raw `string` properties on the event — rejected because validation and opaque-reference intent would scatter across the event factory.

**Canon mapping:** `actor_id` → `GovernanceAuditActorReference`; `aggregate_type` + `aggregate_id` → `GovernanceAuditTargetReference` carrying a single opaque target key for MVP (callers encode type context in the string or in event type; a separate aggregate-type field is deferred unless a future slice needs it).

### 3. Single closed enum `GovernanceAuditEventType` for MVP vocabulary

**Decision:** One `GovernanceAuditEventType` enum with governance-scoped members covering registry and retention definition evidence:

| Member | Meaning |
|--------|---------|
| `PolicyCreated` | A governance policy definition was recorded |
| `PolicyStateChanged` | A policy lifecycle state change was recorded |
| `RetentionDefinitionCreated` | A retention policy definition was recorded |
| `GovernanceScopeBindingCreated` | A document-type governance scope binding was recorded (prepares slice-035) |

Construction rejects undefined enum values via `Enum.IsDefined`.

**Rationale:** Matches existing Governance enum patterns (`GovernancePolicyType`, `RetentionTrigger`). A separate category/action split adds complexity without MVP benefit.

**Alternative considered:** Open string event types — rejected; closed vocabulary enables validation and stable evidence contracts.

### 4. `GovernancePolicyId` is optional

**Decision:** `GovernancePolicyId?` on `GovernanceAuditEvent` — nullable, not required for every event.

**Rationale:** Not all governance audit events are policy-scoped (e.g. future scope-binding events may reference a document-type target without a single policy id). Callers supply the id when the evidence relates to a specific policy. This slice does not enforce per-event-type required-field matrices (that belongs to application/runtime validation in later slices).

**Alternative considered:** Always required — rejected; overly constrains future scope-binding and system-level events.

### 5. `OccurredAt` is caller-supplied `DateTimeOffset`; no `IClock`

**Decision:** `OccurredAt` is a required `DateTimeOffset` parameter on `Create`. Reject `default(DateTimeOffset)` as malformed. The domain factory does not call `DateTimeOffset.UtcNow` or inject `IClock`.

**Rationale:** Keeps the domain pure and testable; the caller (future application/runtime layer) owns clock semantics. Matches wave-6 guardrails and retention slice precedent (no clock in domain).

### 6. Optional correlation, causation, and details

**Decision:**

- `GovernanceAuditCorrelationId?` and `GovernanceAuditCausationId?` — optional lightweight value objects wrapping non-empty trimmed strings when present.
- `GovernanceAuditDetails?` — optional value object wrapping a trimmed string (may be empty when the wrapper is supplied; omit by passing null).

**Rationale:** Aligns with event-model canon fields without requiring payload schema or serialization in this slice.

### 7. Validation scope: structural well-formedness only

**Decision:** This slice validates:

- Non-empty `GovernanceAuditEventId` (reject `Guid.Empty`).
- Defined `GovernanceAuditEventType`.
- Non-default `OccurredAt`.
- Non-null, well-formed actor and target references.
- Non-empty correlation/causation ids when those optional parameters are provided.
- Structural validity of optional `GovernancePolicyId` when supplied (reject `Guid.Empty`).

Does **not** validate: policy existence, actor authorization, target resolution, chronological ordering, duplicate event ids, or payload schema.

**Rationale:** Consistent with slice-032/033 — existence and runtime rules belong to persistence and application layers.

### 8. `GovernanceErrors` extensions

**Decision:** Add audit-scoped errors following existing naming (`Governance.Audit.*`):

- `AuditEventIdRequired`
- `AuditEventTypeUnknown`
- `AuditOccurredAtRequired`
- `AuditActorReferenceRequired`
- `AuditTargetReferenceRequired`
- `AuditCorrelationIdRequired` (when non-null wrapper attempted with blank value)
- `AuditCausationIdRequired` (same pattern)

Reuse `PolicyIdRequired` when an optional `GovernancePolicyId` is supplied with `Guid.Empty`.

### 9. Boundary test strategy

**Decision:** Extend `GovernanceBoundaryTests` to:

- Register new audit types in the domain assembly/namespace assertion.
- Assert `AIX.Governance` still references `AIX.SharedKernel` only.
- Forbid public members on audit types suggesting persistence or messaging (`Save`, `Publish`, `Emit`, `Enqueue`, `Dispatch`, `Persist`, `Append`, `Outbox`, `Bus`).
- Traverse referenced types from audit types and assert no `AIX.Documents`, `AIX.Metadata`, `AIX.Search`, or `AIX.Security` namespace prefixes (same pattern as retention types).

**Rationale:** Proven Wave 4/5/6 pattern; catches accidental coupling before merge.

### Type layout (implementation sketch)

```
Domain/
  GovernanceAuditEventId.cs          // StronglyTypedId<Guid>
  GovernanceAuditEventType.cs        // enum
  GovernanceAuditActorReference.cs // ValueObject
  GovernanceAuditTargetReference.cs// ValueObject
  GovernanceAuditCorrelationId.cs    // optional ValueObject
  GovernanceAuditCausationId.cs      // optional ValueObject
  GovernanceAuditDetails.cs          // optional ValueObject
  GovernanceAuditEvent.cs            // ValueObject, static Create → Result<T>
  GovernanceErrors.cs                // extended
```

## Risks / Trade-offs

- **[Risk] Event vocabulary too small for real audit trails** → Mitigation: enum is closed but extensible; new members added in focused slices without changing the event shape.
- **[Risk] Opaque target reference loses aggregate_type/aggregate_id split** → Mitigation: callers encode context in target string or event type; separate aggregate-type field deferred until slice-035/036 needs it.
- **[Risk] Optional policy id allows inconsistent evidence** → Mitigation: application/runtime layers (slice-036+) can enforce per-event-type required fields; domain stays structurally permissive.
- **[Risk] Accidental introduction of bus/persistence** → Mitigation: boundary tests forbid I/O/messaging member names; no Infrastructure or Application folders in this slice.

## Migration Plan

Not applicable — pure additive domain types in an existing assembly. No database, API, or deployment changes.

## Open Questions

None blocking implementation. Per-event-type required field rules (e.g. `RetentionDefinitionCreated` must include `GovernancePolicyId`) are intentionally deferred to slice-036 application boundary or a future validation slice.
