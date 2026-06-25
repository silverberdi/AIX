# Search Projection Builder

## Purpose

The `AIX.Search` bounded context provides a pure, deterministic projection builder that maps an already-available, already-completed document's data into an `AIX.Search.Contracts.SearchDocument`. The builder consumes a Search-owned input model built from contract-level primitives, performs no I/O, persistence, indexing, query execution, matching, scoring, or ranking, and does not mutate its inputs. It preserves existing bounded-context isolation by taking no production reference to the `AIX.Documents` or `AIX.Metadata` bounded contexts (domain or contracts); cross-context input acquisition is a test-only concern.

## Requirements

### Requirement: Pure search projection builder

The `AIX.Search` bounded context SHALL provide a pure, deterministic projection builder that maps an already-available, already-completed document's data into an `AIX.Search.Contracts.SearchDocument`. The builder SHALL reside in the `AIX.Search` assembly, SHALL NOT perform I/O, persistence, indexing, query execution, matching, scoring, or ranking, and SHALL NOT mutate its inputs. Given identical input, the builder SHALL always produce an equal `SearchDocument`.

#### Scenario: Builder produces a SearchDocument projection

- **WHEN** the builder is given an already-valid projection input for a completed document
- **THEN** it SHALL produce an `AIX.Search.Contracts.SearchDocument` carrying that document's projected data

#### Scenario: Builder is pure and deterministic

- **WHEN** the builder is invoked twice with equal input
- **THEN** it SHALL produce equal `SearchDocument` projections and SHALL NOT mutate the supplied input

#### Scenario: Builder performs no execution or storage

- **WHEN** the builder maps an input into a projection
- **THEN** it SHALL NOT execute, match, score, rank, persist, or index anything; it SHALL only construct the projection

### Requirement: Builder consumes a Search-owned input model

The builder SHALL consume its inputs through a Search-owned input model (an immutable value object using contract-level primitives), and SHALL NOT take a production reference to the `AIX.Documents` or `AIX.Metadata` domain projects, nor to `AIX.Documents.Contracts` / `AIX.Metadata.Contracts`. The input model SHALL be shape-compatible with the captured-metadata and schema-identity contracts so that an adapter can populate it without coupling the builder to those bounded contexts. A test-only adapter MAY use the passive `AIX.Documents.Contracts` / `AIX.Metadata.Contracts` contracts, but only in tests and never the `AIX.Documents` / `AIX.Metadata` domain projects.

#### Scenario: Inputs flow through a Search-owned abstraction

- **WHEN** the builder is invoked
- **THEN** it SHALL accept a Search-owned input value object rather than `AIX.Documents` / `AIX.Metadata` domain or contract types

#### Scenario: Cross-bounded-context input acquisition stays test-only

- **WHEN** the builder is exercised against data shaped like `AIX.Documents.Contracts` and `AIX.Metadata.Contracts`
- **THEN** that data SHALL be mapped into the Search-owned input by a **test-only** adapter that may reference the passive `AIX.Documents.Contracts` / `AIX.Metadata.Contracts` contracts only in tests, and no production reference from `AIX.Search` to those bounded contexts (domain or contracts) SHALL be introduced

### Requirement: Projection mapping rules

The builder SHALL map input data into the `SearchDocument` projection as a faithful structural copy. Document identity, document type identity, and document type version identity SHALL map straight through to the corresponding required projection fields, and the document lifecycle state SHALL map straight through. Standalone keyword values SHALL map into `SearchDocument.StandaloneValues` keyed by keyword code, and grouped keyword values SHALL map into `SearchDocument.GroupValues` as group instances, each carrying a group code, an optional instance key, and keyword-code-keyed values. The builder SHALL preserve the input order of group instances and SHALL NOT merge, deduplicate, normalize, or reorder them.

#### Scenario: Identities and state map straight through

- **WHEN** the builder maps an input with document identity, document type identity, document type version identity, and lifecycle state
- **THEN** the resulting projection SHALL carry those values unchanged in the corresponding fields

#### Scenario: Standalone keyword values map by keyword code

- **WHEN** the input carries standalone captured keyword values
- **THEN** the projection's `StandaloneValues` SHALL contain those values keyed by keyword code, preserving null values

#### Scenario: Grouped keyword values map as ordered group instances

