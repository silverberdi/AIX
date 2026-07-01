# Retention Policy Definitions

## Purpose

The `AIX.Governance` bounded context provides a `RetentionPolicyDefinition` domain model that represents pure, declarative retention policy definition details linked to a governance policy whose type is `Retention`. It carries a policy identity reference (`GovernancePolicyId`), a validated retention duration, a document-agnostic retention trigger, a canon-aligned storage tier intent, and declarative immutability and legal-hold compatibility flags. The model validates structural invariants at construction (reporting malformed input as a failed `Result` with a domain `Error` from the dedicated governance error catalog) and represents retention intent only — it does not execute retention, compute expiry against real documents, delete data, move storage tiers, enforce legal hold, schedule disposition, persist data, or perform I/O. Retention execution, persistence, cross-bounded-context coupling, and tier movement are deferred to later, explicitly-scoped slices. The model lives in the existing `AIX.Governance` assembly, which continues to reference `AIX.SharedKernel` only, preserving existing bounded-context isolation.

## Requirements

### Requirement: Retention policy definition represents declarative retention intent

The `AIX.Governance` bounded context SHALL provide a `RetentionPolicyDefinition` domain model (or equivalent) that represents pure, declarative retention policy definition details linked to a governance policy whose type is `Retention`. The model SHALL carry a policy identity reference, a retention duration, a retention trigger, a storage tier intent, an immutability flag, and a legal-hold compatibility flag. The model SHALL be pure domain: it SHALL NOT execute retention, compute expiration against real documents, delete data, move storage tiers, enforce legal hold, schedule disposition, persist data, or perform I/O.

#### Scenario: A retention definition is created from a valid retention policy

- **WHEN** a retention policy definition is created for a valid `GovernancePolicy` whose type is `Retention`, with a valid duration, a defined trigger, a defined storage tier intent, and supplied immutability and legal-hold compatibility flags
- **THEN** the model SHALL be created carrying the policy identity, duration, trigger, storage tier intent, immutability flag, and legal-hold compatibility flag

#### Scenario: A retention definition is declarative only

- **WHEN** a retention policy definition is created
- **THEN** it SHALL NOT apply retention to documents, compute expiry dates against real documents or aggregates, delete or dispose content, move storage tiers, enforce legal hold, schedule jobs, persist data, or perform I/O; it SHALL represent retention definition data only

### Requirement: Retention policy definition is linked to a retention-typed policy

A `RetentionPolicyDefinition` SHALL be associable only with a governance policy whose type is `Retention`. Construction SHALL reject attempts to attach retention definition details to a non-retention policy type. The model SHALL reference the governance policy by `GovernancePolicyId` (and MAY accept a full `GovernancePolicy` at the factory boundary to derive identity and validate type).

#### Scenario: A non-retention policy type is rejected

- **WHEN** a retention policy definition is constructed for a governance policy or policy type that is not `Retention`
- **THEN** construction SHALL return a failed `Result` with a domain `Error` from the governance error catalog and SHALL NOT produce a definition

#### Scenario: A retention definition can be created by policy identity and type

- **WHEN** a retention policy definition is constructed with a valid non-empty `GovernancePolicyId`, `GovernancePolicyType.Retention`, and otherwise valid retention fields
- **THEN** construction SHALL succeed and the model SHALL carry that policy identity

#### Scenario: An empty policy identity is rejected for identity-based construction

- **WHEN** a retention policy definition is constructed with an empty `GovernancePolicyId` value (`Guid.Empty`) via an identity-based factory
- **THEN** construction SHALL return a failed `Result` with a domain `Error` from the governance error catalog and SHALL NOT produce a definition

### Requirement: Retention duration is a positive validated value

Retention duration SHALL be modeled as a validated value object (or equivalent) representing a positive retention period. Construction SHALL reject zero or negative duration values. Duration SHALL be expressed as a whole number of days for MVP structural modeling. Duration validation SHALL assert structural well-formedness only and SHALL NOT compute calendar expiry dates or interact with a clock.

#### Scenario: A positive duration is accepted

- **WHEN** a retention duration is created with a positive whole number of days
- **THEN** construction SHALL succeed and the value SHALL expose that day count

#### Scenario: Zero duration is rejected

- **WHEN** a retention duration is constructed with zero days
- **THEN** construction SHALL return a failed `Result` with a domain `Error` from the governance error catalog and SHALL NOT produce a duration

#### Scenario: Negative duration is rejected

- **WHEN** a retention duration is constructed with a negative day count
- **THEN** construction SHALL return a failed `Result` with a domain `Error` from the governance error catalog and SHALL NOT produce a duration

#### Scenario: No expiry date is computed

- **WHEN** a retention duration is created
- **THEN** the model SHALL NOT compute an expiry date, reference a document timestamp, or depend on a clock

### Requirement: Retention trigger is a defined document-agnostic value

A retention policy definition SHALL carry a retention trigger from a closed, document-agnostic vocabulary describing when the retention period is anchored (for example lifecycle anchors such as creation, completion, or last modification). Construction SHALL accept only defined trigger values. The trigger vocabulary SHALL NOT reference `DocumentId`, document aggregates, or types from other bounded contexts.

#### Scenario: A defined trigger is accepted

- **WHEN** a retention policy definition is created with a defined retention trigger value
- **THEN** construction SHALL succeed and the model SHALL carry that trigger

#### Scenario: An undefined trigger is rejected

- **WHEN** a retention trigger value that is not a defined enum member is supplied
- **THEN** construction SHALL return a failed `Result` with a domain `Error` from the governance error catalog and SHALL NOT produce a trigger or definition

### Requirement: Storage tier intent uses canon-aligned tier vocabulary

