# Runtime Authorization Boundary

## Purpose

The `AIX.Security` bounded context provides the seam a future runtime calls to obtain an authorization decision. It composes the slice-028 `AccessContext`, the slice-029 `AuthorizationAction`, and the slice-029 `AuthorizationResource` into a single authorization request value, and exposes an application-layer evaluator boundary that turns a request into the slice-029 `AuthorizationDecision`. The default behavior is deny-by-default: a single pure, deterministic evaluator denies every request (carrying the existing `SecurityErrors.AuthorizationDenied` reason) until a concrete authorization policy exists. The boundary is pure domain/application: it does not authenticate, resolve principals/tenants/workspaces, store or transform roles/permissions/claims, persist or load anything, or execute/match/rank/score/page/filter search. It extends the existing `AIX.Security` assembly (referencing `AIX.SharedKernel` and `AIX.Search.Contracts` only) and does not modify `SearchDiscoverabilityPolicy` or any existing security or search type. Runtime, persistence, and infrastructure concerns are deferred to later, explicitly-scoped slices.

## Requirements

### Requirement: An authorization request composes the access context, action, and resource

The `AIX.Security` bounded context SHALL provide an authorization request value that composes the slice-028 `AccessContext` (who and where), the slice-029 `AuthorizationAction` (what action), and the slice-029 `AuthorizationResource` (what resource) into a single request shape, expressed in the existing security vocabulary. The request SHALL carry already-valid parts and SHALL treat a genuinely null access context, action, or resource as a programming error. The request SHALL be a value: two requests with equal context, action, and resource SHALL be equal. The request SHALL compose the existing `AccessContext`, `AuthorizationAction`, and `AuthorizationResource` without modifying them.

#### Scenario: A request carries its context, action, and resource

- **WHEN** an authorization request is created from an access context, an authorization action, and an authorization resource
- **THEN** the request SHALL expose that access context, that action, and that resource

#### Scenario: A null part is a programming error

- **WHEN** an authorization request is created with a null access context, a null action, or a null resource
- **THEN** the creation SHALL be treated as a programming error rather than producing a request

#### Scenario: Equal parts produce equal requests

- **WHEN** two authorization requests are created from equal access context, equal action, and equal resource
- **THEN** the two requests SHALL be equal by value

### Requirement: An authorization evaluator boundary returns an explicit authorization decision

The `AIX.Security` bounded context SHALL provide an application-layer authorization evaluator boundary that accepts an authorization request and returns the slice-029 `AuthorizationDecision`. The boundary SHALL be the seam a future runtime calls to obtain an authorization decision using the existing security vocabulary. The boundary SHALL treat a genuinely null request as a programming error. The boundary SHALL NOT authenticate any principal; SHALL NOT resolve a principal, tenant, or workspace from any source; SHALL NOT store, load, or transform roles, permissions, or claims; and SHALL NOT execute, match, rank, score, page, or filter search.

#### Scenario: The boundary returns a decision for a request

- **WHEN** the authorization evaluator boundary evaluates an authorization request
- **THEN** it SHALL return an explicit authorization decision tied to that request's access context, action, and resource

#### Scenario: A null request is a programming error

- **WHEN** the authorization evaluator boundary is invoked with a null authorization request
- **THEN** the invocation SHALL be treated as a programming error rather than producing a decision

#### Scenario: The boundary exposes only request-in, decision-out

- **WHEN** the authorization evaluator boundary surface is inspected
- **THEN** it SHALL expose only the evaluation of an authorization request into an authorization decision and SHALL expose no member for authenticating, resolving a principal/tenant/workspace, storing or transforming roles/permissions/claims, persisting or loading data, or executing/matching/ranking/scoring/paging/filtering search

### Requirement: The default authorization behavior is deny-by-default

The `AIX.Security` bounded context SHALL provide a single pure, deterministic default authorization evaluator that denies every request when no concrete authorization policy exists yet. The default evaluator SHALL return a deny `AuthorizationDecision` carrying the existing `SecurityErrors.AuthorizationDenied` reason and the request's access context, action, and resource. The default evaluator SHALL NOT allow any request, and SHALL NOT fail open. The default behavior SHALL be deny-by-default rather than allow-by-default.

#### Scenario: The default evaluator denies every request

- **WHEN** the default authorization evaluator evaluates any authorization request
- **THEN** it SHALL return a deny authorization decision and SHALL NOT return an allow decision

#### Scenario: A default deny carries the default denial reason and the request parts

- **WHEN** the default authorization evaluator denies a request
- **THEN** the deny decision SHALL carry the `SecurityErrors.AuthorizationDenied` reason and SHALL carry that request's access context, action, and resource

#### Scenario: Equal requests produce equal default decisions

- **WHEN** the default authorization evaluator evaluates two equal authorization requests
- **THEN** the two resulting deny decisions SHALL be equal by value

### Requirement: The authorization boundary is pure and free of runtime, persistence, and infrastructure

