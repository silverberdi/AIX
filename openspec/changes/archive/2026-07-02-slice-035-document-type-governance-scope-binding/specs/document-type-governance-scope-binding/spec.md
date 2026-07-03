# Document-Type Governance Scope Binding

## Purpose

The `AIX.Governance` bounded context provides a `GovernanceScopeBinding` domain model that represents a pure, declarative association between a governance policy and an opaque document-type scope reference. It carries a strongly-typed binding identity (`GovernanceScopeBindingId`), a policy identity reference (`GovernancePolicyId`), and a governance-owned scope reference (`GovernanceScopeReference`) that represents document-type scope without coupling to `AIX.Metadata`, `AIX.Documents`, or any external bounded-context domain type. The model validates structural invariants at construction (reporting malformed input as a failed `Result` with a domain `Error` from the dedicated governance error catalog) and represents scope binding intent only — it does not execute policies, evaluate retention, resolve scopes, verify policy or document-type existence, persist data, emit audit events, or perform I/O. Policy resolution, audit recording, persistence, cross-bounded-context mapping, and binding lifecycle state are deferred to later, explicitly-scoped slices. The model lives in the existing `AIX.Governance` assembly, which continues to reference `AIX.SharedKernel` only, preserving existing bounded-context isolation.

## ADDED Requirements

### Requirement: Governance scope binding represents a declarative policy-to-scope association

The `AIX.Governance` bounded context SHALL provide a `GovernanceScopeBinding` domain model that represents a declarative association between one `GovernancePolicyId` and one opaque document-type scope reference. The model SHALL carry a strongly-typed binding identity, the policy identity, and the scope reference. The model SHALL be pure domain: it SHALL NOT execute policies, evaluate retention, resolve the scope to a document type, verify policy or document-type existence, persist data, emit audit events, or perform I/O; it SHALL represent a scope-binding definition only.

#### Scenario: A binding is created from valid identity, policy id, and scope reference

- **WHEN** a governance scope binding is created with a valid binding identity, a non-empty policy identity, and a well-formed scope reference
- **THEN** the model SHALL be created carrying that binding identity, policy identity, and scope reference

#### Scenario: A binding is declarative only

- **WHEN** a governance scope binding is created
- **THEN** it SHALL NOT execute policies, evaluate retention, resolve document types, persist data, emit audit events, or perform I/O; it SHALL represent a scope-binding association only

### Requirement: Governance scope binding has a strongly-typed identity

A `GovernanceScopeBinding` SHALL have a strongly-typed identity (`GovernanceScopeBindingId`) following the project's strongly-typed-id convention over a `Guid`. A new identity SHALL be generatable via `GovernanceScopeBindingId.New()`, and the identity SHALL distinguish one binding from another by value.

#### Scenario: A generated binding identity is non-empty and distinct

- **WHEN** two new governance scope binding identities are generated
- **THEN** each SHALL be a non-empty value and SHALL be distinct from the other

#### Scenario: An empty binding identity is rejected as malformed

- **WHEN** a governance scope binding is constructed with an empty binding identity value (`Guid.Empty`)
- **THEN** construction SHALL return a failed `Result` with a domain `Error` from the governance error catalog and SHALL NOT produce a binding

### Requirement: Governance scope reference is an opaque governance-owned value object

A `GovernanceScopeReference` SHALL be a value object wrapping a trimmed non-empty opaque `string` that represents document-type scope from the governance bounded context's perspective. It SHALL NOT reference `DocumentTypeId`, `DocumentType`, or any domain type from `AIX.Metadata`, `AIX.Documents`, `AIX.Search`, or `AIX.Security`. Construction SHALL reject null, empty, or whitespace-only input and SHALL expose the trimmed value on success.

#### Scenario: A well-formed scope reference is created

- **WHEN** a governance scope reference is created with a non-whitespace opaque string
- **THEN** construction SHALL succeed and the value object SHALL expose the trimmed string

#### Scenario: A blank scope reference is rejected

- **WHEN** a governance scope reference is constructed with a null, empty, or whitespace-only string
- **THEN** construction SHALL return a failed `Result` with a domain `Error` from the governance error catalog and SHALL NOT produce a scope reference

#### Scenario: Scope reference does not resolve or validate document types

- **WHEN** a governance scope reference is created with any well-formed opaque string
- **THEN** validation SHALL check only structural well-formedness and SHALL NOT verify that the string corresponds to an existing document type in Metadata or any external store

### Requirement: Governance scope binding references a policy by identity

A `GovernanceScopeBinding` SHALL reference a governance policy by `GovernancePolicyId`. Construction SHALL reject an empty policy identity value (`Guid.Empty`). Construction SHALL NOT verify that the policy exists in any registry or store.

#### Scenario: A binding with a valid policy identity is created

- **WHEN** a governance scope binding is created with a non-empty `GovernancePolicyId` and otherwise valid input
- **THEN** construction SHALL succeed and the model SHALL expose that policy identity

#### Scenario: An empty policy identity is rejected

- **WHEN** a governance scope binding is constructed with an empty `GovernancePolicyId` value (`Guid.Empty`)
- **THEN** construction SHALL return a failed `Result` reusing the existing `PolicyIdRequired` domain error and SHALL NOT produce a binding

