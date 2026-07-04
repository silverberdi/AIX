# Operational UX Application Ports

## Purpose

The `AIX.Operational` bounded context provides an application-layer read seam through which a future runtime, API, or persistence adapter obtains a composed operational workspace definition — the declarative workspace plus its related widget definitions, operational queues, and bulk operation intents. The `AIX.Operational.Application` layer exposes `IOperationalWorkspaceDefinitionReader` (accepts an `OperationalWorkspaceId`, returns an `OperationalWorkspaceDefinition` snapshot or `null` when no definition is available) and a passive `OperationalWorkspaceDefinition` application read model composing existing slice-037–040 domain types. A pure, deterministic default (`EmptyOperationalWorkspaceDefinitionReader`) establishes a safe baseline until persistence-backed adapters exist. The port and read model are intent contracts only: they do not define, mutate, persist, query stores, process queues, plan or execute bulk operations, perform search matching, or access repositories, databases, buses, or outboxes. Domain factories for individual concepts remain in `AIX.Operational.Domain` and are unchanged; application ports and the read model live in `AIX.Operational.Application` within the existing `AIX.Operational` assembly, which continues to reference `AIX.SharedKernel` only. Write/define ports, repository abstractions, separate widget/queue/bulk readers, runtime planners/providers, persistence, APIs, MediatR, DI, and cross-bounded-context coupling are deferred to later, explicitly-scoped slices.

## ADDED Requirements

### Requirement: A passive operational workspace definition application read model composes related declarative concepts

The `AIX.Operational.Application` layer SHALL provide a passive `OperationalWorkspaceDefinition` application read model that composes an `OperationalWorkspace` with read-only collections of `OperationalWidgetDefinition`, `OperationalQueue`, and `BulkOperationIntent`. The read model SHALL live in `AIX.Operational.Application` — it SHALL NOT be a domain entity, domain value object, or domain aggregate. It MAY reference existing domain types from `AIX.Operational.Domain` but SHALL NOT introduce a new domain composition type. The read model SHALL be declarative only — it SHALL NOT mutate entities, validate cross-entity workspace-id consistency, verify workspace existence, enumerate live work items, or perform I/O. Collections SHALL be exposed as read-only defensive copies. A static factory SHALL accept already-valid domain instances and SHALL treat genuinely null workspace or collection references as programming errors.

#### Scenario: The read model carries workspace and related collections

- **WHEN** an `OperationalWorkspaceDefinition` is constructed from a valid workspace and collections of widget definitions, queues, and bulk operation intents
- **THEN** it SHALL expose the workspace and read-only collections of each related concept

#### Scenario: Null inputs are programming errors

- **WHEN** the read model factory is invoked with a null workspace or null collection reference
- **THEN** the invocation SHALL be treated as a programming error

#### Scenario: The read model exposes no runtime or persistence behavior

- **WHEN** the `OperationalWorkspaceDefinition` surface is inspected
- **THEN** it SHALL expose only declarative data and SHALL expose no member for saving, loading, persisting, publishing, processing, executing, planning, searching, matching, ranking, or rendering

#### Scenario: The read model lives in the application layer

- **WHEN** this change is implemented
- **THEN** `OperationalWorkspaceDefinition` SHALL live under `AIX.Operational.Application` in the existing `AIX.Operational` assembly and SHALL NOT be added to `AIX.Operational.Domain`

### Requirement: An operational workspace definition reader boundary returns a composed snapshot or null

The `AIX.Operational.Application` layer SHALL provide an operational workspace definition reader boundary that accepts an `OperationalWorkspaceId` and returns an `OperationalWorkspaceDefinition` snapshot when a composed definition is available, or `null` when no definition is available for that workspace identity. Both the reader interface and the `OperationalWorkspaceDefinition` return type SHALL live in `AIX.Operational.Application`. The boundary SHALL express read intent for a composed operational surface — it SHALL NOT query persistence, enumerate runtime queue items, plan or execute bulk operations, match or evaluate search criteria, or verify that the workspace or child entities exist in any store. The boundary SHALL treat a genuinely null workspace identity reference as a programming error. The boundary SHALL be synchronous.

