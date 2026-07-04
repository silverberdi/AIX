# Bulk Operation Intent Model

## Purpose

The `AIX.Operational` bounded context provides a `BulkOperationIntent` domain model that represents declarative bulk-operation intent bound to an operational workspace. It carries a strongly-typed identity (`BulkOperationIntentId`), a same-bounded-context workspace reference (`OperationalWorkspaceId`), a validated bulk-operation kind (`BulkOperationKind`), an opaque target scope (`BulkOperationTargetScope`), a declarative target grouping intent (`BulkOperationTargetGroupingIntent`), a declarative safety intent (`BulkOperationSafetyIntent`), and an optional human-readable reason (`BulkOperationReason`). The model is pure domain: it validates structural invariants at construction (reporting malformed input as a failed `Result` with a domain `Error` from the dedicated `OperationalErrors` catalog) and represents only declarative bulk-action intent — it does not execute bulk operations, enumerate live targets, persist data, resolve tenant/workspace boundaries, authorize access, schedule jobs, dispatch work, or otherwise perform runtime behavior. UI, persistence, target enumeration, job status/lifecycle, widget coupling, queue typed coupling, application ports, and cross-bounded-context coupling are deferred to later, explicitly-scoped slices. The bounded context references `AIX.SharedKernel` only; no `AIX.Operational.Contracts` assembly is introduced.

## Requirements

### Requirement: Bulk operation intent represents declarative batch-action intent

The `AIX.Operational` bounded context SHALL provide a `BulkOperationIntent` domain model that represents declarative bulk-operation intent bound to an operational workspace. The model SHALL carry a strongly-typed identity, a same-bounded-context workspace reference (`OperationalWorkspaceId`), a validated bulk-operation kind, an opaque target scope, a declarative target grouping intent, a declarative safety intent, and an optional human-readable reason. The model SHALL be pure domain: it SHALL NOT execute bulk operations, enumerate live targets, persist data, resolve tenant/workspace boundaries, authorize access, schedule jobs, dispatch work, or otherwise perform runtime behavior.

#### Scenario: A bulk operation intent is created from valid identity, workspace, kind, target scope, grouping intent, and safety intent

- **WHEN** a bulk operation intent is created with a valid identity, a valid workspace identity, a valid bulk-operation kind, a valid opaque target scope, a valid target grouping intent, a valid safety intent, and no reason
- **THEN** the model SHALL be created carrying that identity, workspace reference, kind, target scope, target grouping intent, safety intent, and a null reason

#### Scenario: A bulk operation intent is declarative only

- **WHEN** a bulk operation intent is created
- **THEN** it SHALL NOT execute bulk operations, dispatch jobs, run background workers, persist data, resolve Security tenant/workspace context, authorize principals, execute search, enumerate document identities, or perform I/O; it SHALL represent declarative bulk-action intent only

### Requirement: Bulk operation intent has a strongly-typed identity

A `BulkOperationIntent` SHALL have a strongly-typed identity (`BulkOperationIntentId`) following the project's strongly-typed-id convention over a `Guid`. A new identity SHALL be generatable via `BulkOperationIntentId.New()`, and the identity SHALL distinguish one bulk operation intent from another by value.

#### Scenario: A generated identity is non-empty and distinct

- **WHEN** two new bulk operation intent identities are generated
- **THEN** each SHALL be a non-empty value and SHALL be distinct from the other

#### Scenario: An empty identity is rejected as malformed

- **WHEN** a bulk operation intent is constructed with an empty identity value (`Guid.Empty`)
- **THEN** construction SHALL return a failed `Result` with a domain `Error` from the operational error catalog and SHALL NOT produce a bulk operation intent

### Requirement: Bulk operation intent binds to an operational workspace identity

A `BulkOperationIntent` SHALL carry an `OperationalWorkspaceId` referencing the operational workspace context within the same bounded context. The reference SHALL be strongly typed. Validation SHALL reject an empty workspace identity (`Guid.Empty`) and SHALL NOT verify that the referenced workspace exists in any registry or store.

#### Scenario: A bulk operation intent with a valid workspace identity is created

- **WHEN** a bulk operation intent is created with a non-empty `OperationalWorkspaceId` and otherwise valid parts
- **THEN** construction SHALL succeed and the model SHALL expose that workspace identity

#### Scenario: An empty workspace identity is rejected

- **WHEN** a bulk operation intent is constructed with an empty workspace identity value (`Guid.Empty`)
- **THEN** construction SHALL return a failed `Result` with a domain `Error` from the operational error catalog and SHALL NOT produce a bulk operation intent

#### Scenario: Workspace existence is not verified

- **WHEN** a bulk operation intent is constructed with a non-empty workspace identity that does not correspond to any persisted workspace
- **THEN** construction SHALL succeed if all structural invariants are satisfied; existence enforcement is deferred to a future registry/persistence slice

