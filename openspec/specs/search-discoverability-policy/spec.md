# Search Discoverability Policy

## Purpose

The `AIX.Security` bounded context provides a pure search discoverability policy that determines, for a given slice-028 `AccessContext` and a passive Wave 4 `AIX.Search.Contracts.SearchDocument` projection, whether that projection is discoverable/visible. The policy expresses its outcome as the slice-029 `AuthorizationDecision` — allow for a discoverable projection, deny (with an explicit denial reason from the dedicated security error catalog) for a non-discoverable one. It is limited to discoverability/visibility: it does not perform general authorization or search query matching, does not inspect or evaluate search criteria, and does not rank, score, page, or execute search. The policy is a pure, deterministic domain rule that composes `AccessContext`, `AuthorizationAction`, `AuthorizationResource`, and `AuthorizationDecision` without modifying them, free of repositories, search indexes, persistence, runtime ports, clocks, and events. It extends the existing `AIX.Security` assembly, which adds a single read-only reference to `AIX.Search.Contracts` (alongside `AIX.SharedKernel`), preserving bounded-context isolation.

## Requirements

### Requirement: Search discoverability is an explicit allow or deny decision

The `AIX.Security` bounded context SHALL provide a pure search discoverability policy that determines, for a given access context (the slice-028 `AccessContext`) and a passive search document projection (the Wave 4 `AIX.Search.Contracts.SearchDocument`), whether that projection is discoverable/visible. The policy SHALL express the outcome as the slice-029 `AuthorizationDecision`: a discoverable projection SHALL produce an allow decision, and a non-discoverable projection SHALL produce a deny decision. The policy SHALL be limited to discoverability/visibility and SHALL NOT perform general authorization or search query matching. The policy SHALL treat a genuinely null access context or null search document as a programming error.

#### Scenario: A discoverable projection produces an allow decision

- **WHEN** the discoverability policy evaluates an access context together with a discoverable search document projection
- **THEN** it SHALL return an allow authorization decision

#### Scenario: A non-discoverable projection produces a deny decision

- **WHEN** the discoverability policy evaluates an access context together with a search document projection that is not discoverable
- **THEN** it SHALL return a deny authorization decision and SHALL NOT return an allow decision and SHALL NOT silently omit the projection

#### Scenario: A null access context or null projection is a programming error

- **WHEN** the discoverability policy is invoked with a null access context or a null search document projection
- **THEN** the invocation SHALL be treated as a programming error rather than producing a decision

### Requirement: The discoverability decision is tied to its context, action, and resource

The discoverability decision SHALL carry the access context it was evaluated for, a discoverability authorization action, and an authorization resource describing the search document. The action SHALL be a well-formed authorization action denoting search discoverability (a `search.discover` action code). The resource SHALL be an authorization resource describing the search document, shaped from the projection's identity and type as opaque strings, and SHALL NOT be coupled to any other bounded context's identity domain type. The decision SHALL compose the existing `AccessContext`, `AuthorizationAction`, `AuthorizationResource`, and `AuthorizationDecision` without modifying them.

#### Scenario: An allow decision carries the context, the discoverability action, and the document resource

- **WHEN** the discoverability policy returns an allow decision for an access context and a search document projection
- **THEN** the decision SHALL carry that access context, a discoverability authorization action, and an authorization resource describing that search document

#### Scenario: A deny decision carries the context, the discoverability action, and the document resource

- **WHEN** the discoverability policy returns a deny decision for an access context and a search document projection
- **THEN** the decision SHALL carry that access context, a discoverability authorization action, and an authorization resource describing that search document

#### Scenario: The document resource is shaped from the projection identity as opaque strings

- **WHEN** the discoverability policy shapes the authorization resource for a search document projection
- **THEN** the resource type and resource reference SHALL be opaque strings derived from the projection's identity and type and SHALL NOT be any other bounded context's identity domain type

### Requirement: A non-discoverable decision carries an explicit denial reason

A deny discoverability decision SHALL carry an explicit denial reason expressed as a domain `Error` from the dedicated security error catalog, so that a non-discoverable projection is denied with a concrete reason rather than treated as a silent match miss. An allow discoverability decision SHALL NOT carry a denial reason.

#### Scenario: A deny decision carries the discoverability denial reason

- **WHEN** the discoverability policy denies a non-discoverable search document projection
- **THEN** the deny decision SHALL carry a denial reason from the dedicated security error catalog that denotes the projection is not discoverable

#### Scenario: An allow decision carries no denial reason

- **WHEN** the discoverability policy allows a discoverable search document projection
- **THEN** the allow decision SHALL NOT carry a denial reason

### Requirement: Discoverability is independent from query matching and is deterministic

The discoverability policy SHALL determine visibility independently from query matching. It SHALL NOT inspect, parse, or evaluate search criteria; SHALL NOT rank, score, page, or execute search; and SHALL NOT depend on any query intent. The policy SHALL be pure and deterministic: equal inputs SHALL produce equal decisions, and the policy SHALL NOT mutate the search document projection.

