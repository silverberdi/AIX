# Governance Policy Registry

## Purpose

The `AIX.Governance` bounded context provides a `GovernancePolicy` domain model that represents a declarative governance policy definition — a typed, named, lifecycle-state-bearing registry entry. It carries a strongly-typed identity (`GovernancePolicyId`), a meaningful code and name, a policy type aligned with the policy-engine canon vocabulary, and a lifecycle state (`Draft`, `Active`, `Disabled`, `Archived`). The model is pure domain: it validates structural invariants at construction (reporting malformed input as a failed `Result` with a domain `Error` from a dedicated governance error catalog) and represents only a policy definition — it does not execute, evaluate, assign, persist, resolve, or otherwise act on policies. Retention definition details, persistence, runtime, cross-bounded-context coupling, and lifecycle state transitions are deferred to later, explicitly-scoped slices. The model lives in the existing `AIX.Governance` assembly, which continues to reference `AIX.SharedKernel` only, preserving existing bounded-context isolation.

## Requirements

### Requirement: Governance policy represents a declarative policy definition

The `AIX.Governance` bounded context SHALL provide a `GovernancePolicy` domain model that represents a declarative governance policy definition — a typed, named, lifecycle-state-bearing registry entry. The model SHALL carry a strongly-typed identity, a meaningful code, a meaningful name, a defined policy type, and a defined lifecycle state. The model SHALL be pure domain: it SHALL NOT execute, evaluate, assign, persist, resolve, or otherwise act on policies, and SHALL NOT expose a runtime path.

#### Scenario: A policy is created from valid identity, code, name, type, and state

- **WHEN** a governance policy is created with a valid identity, a non-empty code, a non-empty name, a defined policy type, and a defined lifecycle state
- **THEN** the model SHALL be created carrying that identity, code, name, type, and state

#### Scenario: A policy is declarative only

- **WHEN** a governance policy is created
- **THEN** it SHALL NOT evaluate rules, execute retention or disposition, assign policies to documents or document types, persist data, resolve applicable policies, or perform I/O; it SHALL represent a policy definition only

### Requirement: Governance policy has a strongly-typed identity

A `GovernancePolicy` SHALL have a strongly-typed identity (`GovernancePolicyId`) following the project's strongly-typed-id convention over a `Guid`. A new identity SHALL be generatable via `GovernancePolicyId.New()`, and the identity SHALL distinguish one policy from another by value.

#### Scenario: A generated identity is non-empty and distinct

- **WHEN** two new governance policy identities are generated
- **THEN** each SHALL be a non-empty value and SHALL be distinct from the other

#### Scenario: An empty identity is rejected as malformed

- **WHEN** a governance policy is constructed with an empty identity value (`Guid.Empty`)
- **THEN** construction SHALL return a failed `Result` with a domain `Error` from the governance error catalog and SHALL NOT produce a policy

### Requirement: Governance policy has a meaningful code and name

A `GovernancePolicy` SHALL carry a code and a name that are non-empty after trimming leading and trailing whitespace. The code and name SHALL identify the policy definition for human and programmatic reference within the governance bounded context. Validation SHALL assert structural well-formedness only and SHALL NOT enforce global or tenant-scoped code uniqueness.

#### Scenario: A policy with valid code and name is created

- **WHEN** a governance policy is created with a non-whitespace code and a non-whitespace name
- **THEN** construction SHALL succeed and the model SHALL expose the trimmed code and trimmed name

#### Scenario: A blank code is rejected

- **WHEN** a governance policy is constructed with a null, empty, or whitespace-only code
- **THEN** construction SHALL return a failed `Result` with a domain `Error` from the governance error catalog and SHALL NOT produce a policy

#### Scenario: A blank name is rejected

- **WHEN** a governance policy is constructed with a null, empty, or whitespace-only name
- **THEN** construction SHALL return a failed `Result` with a domain `Error` from the governance error catalog and SHALL NOT produce a policy

#### Scenario: Code uniqueness is not enforced

- **WHEN** two governance policies are created with the same code but different identities
- **THEN** both constructions SHALL succeed; uniqueness enforcement is deferred to a future registry/persistence slice

### Requirement: Governance policy has a defined policy type

A `GovernancePolicy` SHALL carry a policy type aligned with the policy-engine canon vocabulary. The type vocabulary SHALL include at minimum `Retention` and SHALL support additional canon policy types as defined enum members without requiring definition slices for each type in this change. Construction SHALL accept only a defined policy type.

#### Scenario: A retention policy type is supported

- **WHEN** a governance policy is created with the `Retention` policy type
- **THEN** the model SHALL be created carrying that policy type

#### Scenario: An undefined policy type is rejected

- **WHEN** a governance policy is constructed with a policy type value that is not a defined enum member
- **THEN** construction SHALL return a failed `Result` with a domain `Error` from the governance error catalog and SHALL NOT produce a policy

### Requirement: Governance policy has a defined lifecycle state

A `GovernancePolicy` SHALL carry a lifecycle state with at least `Draft`, `Active`, `Disabled`, and `Archived` members, aligned with the policy-engine canon. The initial state SHALL be supplied explicitly at construction; the factory SHALL NOT silently default to a particular state. Construction SHALL accept only a defined lifecycle state.

#### Scenario: Policies in each lifecycle state can be created