The authorization request value, the evaluator boundary, and the default evaluator SHALL be pure and free of runtime concerns. They SHALL NOT access any repository, database, cache, search index, or external service; SHALL NOT persist or look up anything; SHALL NOT store, look up, or transform roles, permissions, or claims; SHALL NOT authenticate; SHALL NOT resolve tenancy or verify that any principal, tenant, workspace, or resource exists; SHALL NOT carry timestamps, depend on a clock, or emit domain events; and SHALL NOT depend on HTTP, controllers, middleware, a message pipeline, an identity provider, a dependency-injection host, or any transport. Such runtime and infrastructure concerns SHALL be deferred to later, explicitly-scoped slices.

#### Scenario: No repository, persistence, or external access

- **WHEN** the authorization boundary is used
- **THEN** it SHALL NOT access a repository, database, cache, search index, or external service, and SHALL NOT persist or look up anything

#### Scenario: No authentication, resolution, roles, permissions, or claims

- **WHEN** the authorization boundary is used
- **THEN** it SHALL NOT authenticate, SHALL NOT resolve a principal/tenant/workspace, and SHALL NOT store, look up, or transform roles, permissions, or claims

#### Scenario: No runtime search, matching, or result filtering

- **WHEN** the authorization boundary is used
- **THEN** it SHALL NOT execute search, evaluate search criteria, rank, score, page, or filter search results

#### Scenario: No timestamps, clock, events, or transport

- **WHEN** the authorization boundary is used
- **THEN** it SHALL NOT carry timestamps, depend on a clock, emit domain events, or depend on HTTP, controllers, middleware, a message pipeline, an identity provider, a dependency-injection host, or any transport

### Requirement: The boundary does not bridge or modify the search discoverability policy

This change SHALL keep the slice-030 `SearchDiscoverabilityPolicy` a direct, pure policy. The authorization boundary SHALL NOT call, wrap, compose with, or add a bridge method to `SearchDiscoverabilityPolicy`, and this change SHALL NOT modify `SearchDiscoverabilityPolicy`. The relationship between the boundary and the discoverability policy SHALL be limited to sharing the existing `AuthorizationDecision` vocabulary.

#### Scenario: The discoverability policy is unchanged and not bridged

- **WHEN** this change is implemented
- **THEN** `SearchDiscoverabilityPolicy` SHALL remain unchanged and the authorization boundary SHALL NOT call, wrap, compose with, or bridge to it

### Requirement: The boundary extends the existing Security context and preserves bounded-context isolation

This change SHALL extend the existing `AIX.Security` bounded context and SHALL add no new production reference: the `AIX.Security` assembly SHALL reference `AIX.SharedKernel` and `AIX.Search.Contracts` only, and SHALL NOT reference the `AIX.Search` domain project, nor `AIX.Documents`, `AIX.Documents.Contracts`, `AIX.Metadata`, or `AIX.Metadata.Contracts`. The change SHALL NOT create a duplicate `AIX.Security` project, an `AIX.Security.Domain` project, or an `AIX.Security.Contracts` project. The authorization request value SHALL live in the existing `AIX.Security` assembly, and the evaluator boundary and default evaluator SHALL live in the existing `AIX.Security` assembly's application layer. This change SHALL NOT modify `SearchDiscoverabilityPolicy`, `AuthorizationDecision`, `AccessContext`, `AuthorizationAction`, `AuthorizationResource`, the `SecurityErrors` catalog, `AIX.Search`, `AIX.Search.Contracts`, `SearchDocument`, `SearchCriteria`, `SearchProjectionBuilder`, `SavedSearch`, `AIX.Documents`, or `AIX.Metadata`, and SHALL NOT add any new entry to the `SecurityErrors` catalog (the deny-by-default reason reuses the existing `SecurityErrors.AuthorizationDenied`).

#### Scenario: Security references only SharedKernel and the Search contracts

- **WHEN** the `AIX.Security` project is built
- **THEN** it SHALL reference `AIX.SharedKernel` and `AIX.Search.Contracts` only, and SHALL NOT reference `AIX.Search`, `AIX.Documents`, `AIX.Documents.Contracts`, `AIX.Metadata`, or `AIX.Metadata.Contracts`

#### Scenario: The boundary lives in the existing Security assembly

- **WHEN** this change is implemented
- **THEN** the authorization request, the evaluator boundary, and the default evaluator SHALL live in the existing `AIX.Security` assembly, and no duplicate `AIX.Security`, `AIX.Security.Domain`, or `AIX.Security.Contracts` project SHALL be created

#### Scenario: Existing security and search types and the error catalog are unchanged

- **WHEN** this change is implemented
- **THEN** `SearchDiscoverabilityPolicy`, `AuthorizationDecision`, `AccessContext`, `AuthorizationAction`, `AuthorizationResource`, the `SecurityErrors` catalog, `AIX.Search`, `AIX.Search.Contracts`, `SearchDocument`, `SearchCriteria`, `SearchProjectionBuilder`, and `SavedSearch` SHALL remain unchanged, and no new `SecurityErrors` entry SHALL be added