#### Scenario: Policy existence is not validated

- **WHEN** a governance scope binding is constructed with a non-empty policy identity that does not correspond to any known policy
- **THEN** construction SHALL succeed; policy existence enforcement is deferred to application and persistence layers

### Requirement: Governance scope binding validates structural invariants at construction

A `GovernanceScopeBinding` SHALL validate its structural invariants at construction and report malformed input as a failed `Result` carrying a domain `Error` from the dedicated governance error catalog, rather than throwing for expected-invalid input. A genuinely null binding identity or policy identity reference SHALL be treated as a programming error and MAY throw. Validation SHALL assert structural well-formedness only.

#### Scenario: A well-formed binding is produced for valid input

- **WHEN** a governance scope binding is constructed with a valid binding identity, non-empty policy identity, and well-formed scope reference
- **THEN** construction SHALL return a successful `Result` carrying the binding with those values

#### Scenario: Malformed input is reported as a failed result

- **WHEN** a governance scope binding is constructed with an empty binding identity, empty policy identity, or invalid scope reference
- **THEN** construction SHALL return a failed `Result` with a domain `Error` from the dedicated governance error catalog and SHALL NOT produce a binding

### Requirement: Governance scope binding does not emit audit events

The `GovernanceScopeBinding` model and its factory SHALL NOT construct, emit, or imply creation of `GovernanceAuditEvent` records in this slice, including events of type `GovernanceScopeBindingCreated`. Audit evidence recording for binding operations SHALL be deferred to the governance application boundary (slice-036) and future runtime layers.

#### Scenario: Binding creation does not produce audit evidence

- **WHEN** a governance scope binding is successfully created
- **THEN** the operation SHALL produce only the binding model and SHALL NOT emit or construct audit events

### Requirement: Governance scope binding defers execution, persistence, lifecycle state, and cross-cutting concerns

The `GovernanceScopeBinding` model SHALL remain free of policy execution, retention evaluation, scope resolution, binding lifecycle state (such as `IsEnabled` or effective dates), persistence, runtime, and cross-bounded-context domain coupling in this slice. It SHALL NOT depend on a clock or carry timestamps; SHALL NOT model uniqueness constraints across bindings; and SHALL NOT reference types from `AIX.Documents`, `AIX.Metadata`, `AIX.Search`, or `AIX.Security` or their contract projects. Policy resolution ports, audit recording ports, and document-type mapping SHALL be deferred to slice-036 and later slices.

#### Scenario: No binding lifecycle state is modeled

- **WHEN** a governance scope binding is created
- **THEN** the model SHALL NOT expose enable/disable state, effective dates, or lifecycle transition methods; binding lifecycle is deferred to later slices

#### Scenario: No persistence, resolution, or runtime concerns are modeled

- **WHEN** a governance scope binding is created
- **THEN** the model SHALL NOT persist data, resolve applicable policies for a scope, emit domain events, or expose APIs or application ports

#### Scenario: No cross-bounded-context domain references are modeled

- **WHEN** a governance scope binding is created
- **THEN** the model SHALL NOT reference `Document`, `DocumentType`, `DocumentTypeId`, `SearchDocument`, `SecurityPrincipal`, or any domain type from another bounded context

### Requirement: Bounded-context isolation is preserved

This change SHALL extend the existing `AIX.Governance` bounded context and add no new project and no new project references. The `AIX.Governance` assembly SHALL continue to reference `AIX.SharedKernel` only, and SHALL NOT reference the `AIX.Documents`, `AIX.Metadata`, `AIX.Search`, or `AIX.Security` projects, nor `AIX.Documents.Contracts`, `AIX.Metadata.Contracts`, `AIX.Search.Contracts`, or `AIX.Security.Contracts`. The change SHALL NOT create a duplicate `AIX.Governance` project, an `AIX.Governance.Domain` project, or an `AIX.Governance.Contracts` project, and SHALL NOT modify any other bounded context.

#### Scenario: Governance references only SharedKernel

- **WHEN** the `AIX.Governance` project is built
- **THEN** it SHALL reference `AIX.SharedKernel` only, and SHALL NOT reference `AIX.Documents`, `AIX.Documents.Contracts`, `AIX.Metadata`, `AIX.Metadata.Contracts`, `AIX.Search`, `AIX.Search.Contracts`, `AIX.Security`, or `AIX.Security.Contracts`

#### Scenario: The scope binding model lives in the existing Governance assembly

- **WHEN** this change is implemented
- **THEN** the `GovernanceScopeBinding`, `GovernanceScopeBindingId`, `GovernanceScopeReference`, and extended `GovernanceErrors` types SHALL live in the existing `AIX.Governance` assembly's domain namespace, and no duplicate `AIX.Governance`, `AIX.Governance.Domain`, or `AIX.Governance.Contracts` project SHALL be created

#### Scenario: Other bounded contexts are unchanged

- **WHEN** this change is implemented
- **THEN** `AIX.Documents`, `AIX.Metadata`, `AIX.Search`, `AIX.Security`, and their contract projects SHALL remain unchanged, and no cross-bounded-context domain reference SHALL be added
