# Authorization Policy Foundation

## Purpose

The `AIX.Security` bounded context provides an authorization decision surface: the action and resource vocabulary plus an explicit allow/deny outcome shape. It defines the value objects (`AuthorizationAction`, `AuthorizationResource`) and the decision model (`AuthorizationDecision`) that compose the slice-028 `AccessContext` without modifying it. The model is pure domain: it validates structural well-formedness at construction (reporting malformed input as a failed `Result` with a domain `Error` from the dedicated security error catalog) and represents only the decision surface — it does not compute or evaluate authorization decisions, implement any rule or policy engine, expose an application port, or model roles, permissions, claims, authentication, tenancy, or existence checks. Those concerns are deferred to later, explicitly-scoped slices. The model lives in the existing `AIX.Security` assembly, which continues to reference `AIX.SharedKernel` only, preserving existing bounded-context isolation.

## Requirements

### Requirement: Authorization action descriptor is well-formed and non-empty

The `AIX.Security` bounded context SHALL provide an authorization action descriptor (`AuthorizationAction`) that wraps a single action code. The descriptor SHALL be created through a factory that validates structural well-formedness only and returns a `Result`: a non-empty action code SHALL produce a successful result carrying the descriptor, and a null, empty, or whitespace-only action code SHALL produce a failed `Result` with a domain `Error` from the dedicated security error catalog. The descriptor SHALL express the action only and SHALL NOT carry roles, permissions, claims, or any persistence concern. Two action descriptors with the same code SHALL be equal.

#### Scenario: A non-empty action code produces a valid descriptor

- **WHEN** an authorization action descriptor is created with a non-empty action code
- **THEN** construction SHALL return a successful `Result` carrying a descriptor whose code is that action code

#### Scenario: A missing or blank action code is rejected as malformed

- **WHEN** an authorization action descriptor is created with a null, empty, or whitespace-only action code
- **THEN** construction SHALL return a failed `Result` with a domain `Error` from the dedicated security error catalog and SHALL NOT produce a descriptor

#### Scenario: Action descriptors with the same code are equal

- **WHEN** two authorization action descriptors are created with the same action code
- **THEN** they SHALL be equal by value

### Requirement: Authorization resource descriptor is well-formed and non-empty

The `AIX.Security` bounded context SHALL provide an authorization resource descriptor (`AuthorizationResource`) that wraps a resource type and a resource reference, each as an opaque string. The descriptor SHALL be created through a factory that validates structural well-formedness only and returns a `Result`: a non-empty resource type together with a non-empty resource reference SHALL produce a successful result carrying the descriptor; a null, empty, or whitespace-only resource type SHALL produce a failed `Result` with a domain `Error` from the dedicated security error catalog; and a null, empty, or whitespace-only resource reference SHALL produce a failed `Result` with a domain `Error` from the dedicated security error catalog. The resource reference SHALL be treated as an opaque value and SHALL NOT be interpreted, parsed, or coupled to any other bounded context's identity type. Two resource descriptors with the same resource type and resource reference SHALL be equal.

#### Scenario: A non-empty type and reference produce a valid descriptor

- **WHEN** an authorization resource descriptor is created with a non-empty resource type and a non-empty resource reference
- **THEN** construction SHALL return a successful `Result` carrying a descriptor whose resource type and resource reference are those values

#### Scenario: A missing or blank resource type is rejected as malformed

- **WHEN** an authorization resource descriptor is created with a null, empty, or whitespace-only resource type
- **THEN** construction SHALL return a failed `Result` with a domain `Error` from the dedicated security error catalog and SHALL NOT produce a descriptor

#### Scenario: A missing or blank resource reference is rejected as malformed

- **WHEN** an authorization resource descriptor is created with a null, empty, or whitespace-only resource reference
- **THEN** construction SHALL return a failed `Result` with a domain `Error` from the dedicated security error catalog and SHALL NOT produce a descriptor

### Requirement: Authorization decision is an explicit allow or deny tied to context, action, and resource

The `AIX.Security` bounded context SHALL provide an authorization decision model (`AuthorizationDecision`) that explicitly represents either an allow or a deny outcome. A decision SHALL be tied to an access context (the slice-028 `AccessContext`), an authorization action descriptor, and an authorization resource descriptor, and SHALL expose each of them along with whether the outcome is allow or deny. The decision SHALL compose the existing `AccessContext` without modifying it. Two decisions with the same context, action, resource, outcome, and denial reason SHALL be equal.

#### Scenario: An allow decision is tied to its context, action, and resource

- **WHEN** an allow authorization decision is created from an access context, an action descriptor, and a resource descriptor
- **THEN** the decision SHALL represent an allow outcome and SHALL carry that access context, that action descriptor, and that resource descriptor

#### Scenario: A deny decision is tied to its context, action, and resource

- **WHEN** a deny authorization decision is created from an access context, an action descriptor, a resource descriptor, and a denial reason
- **THEN** the decision SHALL represent a deny outcome and SHALL carry that access context, that action descriptor, and that resource descriptor

### Requirement: A denied decision carries a reason; an allowed decision does not

An authorization decision SHALL make the allow/deny invariant unrepresentable in the invalid states: an allowed decision SHALL NOT carry a denial reason, and a denied decision SHALL always carry a denial reason expressed as a domain `Error`. A genuinely null reference supplied for the access context, action, or resource SHALL be treated as a programming error, and a denied decision constructed without a meaningful reason SHALL be treated as a programming error.

