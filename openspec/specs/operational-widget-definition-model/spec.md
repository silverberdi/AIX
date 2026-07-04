# Operational Widget Definition Model

## Purpose

The `AIX.Operational` bounded context provides an `OperationalWidgetDefinition` domain model that represents a declarative operational intent surface bound to an operational workspace. It carries a strongly-typed identity (`OperationalWidgetId`), a same-bounded-context workspace reference (`OperationalWorkspaceId`), validated title (`OperationalWidgetTitle`), validated operational intent type (`OperationalWidgetType`), and an opaque configuration payload (`OperationalWidgetConfiguration`). The model is pure domain: it validates structural invariants at construction (reporting malformed input as a failed `Result` with a domain `Error` from the dedicated `OperationalErrors` catalog) and represents only a declarative operational intent surface — it does not render UI, persist data, resolve tenant/workspace boundaries, authorize access, load runtime data, or execute runtime behavior. UI, persistence, registry existence checks, application ports, and cross-bounded-context coupling are deferred to later, explicitly-scoped slices. The bounded context references `AIX.SharedKernel` only; no `AIX.Operational.Contracts` assembly is introduced.

## Requirements

### Requirement: Operational widget definition represents a declarative intent surface

The `AIX.Operational` bounded context SHALL provide an `OperationalWidgetDefinition` domain model that represents a declarative operational intent surface bound to an operational workspace. The model SHALL carry a strongly-typed identity, a same-bounded-context workspace reference (`OperationalWorkspaceId`), a validated title, a validated operational intent type, and an opaque configuration payload. The model SHALL be pure domain: it SHALL NOT render UI, persist data, resolve tenant/workspace boundaries, authorize access, load runtime data, or otherwise execute runtime behavior.

#### Scenario: A widget definition is created from valid identity, workspace, title, type, and configuration

- **WHEN** an operational widget definition is created with a valid identity, a valid workspace identity, a valid title, a valid operational intent type, and a valid opaque configuration
- **THEN** the model SHALL be created carrying that identity, workspace reference, title, type, and configuration

#### Scenario: A widget definition is declarative only

- **WHEN** an operational widget definition is created
- **THEN** it SHALL NOT render dashboards, bind UI components, persist data, resolve Security tenant/workspace context, authorize principals, execute search, load runtime data, or perform I/O; it SHALL represent a declarative operational intent surface only

### Requirement: Operational widget definition has a strongly-typed identity

An `OperationalWidgetDefinition` SHALL have a strongly-typed identity (`OperationalWidgetId`) following the project's strongly-typed-id convention over a `Guid`. A new identity SHALL be generatable via `OperationalWidgetId.New()`, and the identity SHALL distinguish one operational widget definition from another by value.

#### Scenario: A generated identity is non-empty and distinct

- **WHEN** two new operational widget identities are generated
- **THEN** each SHALL be a non-empty value and SHALL be distinct from the other

#### Scenario: An empty identity is rejected as malformed

- **WHEN** an operational widget definition is constructed with an empty identity value (`Guid.Empty`)
- **THEN** construction SHALL return a failed `Result` with a domain `Error` from the operational error catalog and SHALL NOT produce a widget definition

### Requirement: Operational widget definition binds to an operational workspace identity

An `OperationalWidgetDefinition` SHALL carry an `OperationalWorkspaceId` referencing the operational workspace context within the same bounded context. The reference SHALL be strongly typed. Validation SHALL reject an empty workspace identity (`Guid.Empty`) and SHALL NOT verify that the referenced workspace exists in any registry or store.

#### Scenario: A widget definition with a valid workspace identity is created

- **WHEN** an operational widget definition is created with a non-empty `OperationalWorkspaceId` and otherwise valid parts
- **THEN** construction SHALL succeed and the model SHALL expose that workspace identity

#### Scenario: An empty workspace identity is rejected

- **WHEN** an operational widget definition is constructed with an empty workspace identity value (`Guid.Empty`)
- **THEN** construction SHALL return a failed `Result` with a domain `Error` from the operational error catalog and SHALL NOT produce a widget definition

#### Scenario: Workspace existence is not verified