#### Scenario: The policy does not evaluate search criteria or perform matching

- **WHEN** the discoverability policy evaluates a projection
- **THEN** it SHALL determine discoverability without inspecting or evaluating any search criteria and without ranking, scoring, paging, or executing search

#### Scenario: Equal inputs produce equal decisions

- **WHEN** the discoverability policy is evaluated twice with equal access context and equal search document inputs
- **THEN** the two resulting decisions SHALL be equal by value

#### Scenario: The projection is not mutated

- **WHEN** the discoverability policy evaluates a search document projection
- **THEN** it SHALL NOT modify that projection

### Requirement: The discoverability policy is pure and free of runtime, ports, and infrastructure

The discoverability policy SHALL be a pure domain rule. It SHALL NOT access any repository, search index, database, cache, or external service; SHALL NOT persist or look up anything; SHALL NOT store, look up, or transform roles, permissions, or claims; SHALL NOT authenticate; SHALL NOT resolve tenant or workspace, nor verify that any principal, tenant, workspace, or resource exists; SHALL NOT carry timestamps, depend on a clock, or emit domain events; and SHALL NOT introduce an application port or discoverability-filter interface. Such runtime and infrastructure concerns SHALL be deferred to later, explicitly-scoped slices.

#### Scenario: No repository, index, persistence, or external access

- **WHEN** the discoverability policy is used
- **THEN** it SHALL NOT access a repository, search index, database, cache, or external service, and SHALL NOT persist or look up anything

#### Scenario: No role, permission, claims, authentication, or existence concern

- **WHEN** the discoverability policy is used
- **THEN** it SHALL NOT store, look up, or transform roles, permissions, or claims; SHALL NOT authenticate; SHALL NOT resolve tenancy; and SHALL NOT verify that any principal, tenant, workspace, or resource exists

#### Scenario: No application port or discoverability-filter interface is introduced

- **WHEN** this change is implemented
- **THEN** no application port, authorization policy interface, or discoverability-filter interface SHALL be introduced; such runtime ports are deferred to the runtime application boundary slice

#### Scenario: No timestamps, clock, or events

- **WHEN** the discoverability policy is used
- **THEN** it SHALL NOT carry timestamps, depend on a clock, or emit domain events

### Requirement: The Security to Search link is contract-only and bounded-context isolation is preserved

This change SHALL extend the existing `AIX.Security` bounded context and add exactly one new production reference: a read-only, passive reference to `AIX.Search.Contracts` (the `SearchDocument` projection shape). The `AIX.Security` assembly SHALL reference `AIX.SharedKernel` and `AIX.Search.Contracts` only, and SHALL NOT reference the `AIX.Search` domain project, nor `AIX.Documents`, `AIX.Documents.Contracts`, `AIX.Metadata`, or `AIX.Metadata.Contracts`. The change SHALL NOT create a duplicate `AIX.Security` project, an `AIX.Security.Domain` project, or an `AIX.Security.Contracts` project. The change SHALL NOT modify `AIX.Search`, `AIX.Search.Contracts`, `SearchDocument`, `SearchCriteria`, `SearchProjectionBuilder`, `SavedSearch`, `AIX.Documents`, or `AIX.Metadata`, SHALL NOT add behavior to `AIX.Search.Contracts`, and SHALL NOT add any reference from `AIX.Search.Contracts` back to `AIX.Security`. The dedicated security error catalog SHALL be extended with the discoverability denial reason; no other bounded context's error catalog SHALL be modified.

#### Scenario: Security references only SharedKernel and the Search contracts

- **WHEN** the `AIX.Security` project is built
- **THEN** it SHALL reference `AIX.SharedKernel` and `AIX.Search.Contracts` only, and SHALL NOT reference `AIX.Search`, `AIX.Documents`, `AIX.Documents.Contracts`, `AIX.Metadata`, or `AIX.Metadata.Contracts`

#### Scenario: The discoverability policy lives in the existing Security assembly

- **WHEN** this change is implemented
- **THEN** the search discoverability policy and the new security error entry SHALL live in the existing `AIX.Security` assembly's domain namespace, and no duplicate `AIX.Security`, `AIX.Security.Domain`, or `AIX.Security.Contracts` project SHALL be created

#### Scenario: Search and other contexts are unchanged and not reverse-coupled

- **WHEN** this change is implemented
- **THEN** `AIX.Search`, `AIX.Search.Contracts`, `SearchDocument`, `SearchCriteria`, `SearchProjectionBuilder`, `SavedSearch`, `AIX.Documents`, and `AIX.Metadata` SHALL remain unchanged, `AIX.Search.Contracts` SHALL remain passive with no reference back to `AIX.Security`, and no cross-bounded-context domain reference SHALL be added
