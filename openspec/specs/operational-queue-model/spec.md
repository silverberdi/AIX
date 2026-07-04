# Operational Queue Model

## Purpose

The `AIX.Operational` bounded context provides an `OperationalQueue` domain model that represents a declarative operational work-intent grouping bound to an operational workspace. It carries a strongly-typed identity (`OperationalQueueId`), a same-bounded-context workspace reference (`OperationalWorkspaceId`), validated name (`OperationalQueueName`), validated operational queue kind (`OperationalQueueKind`), opaque scope describing what work belongs in the queue (`OperationalQueueScope`), and declarative priority intent (`OperationalQueuePriorityIntent`). The model is pure domain: it validates structural invariants at construction (reporting malformed input as a failed `Result` with a domain `Error` from the dedicated `OperationalErrors` catalog) and represents only a declarative work-intent grouping — it does not process work, enumerate queue members, persist data, resolve tenant/workspace boundaries, authorize access, execute search, dispatch jobs, or otherwise execute runtime behavior. UI, persistence, membership enumeration, item ordering, widget coupling, application ports, and cross-bounded-context coupling are deferred to later, explicitly-scoped slices. The bounded context references `AIX.SharedKernel` only; no `AIX.Operational.Contracts` assembly is introduced.

## Requirements

### Requirement: Operational queue represents a declarative work-intent grouping

The `AIX.Operational` bounded context SHALL provide an `OperationalQueue` domain model that represents a declarative operational work-intent grouping bound to an operational workspace. The model SHALL carry a strongly-typed identity, a same-bounded-context workspace reference (`OperationalWorkspaceId`), a validated name, a validated operational queue kind, an opaque scope describing what work belongs in the queue, and a declarative priority intent. The model SHALL be pure domain: it SHALL NOT process work, enumerate queue members, persist data, resolve tenant/workspace boundaries, authorize access, execute search, dispatch jobs, or otherwise execute runtime behavior.

#### Scenario: A queue is created from valid identity, workspace, name, kind, scope, and priority intent

- **WHEN** an operational queue is created with a valid identity, a valid workspace identity, a valid name, a valid queue kind, a valid opaque scope, and a valid priority intent
- **THEN** the model SHALL be created carrying that identity, workspace reference, name, kind, scope, and priority intent

#### Scenario: A queue is declarative only

- **WHEN** an operational queue is created
- **THEN** it SHALL NOT process queue items, dispatch jobs, run background workers, persist data, resolve Security tenant/workspace context, authorize principals, execute search, enumerate document identities, or perform I/O; it SHALL represent a declarative work-intent grouping only

### Requirement: Operational queue has a strongly-typed identity

An `OperationalQueue` SHALL have a strongly-typed identity (`OperationalQueueId`) following the project's strongly-typed-id convention over a `Guid`. A new identity SHALL be generatable via `OperationalQueueId.New()`, and the identity SHALL distinguish one operational queue from another by value.

#### Scenario: A generated identity is non-empty and distinct

- **WHEN** two new operational queue identities are generated
- **THEN** each SHALL be a non-empty value and SHALL be distinct from the other

#### Scenario: An empty identity is rejected as malformed

- **WHEN** an operational queue is constructed with an empty identity value (`Guid.Empty`)
- **THEN** construction SHALL return a failed `Result` with a domain `Error` from the operational error catalog and SHALL NOT produce a queue

### Requirement: Operational queue binds to an operational workspace identity

An `OperationalQueue` SHALL carry an `OperationalWorkspaceId` referencing the operational workspace context within the same bounded context. The reference SHALL be strongly typed. Validation SHALL reject an empty workspace identity (`Guid.Empty`) and SHALL NOT verify that the referenced workspace exists in any registry or store.

#### Scenario: A queue with a valid workspace identity is created

- **WHEN** an operational queue is created with a non-empty `OperationalWorkspaceId` and otherwise valid parts
- **THEN** construction SHALL succeed and the model SHALL expose that workspace identity

#### Scenario: An empty workspace identity is rejected

- **WHEN** an operational queue is constructed with an empty workspace identity value (`Guid.Empty`)
- **THEN** construction SHALL return a failed `Result` with a domain `Error` from the operational error catalog and SHALL NOT produce a queue

#### Scenario: Workspace existence is not verified

- **WHEN** an operational queue is constructed with a non-empty workspace identity that does not correspond to any persisted workspace
- **THEN** construction SHALL succeed if all structural invariants are satisfied; existence enforcement is deferred to a future registry/persistence slice

### Requirement: Operational queue has a validated name

An `OperationalQueue` SHALL carry a name modeled as `OperationalQueueName` — a value object that rejects null, empty, or whitespace-only input, trims leading and trailing whitespace on success, and enforces a maximum length of **200** characters. Validation SHALL assert structural well-formedness only and SHALL NOT enforce global or workspace-scoped name uniqueness.

#### Scenario: A queue with a valid name is created

- **WHEN** an operational queue name is created with a non-whitespace value of at most 200 characters
- **THEN** construction SHALL succeed and the model SHALL expose the trimmed name