- **WHEN** an operational widget definition is constructed with a non-empty workspace identity that does not correspond to any persisted workspace
- **THEN** construction SHALL succeed if all structural invariants are satisfied; existence enforcement is deferred to a future registry/persistence slice

### Requirement: Operational widget definition has a validated title

An `OperationalWidgetDefinition` SHALL carry a title modeled as `OperationalWidgetTitle` — a value object that rejects null, empty, or whitespace-only input, trims leading and trailing whitespace on success, and enforces a maximum length of **200** characters. Validation SHALL assert structural well-formedness only and SHALL NOT enforce global or workspace-scoped title uniqueness.

#### Scenario: A widget definition with a valid title is created

- **WHEN** an operational widget title is created with a non-whitespace value of at most 200 characters
- **THEN** construction SHALL succeed and the model SHALL expose the trimmed title

#### Scenario: A blank title is rejected

- **WHEN** an operational widget title is constructed with a null, empty, or whitespace-only value
- **THEN** construction SHALL return a failed `Result` with a domain `Error` from the operational error catalog and SHALL NOT produce a title

#### Scenario: An over-long title is rejected

- **WHEN** an operational widget title is constructed with a value exceeding 200 characters
- **THEN** construction SHALL return a failed `Result` with a domain `Error` from the operational error catalog and SHALL NOT produce a title

#### Scenario: Title uniqueness is not enforced

- **WHEN** two operational widget definitions are created with the same title but different identities
- **THEN** both constructions SHALL succeed; uniqueness enforcement is deferred to a future registry/persistence slice

### Requirement: Operational widget definition has a validated operational intent type

An `OperationalWidgetDefinition` SHALL carry an operational intent type modeled as `OperationalWidgetType` — a value object representing declarative operational intent categories without UI framework coupling. The type SHALL support a closed vocabulary of normalized lowercase codes with the following declarative meanings: **`summary`** (declarative summary/count intent), **`list`** (declarative list intent), and **`action-set`** (declarative grouped-action intent). Construction SHALL reject null, empty, or whitespace-only input and SHALL reject unknown type codes. The type SHALL NOT use UI-specific naming such as component, screen, dashboard, panel, table, or renderer terms.

#### Scenario: A widget definition with a known operational intent type is created

- **WHEN** an operational widget type is created with a known code (`summary`, `list`, or `action-set`) in any casing with surrounding whitespace trimmed
- **THEN** construction SHALL succeed and the model SHALL expose the normalized lowercase code

#### Scenario: A blank type code is rejected

- **WHEN** an operational widget type is constructed with a null, empty, or whitespace-only value
- **THEN** construction SHALL return a failed `Result` with a domain `Error` from the operational error catalog and SHALL NOT produce a type

#### Scenario: An unknown type code is rejected

- **WHEN** an operational widget type is constructed with a code not in the closed vocabulary
- **THEN** construction SHALL return a failed `Result` with a domain `Error` from the operational error catalog identifying the type as unsupported and SHALL NOT produce a type

### Requirement: Operational widget definition has an opaque configuration payload

An `OperationalWidgetDefinition` SHALL carry configuration modeled as `OperationalWidgetConfiguration` — an opaque value object wrapping a trimmed non-empty string with a maximum length of **4000** characters. The configuration SHALL NOT be parsed, interpreted, or coupled to Metadata layout types, renderer bindings, Angular components, PrimeNG widgets, or runtime data sources. Validation SHALL assert structural well-formedness only.

#### Scenario: A widget definition with a valid opaque configuration is created

- **WHEN** an operational widget configuration is created with a non-whitespace opaque string of at most 4000 characters
- **THEN** construction SHALL succeed and the model SHALL expose the trimmed opaque configuration value

#### Scenario: A blank configuration is rejected

- **WHEN** an operational widget configuration is constructed with a null, empty, or whitespace-only value
- **THEN** construction SHALL return a failed `Result` with a domain `Error` from the operational error catalog and SHALL NOT produce a configuration

#### Scenario: An over-long configuration is rejected

- **WHEN** an operational widget configuration is constructed with a value exceeding 4000 characters
- **THEN** construction SHALL return a failed `Result` with a domain `Error` from the operational error catalog and SHALL NOT produce a configuration

#### Scenario: Configuration does not reference renderer or layout metadata

