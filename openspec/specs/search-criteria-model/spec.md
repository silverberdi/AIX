# Search Criteria Model

## Purpose

The `AIX.Search` bounded context provides a structured search criteria model composed of pure domain value objects that express which completed documents a caller is looking for. The model is defined in the `AIX.Search` domain assembly (referencing `AIX.SharedKernel` only), is independent of query execution, and performs no matching, scoring, ranking, or persistence. It expresses query intent over the facets exposed by the `SearchDocument` projection without coupling to the projection contract, preserving existing bounded-context isolation.

## Requirements

### Requirement: Structured search criteria model

The `AIX.Search` bounded context SHALL provide a structured search criteria model composed of pure domain value objects that express which completed documents a caller is looking for. The model SHALL be defined in the `AIX.Search` domain assembly (referencing `AIX.SharedKernel` only), SHALL be independent of query execution, and SHALL NOT perform matching, scoring, ranking, or persistence.

#### Scenario: Criteria model resides in the Search domain

- **WHEN** structured search criteria are modeled
- **THEN** the criteria value objects SHALL reside in the `AIX.Search` domain assembly rather than in `AIX.Search.Contracts`, `AIX.Documents`, or `AIX.Metadata`

#### Scenario: Criteria are independent of execution

- **WHEN** the search criteria model is defined
- **THEN** it SHALL express only the query intent and SHALL NOT execute, match, score, rank, or persist anything

### Requirement: Criteria cover the discoverable document facets

The criteria model SHALL be able to express filters over each facet that the `SearchDocument` projection exposes: document identity, document type identity, document type version identity, document lifecycle state, standalone keyword values, and grouped keyword values. Each facet filter SHALL use contract-level primitives (`Guid`, `string`) consistent with the corresponding `SearchDocument` field.

#### Scenario: Filter by document identity

- **WHEN** a caller constrains a search to one or more specific documents
- **THEN** the model SHALL provide a criterion expressing a filter over document identity

#### Scenario: Filter by document type identity

- **WHEN** a caller constrains a search to a document type
- **THEN** the model SHALL provide a criterion expressing a filter over document type identity

#### Scenario: Filter by document type version identity

- **WHEN** a caller constrains a search to a bound document type version
- **THEN** the model SHALL provide a criterion expressing a filter over document type version identity

#### Scenario: Filter by lifecycle state

- **WHEN** a caller constrains a search to a discoverable lifecycle state (e.g. `Completed`)
- **THEN** the model SHALL provide a criterion expressing a filter over document state

#### Scenario: Filter by standalone keyword value

- **WHEN** a caller constrains a search by a standalone keyword value
- **THEN** the model SHALL provide a criterion expressing a filter over a keyword code and its expected value

#### Scenario: Filter by grouped keyword value

- **WHEN** a caller constrains a search by a grouped keyword value
- **THEN** the model SHALL provide a criterion expressing a filter over a group code, a keyword code, and its expected value

### Requirement: Criteria composition and unconstrained form

The model SHALL provide a criteria root value object that composes already-valid facet criteria into a single structured query intent, interpreted as a conjunction (logical AND) of the supplied filters. The root SHALL deduplicate equivalent criteria and SHALL support a well-defined empty / unconstrained form that represents "no filters" without being treated as malformed. The root SHALL NOT re-aggregate child-criterion validation; child criteria are validated at their own factories.

#### Scenario: Compose and deduplicate valid criteria

- **WHEN** valid facet criteria are supplied to the criteria root
- **THEN** the root SHALL compose them, deduplicate equivalent criteria, and expose the combined structured intent as a conjunction (all supplied filters apply together)

#### Scenario: Represent unconstrained criteria

- **WHEN** a caller supplies no filters
- **THEN** the criteria root SHALL be constructible as a valid empty / unconstrained criteria set rather than failing validation

### Requirement: Malformed criteria are rejected at the criterion factory

Constructing an individual criterion SHALL validate well-formedness and SHALL report malformed input as a failed `Result` carrying a domain `Error`, rather than throwing for expected-invalid input. Validation SHALL check only well-formedness and SHALL NOT evaluate criteria against any document or verify that referenced codes, types, or versions exist. Validation of child criteria SHALL occur at their own factories; the criteria root composes already-valid criteria and SHALL NOT re-aggregate child validation errors.

#### Scenario: Reject empty or whitespace keyword or group codes

- **WHEN** a keyword-value or grouped-keyword-value criterion is constructed with a null, empty, or whitespace keyword code or group code
- **THEN** construction SHALL return a failed `Result` with a domain `Error` and SHALL NOT produce a criterion

#### Scenario: Reject empty identity or membership sets

- **WHEN** an identity or value criterion is constructed with no identifiers or values (an empty set) or with an empty/`Guid.Empty` identifier
- **THEN** construction SHALL return a failed `Result` with a domain `Error`

#### Scenario: Validation does not perform matching or existence checks

- **WHEN** a criterion or criteria root is validated
- **THEN** validation SHALL assert only structural well-formedness and SHALL NOT evaluate the criteria against any `SearchDocument` or verify that referenced codes, types, or versions exist

### Requirement: Criteria are immutable and compatible with the projection without coupling

The criteria value objects SHALL be immutable after construction (read-only members, defensive copies of input collections) and SHALL be shape-compatible with the `SearchDocument` projection. The criteria model SHALL NOT reference, embed, or extend `AIX.Search.Contracts` / `SearchDocument`, and SHALL NOT add behavior to `SearchDocument`.

#### Scenario: Criteria are immutable after construction

- **WHEN** a caller constructs a criterion or criteria root from input collections
- **THEN** subsequent mutation of the caller's input collections SHALL NOT change the constructed value's exposed values

#### Scenario: Criteria do not couple to the projection contract

- **WHEN** the criteria model is built
- **THEN** it SHALL NOT reference, embed, or extend `AIX.Search.Contracts` / `SearchDocument`, and `SearchDocument` SHALL remain a passive, behavior-free projection

### Requirement: Bounded-context isolation is preserved

This change SHALL preserve existing bounded-context isolation. `AIX.Search` SHALL reference `AIX.SharedKernel` and its own passive `AIX.Search.Contracts` project only, and SHALL NOT reference the `AIX.Documents` or `AIX.Metadata` domain projects nor `AIX.Documents.Contracts` / `AIX.Metadata.Contracts`; `AIX.Search.Contracts` SHALL remain passive; and `AIX.Documents.Contracts` SHALL remain passive and SHALL NOT be reverse-coupled. The criteria value objects themselves SHALL remain decoupled from `SearchDocument` (they do not reference, embed, or extend it).

#### Scenario: Search references SharedKernel and its own contracts only

- **WHEN** the `AIX.Search` project is built
- **THEN** it SHALL reference `AIX.SharedKernel` and `AIX.Search.Contracts` only, and SHALL NOT reference the `AIX.Documents` or `AIX.Metadata` domain projects nor `AIX.Documents.Contracts` / `AIX.Metadata.Contracts`

#### Scenario: Contracts remain passive and not reverse-coupled

- **WHEN** this change is implemented
- **THEN** `AIX.Search.Contracts` SHALL remain a passive projection contract and `AIX.Documents.Contracts` SHALL remain a passive contracts surface that gains no reference to `AIX.Search`
