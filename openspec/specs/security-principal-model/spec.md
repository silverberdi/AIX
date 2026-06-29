# Security Principal Model

## Purpose

The `AIX.Security` bounded context provides a `SecurityPrincipal` domain model that represents who is acting in the system. It carries a strongly-typed identity (`PrincipalId`) and a principal type that distinguishes at least a user actor from a service actor. The model is pure domain: it validates its structural invariants at construction (reporting malformed input as a failed `Result` with a domain `Error` from a dedicated security error catalog) and represents only the acting identity — independently of how that identity authenticated. Authentication, authorization, tenancy/workspace, persistence, runtime, and search concerns are deferred to later, explicitly-scoped slices. The model lives in the existing `AIX.Security` assembly, which continues to reference `AIX.SharedKernel` only, preserving existing bounded-context isolation.

## Requirements

### Requirement: Security principal represents who is acting

The `AIX.Security` bounded context SHALL provide a `SecurityPrincipal` domain model that represents who is acting in the system. The model SHALL carry a strongly-typed identity and a principal type, and SHALL represent the acting identity independently of how that identity authenticated. The model SHALL be pure domain: it SHALL NOT perform authentication, persistence, I/O, authorization, tenancy resolution, or search, and SHALL NOT expose a runtime path.

#### Scenario: A principal is created from a valid identity and type

- **WHEN** a security principal is created with a valid identity and a valid principal type
- **THEN** the model SHALL be created carrying that identity and that principal type

#### Scenario: A principal does not model how it authenticated

- **WHEN** a security principal is created
- **THEN** it SHALL NOT carry or require tokens, claims, passwords, credentials, JWT, OAuth, OIDC, identity-provider, or session data, and SHALL represent only who is acting — not how they authenticated

### Requirement: Security principal has a strongly-typed identity

A `SecurityPrincipal` SHALL have a strongly-typed identity (`PrincipalId`) following the project's strongly-typed-id convention over a `Guid`. A new identity SHALL be generatable, and the identity SHALL distinguish one principal's identity from another.

#### Scenario: A generated identity is non-empty and distinct

- **WHEN** two new principal identities are generated
- **THEN** each SHALL be a non-empty value and SHALL be distinct from the other

#### Scenario: An empty identity is rejected as malformed

- **WHEN** a security principal is constructed with an empty identity value
- **THEN** construction SHALL return a failed `Result` with a domain `Error` and SHALL NOT produce a principal

### Requirement: Security principal has a valid principal type

A `SecurityPrincipal` SHALL carry a principal type that distinguishes at least a user actor from a service actor. The principal type SHALL express the kind of actor only, and SHALL NOT describe an authentication mechanism or provider. Construction SHALL accept only a defined principal type.

#### Scenario: User and service principals are supported

- **WHEN** a security principal is created as a user actor, and another is created as a service actor
- **THEN** both SHALL be created, each carrying its respective principal type

#### Scenario: An undefined principal type is rejected

- **WHEN** a security principal is constructed with a principal type value that is not a defined member
- **THEN** construction SHALL return a failed `Result` with a domain `Error` and SHALL NOT produce a principal

### Requirement: Security principal validates structural invariants at construction

A `SecurityPrincipal` SHALL validate its structural invariants at construction and report malformed input as a failed `Result` carrying a domain `Error` from a dedicated security error catalog, rather than throwing for expected-invalid input. A principal SHALL be required to have a valid (non-empty) identity and a valid (defined) principal type. Validation SHALL assert structural well-formedness only and SHALL NOT verify that the identity exists in any directory or store, and SHALL NOT authenticate the principal.

#### Scenario: A well-formed principal is produced for valid input

- **WHEN** a security principal is constructed with a valid identity and a defined principal type
- **THEN** construction SHALL return a successful `Result` carrying the principal with that identity and type

#### Scenario: Malformed input is reported as a failed result

