# Tenant Workspace Boundary

## Purpose

The `AIX.Security` bounded context provides a tenant/workspace boundary domain model that represents where an acting principal acts. It combines an acting `SecurityPrincipal` with a strongly-typed tenant identity (`TenantId`) and workspace identity (`WorkspaceId`) into an access context. The model is pure domain: identities follow the project's strongly-typed-id convention over a `Guid`, and the access context validates its structural invariants at construction (reporting malformed input as a failed `Result` with a domain `Error` from the dedicated security error catalog). It expresses identity and boundary only — it makes no authorization decisions, performs no tenancy resolution, and carries no provisioning, persistence, or search concerns; those are deferred to later, explicitly-scoped slices. The model lives in the existing `AIX.Security` assembly, which continues to reference `AIX.SharedKernel` only, preserving existing bounded-context isolation.

## Requirements

### Requirement: Tenant identity is strongly typed and well-formed

The `AIX.Security` bounded context SHALL provide a strongly-typed tenant identity (`TenantId`) following the project's strongly-typed-id convention over a `Guid`. A new tenant identity SHALL be generatable, each generated identity SHALL be non-empty and distinct, and an empty identity value SHALL be rejected as malformed. The tenant identity SHALL express identity only and SHALL NOT carry tenant settings, configuration, provisioning state, or any persistence concern.

#### Scenario: A generated tenant identity is non-empty and distinct

- **WHEN** two new tenant identities are generated
- **THEN** each SHALL be a non-empty value and SHALL be distinct from the other

#### Scenario: An empty tenant identity is rejected as malformed

- **WHEN** an access context is constructed with an empty tenant identity value
- **THEN** construction SHALL return a failed `Result` with a domain `Error` from the dedicated security error catalog and SHALL NOT produce a context

### Requirement: Workspace identity is strongly typed and well-formed

The `AIX.Security` bounded context SHALL provide a strongly-typed workspace identity (`WorkspaceId`) following the project's strongly-typed-id convention over a `Guid`. A new workspace identity SHALL be generatable, each generated identity SHALL be non-empty and distinct, and an empty identity value SHALL be rejected as malformed. The workspace identity SHALL express identity only and SHALL NOT carry workspace settings, configuration, provisioning state, or any persistence concern.

#### Scenario: A generated workspace identity is non-empty and distinct

- **WHEN** two new workspace identities are generated
- **THEN** each SHALL be a non-empty value and SHALL be distinct from the other

#### Scenario: An empty workspace identity is rejected as malformed

- **WHEN** an access context is constructed with an empty workspace identity value
- **THEN** construction SHALL return a failed `Result` with a domain `Error` from the dedicated security error catalog and SHALL NOT produce a context

### Requirement: Access context binds an acting principal to a tenant/workspace boundary

The `AIX.Security` bounded context SHALL provide an access-context domain model that combines an acting `SecurityPrincipal` with a tenant/workspace boundary (a `TenantId` and a `WorkspaceId`). The model SHALL represent where a principal acts. It SHALL expose the acting principal, the tenant identity, and the workspace identity, and SHALL compose the existing `SecurityPrincipal` without modifying it.

#### Scenario: A context is created from a valid principal and boundary

- **WHEN** an access context is created with a valid acting principal, a valid tenant identity, and a valid workspace identity
- **THEN** construction SHALL return a successful `Result` carrying the context with that principal, that tenant identity, and that workspace identity

#### Scenario: The context represents where a principal acts, not how tenancy is resolved

- **WHEN** an access context is created
- **THEN** it SHALL carry only the acting principal and the tenant/workspace boundary, and SHALL NOT resolve, infer, or carry how the boundary was determined (no HTTP header, hostname, subdomain, claim, token, or configuration input)

### Requirement: Access context validates structural invariants at construction

An access context SHALL validate its structural invariants at construction and report malformed input as a failed `Result` carrying a domain `Error` from the dedicated security error catalog, rather than throwing for expected-invalid input. A context SHALL be required to have a non-null acting principal, a valid (non-empty) tenant identity, and a valid (non-empty) workspace identity. A genuinely null reference SHALL be treated as a programming error. Validation SHALL assert structural well-formedness only and SHALL NOT verify that the principal, tenant, or workspace exists in any directory or store.

