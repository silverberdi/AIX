## 1. Validation port and result type

- [x] 1.1 Add `ICaptureMetadataValidator` interface in `AIX.Documents.Domain` — `Validate(DocumentTypeId, DocumentTypeVersionId, CapturedMetadataPayload)` returning `CaptureValidationResult`
- [x] 1.2 Add `CaptureMetadataSetResult` in `AIX.Documents.Domain` with `Success()`, `ValidationFailure(CaptureValidationResult)`, and `DomainFailure(Error)` factory methods

## 2. Document aggregate validation gate

- [x] 2.1 Update `SetCapturedMetadata` signature to accept `ICaptureMetadataValidator validator` and return `CaptureMetadataSetResult`
- [x] 2.2 Enforce Complete guard before validation — return `DomainFailure(DocumentErrors.CannotModifyWhenComplete)` without calling validator
- [x] 2.3 Call validator with document's `DocumentTypeId` and `DocumentTypeVersionId`; on validation failure return `ValidationFailure` without mutating `_capturedMetadata` or emitting events
- [x] 2.4 On validation success, preserve slice-017 behavior: map to `DocumentCapturedMetadata`, replace state, emit `DocumentMetadataCaptured`, return `Success()`

## 3. Test infrastructure

- [x] 3.1 Add `AIX.Metadata` project reference to `backend/tests/AIX.Documents.Tests/AIX.Documents.Tests.csproj`
- [x] 3.2 Add `AlwaysValidCaptureMetadataValidator` stub in `AIX.Documents.Tests` for slice-017 regression scenarios
- [x] 3.3 Add `MetadataDelegatingCaptureMetadataValidator` in `AIX.Documents.Tests` — map `CapturedMetadataPayload` → `VersionMetadataPayload`, delegate to `DocumentType.ValidateMetadataAgainstVersion`, map `SchemaValidationResult` → `CaptureValidationResult` preserving error order
- [x] 3.4 Add test fixture helpers (`CaptureValidationContext`) to build `DocumentType` + `KeywordRegistry` + version with fields/groups for validation scenarios

## 4. Update existing capture metadata tests

- [x] 4.1 Update all slice-017 tests in `CaptureDocumentMetadataTests.cs` to pass `AlwaysValidCaptureMetadataValidator` and assert on `CaptureMetadataSetResult`
- [x] 4.2 Ensure `complete_document_rejects_metadata_update` still fails with `CannotModifyWhenComplete` before validation is invoked

## 5. Validation behavior tests (`AIX.Documents.Tests`)

- [x] 5.1 `valid_metadata_passes_validation_and_is_stored`
- [x] 5.2 `invalid_metadata_rejected_and_not_stored`
- [x] 5.3 `fails_unknown_metadata_key`
- [x] 5.4 `rejects_hidden_field_on_capture`
- [x] 5.5 `fails_missing_required_field`
- [x] 5.6 `fails_missing_required_group_instance`
- [x] 5.7 `fails_invalid_keyword_value`
- [x] 5.8 `returns_multiple_validation_errors_when_applicable`
- [x] 5.9 `complete_document_still_rejects_metadata_regardless_of_validation`

## 6. Verification and handoff

- [x] 6.1 Build verified — `dotnet build` of `AIX.Documents.Tests` + dependencies completed with **0 errors** (pre-existing `AIX.Metadata` CS8629 warnings only); no `AIX.Documents` → `AIX.Metadata` production reference (test-only); `AIX.Documents.Contracts` unchanged. Full `dotnet test AIX.sln` intentionally **not run inside Cursor** per execution rule — run locally to confirm regression.
- [x] 6.2 Update `ai/backlog/mvp/index.md`, `ai/context/memory.md`, and `ai/context/current-state.md` for slice-018 completion
- [x] 6.3 Point `ai/tasks/current-task.md` at slice-019
