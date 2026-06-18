## ADDED Requirements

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
