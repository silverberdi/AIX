# Governance Application Ports

## Purpose

The `AIX.Governance` bounded context provides application-layer ports through which a future runtime resolves applicable governance policies for a scope and expresses audit-recording intent. It exposes `IGovernancePolicyResolver` (accepts a `GovernanceScopeReference`, returns applicable `GovernancePolicyId` values) and `IGovernanceAuditEventRecorder` (accepts a validated `GovernanceAuditEvent`). Pure, deterministic defaults (`EmptyGovernancePolicyResolver`, `NoOpGovernanceAuditEventRecorder`) establish safe baselines until persistence-backed adapters exist. The ports are intent contracts only: they do not execute policies, evaluate retention, persist data, publish messages, or access repositories, databases, buses, or outboxes. Domain types remain in `AIX.Governance.Domain`; application ports live in `AIX.Governance.Application` within the existing `AIX.Governance` assembly, which continues to reference `AIX.SharedKernel` only. Binding lookup ports, repositories, persistence, APIs, MediatR, DI, and cross-bounded-context coupling are deferred to later, explicitly-scoped slices.

## ADDED Requirements

### Requirement: A governance policy resolver boundary returns applicable policy identities for a scope

The `AIX.Governance` bounded context SHALL provide an application-layer governance policy resolver boundary that accepts a `GovernanceScopeReference` and returns an `IReadOnlyCollection<GovernancePolicyId>` representing the governance policies applicable to that scope. The boundary SHALL express which policy identities apply — it SHALL NOT execute policies, evaluate retention, materialize full `GovernancePolicy` aggregates, query persistence, or verify that referenced policies or scopes exist in any store. The boundary SHALL treat a genuinely null scope reference as a programming error. The boundary SHALL be synchronous.

#### Scenario: The resolver returns policy identities for a scope

- **WHEN** the governance policy resolver boundary resolves a well-formed scope reference
- **THEN** it SHALL return a read-only collection of `GovernancePolicyId` values (which MAY be empty)

#### Scenario: A null scope reference is a programming error

- **WHEN** the governance policy resolver boundary is invoked with a null scope reference
- **THEN** the invocation SHALL be treated as a programming error rather than returning policy identities

#### Scenario: The resolver exposes only scope-in, policy-ids-out

- **WHEN** the governance policy resolver boundary surface is inspected
- **THEN** it SHALL expose only resolution of a scope reference into applicable policy identities and SHALL expose no member for executing policies, evaluating retention, loading or saving data, querying repositories or databases, publishing messages, or resolving document types

### Requirement: A governance audit event recorder boundary accepts audit evidence

The `AIX.Governance` bounded context SHALL provide an application-layer governance audit event recorder boundary that accepts a validated `GovernanceAuditEvent` and expresses audit-recording intent. The boundary SHALL NOT persist data, publish or enqueue messages, route to an outbox or event bus, or verify storage success. The boundary SHALL treat a genuinely null audit event as a programming error. The boundary SHALL be synchronous.

#### Scenario: The recorder accepts a validated audit event

- **WHEN** the governance audit event recorder boundary records a non-null `GovernanceAuditEvent`
- **THEN** it SHALL accept the event as recording intent without throwing for a well-formed event

#### Scenario: A null audit event is a programming error

- **WHEN** the governance audit event recorder boundary is invoked with a null audit event
- **THEN** the invocation SHALL be treated as a programming error

#### Scenario: The recorder exposes only event-in recording intent

- **WHEN** the governance audit event recorder boundary surface is inspected
- **THEN** it SHALL expose only acceptance of a `GovernanceAuditEvent` and SHALL expose no member for persisting, publishing, enqueueing, dispatching, appending to an outbox, or accessing a bus, repository, database, or external service

### Requirement: Default governance policy resolution is empty

The `AIX.Governance` bounded context SHALL provide a single pure, deterministic default governance policy resolver that returns an empty collection of policy identities for every scope when no persistence-backed resolution exists yet. The default resolver SHALL be stateless, SHALL perform no I/O, and SHALL NOT execute policies or evaluate retention.

#### Scenario: The default resolver returns no policies for any scope

- **WHEN** the default governance policy resolver resolves any well-formed scope reference
- **THEN** it SHALL return an empty read-only collection and SHALL NOT return any policy identity

#### Scenario: Equal scope references produce equal default resolution

- **WHEN** the default governance policy resolver resolves two equal scope references
- **THEN** the two resulting collections SHALL be equal (both empty)

### Requirement: Default governance audit recording is a no-op

The `AIX.Governance` bounded context SHALL provide a single pure, deterministic default governance audit event recorder that accepts audit events without performing I/O when no persistence-backed recording exists yet. The default recorder SHALL be stateless, SHALL NOT persist, publish, or enqueue messages, and SHALL NOT throw for a non-null validated audit event.

#### Scenario: The default recorder accepts events without I/O

