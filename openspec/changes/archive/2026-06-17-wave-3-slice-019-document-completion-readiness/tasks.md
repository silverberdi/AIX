## 1. Readiness result and errors

- [x] 1.1 Add `CaptureReadinessResult` in `AIX.Documents.Domain` with `IsReady`, `IReadOnlyList<Error> Reasons`, and `Ready()` / `NotReady(params Error[])` factory methods (empty `Reasons` when ready)
- [x] 1.2 Add not-ready reason errors to `DocumentErrors`: `MetadataRequired` (`Documents.Capture.MetadataRequired`), `MetadataInvalid` (`Documents.Capture.MetadataInvalid`), `PrimaryFileRequired` (`Documents.Capture.PrimaryFileRequired`)

## 2. Readiness policy

- [x] 2.1 Add static `DocumentCaptureReadiness` policy in `AIX.Documents.Domain` with `Evaluate(Document document, ICaptureMetadataValidator validator)` returning `CaptureReadinessResult`
- [x] 2.2 Null-check `document` and `validator`
- [x] 2.3 If `document.CapturedMetadata is null` → add `MetadataRequired` and skip the validity check
- [x] 2.4 Else reconstruct a `CapturedMetadataPayload` from `CapturedMetadata` (standalone values + group instances) and call `validator.Validate(DocumentTypeId, DocumentTypeVersionId, payload)`; if `!IsValid` → add `MetadataInvalid`
- [x] 2.5 If no file has `Role == DocumentFileRole.Primary` → add `PrimaryFileRequired`
- [x] 2.6 Return `Ready()` when no reasons, else `NotReady(reasons)` with deterministic order (metadata reason before primary-file reason); ensure no state mutation and no events
- [x] 2.7 Confirm `Document.Complete` / `AttachFile` / `SetCapturedMetadata` are unchanged from the slice-018 baseline

## 3. Readiness behavior tests (`AIX.Documents.Tests`)

- [x] 3.1 `ready_when_valid_metadata_and_primary_file`
- [x] 3.2 `not_ready_when_metadata_missing`
- [x] 3.3 `not_ready_when_metadata_invalid`
- [x] 3.4 `not_ready_when_primary_file_missing`
- [x] 3.5 `not_ready_when_only_supporting_files`
- [x] 3.6 `not_ready_when_no_files`
- [x] 3.7 `readiness_does_not_mutate_document_state` (state, metadata, files, and recorded domain events unchanged after evaluation)
- [x] 3.8 Reuse `CaptureValidationContext`, `MetadataDelegatingCaptureMetadataValidator`, and `AlwaysValidCaptureMetadataValidator`; add a failing-validator path for the metadata-invalid scenario (no new project references)

## 4. Verification and handoff

- [x] 4.1 Build `AIX.Documents` + `AIX.Documents.Tests`; confirm no `AIX.Documents` → `AIX.Metadata` production reference and `AIX.Documents.Contracts` unchanged. Run full `dotnet restore AIX.sln && dotnet build AIX.sln && dotnet test AIX.sln` locally (do not run tests during the proposal phase; do not use `dotnet test ... --verbosity quiet | tail`)
- [x] 4.2 Update `ai/backlog/mvp/index.md`, `ai/context/memory.md`, and `ai/context/current-state.md` for slice-019 completion
- [x] 4.3 Point `ai/tasks/current-task.md` at slice-020