#### Scenario: The reader returns a composed definition when available

- **WHEN** the operational workspace definition reader boundary reads a workspace identity for which a composed definition is available
- **THEN** it SHALL return a non-null `OperationalWorkspaceDefinition` snapshot

#### Scenario: The reader returns null when no definition is available

- **WHEN** the operational workspace definition reader boundary reads a workspace identity for which no composed definition is available
- **THEN** it SHALL return `null` and SHALL NOT throw solely because the definition is unavailable

#### Scenario: A null workspace identity reference is a programming error

- **WHEN** the operational workspace definition reader boundary is invoked with a null workspace identity reference
- **THEN** the invocation SHALL be treated as a programming error

#### Scenario: The reader exposes only identity-in, composed-definition-out

- **WHEN** the operational workspace definition reader boundary surface is inspected
- **THEN** it SHALL expose only reading a workspace identity into an optional composed definition and SHALL expose no member for defining, registering, updating, deleting, saving, loading, persisting, querying repositories or databases, publishing messages, processing queues, planning or executing bulk operations, searching, matching, ranking, or rendering

### Requirement: Default operational workspace definition reading returns null

The `AIX.Operational.Application` layer SHALL provide a single pure, deterministic default operational workspace definition reader that returns `null` for every workspace identity when no persistence-backed reading exists yet. The default reader SHALL be stateless, SHALL perform no I/O, and SHALL NOT define, mutate, or compose definitions from a store.

#### Scenario: The default reader returns null for any workspace identity

- **WHEN** the default operational workspace definition reader reads any well-formed workspace identity
- **THEN** it SHALL return `null` and SHALL NOT return a composed definition

#### Scenario: Equal workspace identities produce equal default read results

- **WHEN** the default operational workspace definition reader reads two equal workspace identities
- **THEN** both results SHALL be equal (both `null`)

#### Scenario: The default reader is stateless

- **WHEN** two fresh instances of the default operational workspace definition reader each read the same workspace identity
- **THEN** both SHALL behave identically and SHALL NOT retain state between invocations

### Requirement: Write and define application ports are deferred

The `AIX.Operational` bounded context SHALL NOT introduce application ports whose primary purpose is defining, registering, updating, deleting, or persisting operational workspaces, widget definitions, queues, or bulk operation intents in this change. Structural definition SHALL remain the responsibility of existing domain factories (`OperationalWorkspace.Create`, `OperationalWidgetDefinition.Create`, `OperationalQueue.Create`, `BulkOperationIntent.Create`).

#### Scenario: No write or define port exists

- **WHEN** the operational application layer surface is inspected
- **THEN** it SHALL NOT expose a port whose primary purpose is saving, registering, updating, deleting, or persisting operational definitions

### Requirement: Repository and separate catalog reader ports are deferred

The `AIX.Operational` bounded context SHALL NOT introduce repository interfaces, definition stores, or separate widget, queue, or bulk-intent reader or provider ports in this change. Lookup of related entities SHALL remain an implementation detail of future persistence-backed reader adapters.

#### Scenario: No repository or store port exists

- **WHEN** the operational application layer surface is inspected
- **THEN** it SHALL NOT expose a port whose primary purpose is loading or saving operational definitions from a repository, database, or store

#### Scenario: No separate widget, queue, or bulk reader port exists

- **WHEN** the operational application layer surface is inspected
- **THEN** it SHALL NOT expose separate ports whose primary purpose is reading widget definitions, operational queues, or bulk operation intents independently of the composed workspace definition reader

### Requirement: Existing domain types and factories remain unchanged

Existing operational domain types and factories for workspace, widget definition, queue, and bulk operation intent SHALL NOT be modified in this change. This slice SHALL NOT introduce any new type under `AIX.Operational.Domain`. Domain factories SHALL NOT perform cross-entity composition, persistence, or side effects.

#### Scenario: Domain factories do not compose workspace definitions