#### Scenario: A blank name is rejected

- **WHEN** an operational queue name is constructed with a null, empty, or whitespace-only value
- **THEN** construction SHALL return a failed `Result` with a domain `Error` from the operational error catalog and SHALL NOT produce a name

#### Scenario: An over-long name is rejected

- **WHEN** an operational queue name is constructed with a value exceeding 200 characters
- **THEN** construction SHALL return a failed `Result` with a domain `Error` from the operational error catalog and SHALL NOT produce a name

#### Scenario: Name uniqueness is not enforced

- **WHEN** two operational queues are created with the same name but different identities
- **THEN** both constructions SHALL succeed; uniqueness enforcement is deferred to a future registry/persistence slice

### Requirement: Operational queue has a validated operational queue kind

An `OperationalQueue` SHALL carry an operational queue kind modeled as `OperationalQueueKind` — a value object representing declarative work-intent categories without UI or execution coupling. The kind SHALL support a closed vocabulary of normalized lowercase codes with the following declarative meanings: **`inbox`** (general intake grouping intent), **`review`** (review grouping intent), and **`triage`** (assessment grouping intent). Construction SHALL reject null, empty, or whitespace-only input and SHALL reject unknown kind codes. The kind SHALL NOT use UI-specific naming such as dashboard, component, screen, panel, table, or renderer terms, and SHALL NOT use execution-oriented naming such as processor, worker, job, dispatcher, handler, or scheduler terms. The `triage` kind SHALL express assessment grouping intent only and SHALL NOT imply automatic triage, classification, routing, or ranking behavior.

#### Scenario: A queue with a known operational queue kind is created

- **WHEN** an operational queue kind is created with a known code (`inbox`, `review`, or `triage`) in any casing with surrounding whitespace trimmed
- **THEN** construction SHALL succeed and the model SHALL expose the normalized lowercase code

#### Scenario: A blank kind code is rejected

- **WHEN** an operational queue kind is constructed with a null, empty, or whitespace-only value
- **THEN** construction SHALL return a failed `Result` with a domain `Error` from the operational error catalog and SHALL NOT produce a kind

#### Scenario: An unknown kind code is rejected

- **WHEN** an operational queue kind is constructed with a code not in the closed vocabulary
- **THEN** construction SHALL return a failed `Result` with a domain `Error` from the operational error catalog identifying the kind as unsupported and SHALL NOT produce a kind

### Requirement: Operational queue has an opaque scope describing work membership intent

An `OperationalQueue` SHALL carry scope modeled as `OperationalQueueScope` — an opaque value object wrapping a trimmed non-empty string with a maximum length of **4000** characters. The scope SHALL describe **what work belongs in the queue declaratively** without enumerating queue members, without referencing document or search identities, and without embedding or requiring `SearchCriteria`. Validation SHALL assert structural well-formedness only.

#### Scenario: A queue with a valid opaque scope is created

- **WHEN** an operational queue scope is created with a non-whitespace opaque string of at most 4000 characters
- **THEN** construction SHALL succeed and the model SHALL expose the trimmed opaque scope value

#### Scenario: A blank scope is rejected

- **WHEN** an operational queue scope is constructed with a null, empty, or whitespace-only value
- **THEN** construction SHALL return a failed `Result` with a domain `Error` from the operational error catalog and SHALL NOT produce a scope

#### Scenario: An over-long scope is rejected

- **WHEN** an operational queue scope is constructed with a value exceeding 4000 characters
- **THEN** construction SHALL return a failed `Result` with a domain `Error` from the operational error catalog and SHALL NOT produce a scope

#### Scenario: Scope does not enumerate members or reference search criteria

- **WHEN** an operational queue scope is created
- **THEN** the scope model SHALL NOT carry a collection of member references, document identities, or search criteria; membership enumeration and search evaluation are deferred to future runtime slices

### Requirement: Operational queue has a declarative priority intent

An `OperationalQueue` SHALL carry priority intent modeled as `OperationalQueuePriorityIntent` — the **only** place where relative priority is modeled. It SHALL be a value object wrapping a positive integer rank where **`Rank >= 1`**, and lower rank values express higher operational intent priority (rank `1` is the highest intent). Priority intent SHALL be **declarative only**: it SHALL represent relative priority intent among queues and SHALL NOT define runtime scheduling, item ordering within a queue, or automatic triage/classification algorithms.

#### Scenario: A queue with a valid priority intent is created

- **WHEN** an operational queue priority intent is created with a rank of at least 1
- **THEN** construction SHALL succeed and the model SHALL expose that rank

#### Scenario: A non-positive priority rank is rejected

- **WHEN** an operational queue priority intent is constructed with a rank less than 1
- **THEN** construction SHALL return a failed `Result` with a domain `Error` from the operational error catalog and SHALL NOT produce a priority intent

#### Scenario: Priority intent is declarative only

