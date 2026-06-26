# Saved Search Aggregate

## Purpose

The `AIX.Search` bounded context provides a `SavedSearch` aggregate root that captures a reusable, named search definition by composing the slice-023 `SearchCriteria` model. The aggregate is pure domain: it carries a strongly-typed identity, a required name, an optional description, and a contained search criteria definition, validating well-formedness at construction and through invariant-guarded modification. It performs no persistence, I/O, query execution, matching, scoring, ranking, indexing, or authorization, and defers ownership, audit timestamps, domain events, and result evaluation to later, explicitly-scoped slices. The change preserves existing bounded-context isolation and adds no new project references.

## Requirements

### Requirement: Saved Search captures a reusable named search definition

The `AIX.Search` bounded context SHALL provide a `SavedSearch` aggregate root that captures a reusable, named search definition. The aggregate SHALL carry a strongly-typed identity, a required name, an optional description, and a contained search criteria definition. The aggregate SHALL be pure domain: it SHALL NOT perform persistence, I/O, query execution, matching, scoring, ranking, indexing, or authorization, and SHALL NOT expose a runtime search path.

#### Scenario: A saved search is created from a name and criteria

- **WHEN** a saved search is created with a valid name and a valid search criteria definition
- **THEN** the aggregate SHALL be created carrying a generated identity, that name, that criteria, and (optionally) a description

#### Scenario: A saved search performs no execution or storage

- **WHEN** a saved search is created or modified
- **THEN** it SHALL NOT execute, match, score, rank, persist, index, or expose anything; it SHALL only hold the validated definition

### Requirement: Saved Search has a strongly-typed identity

A `SavedSearch` SHALL have a strongly-typed identity (`SavedSearchId`) following the project's strongly-typed-id convention over a `Guid`. The identity SHALL be generated for a new saved search and SHALL distinguish one saved search from another regardless of equal attribute values.

#### Scenario: New saved searches receive distinct identities

- **WHEN** two saved searches are created
- **THEN** each SHALL receive its own distinct identity, even when their name, description, and criteria are equal

#### Scenario: Identity is stable across modification

- **WHEN** a saved search is renamed, its criteria are revised, or its description is changed
- **THEN** its identity SHALL remain unchanged

### Requirement: Saved Search contains a slice-023 SearchCriteria

A `SavedSearch` SHALL contain a `SearchCriteria` definition (the slice-023 structured criteria model) by composition. The aggregate SHALL reuse the existing criteria model rather than re-modeling filters, and SHALL NOT add behavior to or modify the criteria model.

#### Scenario: The saved definition carries its criteria

- **WHEN** a saved search is created with a search criteria definition
- **THEN** the aggregate SHALL expose that same criteria definition as its contained criteria

#### Scenario: An empty / unconstrained criteria definition is allowed

- **WHEN** a saved search is created with an empty / unconstrained criteria definition (the "match all discoverable documents" intent)
- **THEN** the aggregate SHALL accept it as a valid saved definition and SHALL NOT treat empty criteria as malformed

### Requirement: Saved Search validates name and description at construction

A `SavedSearch` SHALL validate well-formedness at construction and report malformed input as a failed `Result` carrying a domain `Error` from a dedicated saved-search error catalog, rather than throwing for expected-invalid input. The name SHALL be required (non-empty, non-whitespace) and bounded in length; the description SHALL be optional, with whitespace-only treated as absent, and bounded in length when present. Validation SHALL assert structural well-formedness only and SHALL NOT verify that any referenced codes, types, identifiers, or versions exist, and SHALL NOT evaluate the criteria.

#### Scenario: A missing or blank name is rejected

- **WHEN** a saved search is constructed with a null, empty, or whitespace-only name
- **THEN** construction SHALL return a failed `Result` with a domain `Error` and SHALL NOT produce a saved search

#### Scenario: An over-long name or description is rejected

- **WHEN** a saved search is constructed with a name or description that exceeds its allowed maximum length
- **THEN** construction SHALL return a failed `Result` with a domain `Error` and SHALL NOT produce a saved search

#### Scenario: A blank description is treated as absent

- **WHEN** a saved search is constructed with a whitespace-only description
- **THEN** the aggregate SHALL be created with no description (absent) rather than rejected

#### Scenario: Validation does not perform existence checks or evaluation

- **WHEN** a saved search is constructed
- **THEN** validation SHALL check only structural well-formedness and SHALL NOT verify that referenced codes, types, identifiers, or versions exist, and SHALL NOT evaluate the criteria against any document

### Requirement: Saved Search supports invariant-guarded modification