- **WHEN** an operational widget configuration is created
- **THEN** the configuration model SHALL NOT reference, embed, or require Metadata layout types, renderer bindings, or UI component identifiers; adapters map renderer concerns outside this bounded context

### Requirement: Operational widget definition validates structural invariants at construction

An `OperationalWidgetDefinition` SHALL validate its structural invariants at construction and report malformed input as a failed `Result` carrying a domain `Error` from the dedicated operational error catalog, rather than throwing for expected-invalid input. A genuinely null identity, workspace identity, title, type, or configuration reference SHALL be treated as a programming error and MAY throw. Validation SHALL assert structural well-formedness only and SHALL NOT verify that the widget or referenced workspace exists in any registry or store.

#### Scenario: A well-formed widget definition is produced for valid input

- **WHEN** an operational widget definition is constructed with a valid identity, a valid workspace identity, and already-valid title, type, and configuration value objects
- **THEN** construction SHALL return a successful `Result` carrying the widget definition with those values

#### Scenario: Malformed widget identity is reported as a failed result

- **WHEN** an operational widget definition is constructed with an empty identity and otherwise valid parts
- **THEN** construction SHALL return a failed `Result` with a domain `Error` from the dedicated operational error catalog and SHALL NOT produce a widget definition

#### Scenario: Validation performs no existence or registry lookup

- **WHEN** an operational widget definition is constructed
- **THEN** validation SHALL check only structural well-formedness and SHALL NOT verify that the identity, title, or referenced workspace exists in any registry, database, or external store

### Requirement: Operational widget definition defers UI, persistence, and cross-cutting concerns

The operational widget definition model SHALL remain free of UI, persistence, runtime resolution, authorization, search, governance, and cross-bounded-context domain coupling in this slice. It SHALL NOT model dashboards, layout positions, queue processors, bulk operations, domain events, clocks, timestamps, or lifecycle transitions; SHALL NOT expose application ports; and SHALL NOT reference types from `AIX.Documents`, `AIX.Metadata`, `AIX.Search`, `AIX.Security`, `AIX.Governance`, or `AIX.Workflow`. These concerns SHALL be deferred to later, explicitly-scoped slices.

#### Scenario: No UI or rendering concerns are modeled

- **WHEN** an operational widget definition is created
- **THEN** the model SHALL NOT carry dashboard layout, Angular component references, PrimeNG widget bindings, screen definitions, or renderer metadata

#### Scenario: No persistence, events, or runtime concerns are modeled

- **WHEN** an operational widget definition is created
- **THEN** the model SHALL NOT persist data, emit domain events, depend on a clock, carry audit timestamps, load runtime data, or expose APIs or application ports

#### Scenario: Bounded context references SharedKernel only

- **WHEN** the `AIX.Operational` production assembly is built
- **THEN** it SHALL reference `AIX.SharedKernel` only and SHALL NOT reference any other bounded-context domain or contract assembly; `AIX.Operational.Contracts` SHALL NOT be introduced in this slice

### Requirement: Operational widget errors use the dedicated operational error catalog

Malformed operational widget input SHALL be reported through the dedicated `OperationalErrors` catalog owned by the `AIX.Operational` bounded context. The catalog SHALL be extended with errors for empty widget identity, empty workspace identity, blank or over-long title, blank or unsupported type, and blank or over-long configuration. Error codes SHALL follow the `Operational.Widget.*` naming style. No other bounded context's `*Errors` catalog SHALL be extended by this slice.

#### Scenario: Empty widget identity maps to a dedicated error

- **WHEN** an operational widget definition is constructed with an empty identity
- **THEN** the failed `Result` SHALL carry an `Error` from `OperationalErrors` with a code following the `Operational.Widget.*` naming style

#### Scenario: Unsupported type maps to a dedicated error

- **WHEN** an operational widget type is constructed with an unknown code
- **THEN** the failed `Result` SHALL carry an `Error` from `OperationalErrors` identifying the type as unsupported

#### Scenario: Other bounded context error catalogs are unchanged

- **WHEN** this slice is applied
- **THEN** `SecurityErrors`, `GovernanceErrors`, `SavedSearchErrors`, `SearchCriteriaErrors`, and other existing error catalogs SHALL NOT be modified