A retention policy definition SHALL carry a storage tier intent from a closed enum aligned with the retention-and-disposition canon. The tier intent vocabulary SHALL include at minimum `Hot`, `Cool`, `Cold`, and `Archive`. The tier intent represents declarative target tier only and SHALL NOT perform tier transitions or storage provider operations.

#### Scenario: Each canon tier intent is supported

- **WHEN** retention policy definitions are created with storage tier intents `Hot`, `Cool`, `Cold`, and `Archive` respectively (each with otherwise valid input)
- **THEN** each SHALL be created carrying its respective tier intent

#### Scenario: An undefined storage tier intent is rejected

- **WHEN** a storage tier intent value that is not a defined enum member is supplied
- **THEN** construction SHALL return a failed `Result` with a domain `Error` from the governance error catalog and SHALL NOT produce a tier intent or definition

#### Scenario: No tier movement occurs

- **WHEN** a storage tier intent is set on a retention policy definition
- **THEN** the model SHALL NOT move blobs, invoke storage providers, or schedule tier transitions

### Requirement: Immutability and legal-hold compatibility are declarative flags

A retention policy definition SHALL carry immutability and legal-hold compatibility as explicit boolean flags supplied at construction. The flags SHALL be stored as declarative data only. Construction SHALL NOT enforce immutability on content or enforce legal hold.

#### Scenario: Flags are stored as supplied

- **WHEN** a retention policy definition is created with immutability and legal-hold compatibility flags set to true or false
- **THEN** the model SHALL expose those flag values unchanged

#### Scenario: Flags are not enforced

- **WHEN** a retention policy definition is created with immutability or legal-hold compatibility set to true
- **THEN** the model SHALL NOT enforce immutability, block mutations, or activate legal hold on any aggregate or storage object

### Requirement: Retention policy definition validates structural invariants at construction

A `RetentionPolicyDefinition` and its constituent value objects SHALL validate structural invariants at construction and report malformed input as a failed `Result` carrying a domain `Error` from the dedicated governance error catalog (`GovernanceErrors`), rather than throwing for expected-invalid input. A genuinely null policy reference (when required) SHALL be treated as a programming error and MAY throw. Validation SHALL assert structural well-formedness only and SHALL NOT verify that the referenced policy exists in a registry or store.

#### Scenario: A well-formed definition is produced for valid input

- **WHEN** a retention policy definition is constructed with a retention-typed policy (or valid retention identity + type), positive duration, defined trigger, defined storage tier intent, and explicit boolean flags
- **THEN** construction SHALL return a successful `Result` carrying the definition with those values

#### Scenario: Malformed input is reported as a failed result

- **WHEN** a retention policy definition is constructed with a non-retention policy type, invalid duration, undefined trigger, undefined storage tier intent, or empty policy identity (where applicable)
- **THEN** construction SHALL return a failed `Result` with a domain `Error` from the dedicated governance error catalog and SHALL NOT produce a definition

#### Scenario: Validation performs no registry existence lookup

- **WHEN** a retention policy definition is constructed
- **THEN** validation SHALL check only structural well-formedness and SHALL NOT verify that the policy identity exists in any registry, database, or external store

### Requirement: Retention policy definition defers execution, persistence, and cross-cutting concerns

The retention policy definition model SHALL remain free of retention execution, disposition, legal-hold enforcement, storage integration, persistence, runtime scheduling, and cross-bounded-context domain coupling in this slice. It SHALL NOT reference types from `AIX.Documents`, `AIX.Metadata`, `AIX.Search`, or `AIX.Security`; SHALL NOT depend on `IClock`; and SHALL NOT expose evaluation, scheduling, disposition, or tier-movement methods. These concerns SHALL be deferred to later, explicitly-scoped slices.

#### Scenario: No document or cross-BC domain references

- **WHEN** a retention policy definition is created
- **THEN** the model SHALL NOT reference `Document`, `DocumentId`, `DocumentType`, `SearchDocument`, `SecurityPrincipal`, or any domain type from another bounded context

#### Scenario: No persistence, clocks, or runtime concerns

- **WHEN** a retention policy definition is created
- **THEN** the model SHALL NOT persist data, depend on a clock, emit domain events, or expose APIs or application ports

### Requirement: Bounded-context isolation is preserved

This change SHALL extend the existing `AIX.Governance` bounded context and add no new project and no new project references. The `AIX.Governance` assembly SHALL continue to reference `AIX.SharedKernel` only, and SHALL NOT reference the `AIX.Documents`, `AIX.Metadata`, `AIX.Search`, or `AIX.Security` projects, nor their contract projects. The change SHALL NOT create a duplicate `AIX.Governance` project, an `AIX.Governance.Domain` project, or an `AIX.Governance.Contracts` project, and SHALL NOT modify any other bounded context.

#### Scenario: Governance references only SharedKernel

- **WHEN** the `AIX.Governance` project is built
- **THEN** it SHALL reference `AIX.SharedKernel` only, and SHALL NOT reference `AIX.Documents`, `AIX.Documents.Contracts`, `AIX.Metadata`, `AIX.Metadata.Contracts`, `AIX.Search`, `AIX.Search.Contracts`, `AIX.Security`, or `AIX.Security.Contracts`

#### Scenario: Retention definition types live in the existing Governance assembly

- **WHEN** this change is implemented
- **THEN** the `RetentionPolicyDefinition`, retention duration/trigger/tier types, and extended `GovernanceErrors` entries SHALL live in the existing `AIX.Governance` assembly's domain namespace, and no duplicate governance project SHALL be created

#### Scenario: Other bounded contexts are unchanged

- **WHEN** this change is implemented
- **THEN** `AIX.Documents`, `AIX.Metadata`, `AIX.Search`, `AIX.Security`, and their contract projects SHALL remain unchanged, and no cross-bounded-context domain reference SHALL be added
