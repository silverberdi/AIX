# Capture Metadata Validation

## Purpose

Captured metadata payloads are validated against the document's bound `DocumentTypeVersionId` before being stored on the `Document` aggregate. Validation is centralized in Metadata and integrated into Documents through an explicit behavioral port (`ICaptureMetadataValidator`), enabling cross-bounded-context integration without a direct project reference.

## Requirements

### Requirement: Capture metadata is validated against bound version

Before a Draft document accepts a captured metadata payload, the system SHALL validate the payload against the document's bound `DocumentTypeVersionId` using the centralized version-scoped schema validation rules established in Wave 2.

#### Scenario: Valid payload is accepted

- **WHEN** a Draft document receives a metadata payload that passes version-scoped validation via `ICaptureMetadataValidator`
- **THEN** the metadata SHALL be stored on the document with the same replace semantics and event emission as slice 017

#### Scenario: Invalid payload is rejected

- **WHEN** a Draft document receives a metadata payload that fails version-scoped validation
- **THEN** the metadata SHALL NOT be stored, no `DocumentMetadataCaptured` event SHALL be emitted, and the operation SHALL return validation errors via `CaptureValidationResult`

#### Scenario: Invalid payload does not mutate existing metadata

- **WHEN** a Draft document already has captured metadata and receives a replacement payload that fails validation
- **THEN** the existing captured metadata SHALL remain unchanged

#### Scenario: Validation rejects unknown keys

- **WHEN** a payload contains keys not defined on the bound version composition
- **THEN** validation SHALL fail with a deterministic error

#### Scenario: Validation rejects hidden or deprecated fields on capture

- **WHEN** a payload provides values for hidden or deprecated fields on the capture path
- **THEN** validation SHALL fail with a deterministic error

#### Scenario: Validation rejects missing required standalone field

- **WHEN** a payload omits a required standalone field defined on the bound version composition
- **THEN** validation SHALL fail with a deterministic error

#### Scenario: Validation rejects missing required group instance

- **WHEN** a payload omits a required keyword group instance defined on the bound version composition
- **THEN** validation SHALL fail with a deterministic error

### Requirement: Validation ownership remains centralized

Keyword value rules SHALL be enforced through the existing `KeywordValidator` delegation path in Metadata. Documents SHALL NOT reimplement keyword parsing or value rule logic.

#### Scenario: Value rule failures delegate to keyword validator

- **WHEN** a payload contains an invalid keyword value for a defined field
- **THEN** validation SHALL fail using the same value rules as `VersionSchemaValidator`

#### Scenario: Multiple validation errors are returned

- **WHEN** a payload violates multiple schema rules in a single capture attempt
- **THEN** validation SHALL return all applicable errors in deterministic order within `CaptureValidationResult`

### Requirement: Validation port enables cross-bounded-context integration

Documents SHALL integrate validation through an explicit behavioral port (`ICaptureMetadataValidator`) in `AIX.Documents.Domain`, injected as a method parameter on `SetCapturedMetadata` — not through a direct project reference from `AIX.Documents` to `AIX.Metadata.Domain`. The port SHALL NOT be defined in `AIX.Documents.Contracts`.

#### Scenario: Validation port is defined in Documents domain

- **WHEN** slice 018 is implemented
- **THEN** `ICaptureMetadataValidator` SHALL be defined in `AIX.Documents.Domain`, accepting `DocumentTypeId`, `DocumentTypeVersionId`, and `CapturedMetadataPayload`, returning `CaptureValidationResult`

#### Scenario: Contracts project remains passive DTOs only

- **WHEN** slice 018 is implemented
- **THEN** `AIX.Documents.Contracts` SHALL contain only passive DTO/result types and SHALL NOT define `ICaptureMetadataValidator`

#### Scenario: Documents tests validate through adapter

- **WHEN** Documents behavior tests exercise metadata capture validation
- **THEN** they SHALL use a test adapter implementing the port that delegates to `DocumentType.ValidateMetadataAgainstVersion`

#### Scenario: Complete document rejects before validation

- **WHEN** a Complete document receives a metadata update via `SetCapturedMetadata`
- **THEN** the operation SHALL fail with `DocumentErrors.CannotModifyWhenComplete` without invoking the validation port