### Requirement: Bulk operation intent has a validated bulk-operation kind

A `BulkOperationIntent` SHALL carry a bulk-operation kind modeled as `BulkOperationKind` — a value object representing declarative bulk-action intent categories without UI or execution coupling. The kind SHALL support a closed vocabulary of normalized lowercase codes with the following declarative meanings: **`assign`** (assignment intent), **`classify`** (classification intent — declarative labeling only; does not imply automatic classification algorithms), **`tag`** (tagging intent), and **`annotate`** (annotation intent). Construction SHALL reject null, empty, or whitespace-only input and SHALL reject unknown kind codes. The kind SHALL NOT use UI-specific naming such as dashboard, component, screen, panel, table, or renderer terms, and SHALL NOT use execution-oriented naming such as processor, worker, job, dispatcher, handler, scheduler, command, or execute terms, nor routing, workflow routing, lifecycle, state change, state transition, or status update vocabulary.

#### Scenario: A bulk operation intent with a known bulk-operation kind is created

- **WHEN** a bulk operation kind is created with a known code (`assign`, `classify`, `tag`, or `annotate`) in any casing with surrounding whitespace trimmed
- **THEN** construction SHALL succeed and the model SHALL expose the normalized lowercase code

#### Scenario: A blank kind code is rejected

- **WHEN** a bulk operation kind is constructed with a null, empty, or whitespace-only value
- **THEN** construction SHALL return a failed `Result` with a domain `Error` from the operational error catalog and SHALL NOT produce a kind

#### Scenario: An unknown kind code is rejected

- **WHEN** a bulk operation kind is constructed with a code not in the closed vocabulary
- **THEN** construction SHALL return a failed `Result` with a domain `Error` from the operational error catalog identifying the kind as unsupported and SHALL NOT produce a kind

### Requirement: Bulk operation intent has an opaque target scope

A `BulkOperationIntent` SHALL carry target scope modeled as `BulkOperationTargetScope` — an opaque value object wrapping a trimmed non-empty string with a maximum length of **4000** characters. The target scope SHALL describe **what work is targeted declaratively** without enumerating live target identities, without referencing document or search identities, and without embedding or requiring `SearchCriteria`. Validation SHALL assert structural well-formedness only.

#### Scenario: A bulk operation intent with a valid opaque target scope is created

- **WHEN** a bulk operation target scope is created with a non-whitespace opaque string of at most 4000 characters
- **THEN** construction SHALL succeed and the model SHALL expose the trimmed opaque target scope value

#### Scenario: A blank target scope is rejected

- **WHEN** a bulk operation target scope is constructed with a null, empty, or whitespace-only value
- **THEN** construction SHALL return a failed `Result` with a domain `Error` from the operational error catalog and SHALL NOT produce a target scope

#### Scenario: An over-long target scope is rejected

- **WHEN** a bulk operation target scope is constructed with a value exceeding 4000 characters
- **THEN** construction SHALL return a failed `Result` with a domain `Error` from the operational error catalog and SHALL NOT produce a target scope

#### Scenario: Target scope does not enumerate live targets or reference search criteria

- **WHEN** a bulk operation target scope is created
- **THEN** the target scope model SHALL NOT carry a collection of target references, document identities, or search criteria; live target enumeration and search evaluation are deferred to future runtime slices

### Requirement: Bulk operation intent has a declarative target grouping intent

A `BulkOperationIntent` SHALL carry target grouping intent modeled as `BulkOperationTargetGroupingIntent` — a value object representing **how targets are grouped declaratively** without membership enumeration. The grouping intent SHALL support a closed vocabulary of normalized lowercase codes with the following declarative meanings: **`explicit-selection`** (user-selected target set intent), **`scope-match`** (targets implied by an opaque scope descriptor), and **`queue-context`** (targets implied by queue context as a grouping concept only). Construction SHALL reject null, empty, or whitespace-only input and SHALL reject unknown grouping codes. The grouping intent SHALL NOT require a typed `OperationalQueueId` reference and SHALL NOT enumerate queue members or resolve queue contents.

#### Scenario: A bulk operation intent with a known target grouping intent is created

- **WHEN** a bulk operation target grouping intent is created with a known code (`explicit-selection`, `scope-match`, or `queue-context`) in any casing with surrounding whitespace trimmed
- **THEN** construction SHALL succeed and the model SHALL expose the normalized lowercase code

#### Scenario: A blank target grouping code is rejected

- **WHEN** a bulk operation target grouping intent is constructed with a null, empty, or whitespace-only value
- **THEN** construction SHALL return a failed `Result` with a domain `Error` from the operational error catalog and SHALL NOT produce a target grouping intent

#### Scenario: An unknown target grouping code is rejected