- **WHEN** the input carries repeatable grouped captured keyword values
- **THEN** the projection's `GroupValues` SHALL contain one group instance per input instance (group code, optional instance key, keyword-code-keyed values), preserving input order and without merging or deduplicating instances

### Requirement: Optional schema descriptors are passed through, not required

The builder SHALL treat document type code, version number, and schema binding key as optional descriptors. When the input supplies them, the builder SHALL map them into the corresponding optional projection fields; when the input omits them, the builder SHALL leave those projection fields absent (null) and SHALL NOT treat the omission as an error. Only document identity, document type identity, document type version identity, and lifecycle state SHALL be required.

#### Scenario: Optional descriptors mapped when present

- **WHEN** the input supplies document type code, version number, or schema binding key
- **THEN** the projection SHALL carry those optional descriptors

#### Scenario: Missing optional descriptors are not errors

- **WHEN** the input omits one or more optional descriptors
- **THEN** the builder SHALL still produce a projection, leaving the corresponding optional fields absent, without reporting an error

### Requirement: Input well-formedness is validated at the input factory; the builder is total

The Search-owned input model SHALL validate its own well-formedness at construction (required identities present and non-empty, lifecycle state non-empty and non-whitespace, defensive copies of input collections), reporting malformed input as a failed `Result` carrying a domain `Error` rather than throwing for expected-invalid input. The builder SHALL operate over an already-valid input and SHALL produce a `SearchDocument` without re-validating. Validation SHALL assert structural well-formedness only and SHALL NOT verify that referenced codes, types, or versions exist, and SHALL NOT evaluate the document against any criteria.

#### Scenario: Malformed input is rejected at construction

- **WHEN** a projection input is constructed missing a required identity (or with an empty/`Guid.Empty` identity) or with an empty/whitespace lifecycle state
- **THEN** construction SHALL return a failed `Result` with a domain `Error` and SHALL NOT produce an input value

#### Scenario: Builder does not re-validate or perform existence checks

- **WHEN** the builder maps an already-valid input
- **THEN** it SHALL produce a projection without re-validating, and SHALL NOT verify that codes, types, or versions exist or evaluate the document against any criteria

### Requirement: Completed-only is a caller precondition

The builder SHALL treat document completion as a precondition established by the caller (upstream of `AIX.Search`) and SHALL NOT re-derive completion or interpret another bounded context's lifecycle vocabulary. The builder SHALL map the supplied lifecycle state through without special-casing any particular state literal.

#### Scenario: Lifecycle state is mapped without semantic interpretation

- **WHEN** the builder maps an input whose lifecycle state indicates a completed/discoverable document
- **THEN** it SHALL carry that state through to the projection without hard-coding or interpreting a specific lifecycle-state literal

### Requirement: Bounded-context isolation is preserved

This change SHALL preserve existing bounded-context isolation. The `AIX.Search` assembly MAY reference `AIX.SharedKernel` and its own passive `AIX.Search.Contracts` project, and SHALL NOT reference the `AIX.Documents` or `AIX.Metadata` domain projects, nor `AIX.Documents.Contracts` / `AIX.Metadata.Contracts`, in production. `AIX.Search.Contracts` / `SearchDocument` SHALL remain passive and unchanged; `AIX.Documents` production SHALL NOT reference `AIX.Metadata`; and `AIX.Documents.Contracts` SHALL remain passive and SHALL NOT be reverse-coupled.

#### Scenario: Search references only SharedKernel and its own contracts

- **WHEN** the `AIX.Search` project is built
- **THEN** it SHALL reference `AIX.SharedKernel` and `AIX.Search.Contracts` only, and SHALL NOT reference `AIX.Documents`, `AIX.Documents.Contracts`, `AIX.Metadata`, or `AIX.Metadata.Contracts`

#### Scenario: Projection contract stays passive and unchanged

- **WHEN** this change is implemented
- **THEN** `AIX.Search.Contracts` SHALL remain a passive, data-only projection contract with no behavioral ports, and `SearchDocument` SHALL be unchanged

#### Scenario: Documents contracts remain passive and not reverse-coupled

- **WHEN** this change is implemented
- **THEN** `AIX.Documents.Contracts` SHALL remain a passive contracts surface that gains no reference to `AIX.Search`, and `AIX.Documents` production SHALL NOT reference `AIX.Metadata`
