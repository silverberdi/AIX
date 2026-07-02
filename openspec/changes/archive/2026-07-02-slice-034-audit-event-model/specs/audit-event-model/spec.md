# Governance Audit Event Model

## Purpose

The `AIX.Governance` bounded context provides a `GovernanceAuditEvent` domain model that represents pure, structured governance audit evidence per the event-model canon. It carries a strongly-typed event identity, a defined governance-scoped event type, a caller-supplied occurred-at timestamp, opaque actor and target references, an optional governance policy identity, optional correlation and causation identifiers, and optional free-text details. The model validates structural invariants at construction (reporting malformed input as a failed `Result` with a domain `Error` from the dedicated governance error catalog) and records that something governance-relevant happened — it does not persist, publish, dispatch, emit runtime events, enqueue outbox records, evaluate authorization, execute policies, or perform I/O. Audit persistence, messaging, application ports, and cross-bounded-context coupling are deferred to later, explicitly-scoped slices. The model lives in the existing `AIX.Governance` assembly, which continues to reference `AIX.SharedKernel` only, preserving existing bounded-context isolation.

## ADDED Requirements

### Requirement: Governance audit event represents structured governance evidence

The `AIX.Governance` bounded context SHALL provide a `GovernanceAuditEvent` domain model (or equivalent) that represents pure, structured governance audit evidence. The model SHALL carry a strongly-typed event identity, a defined governance-scoped event type, a caller-supplied occurred-at timestamp, an opaque actor reference, an opaque target reference, an optional governance policy identity, optional correlation and causation identifiers, and optional details. The model SHALL be pure domain: it SHALL NOT persist data, publish or dispatch messages, emit runtime or domain events, write to an outbox, evaluate authorization, execute policies, or perform I/O.

#### Scenario: A valid audit event is created

- **WHEN** a governance audit event is created with a valid non-empty event identity, a defined event type, a non-default occurred-at timestamp supplied by the caller, a valid opaque actor reference, a valid opaque target reference, and optional policy identity, correlation, causation, and details as applicable
- **THEN** the model SHALL be created carrying those values

#### Scenario: An audit event is evidence only

- **WHEN** a governance audit event is created
- **THEN** it SHALL NOT persist data, publish to an event bus, enqueue outbox records, emit runtime events, evaluate authorization, execute retention or disposition, or perform I/O; it SHALL represent audit evidence data only

### Requirement: Governance audit event has a strongly-typed identity

A `GovernanceAuditEvent` SHALL have a strongly-typed identity (`GovernanceAuditEventId`) following the project's strongly-typed-id convention over a `Guid`. A new identity SHALL be generatable via `GovernanceAuditEventId.New()`, and the identity SHALL distinguish one audit event from another by value.

#### Scenario: A generated identity is non-empty and distinct

- **WHEN** two new governance audit event identities are generated
- **THEN** each SHALL be a non-empty value and SHALL be distinct from the other

#### Scenario: An empty identity is rejected as malformed

- **WHEN** a governance audit event is constructed with an empty identity value (`Guid.Empty`)
- **THEN** construction SHALL return a failed `Result` with a domain `Error` from the governance error catalog and SHALL NOT produce an audit event

### Requirement: Governance audit event type uses a closed governance-scoped vocabulary

A `GovernanceAuditEvent` SHALL carry an event type from a closed governance-scoped vocabulary. The MVP vocabulary SHALL include at minimum `PolicyCreated`, `PolicyStateChanged`, `RetentionDefinitionCreated`, and `GovernanceScopeBindingCreated`. Construction SHALL accept only defined event type values.

#### Scenario: A defined event type is accepted

- **WHEN** a governance audit event is created with a defined `GovernanceAuditEventType` value
- **THEN** construction SHALL succeed and the model SHALL carry that event type

#### Scenario: An undefined event type is rejected

- **WHEN** a governance audit event is constructed with an event type value that is not a defined enum member
- **THEN** construction SHALL return a failed `Result` with a domain `Error` from the governance error catalog and SHALL NOT produce an audit event

### Requirement: Occurred-at is caller-supplied and not clock-driven

A `GovernanceAuditEvent` SHALL carry an `OccurredAt` timestamp as a `DateTimeOffset` supplied explicitly by the caller at construction. The domain factory SHALL NOT access a system clock or `IClock`. Construction SHALL reject a default (`default(DateTimeOffset)`) occurred-at value as malformed.

#### Scenario: A caller-supplied timestamp is accepted

- **WHEN** a governance audit event is created with a non-default `DateTimeOffset` occurred-at value supplied by the caller
- **THEN** construction SHALL succeed and the model SHALL expose that occurred-at value

#### Scenario: A default occurred-at is rejected

- **WHEN** a governance audit event is constructed with `default(DateTimeOffset)` as the occurred-at value
- **THEN** construction SHALL return a failed `Result` with a domain `Error` from the governance error catalog and SHALL NOT produce an audit event

#### Scenario: The domain does not read the system clock

- **WHEN** a governance audit event factory is invoked
- **THEN** it SHALL NOT call `DateTimeOffset.UtcNow`, `DateTime.UtcNow`, or any injected clock abstraction

### Requirement: Actor and target references are opaque governance audit data