- **WHEN** a bulk operation target grouping intent is constructed with a code not in the closed vocabulary
- **THEN** construction SHALL return a failed `Result` with a domain `Error` from the operational error catalog identifying the grouping as unsupported and SHALL NOT produce a target grouping intent

#### Scenario: Queue-context grouping does not require a typed queue reference

- **WHEN** a bulk operation intent is created with a `queue-context` target grouping intent
- **THEN** the model SHALL NOT require or embed an `OperationalQueueId`; queue relationship is expressed as grouping intent only

### Requirement: Bulk operation intent has a declarative safety intent

A `BulkOperationIntent` SHALL carry safety intent modeled as `BulkOperationSafetyIntent` — a value object carrying declarative safety and confirmation boundaries: a positive maximum target count (`MaxTargetCount >= 1`), a `RequiresConfirmation` flag, and a `RequiresPreview` flag. Safety intent SHALL be **declarative only**: it SHALL represent intended safety boundaries and SHALL NOT enforce confirmation, generate previews, perform dry runs, estimate impact, query live targets, schedule or dispatch work, or validate that the target count is achievable against live data.

#### Scenario: A bulk operation intent with a valid safety intent is created

- **WHEN** a bulk operation safety intent is created with a maximum target count of at least 1 and any combination of confirmation and preview-intent flags
- **THEN** construction SHALL succeed and the model SHALL expose those safety boundary values

#### Scenario: A non-positive maximum target count is rejected

- **WHEN** a bulk operation safety intent is constructed with a maximum target count less than 1
- **THEN** construction SHALL return a failed `Result` with a domain `Error` from the operational error catalog and SHALL NOT produce a safety intent

#### Scenario: Safety intent is declarative only

- **WHEN** a bulk operation safety intent is created with `RequiresConfirmation` set to true or `RequiresPreview` set to true
- **THEN** the model SHALL NOT prompt users, enforce confirmation workflows, generate previews, execute dry runs, estimate impact, query live targets, schedule jobs, dispatch work, or perform I/O; it SHALL represent declarative safety, confirmation, and review/preview intent boundaries only

### Requirement: Bulk operation intent may carry an optional reason

A `BulkOperationIntent` MAY carry an optional human-readable reason modeled as `BulkOperationReason` — a value object wrapping a trimmed non-empty string with a maximum length of **500** characters. When no reason is supplied, the aggregate SHALL expose a null reason. `BulkOperationReason.Create(string value)` SHALL reject null, empty, or whitespace-only input and SHALL reject over-long reason text. Blank reason input at the value-object factory SHALL NOT be treated as "optional omitted"; omission is expressed only by passing null at the aggregate factory.

#### Scenario: A bulk operation intent with a valid reason is created

- **WHEN** a bulk operation intent is created with a valid reason of at most 500 characters and otherwise valid parts
- **THEN** construction SHALL succeed and the model SHALL expose the trimmed reason

#### Scenario: A blank reason is rejected at value-object construction

- **WHEN** a bulk operation reason is constructed with a null, empty, or whitespace-only value
- **THEN** construction SHALL return a failed `Result` with a domain `Error` from the operational error catalog and SHALL NOT produce a reason

#### Scenario: An over-long reason is rejected

- **WHEN** a bulk operation reason is constructed with a value exceeding 500 characters
- **THEN** construction SHALL return a failed `Result` with a domain `Error` from the operational error catalog and SHALL NOT produce a reason

#### Scenario: Reason is optional

- **WHEN** a bulk operation intent is created without a reason and otherwise valid parts
- **THEN** construction SHALL succeed and the model SHALL expose a null reason

### Requirement: Bulk operation intent does not model status or lifecycle

A `BulkOperationIntent` SHALL NOT carry job status, execution lifecycle state, timestamps, or transition methods. Status and lifecycle tracking are deferred to future runtime and persistence slices.

#### Scenario: No job status is modeled

- **WHEN** a bulk operation intent is created
- **THEN** the model SHALL NOT carry status values such as pending, running, completed, or failed, and SHALL NOT expose lifecycle transition methods

#### Scenario: No execution timestamps are modeled

- **WHEN** a bulk operation intent is created
- **THEN** the model SHALL NOT depend on a clock, carry submitted/completed timestamps, or emit domain events

### Requirement: Bulk operation intent validates structural invariants at construction

A `BulkOperationIntent` SHALL validate its structural invariants at construction and report malformed input as a failed `Result` carrying a domain `Error` from the dedicated operational error catalog, rather than throwing for expected-invalid input. A genuinely null identity, workspace identity, kind, target scope, target grouping intent, or safety intent reference SHALL be treated as a programming error and MAY throw. Validation SHALL assert structural well-formedness only and SHALL NOT verify that the intent, referenced workspace, or scope-resolved targets exist in any registry or store.