A `SavedSearch` SHALL allow its definition to be modified only through invariant-guarded operations — renaming, revising the contained criteria, and changing the description — each enforcing the same well-formedness rules as construction and returning a `Result`. The aggregate SHALL NOT expose unguarded public setters, and a failed modification SHALL leave the aggregate unchanged.

#### Scenario: Renaming with a valid name succeeds

- **WHEN** a saved search is renamed to a valid name
- **THEN** the aggregate SHALL carry the new name and SHALL return a successful `Result`

#### Scenario: Renaming with an invalid name leaves the aggregate unchanged

- **WHEN** a saved search is renamed to a null, empty, whitespace-only, or over-long name
- **THEN** the operation SHALL return a failed `Result` and the aggregate SHALL retain its previous name

#### Scenario: Revising the criteria replaces the contained definition

- **WHEN** a saved search's criteria are revised to another valid criteria definition (including the empty / unconstrained form)
- **THEN** the aggregate SHALL carry the new criteria and SHALL return a successful `Result`

#### Scenario: Changing the description re-applies the description rules

- **WHEN** a saved search's description is changed
- **THEN** the new description SHALL be validated and normalized by the same rules as construction (optional, whitespace-only treated as absent, bounded length), returning a `Result`

### Requirement: Saved Search defers persistence, runtime, events, ownership, and matching concerns

The `SavedSearch` aggregate SHALL remain free of persistence, runtime, event, ownership, and matching concerns in this slice. It SHALL NOT carry created/updated audit timestamps, SHALL NOT depend on a clock, SHALL NOT emit domain events, and SHALL NOT carry owner/tenant/user, sharing, scheduling, or permission data, nor evaluate documents. These concerns SHALL be deferred to later, explicitly-scoped slices (Security/Wave 5 for ownership/authorization; a future persistence/runtime path for timestamps and domain events; the Optional/Deferred match policy for evaluation).

#### Scenario: No timestamps or domain events are emitted

- **WHEN** a saved search is created or modified
- **THEN** the aggregate SHALL NOT carry created/updated timestamps, SHALL NOT depend on a clock, and SHALL NOT emit any domain event; saved-search events are deferred until a persistence/runtime/dispatch consumer exists

#### Scenario: No ownership, tenant, or permission data is modeled

- **WHEN** a saved search is created
- **THEN** the aggregate SHALL NOT carry owner, tenant, creator, sharing, or permission data and SHALL NOT enforce authorization

#### Scenario: No result evaluation is performed

- **WHEN** a saved search holds a criteria definition
- **THEN** it SHALL NOT match, evaluate, score, or rank that criteria against any document; result evaluation is deferred to the Optional/Deferred match policy slice

### Requirement: Bounded-context isolation is preserved

This change SHALL preserve existing bounded-context isolation and add no new project references. The `AIX.Search` assembly SHALL continue to reference `AIX.SharedKernel` and its own passive `AIX.Search.Contracts` only, and SHALL NOT reference the `AIX.Documents` or `AIX.Metadata` domain projects, nor `AIX.Documents.Contracts` / `AIX.Metadata.Contracts`. The `SavedSearch` aggregate SHALL NOT reference, embed, or add behavior to `AIX.Search.Contracts` / `SearchDocument`, and SHALL NOT modify the slice-023 criteria model or the slice-024 projection builder. `AIX.Search.Contracts` / `SearchDocument` SHALL remain passive and unchanged; `AIX.Documents` production SHALL NOT reference `AIX.Metadata`; and `AIX.Documents.Contracts` SHALL remain passive and SHALL NOT be reverse-coupled.

#### Scenario: Search references only SharedKernel and its own contracts

- **WHEN** the `AIX.Search` project is built
- **THEN** it SHALL reference `AIX.SharedKernel` and `AIX.Search.Contracts` only, and SHALL NOT reference `AIX.Documents`, `AIX.Documents.Contracts`, `AIX.Metadata`, or `AIX.Metadata.Contracts`

#### Scenario: The aggregate does not couple to the projection contract

- **WHEN** this change is implemented
- **THEN** the `SavedSearch` aggregate SHALL NOT reference, embed, or add behavior to `SearchDocument` / `AIX.Search.Contracts`, and the criteria model and projection builder SHALL be unchanged

#### Scenario: Contracts remain passive and not reverse-coupled

- **WHEN** this change is implemented
- **THEN** `AIX.Search.Contracts` SHALL remain a passive, data-only projection contract with `SearchDocument` unchanged, `AIX.Documents.Contracts` SHALL remain passive and gain no reference to `AIX.Search`, and `AIX.Documents` production SHALL NOT reference `AIX.Metadata`