- **WHEN** an operational workspace, widget definition, queue, or bulk operation intent is successfully created via its domain factory
- **THEN** the operation SHALL produce only the requested domain model and SHALL NOT construct or emit a composed workspace definition

#### Scenario: No new domain composition type is introduced

- **WHEN** the `AIX.Operational.Domain` surface is inspected after this change
- **THEN** it SHALL contain the same domain types as before slice-041 and SHALL NOT include `OperationalWorkspaceDefinition` or any other new domain composition type

### Requirement: Operational application ports are pure and free of runtime, persistence, and infrastructure

The operational workspace definition reader boundary and its default implementation SHALL be pure application contracts free of runtime and infrastructure concerns. They SHALL NOT access any repository, database, cache, or external service; SHALL NOT persist or look up operational definitions; SHALL NOT publish, enqueue, or dispatch messages or use an outbox or event bus; SHALL NOT process queues, execute bulk operations, or perform search matching, scoring, ranking, or evaluation; SHALL NOT depend on HTTP, controllers, MediatR, a message pipeline, dependency injection, or any transport; and SHALL NOT reference types from `AIX.Documents`, `AIX.Metadata`, `AIX.Search`, `AIX.Security`, `AIX.Governance`, or their contract projects. Such concerns SHALL be deferred to later, explicitly-scoped slices.

#### Scenario: No repository, persistence, or external access

- **WHEN** the operational application ports are used
- **THEN** they SHALL NOT access a repository, database, cache, or external service and SHALL NOT persist or look up data

#### Scenario: No messaging, queue processing, or bulk execution semantics

- **WHEN** the operational application ports are used
- **THEN** they SHALL NOT publish, enqueue, or dispatch messages, process operational queues as runtime workers, or plan or execute bulk operations

#### Scenario: No search matching or cross-bounded-context references

- **WHEN** the operational application ports are used
- **THEN** they SHALL NOT perform search matching, scoring, ranking, or evaluation and SHALL NOT reference domain or contract types from other bounded contexts

### Requirement: Bounded-context isolation is preserved

This change SHALL extend the existing `AIX.Operational` bounded context and add no new project and no new project references. Application ports and the application read model SHALL live in `AIX.Operational.Application` within the existing `AIX.Operational` assembly; existing domain types SHALL remain in `AIX.Operational.Domain` unchanged. The `AIX.Operational` assembly SHALL continue to reference `AIX.SharedKernel` only. The change SHALL NOT create a duplicate `AIX.Operational` project, an `AIX.Operational.Domain` project, an `AIX.Operational.Contracts` project, MediatR handlers, DI registration, or an `Infrastructure/` folder, and SHALL NOT modify any other bounded context.

#### Scenario: Operational references only SharedKernel

- **WHEN** the `AIX.Operational` project is built
- **THEN** it SHALL reference `AIX.SharedKernel` only, and SHALL NOT reference `AIX.Documents`, `AIX.Documents.Contracts`, `AIX.Metadata`, `AIX.Metadata.Contracts`, `AIX.Search`, `AIX.Search.Contracts`, `AIX.Security`, `AIX.Security.Contracts`, `AIX.Governance`, or any other bounded context

#### Scenario: Application types live in the existing Operational assembly

- **WHEN** this change is implemented
- **THEN** `OperationalWorkspaceDefinition`, the operational workspace definition reader port interface, and its default implementation SHALL live under `AIX.Operational.Application` in the existing `AIX.Operational` assembly, and existing domain types SHALL remain under `AIX.Operational.Domain` unchanged

#### Scenario: No operational contracts project or MediatR layer

- **WHEN** this change is implemented
- **THEN** no `AIX.Operational.Contracts` project SHALL be created, no MediatR command/query/handler types SHALL be added, and no dependency-injection registration for operational ports SHALL be added

#### Scenario: Other bounded contexts are unchanged

- **WHEN** this change is implemented
- **THEN** `AIX.Documents`, `AIX.Metadata`, `AIX.Search`, `AIX.Security`, `AIX.Governance`, and their contract projects SHALL remain unchanged, and no cross-bounded-context domain reference SHALL be added