#### Scenario: A well-formed bulk operation intent is produced for valid input

- **WHEN** a bulk operation intent is constructed with a valid identity, a valid workspace identity, and already-valid kind, target scope, target grouping intent, and safety intent value objects
- **THEN** construction SHALL return a successful `Result` carrying the bulk operation intent with those values

#### Scenario: Malformed intent identity is reported as a failed result

- **WHEN** a bulk operation intent is constructed with an empty identity and otherwise valid parts
- **THEN** construction SHALL return a failed `Result` with a domain `Error` from the dedicated operational error catalog and SHALL NOT produce a bulk operation intent

#### Scenario: Validation performs no existence, target resolution, or registry lookup

- **WHEN** a bulk operation intent is constructed
- **THEN** validation SHALL check only structural well-formedness and SHALL NOT verify that the identity, referenced workspace, target scope, or live targets exist in any registry, database, or external store

### Requirement: Bulk operation intent defers execution, UI, and cross-cutting concerns

The bulk operation intent model SHALL remain free of UI, persistence, runtime processing, authorization, search, governance, widget coupling, queue coupling, and cross-bounded-context domain coupling in this slice. It SHALL NOT model dashboards, bulk processors, domain events, clocks, timestamps, lifecycle transitions, or target identity collections; SHALL NOT reference `OperationalWidgetDefinition` or require `OperationalQueueId`; SHALL NOT expose application ports; and SHALL NOT reference types from `AIX.Documents`, `AIX.Metadata`, `AIX.Search`, `AIX.Security`, `AIX.Governance`, or `AIX.Workflow`. These concerns SHALL be deferred to later, explicitly-scoped slices.

#### Scenario: No UI or rendering concerns are modeled

- **WHEN** a bulk operation intent is created
- **THEN** the model SHALL NOT carry dashboard layout, Angular component references, PrimeNG widget bindings, screen definitions, or renderer metadata

#### Scenario: No persistence, processing, or runtime concerns are modeled

- **WHEN** a bulk operation intent is created
- **THEN** the model SHALL NOT persist data, emit domain events, depend on a clock, carry audit timestamps, execute bulk operations, dispatch jobs, run workers, load runtime data, or expose APIs or application ports

#### Scenario: No forced widget or queue coupling is modeled

- **WHEN** a bulk operation intent is created
- **THEN** the model SHALL NOT require or embed an `OperationalWidgetDefinition`, `OperationalWidgetId`, or `OperationalQueueId`; widget and queue relationships are deferred to future composition layers or opaque scope/grouping intent only

#### Scenario: Bounded context references SharedKernel only

- **WHEN** the `AIX.Operational` production assembly is built
- **THEN** it SHALL reference `AIX.SharedKernel` only and SHALL NOT reference any other bounded-context domain or contract assembly; `AIX.Operational.Contracts` SHALL NOT be introduced in this slice

### Requirement: Bulk operation intent errors use the dedicated operational error catalog

Malformed bulk operation intent input SHALL be reported through the dedicated `OperationalErrors` catalog owned by the `AIX.Operational` bounded context. The catalog SHALL be extended with errors for empty intent identity, empty workspace identity, blank or unsupported kind, blank or over-long target scope, blank or unsupported target grouping, invalid safety maximum target count, blank reason, and over-long reason. Error codes SHALL follow the `Operational.BulkIntent.*` naming style. No other bounded context's `*Errors` catalog SHALL be extended by this slice.

#### Scenario: Empty intent identity maps to a dedicated error

- **WHEN** a bulk operation intent is constructed with an empty identity
- **THEN** the failed `Result` SHALL carry an `Error` from `OperationalErrors` with a code following the `Operational.BulkIntent.*` naming style

#### Scenario: Unsupported kind maps to a dedicated error

- **WHEN** a bulk operation kind is constructed with an unknown code
- **THEN** the failed `Result` SHALL carry an `Error` from `OperationalErrors` identifying the kind as unsupported

#### Scenario: Blank reason maps to a dedicated error

- **WHEN** a bulk operation reason is constructed with a null, empty, or whitespace-only value
- **THEN** the failed `Result` SHALL carry an `Error` from `OperationalErrors` identifying the reason as required

#### Scenario: Invalid safety maximum target count maps to a dedicated error

- **WHEN** a bulk operation safety intent is constructed with a maximum target count less than 1
- **THEN** the failed `Result` SHALL carry an `Error` from `OperationalErrors` identifying the maximum target count as invalid

#### Scenario: Other bounded context error catalogs are unchanged

- **WHEN** this slice is applied
- **THEN** `SecurityErrors`, `GovernanceErrors`, `SavedSearchErrors`, `SearchCriteriaErrors`, and other existing error catalogs SHALL NOT be modified