#### Scenario: An allowed decision carries no denial reason

- **WHEN** an allow authorization decision is created
- **THEN** it SHALL represent an allow outcome and SHALL NOT carry a denial reason

#### Scenario: A denied decision carries a denial reason

- **WHEN** a deny authorization decision is created with a denial reason
- **THEN** it SHALL represent a deny outcome and SHALL carry that denial reason as a domain `Error`

#### Scenario: A denied decision without a meaningful reason is a programming error

- **WHEN** a deny authorization decision is constructed without a meaningful denial reason
- **THEN** construction SHALL be treated as a programming error rather than producing a denied decision with no reason

### Requirement: The authorization model defines a decision surface, not an evaluator

The authorization model SHALL define the decision surface — the action and resource vocabulary and the allow/deny outcome shape — and SHALL NOT compute or evaluate authorization decisions in this slice. It SHALL NOT implement any rule engine, policy engine, policy DSL, external policy engine, or role-based access-control evaluation; SHALL NOT expose an application port or policy interface that produces decisions (deferred to the runtime application boundary slice); SHALL NOT store, look up, or transform roles, permissions, or claims; SHALL NOT authenticate; SHALL NOT resolve tenant or workspace; and SHALL NOT verify that any principal, tenant, workspace, or resource exists in any store, directory, registry, or provider. These concerns SHALL be deferred to later, explicitly-scoped slices.

#### Scenario: No decision-computing logic is provided

- **WHEN** the authorization model is used
- **THEN** it SHALL only allow callers to construct explicit allow/deny decisions over already-valid parts and SHALL NOT provide any logic that decides allow versus deny, evaluates rules, or implements a policy/rule engine

#### Scenario: No application port or policy interface is introduced

- **WHEN** this change is implemented
- **THEN** no authorization application port or policy interface that produces decisions SHALL be introduced; such ports are deferred to the runtime application boundary slice

#### Scenario: No role, permission, claims, authentication, or existence concern is modeled

- **WHEN** the authorization model is used
- **THEN** it SHALL NOT store, look up, or transform roles, permissions, or claims; SHALL NOT authenticate; SHALL NOT resolve tenancy; and SHALL NOT verify that any principal, tenant, workspace, or resource exists in any store, directory, registry, or provider

### Requirement: The authorization model is pure and deterministic

The authorization model SHALL be pure and deterministic. It SHALL NOT carry created/updated audit timestamps, depend on a clock, or emit domain events; SHALL NOT perform persistence, I/O, search, or discoverability evaluation; and equal inputs SHALL produce equal value objects. Malformed structural input SHALL be reported as a failed `Result` via the dedicated security error catalog rather than thrown, while genuinely null references SHALL be treated as programming errors.

#### Scenario: Equal inputs produce equal descriptors and decisions

- **WHEN** two action descriptors, two resource descriptors, or two decisions are constructed from equal inputs
- **THEN** the corresponding pair SHALL be equal by value

#### Scenario: No timestamps, clock, events, persistence, or search are involved

- **WHEN** the authorization model is used
- **THEN** it SHALL NOT carry timestamps, depend on a clock, or emit domain events, and SHALL NOT perform persistence, I/O, search, or discoverability evaluation

### Requirement: Bounded-context isolation is preserved

This change SHALL extend the existing `AIX.Security` bounded context and add no new project and no new project references. The `AIX.Security` assembly SHALL continue to reference `AIX.SharedKernel` only, and SHALL NOT reference the `AIX.Documents`, `AIX.Metadata`, or `AIX.Search` projects, nor `AIX.Documents.Contracts`, `AIX.Metadata.Contracts`, or `AIX.Search.Contracts`. The change SHALL NOT create a duplicate `AIX.Security` project, an `AIX.Security.Domain` project, or an `AIX.Security.Contracts` project, and SHALL NOT modify `AIX.Search`, `AIX.Search.Contracts`, `SearchDocument`, `SearchCriteria`, `SavedSearch`, `AIX.Documents`, or `AIX.Metadata`. The dedicated security error catalog SHALL be extended for malformed authorization input; no other bounded context's error catalog SHALL be modified.

#### Scenario: Security references only SharedKernel

- **WHEN** the `AIX.Security` project is built
- **THEN** it SHALL reference `AIX.SharedKernel` only, and SHALL NOT reference `AIX.Documents`, `AIX.Documents.Contracts`, `AIX.Metadata`, `AIX.Metadata.Contracts`, `AIX.Search`, or `AIX.Search.Contracts`

#### Scenario: The authorization model lives in the existing Security assembly

- **WHEN** this change is implemented
- **THEN** the `AuthorizationAction`, `AuthorizationResource`, and `AuthorizationDecision` types, and the new security error entries, SHALL live in the existing `AIX.Security` assembly's domain namespace, and no duplicate `AIX.Security`, `AIX.Security.Domain`, or `AIX.Security.Contracts` project SHALL be created

#### Scenario: Search and other contexts are unchanged

- **WHEN** this change is implemented
- **THEN** `AIX.Search`, `AIX.Search.Contracts`, `SearchDocument`, `SearchCriteria`, `SavedSearch`, `AIX.Documents`, and `AIX.Metadata` SHALL remain unchanged, and no cross-bounded-context reference SHALL be added
