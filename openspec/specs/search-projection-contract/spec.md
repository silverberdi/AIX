# Search Projection Contract

## Purpose

The `AIX.Search` bounded context owns the model of how completed documents become discoverable through structured, metadata-driven search. This capability defines the passive `SearchDocument` projection contract that describes the discoverable representation of a completed document, delivered domain-first and obtaining cross-bounded-context inputs only through approved, read-only contracts. No runtime, queryable, or indexing search path is introduced.

## Requirements

### Requirement: Search bounded-context intent

The `AIX.Search` bounded context SHALL own the model of how completed documents become discoverable through structured, metadata-driven search. Search SHALL be delivered domain-first and SHALL obtain cross-bounded-context inputs only through approved, read-only contracts. Search SHALL NOT expose a runtime or queryable search path in this slice.

#### Scenario: Search owns discoverability modeling

- **WHEN** the discoverable shape of a completed document is modeled
- **THEN** the model SHALL reside within the `AIX.Search` bounded context rather than in `AIX.Documents` or `AIX.Metadata`

#### Scenario: No runtime search exposure

- **WHEN** slice-022 is implemented
- **THEN** no query execution, persistence, indexing, API, or UI search path SHALL be introduced; only the passive search projection model SHALL be defined

### Requirement: Search document projection contract

The system SHALL expose a passive `SearchDocument` projection contract, defined in a separate passive `AIX.Search.Contracts` project, that describes the discoverable representation of a completed document. The projection SHALL carry document identity, document type and version identity, document state, and indexed metadata/keyword values, and SHALL be a data-only contract with no behavior. The projection SHALL own its own field shape using contract-level primitives and SHALL NOT embed or re-export other bounded contexts' contract types.

#### Scenario: Projection carries document identity

- **WHEN** a `SearchDocument` projection is constructed for a completed document
- **THEN** it SHALL carry the document's stable identity

#### Scenario: Projection carries document type and version identity

- **WHEN** a `SearchDocument` projection is constructed
- **THEN** it SHALL carry the document type identity and the bound document type version identity so projections are version-aware

#### Scenario: Projection carries document state

- **WHEN** a `SearchDocument` projection is constructed
- **THEN** it SHALL carry the document's discoverable lifecycle state (e.g. completed)

#### Scenario: Projection carries indexed standalone keyword values

- **WHEN** a completed document has standalone captured keyword values
- **THEN** the projection SHALL carry those indexed values keyed by keyword code

#### Scenario: Projection carries indexed grouped keyword values

- **WHEN** a completed document has repeatable group instances of captured keyword values
- **THEN** the projection SHALL carry them as group instances, each with a group code, an optional instance key, and keyword-code-keyed values

### Requirement: Search projection is passive and immutable

The `SearchDocument` projection contract SHALL be a passive, immutable data type with no behavioral ports, no query/filter logic, and no query execution. Once constructed, a projection's exposed values SHALL NOT change.

#### Scenario: Projection exposes no behavior

- **WHEN** the search projection contract surface is inspected
- **THEN** it SHALL contain only data members and SHALL define no behavioral ports, validators, query, or matching logic

#### Scenario: Projection is immutable after construction

- **WHEN** a caller constructs a `SearchDocument` projection from input collections
- **THEN** subsequent mutation of the caller's input collections SHALL NOT change the projection's exposed values

### Requirement: Allowed cross-bounded-context inputs

The `SearchDocument` projection SHALL be compatible with data derived from approved, read-only cross-bounded-context contracts (such as `AIX.Documents.Contracts` and `AIX.Metadata.Contracts`) without depending on or embedding those contract types. `AIX.Search.Contracts` SHALL NOT depend on the `AIX.Documents`, `AIX.Metadata`, or `AIX.Search` domain projects.

#### Scenario: Projection is compatible with approved-contract-derived data

- **WHEN** document, type/version, and metadata data derived from approved read-only contracts is mapped into a `SearchDocument` projection
- **THEN** the projection's shape SHALL accommodate that data using its own contract-level fields, without referencing another bounded context's domain types

#### Scenario: Domain coupling is deferred behind adapters

- **WHEN** a future need for domain-derived data arises
- **THEN** it SHALL be satisfied behind a test-only adapter in a later slice rather than by a production reference from `AIX.Search.Contracts` to a domain project

### Requirement: Bounded-context isolation is preserved

This change SHALL preserve existing bounded-context isolation. `AIX.Search.Contracts` SHALL NOT reference the `AIX.Documents`, `AIX.Metadata`, or `AIX.Search` domain projects; `AIX.Documents` production SHALL NOT reference `AIX.Metadata`; and `AIX.Documents.Contracts` SHALL remain passive and SHALL NOT be reverse-coupled.

#### Scenario: Search contracts do not reference Documents, Metadata, or Search domains

- **WHEN** the `AIX.Search.Contracts` project is built
- **THEN** it SHALL NOT reference the `AIX.Documents`, `AIX.Metadata`, or `AIX.Search` domain projects, and SHALL NOT reference `AIX.SharedKernel` unless a specific primitive is justified

#### Scenario: Documents production does not reference Metadata

- **WHEN** `AIX.Documents` production is built
- **THEN** it SHALL NOT reference `AIX.Metadata`

#### Scenario: Documents contracts remain passive and not reverse-coupled

- **WHEN** this change is implemented
- **THEN** `AIX.Documents.Contracts` SHALL remain a passive contracts surface and SHALL NOT gain a reference to `AIX.Search`
