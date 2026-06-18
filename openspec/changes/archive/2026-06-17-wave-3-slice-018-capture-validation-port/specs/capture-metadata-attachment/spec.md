## REMOVED Requirements

### Requirement: No schema validation in attachment slice

**Reason**: Slice 018 introduces version-scoped validation via `ICaptureMetadataValidator` before metadata is stored. The temporary slice-017 bypass is superseded.

**Migration**: `SetCapturedMetadata` now requires an `ICaptureMetadataValidator` parameter. Callers must supply a validator; invalid payloads are rejected without mutation.

## MODIFIED Requirements

### Requirement: Document holds captured metadata in Draft

A Document in Draft state SHALL hold the captured metadata payload associated with its bound `DocumentTypeVersionId` after the payload passes version-scoped validation. The payload SHALL be replaceable while the document remains in Draft.

#### Scenario: Attach metadata to draft document

- **WHEN** a Draft document receives a captured metadata payload via `SetCapturedMetadata` that passes validation
- **THEN** the document SHALL expose the current payload through `CapturedMetadata`

#### Scenario: Replace metadata on draft document

- **WHEN** a Draft document already has captured metadata and receives a new captured payload via `SetCapturedMetadata` that passes validation
- **THEN** the document SHALL replace the prior payload with the new payload

#### Scenario: Document starts without metadata

- **WHEN** a document is created via `Create`
- **THEN** `CapturedMetadata` SHALL be null until explicitly set with a valid payload
