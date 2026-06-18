# Capture Completion Rules

## Purpose

Defines the MVP rules that determine whether a Draft document is ready to complete. Completion readiness is a pure, persistence-free Documents-owned policy that evaluates captured metadata validity (via the centralized `ICaptureMetadataValidator` port) and primary file attachment, returning a deterministic readiness outcome without changing the document's `Complete` behavior.

## Requirements

### Requirement: Completion readiness evaluates capture correctness

The system SHALL evaluate whether a Draft document is ready to complete based on MVP capture rules, without changing the document's `Complete` behavior. At minimum, readiness SHALL require captured metadata that is present and passes version-scoped validation against the bound `DocumentTypeVersionId`, and a primary file attached. Evaluation SHALL be exposed through a Documents-owned readiness policy that returns a deterministic readiness outcome (ready, or not-ready with one or more reasons).

#### Scenario: Ready when metadata valid and primary file attached

- **WHEN** a Draft document has captured metadata that passes version-scoped validation and a primary file attached
- **THEN** completion readiness SHALL indicate the document is ready and SHALL carry no not-ready reasons

#### Scenario: Not ready when metadata missing

- **WHEN** a Draft document has no captured metadata
- **THEN** completion readiness SHALL indicate the document is not ready with a deterministic metadata-required reason

#### Scenario: Not ready when metadata invalid

- **WHEN** a Draft document has captured metadata that fails version-scoped validation via the injected validator
- **THEN** completion readiness SHALL indicate the document is not ready with a deterministic metadata-invalid reason

#### Scenario: Not ready when primary file missing

- **WHEN** a Draft document has valid captured metadata but no primary file attached
- **THEN** completion readiness SHALL indicate the document is not ready with a deterministic primary-file-required reason

#### Scenario: Not ready when only supporting files are attached

- **WHEN** a Draft document has valid captured metadata and only supporting files attached
- **THEN** completion readiness SHALL indicate the document is not ready with a deterministic primary-file-required reason

#### Scenario: Not ready when no files are attached

- **WHEN** a Draft document has valid captured metadata and no files attached
- **THEN** completion readiness SHALL indicate the document is not ready with a deterministic primary-file-required reason

### Requirement: Completion readiness is pure and persistence-free

Completion readiness evaluation SHALL operate solely on in-memory aggregate state and the injected validation collaborator. It SHALL NOT mutate document state, attach files, change captured metadata, emit domain events, or require databases, repositories, or HTTP APIs.

#### Scenario: Readiness evaluation does not mutate document state

- **WHEN** completion readiness is evaluated for a document in any input combination
- **THEN** the document's state, captured metadata, attached files, and recorded domain events SHALL be unchanged by the evaluation

#### Scenario: Readiness evaluated in unit tests

- **WHEN** completion readiness is tested
- **THEN** tests SHALL construct document, metadata, and file state in memory with an injected validator and assert readiness outcomes without persistence

### Requirement: Completion readiness reuses centralized validation through the port

Completion readiness SHALL determine metadata validity through the `ICaptureMetadataValidator` port established in slice 018. Documents SHALL NOT reimplement keyword parsing or value rule logic, and SHALL NOT add a production project reference from `AIX.Documents` to `AIX.Metadata.Domain`.

#### Scenario: Metadata validity check delegates to the validator port

- **WHEN** readiness evaluates whether captured metadata is valid
- **THEN** it SHALL call `ICaptureMetadataValidator.Validate` with the document's `DocumentTypeId`, `DocumentTypeVersionId`, and the captured payload, and treat an invalid result as a not-ready reason

#### Scenario: Documents does not reference Metadata domain for readiness

- **WHEN** the `AIX.Documents` production assembly is inspected after slice 019
- **THEN** it SHALL NOT reference `AIX.Metadata`, and readiness validity SHALL be reached only through the injected port