- **WHEN** an operational queue priority intent is created
- **THEN** the model SHALL NOT schedule jobs, dispatch work, order queue items, invoke background processing, or perform automatic triage or classification; it SHALL represent declarative relative priority intent only

#### Scenario: Item ordering within a queue is not modeled

- **WHEN** an operational queue is created
- **THEN** the model SHALL NOT carry item sequence numbers, sort orders, or ordered membership collections; item ordering is deferred to future runtime slices

### Requirement: Operational queue validates structural invariants at construction

An `OperationalQueue` SHALL validate its structural invariants at construction and report malformed input as a failed `Result` carrying a domain `Error` from the dedicated operational error catalog, rather than throwing for expected-invalid input. A genuinely null identity, workspace identity, name, kind, scope, or priority intent reference SHALL be treated as a programming error and MAY throw. Validation SHALL assert structural well-formedness only and SHALL NOT verify that the queue, referenced workspace, or scope-resolved work exists in any registry or store.

#### Scenario: A well-formed queue is produced for valid input

- **WHEN** an operational queue is constructed with a valid identity, a valid workspace identity, and already-valid name, kind, scope, and priority intent value objects
- **THEN** construction SHALL return a successful `Result` carrying the queue with those values

#### Scenario: Malformed queue identity is reported as a failed result

- **WHEN** an operational queue is constructed with an empty identity and otherwise valid parts
- **THEN** construction SHALL return a failed `Result` with a domain `Error` from the dedicated operational error catalog and SHALL NOT produce a queue

#### Scenario: Validation performs no existence, membership, or registry lookup

- **WHEN** an operational queue is constructed
- **THEN** validation SHALL check only structural well-formedness and SHALL NOT verify that the identity, name, referenced workspace, scope-resolved work, or queue members exist in any registry, database, or external store

### Requirement: Operational queue defers execution, UI, and cross-cutting concerns

The operational queue model SHALL remain free of UI, persistence, runtime processing, authorization, search, governance, widget coupling, and cross-bounded-context domain coupling in this slice. It SHALL NOT model dashboards, queue processors, bulk operation execution, domain events, clocks, timestamps, lifecycle transitions, or membership collections; SHALL NOT reference `OperationalWidgetDefinition`; SHALL NOT expose application ports; and SHALL NOT reference types from `AIX.Documents`, `AIX.Metadata`, `AIX.Search`, `AIX.Security`, `AIX.Governance`, or `AIX.Workflow`. These concerns SHALL be deferred to later, explicitly-scoped slices.

#### Scenario: No UI or rendering concerns are modeled

- **WHEN** an operational queue is created
- **THEN** the model SHALL NOT carry dashboard layout, Angular component references, PrimeNG widget bindings, screen definitions, or renderer metadata

#### Scenario: No persistence, processing, or runtime concerns are modeled

- **WHEN** an operational queue is created
- **THEN** the model SHALL NOT persist data, emit domain events, depend on a clock, carry audit timestamps, process queue items, dispatch jobs, run workers, load runtime data, or expose APIs or application ports

#### Scenario: No forced widget coupling is modeled

- **WHEN** an operational queue is created
- **THEN** the model SHALL NOT require or embed an `OperationalWidgetDefinition` or `OperationalWidgetId`; widget relationships are deferred to future composition layers

#### Scenario: Bounded context references SharedKernel only

- **WHEN** the `AIX.Operational` production assembly is built
- **THEN** it SHALL reference `AIX.SharedKernel` only and SHALL NOT reference any other bounded-context domain or contract assembly; `AIX.Operational.Contracts` SHALL NOT be introduced in this slice

### Requirement: Operational queue errors use the dedicated operational error catalog

Malformed operational queue input SHALL be reported through the dedicated `OperationalErrors` catalog owned by the `AIX.Operational` bounded context. The catalog SHALL be extended with errors for empty queue identity, empty workspace identity, blank or over-long name, blank or unsupported kind, blank or over-long scope, and invalid priority intent rank. Error codes SHALL follow the `Operational.Queue.*` naming style. No other bounded context's `*Errors` catalog SHALL be extended by this slice.

#### Scenario: Empty queue identity maps to a dedicated error

- **WHEN** an operational queue is constructed with an empty identity
- **THEN** the failed `Result` SHALL carry an `Error` from `OperationalErrors` with a code following the `Operational.Queue.*` naming style

#### Scenario: Unsupported kind maps to a dedicated error

- **WHEN** an operational queue kind is constructed with an unknown code
- **THEN** the failed `Result` SHALL carry an `Error` from `OperationalErrors` identifying the kind as unsupported

#### Scenario: Invalid priority intent maps to a dedicated error

- **WHEN** an operational queue priority intent is constructed with a rank less than 1
- **THEN** the failed `Result` SHALL carry an `Error` from `OperationalErrors` identifying the priority intent as invalid

#### Scenario: Other bounded context error catalogs are unchanged

- **WHEN** this slice is applied
- **THEN** `SecurityErrors`, `GovernanceErrors`, `SavedSearchErrors`, `SearchCriteriaErrors`, and other existing error catalogs SHALL NOT be modified
