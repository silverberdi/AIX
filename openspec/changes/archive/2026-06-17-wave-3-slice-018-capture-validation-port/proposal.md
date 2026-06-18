## Why

Slice 017 stores captured metadata on Draft documents without schema checks, so invalid payloads can be persisted against a bound `DocumentTypeVersionId`. Wave 3 Capture MVP requires version-scoped validation before metadata is stored, reusing Wave 2 Metadata rules without coupling `AIX.Documents` to `AIX.Metadata.Domain`.

## What Changes

- Introduce `ICaptureMetadataValidator` behavioral port in `AIX.Documents.Domain` (not in `AIX.Documents.Contracts`).
- Gate `Document.SetCapturedMetadata` — validate via injected port before storing; reject invalid payloads without mutating existing metadata or emitting events.
- **BREAKING:** `SetCapturedMetadata` signature gains `ICaptureMetadataValidator` parameter and returns `CaptureMetadataSetResult` (supports multiple validation errors; preserves `DocumentErrors.CannotModifyWhenComplete` for Complete documents).
- Add test adapter in `AIX.Documents.Tests` that delegates to `DocumentType.ValidateMetadataAgainstVersion` / `VersionSchemaValidator`, mapping `SchemaValidationResult` → `CaptureValidationResult`.
- Add `AlwaysValidCaptureMetadataValidator` test stub for slice-017 regression scenarios.
- Update existing capture metadata tests to pass a validator.

**Out of scope for this change:** completion readiness (slice 019), `Complete()` enforcement (slice 020), DI registration, production Metadata adapter in `AIX.Documents`, persistence, APIs, MediatR, UI, multi-tenancy, storage, OCR, search, retention, workflows. No changes to `AIX.Documents.Contracts` or `AIX.Metadata` unless a justified bugfix.

## Capabilities

### New Capabilities

- `capture-metadata-validation`: Version-scoped validation gate on metadata capture via `ICaptureMetadataValidator`; centralized Metadata rules; invalid payloads rejected without mutation.

### Modified Capabilities

- `capture-metadata-attachment`: Remove slice-017 no-validation requirement; successful capture now requires passing schema validation through the port.

## Impact

| Area | Impact |
|------|--------|
| **Projects** | `AIX.Documents` (Domain — port, result type, aggregate gate), `AIX.Documents.Tests` (adapters, validation scenarios, updated slice-017 tests) |
| **New test dependency** | `AIX.Documents.Tests` → `AIX.Metadata` (test adapter only) |
| **Forbidden** | `AIX.Documents` → `AIX.Metadata` (no production domain reference) |
| **Unchanged** | `AIX.Documents.Contracts`, `AIX.Metadata` validation core, `Create` / `AttachFile` / `Complete` semantics |
| **Future slices** | 019 readiness and 020 `Complete()` enforcement build on validated metadata |

**Validation:** `cd backend && dotnet restore AIX.sln && dotnet build AIX.sln && dotnet test AIX.sln`
