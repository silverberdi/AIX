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

### Requirement: Completion enforces capture readiness

The `Document.Complete` operation SHALL transition a Draft document to Complete only when the document is capture-ready according to the completion readiness policy (captured metadata present and version-valid, and a primary file attached). `Complete` SHALL evaluate readiness through the existing readiness policy and the `ICaptureMetadataValidator` port; it SHALL NOT introduce new readiness rules. When readiness fails, `Complete` SHALL return a deterministic domain failure carrying a not-ready reason, SHALL leave the document in Draft, and SHALL NOT emit `DocumentCompleted`.

#### Scenario: Complete succeeds when capture-ready

- **WHEN** a Draft document with version-valid captured metadata and an attached primary file is completed
- **THEN** the document SHALL transition to Complete, `Complete` SHALL return success, and a `DocumentCompleted` domain event SHALL be recorded while prior domain events are preserved

#### Scenario: Complete fails when metadata missing

- **WHEN** a Draft document with no captured metadata is completed
- **THEN** `Complete` SHALL fail with the `Documents.Capture.MetadataRequired` reason, the document SHALL remain Draft, and no `DocumentCompleted` event SHALL be recorded

#### Scenario: Complete fails when metadata invalid

- **WHEN** a Draft document whose captured metadata fails version-scoped validation via the injected validator is completed
- **THEN** `Complete` SHALL fail with the `Documents.Capture.MetadataInvalid` reason, the document SHALL remain Draft, and no `DocumentCompleted` event SHALL be recorded

#### Scenario: Complete fails when primary file missing

- **WHEN** a Draft document with valid captured metadata but no primary file attached is completed
- **THEN** `Complete` SHALL fail with the `Documents.Capture.PrimaryFileRequired` reason, the document SHALL remain Draft, and no `DocumentCompleted` event SHALL be recorded

#### Scenario: Complete fails when only supporting files are attached

- **WHEN** a Draft document with valid captured metadata and only supporting files attached is completed
- **THEN** `Complete` SHALL fail with the `Documents.Capture.PrimaryFileRequired` reason, the document SHALL remain Draft, and no `DocumentCompleted` event SHALL be recorded

#### Scenario: Failed complete does not emit completed event or change state

- **WHEN** a completion attempt fails because the document is not capture-ready
- **THEN** the document's state SHALL remain Draft and the recorded domain events SHALL NOT include a `DocumentCompleted` event from the failed attempt

### Requirement: Completion enforcement preserves existing completion guarantees

Enforcing capture readiness on completion SHALL NOT change the existing completion and immutability guarantees. An already-Complete document SHALL still be rejected without re-evaluating readiness, and a successfully completed document SHALL remain immutable to metadata and file changes.

#### Scenario: Already-complete document still rejected

- **WHEN** `Complete` is called on a document that is already Complete
- **THEN** the operation SHALL fail with `DocumentErrors.AlreadyComplete` without evaluating readiness or invoking the validator

#### Scenario: Completed document rejects metadata and file changes

- **WHEN** a document has been successfully completed under capture enforcement and a subsequent `SetCapturedMetadata` or `AttachFile` is attempted
- **THEN** each operation SHALL fail with `DocumentErrors.CannotModifyWhenComplete` and the document's captured metadata and files SHALL remain unchanged

### Requirement: Completion enforcement reuses centralized validation through the port

Completion enforcement SHALL reach metadata validity only through the `ICaptureMetadataValidator` port supplied to `Complete`. Documents SHALL NOT reimplement keyword parsing or value rule logic for completion, and SHALL NOT add a production project reference from `AIX.Documents` to `AIX.Metadata.Domain`.

#### Scenario: Complete validates metadata through the injected port

- **WHEN** `Complete` evaluates whether captured metadata is valid
- **THEN** it SHALL determine validity through the readiness policy's call to `ICaptureMetadataValidator.Validate` with the document's `DocumentTypeId`, `DocumentTypeVersionId`, and captured payload, treating an invalid result as a not-ready completion failure

#### Scenario: Documents does not reference Metadata domain for completion

- **WHEN** the `AIX.Documents` production assembly is inspected after slice 020
- **THEN** it SHALL NOT reference `AIX.Metadata`, and completion metadata validity SHALL be reached only through the injected port