- **WHEN** governance policies are created with `Draft`, `Active`, `Disabled`, and `Archived` states respectively (each with otherwise valid input)
- **THEN** each SHALL be created carrying its respective lifecycle state

#### Scenario: An undefined lifecycle state is rejected

- **WHEN** a governance policy is constructed with a lifecycle state value that is not a defined enum member
- **THEN** construction SHALL return a failed `Result` with a domain `Error` from the governance error catalog and SHALL NOT produce a policy

#### Scenario: No lifecycle state transitions are modeled

- **WHEN** a governance policy is created
- **THEN** the model SHALL NOT expose methods to transition lifecycle state (such as activate, disable, or archive); state changes are deferred to later slices

### Requirement: Governance policy validates structural invariants at construction

A `GovernancePolicy` SHALL validate its structural invariants at construction and report malformed input as a failed `Result` carrying a domain `Error` from a dedicated governance error catalog, rather than throwing for expected-invalid input. A genuinely null identity reference SHALL be treated as a programming error and MAY throw. Validation SHALL assert structural well-formedness only and SHALL NOT verify that the policy exists in any registry or store.

#### Scenario: A well-formed policy is produced for valid input

- **WHEN** a governance policy is constructed with a valid identity, meaningful code and name, a defined policy type, and a defined lifecycle state
- **THEN** construction SHALL return a successful `Result` carrying the policy with those values

#### Scenario: Malformed input is reported as a failed result

- **WHEN** a governance policy is constructed with an empty identity, blank code, blank name, undefined policy type, or undefined lifecycle state
- **THEN** construction SHALL return a failed `Result` with a domain `Error` from the dedicated governance error catalog and SHALL NOT produce a policy

#### Scenario: Validation performs no existence or registry lookup

- **WHEN** a governance policy is constructed
- **THEN** validation SHALL check only structural well-formedness and SHALL NOT verify that the identity or code exists in any registry, database, or external store

### Requirement: Governance policy defers execution, persistence, and cross-cutting concerns

The `GovernancePolicy` model SHALL remain free of policy execution, retention evaluation, disposition, legal-hold enforcement, persistence, runtime, and cross-bounded-context domain coupling in this slice. It SHALL NOT model retention duration, triggers, storage tiers, audit events, document-type references, tenant overrides, versioning metadata, effective dates, or domain events; SHALL NOT depend on a clock or carry timestamps; and SHALL NOT reference types from `AIX.Documents`, `AIX.Metadata`, `AIX.Search`, or `AIX.Security`. These concerns SHALL be deferred to later, explicitly-scoped slices.

#### Scenario: No retention execution or definition details are modeled

- **WHEN** a governance policy is created
- **THEN** the model SHALL NOT carry retention duration, trigger, storage-tier intent, immutability flags, or legal-hold compatibility data; retention definition details are deferred to the retention policy definitions slice

#### Scenario: No persistence, events, or runtime concerns are modeled

- **WHEN** a governance policy is created
- **THEN** the model SHALL NOT persist data, emit domain events, depend on a clock, carry audit timestamps, or expose APIs or application ports

#### Scenario: No cross-bounded-context domain references are modeled

- **WHEN** a governance policy is created
- **THEN** the model SHALL NOT reference `Document`, `DocumentType`, `SearchDocument`, `SecurityPrincipal`, or any domain type from another bounded context

### Requirement: Bounded-context isolation is preserved

This change SHALL extend the existing `AIX.Governance` bounded context and add no new project and no new project references. The `AIX.Governance` assembly SHALL continue to reference `AIX.SharedKernel` only, and SHALL NOT reference the `AIX.Documents`, `AIX.Metadata`, `AIX.Search`, or `AIX.Security` projects, nor `AIX.Documents.Contracts`, `AIX.Metadata.Contracts`, `AIX.Search.Contracts`, or `AIX.Security.Contracts`. The change SHALL NOT create a duplicate `AIX.Governance` project, an `AIX.Governance.Domain` project, or an `AIX.Governance.Contracts` project, and SHALL NOT modify any other bounded context.

#### Scenario: Governance references only SharedKernel

- **WHEN** the `AIX.Governance` project is built
- **THEN** it SHALL reference `AIX.SharedKernel` only, and SHALL NOT reference `AIX.Documents`, `AIX.Documents.Contracts`, `AIX.Metadata`, `AIX.Metadata.Contracts`, `AIX.Search`, `AIX.Search.Contracts`, `AIX.Security`, or `AIX.Security.Contracts`

#### Scenario: The policy registry model lives in the existing Governance assembly

- **WHEN** this change is implemented
- **THEN** the `GovernancePolicy`, `GovernancePolicyId`, `GovernancePolicyType`, `GovernancePolicyState`, and `GovernanceErrors` types SHALL live in the existing `AIX.Governance` assembly's domain namespace, and no duplicate `AIX.Governance`, `AIX.Governance.Domain`, or `AIX.Governance.Contracts` project SHALL be created

#### Scenario: Other bounded contexts are unchanged

- **WHEN** this change is implemented
- **THEN** `AIX.Documents`, `AIX.Metadata`, `AIX.Search`, `AIX.Security`, and their contract projects SHALL remain unchanged, and no cross-bounded-context domain reference SHALL be added