#### Scenario: A well-formed context is produced for valid input

- **WHEN** an access context is constructed with a non-null acting principal, a non-empty tenant identity, and a non-empty workspace identity
- **THEN** construction SHALL return a successful `Result` carrying the context

#### Scenario: Malformed input is reported as a failed result

- **WHEN** an access context is constructed with an empty tenant identity or an empty workspace identity
- **THEN** construction SHALL return a failed `Result` with a domain `Error` from the dedicated security error catalog and SHALL NOT produce a context

#### Scenario: Validation performs no existence check

- **WHEN** an access context is constructed
- **THEN** validation SHALL check only structural well-formedness and SHALL NOT verify that the principal, tenant, or workspace exists in any directory, store, registry, or provider

### Requirement: Tenant/workspace boundary makes no authorization or tenancy-resolution decisions

The tenant/workspace boundary model SHALL remain free of authorization, tenancy-resolution, provisioning, persistence, and search concerns in this slice. It SHALL NOT make any allow/deny or authorization decision; SHALL NOT model roles, permissions, claims transformation, or authorization policy; SHALL NOT resolve tenant or workspace from HTTP headers, hostnames, subdomains, claims, tokens, or configuration; SHALL NOT provision, register, or configure tenants or workspaces; SHALL NOT carry billing, quota, or settings data; SHALL NOT carry created/updated audit timestamps, depend on a clock, or emit domain events; and SHALL NOT perform persistence, search, or discoverability evaluation. These concerns SHALL be deferred to later, explicitly-scoped slices.

#### Scenario: No authorization decision is made

- **WHEN** an access context is created
- **THEN** the model SHALL NOT carry role, permission, or policy data and SHALL NOT make an authorization decision; authorization is deferred to the authorization policy slice

#### Scenario: No tenancy resolution is performed

- **WHEN** an access context is created
- **THEN** the model SHALL NOT resolve or infer the tenant or workspace from an HTTP header, hostname, subdomain, claim, token, or configuration; the boundary is supplied to the model, not determined by it

#### Scenario: No provisioning, persistence, or search concerns are modeled

- **WHEN** an access context is created
- **THEN** the model SHALL NOT provision or register a tenant or workspace, SHALL NOT carry billing/quota/settings data, SHALL NOT carry timestamps or emit domain events, SHALL NOT persist anything, and SHALL NOT evaluate search discoverability; these concerns are deferred to their respective slices

### Requirement: Bounded-context isolation is preserved

This change SHALL extend the existing `AIX.Security` bounded context and add no new project and no new project references. The `AIX.Security` assembly SHALL continue to reference `AIX.SharedKernel` only, and SHALL NOT reference the `AIX.Documents`, `AIX.Metadata`, or `AIX.Search` projects, nor `AIX.Documents.Contracts`, `AIX.Metadata.Contracts`, or `AIX.Search.Contracts`. The change SHALL NOT create a duplicate `AIX.Security` project, an `AIX.Security.Domain` project, or an `AIX.Security.Contracts` project, and SHALL NOT modify `AIX.Search`, `AIX.Search.Contracts`, `SearchDocument`, `SearchCriteria`, or `SavedSearch`.

#### Scenario: Security references only SharedKernel

- **WHEN** the `AIX.Security` project is built
- **THEN** it SHALL reference `AIX.SharedKernel` only, and SHALL NOT reference `AIX.Documents`, `AIX.Documents.Contracts`, `AIX.Metadata`, `AIX.Metadata.Contracts`, `AIX.Search`, or `AIX.Search.Contracts`

#### Scenario: The boundary model lives in the existing Security assembly

- **WHEN** this change is implemented
- **THEN** the `TenantId`, `WorkspaceId`, and access-context types, and the new `SecurityErrors` entries, SHALL live in the existing `AIX.Security` assembly's domain namespace, and no duplicate `AIX.Security`, `AIX.Security.Domain`, or `AIX.Security.Contracts` project SHALL be created

#### Scenario: Search and other contexts are unchanged

- **WHEN** this change is implemented
- **THEN** `AIX.Search`, `AIX.Search.Contracts`, `SearchDocument`, `SearchCriteria`, and `SavedSearch` SHALL remain unchanged, and no cross-bounded-context reference SHALL be added