- **WHEN** a security principal is constructed with an empty identity or an undefined principal type
- **THEN** construction SHALL return a failed `Result` with a domain `Error` from the dedicated security error catalog and SHALL NOT produce a principal

#### Scenario: Validation performs no existence check or authentication

- **WHEN** a security principal is constructed
- **THEN** validation SHALL check only structural well-formedness and SHALL NOT verify that the identity exists in any directory, store, or provider, and SHALL NOT authenticate the principal

### Requirement: Security principal defers authentication, authorization, tenancy, persistence, and search concerns

The `SecurityPrincipal` model SHALL remain free of authentication, authorization, tenancy, persistence, runtime, and search concerns in this slice. It SHALL NOT model tokens, claims, passwords, credentials, JWT, OAuth, OIDC, or identity-provider integration; SHALL NOT model roles, permissions, claims transformation, or authorization decisions; SHALL NOT model tenant, workspace, or access context; SHALL NOT carry created/updated audit timestamps, depend on a clock, or emit domain events; and SHALL NOT perform persistence, search, or discoverability evaluation. These concerns SHALL be deferred to later, explicitly-scoped slices.

#### Scenario: No authentication or credential data is modeled

- **WHEN** a security principal is created
- **THEN** the model SHALL NOT carry or require tokens, claims, passwords, credentials, JWT, OAuth, OIDC, identity-provider, or session data; authentication is a deferred, separately-scoped concern

#### Scenario: No authorization, role, or permission data is modeled

- **WHEN** a security principal is created
- **THEN** the model SHALL NOT carry role, permission, or claim data and SHALL NOT make an authorization decision; authorization is deferred to the authorization policy slice

#### Scenario: No tenant, workspace, persistence, or search concerns are modeled

- **WHEN** a security principal is created
- **THEN** the model SHALL NOT carry tenant or workspace data, SHALL NOT carry timestamps or emit domain events, SHALL NOT persist anything, and SHALL NOT evaluate search discoverability; these concerns are deferred to the tenant/workspace, persistence, and search-discoverability slices

### Requirement: Bounded-context isolation is preserved

This change SHALL extend the existing `AIX.Security` bounded context and add no new project and no new project references. The `AIX.Security` assembly SHALL continue to reference `AIX.SharedKernel` only, and SHALL NOT reference the `AIX.Documents`, `AIX.Metadata`, or `AIX.Search` projects, nor `AIX.Documents.Contracts`, `AIX.Metadata.Contracts`, or `AIX.Search.Contracts`. The change SHALL NOT create a duplicate `AIX.Security` project, an `AIX.Security.Domain` project, or an `AIX.Security.Contracts` project, and SHALL NOT modify `AIX.Search`, `AIX.Search.Contracts`, `SearchDocument`, `SearchCriteria`, or `SavedSearch`.

#### Scenario: Security references only SharedKernel

- **WHEN** the `AIX.Security` project is built
- **THEN** it SHALL reference `AIX.SharedKernel` only, and SHALL NOT reference `AIX.Documents`, `AIX.Documents.Contracts`, `AIX.Metadata`, `AIX.Metadata.Contracts`, `AIX.Search`, or `AIX.Search.Contracts`

#### Scenario: The principal model lives in the existing Security assembly

- **WHEN** this change is implemented
- **THEN** the `SecurityPrincipal`, `PrincipalId`, principal type, and `SecurityErrors` types SHALL live in the existing `AIX.Security` assembly's domain namespace, and no duplicate `AIX.Security`, `AIX.Security.Domain`, or `AIX.Security.Contracts` project SHALL be created

#### Scenario: Search and other contexts are unchanged

- **WHEN** this change is implemented
- **THEN** `AIX.Search`, `AIX.Search.Contracts`, `SearchDocument`, `SearchCriteria`, and `SavedSearch` SHALL remain unchanged, and no cross-bounded-context reference SHALL be added