A `GovernanceAuditEvent` SHALL carry actor and target references modeled as opaque governance-owned value objects (or equivalent) wrapping validated non-empty trimmed strings. Actor and target references SHALL NOT be parsed into or typed as `SecurityPrincipal`, `DocumentId`, document aggregates, metadata types, or types from other bounded contexts.

#### Scenario: Valid opaque references are accepted

- **WHEN** a governance audit event is created with non-whitespace actor and target reference values
- **THEN** construction SHALL succeed and the model SHALL expose those opaque references

#### Scenario: A blank actor reference is rejected

- **WHEN** a governance audit event is constructed with a null, empty, or whitespace-only actor reference
- **THEN** construction SHALL return a failed `Result` with a domain `Error` from the governance error catalog and SHALL NOT produce an audit event

#### Scenario: A blank target reference is rejected

- **WHEN** a governance audit event is constructed with a null, empty, or whitespace-only target reference
- **THEN** construction SHALL return a failed `Result` with a domain `Error` from the governance error catalog and SHALL NOT produce an audit event

### Requirement: Governance policy identity is optional

A `GovernanceAuditEvent` MAY carry an optional `GovernancePolicyId` when the recorded evidence relates to a specific governance policy. When a policy identity is supplied, construction SHALL reject an empty policy identity value (`Guid.Empty`). When no policy identity is supplied, construction SHALL succeed without requiring one.

#### Scenario: An audit event without a policy identity is accepted

- **WHEN** a governance audit event is created without a governance policy identity
- **THEN** construction SHALL succeed and the model SHALL not require a policy identity

#### Scenario: A valid optional policy identity is accepted

- **WHEN** a governance audit event is created with a non-empty `GovernancePolicyId`
- **THEN** construction SHALL succeed and the model SHALL carry that policy identity

#### Scenario: An empty optional policy identity is rejected

- **WHEN** a governance audit event is constructed with an empty `GovernancePolicyId` value (`Guid.Empty`)
- **THEN** construction SHALL return a failed `Result` with a domain `Error` from the governance error catalog and SHALL NOT produce an audit event

### Requirement: Optional correlation, causation, and details are supported

A `GovernanceAuditEvent` MAY carry optional correlation and causation identifiers and optional free-text details. When correlation or causation identifiers are supplied, they SHALL be non-empty trimmed strings. Details MAY be omitted entirely; when supplied, details SHALL be carried as plain governance-owned text without schema validation in this slice.

#### Scenario: An audit event without optional fields is accepted

- **WHEN** a governance audit event is created without correlation, causation, or details
- **THEN** construction SHALL succeed

#### Scenario: Valid optional correlation and causation identifiers are accepted

- **WHEN** a governance audit event is created with non-whitespace correlation and causation identifier values
- **THEN** construction SHALL succeed and the model SHALL carry those identifiers

#### Scenario: A blank correlation identifier is rejected when supplied

- **WHEN** a governance audit event is constructed with an empty or whitespace-only correlation identifier parameter
- **THEN** construction SHALL return a failed `Result` with a domain `Error` from the governance error catalog and SHALL NOT produce an audit event

#### Scenario: A blank causation identifier is rejected when supplied

- **WHEN** a governance audit event is constructed with an empty or whitespace-only causation identifier parameter
- **THEN** construction SHALL return a failed `Result` with a domain `Error` from the governance error catalog and SHALL NOT produce an audit event

### Requirement: Governance audit errors extend the governance error catalog

Structural validation failures for governance audit events SHALL be reported as failed `Result` values carrying domain `Error` instances from the `GovernanceErrors` catalog owned by `AIX.Governance`. Audit-specific errors SHALL describe structural well-formedness only and SHALL NOT reflect persistence failures, messaging failures, authorization outcomes, or policy existence checks.

#### Scenario: Malformed audit input returns a governance domain error

- **WHEN** governance audit event construction fails due to malformed input
- **THEN** the failure SHALL be a failed `Result` with an `Error` from `GovernanceErrors` and SHALL NOT throw for expected validation failures

### Requirement: Governance assembly boundary is preserved

The `AIX.Governance` assembly SHALL continue to reference `AIX.SharedKernel` only. New governance audit types SHALL live in `AIX.Governance.Domain` and SHALL NOT introduce references to `AIX.Documents`, `AIX.Metadata`, `AIX.Search`, `AIX.Security`, or any Contracts project. Boundary tests SHALL verify assembly references and SHALL verify audit types expose no persistence, outbox, or messaging members.

#### Scenario: Governance references SharedKernel only

- **WHEN** the `AIX.Governance` assembly metadata is inspected after this change
- **THEN** it SHALL reference `AIX.SharedKernel` and SHALL NOT reference other bounded-context domain or contract assemblies

#### Scenario: Audit types do not expose I/O or messaging members

- **WHEN** the public surface of governance audit domain types is inspected
- **THEN** it SHALL NOT include members whose names imply persistence, outbox, or messaging operations such as save, publish, emit, enqueue, dispatch, persist, or append

#### Scenario: Audit types do not reference forbidden bounded contexts

- **WHEN** governance audit domain types are analyzed for referenced type namespaces
- **THEN** no referenced type namespace SHALL start with `AIX.Documents`, `AIX.Metadata`, `AIX.Search`, or `AIX.Security`