- **WHEN** the default governance audit event recorder records a non-null `GovernanceAuditEvent`
- **THEN** it SHALL complete without throwing and SHALL NOT persist, publish, or enqueue the event

#### Scenario: The default recorder is stateless

- **WHEN** two fresh instances of the default governance audit event recorder each record the same audit event
- **THEN** both SHALL behave identically and SHALL NOT retain state between invocations

### Requirement: Governance scope binding reader is deferred

The `AIX.Governance` bounded context SHALL NOT introduce an `IGovernanceScopeBindingReader` or equivalent binding-lookup port in this change. Binding lookup SHALL remain an implementation detail of future persistence-backed resolver adapters.

#### Scenario: No binding reader port exists

- **WHEN** the governance application layer surface is inspected
- **THEN** it SHALL NOT expose a port whose primary purpose is reading `GovernanceScopeBinding` records from a store or returning bindings by scope or policy

### Requirement: Domain factories do not emit audit events

Existing governance domain factories, including `GovernanceScopeBinding.Create`, SHALL NOT be modified to construct, emit, or imply creation of `GovernanceAuditEvent` records in this change. Audit evidence for binding and other governance operations SHALL be recorded by future runtime orchestration calling `IGovernanceAuditEventRecorder`, not by domain factories.

#### Scenario: Scope binding creation does not emit audit evidence

- **WHEN** a governance scope binding is successfully created via its domain factory
- **THEN** the operation SHALL produce only the binding model and SHALL NOT construct or emit audit events

### Requirement: Governance application ports are pure and free of runtime, persistence, and infrastructure

The governance policy resolver boundary, the audit event recorder boundary, and their default implementations SHALL be pure application contracts free of runtime and infrastructure concerns. They SHALL NOT access any repository, database, cache, or external service; SHALL NOT persist or look up bindings, policies, or audit events; SHALL NOT publish, enqueue, or dispatch messages or use an outbox or event bus; SHALL NOT execute policies, evaluate retention, or perform authorization; SHALL NOT resolve document types or map scopes across bounded contexts; SHALL NOT depend on HTTP, controllers, MediatR, a message pipeline, dependency injection, or any transport; and SHALL NOT reference types from `AIX.Documents`, `AIX.Metadata`, `AIX.Search`, `AIX.Security`, or their contract projects. Such concerns SHALL be deferred to later, explicitly-scoped slices.

#### Scenario: No repository, persistence, or external access

- **WHEN** the governance application ports are used
- **THEN** they SHALL NOT access a repository, database, cache, or external service and SHALL NOT persist or look up data

#### Scenario: No messaging or outbox semantics

- **WHEN** the governance application ports are used
- **THEN** they SHALL NOT publish, enqueue, or dispatch messages and SHALL NOT use an outbox or event bus

#### Scenario: No policy execution, retention evaluation, or cross-bounded-context references

- **WHEN** the governance application ports are used
- **THEN** they SHALL NOT execute policies, evaluate retention, resolve document types, and SHALL NOT reference domain or contract types from other bounded contexts

### Requirement: Bounded-context isolation is preserved

This change SHALL extend the existing `AIX.Governance` bounded context and add no new project and no new project references. Application ports SHALL live in `AIX.Governance.Application` within the existing `AIX.Governance` assembly; domain types SHALL remain in `AIX.Governance.Domain`. The `AIX.Governance` assembly SHALL continue to reference `AIX.SharedKernel` only. The change SHALL NOT create a duplicate `AIX.Governance` project, an `AIX.Governance.Domain` project, an `AIX.Governance.Contracts` project, MediatR handlers, DI registration, or an `Infrastructure/` folder, and SHALL NOT modify any other bounded context.

#### Scenario: Governance references only SharedKernel

- **WHEN** the `AIX.Governance` project is built
- **THEN** it SHALL reference `AIX.SharedKernel` only, and SHALL NOT reference `AIX.Documents`, `AIX.Documents.Contracts`, `AIX.Metadata`, `AIX.Metadata.Contracts`, `AIX.Search`, `AIX.Search.Contracts`, `AIX.Security`, or `AIX.Security.Contracts`

#### Scenario: Application ports live in the existing Governance assembly

- **WHEN** this change is implemented
- **THEN** the governance application port interfaces and their default implementations SHALL live under `AIX.Governance.Application` in the existing `AIX.Governance` assembly, and domain types SHALL remain under `AIX.Governance.Domain`

#### Scenario: No governance contracts project or MediatR layer

- **WHEN** this change is implemented
- **THEN** no `AIX.Governance.Contracts` project SHALL be created, no MediatR command/query/handler types SHALL be added, and no dependency-injection registration for governance ports SHALL be added

#### Scenario: Other bounded contexts are unchanged

- **WHEN** this change is implemented
- **THEN** `AIX.Documents`, `AIX.Metadata`, `AIX.Search`, `AIX.Security`, and their contract projects SHALL remain unchanged, and no cross-bounded-context domain reference SHALL be added
