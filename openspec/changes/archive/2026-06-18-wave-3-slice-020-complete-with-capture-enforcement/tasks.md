## 1. Enforce readiness in `Document.Complete`

- [x] 1.1 Change `Document.Complete` signature to `Complete(ICaptureMetadataValidator validator, IClock clock)`; null-check `validator` and `clock`
- [x] 1.2 Keep the `AlreadyComplete` guard first: if `State == DocumentState.Complete` return `Result.Failure(DocumentErrors.AlreadyComplete)` without invoking the validator or evaluating readiness
- [x] 1.3 Call `DocumentCaptureReadiness.Evaluate(this, validator)`; if `!IsReady` return `Result.Failure(readiness.Reasons[0])` with no state change and no `DocumentCompleted` event
- [x] 1.4 On ready: set `State = DocumentState.Complete` and add the `DocumentCompleted` event, then return `Result.Success()` (unchanged success behavior)
- [x] 1.5 Confirm `DocumentCaptureReadiness`, `CaptureReadinessResult`, `DocumentErrors` (`MetadataRequired` / `MetadataInvalid` / `PrimaryFileRequired`), `AttachFile`, and `SetCapturedMetadata` are unchanged (reuse only)

## 2. Update existing `Complete` call sites / test helpers

- [x] 2.1 `CompleteDocumentTests`: update the create/complete helpers to build a capture-ready document (valid metadata + primary file via `CaptureValidationContext`) and pass a validator to `Complete`; keep existing assertions (`draft_can_transition_to_complete`, `completing_already_complete_document_fails`, `complete_emits_document_completed_event`, `complete_preserves_prior_domain_events`, `complete_document_remains_complete_after_failed_transition`) green
- [x] 2.2 `AttachDocumentFileTests.CreateCompleteDocument`: make the document capture-ready (metadata + primary file) and pass a validator before `Complete`
- [x] 2.3 `CaptureDocumentMetadataTests` (`complete_document_rejects_metadata_update`, `complete_document_file_rules_still_enforced`): attach a primary file and pass a validator so `Complete` still succeeds, preserving the post-Complete immutability assertions
- [x] 2.4 `CaptureMetadataValidationTests` (`complete_document_still_rejects_metadata_regardless_of_validation`): attach a primary file and pass a validator so `Complete` still succeeds
- [x] 2.5 Reuse `CaptureValidationContext` / `MetadataDelegatingCaptureMetadataValidator` / `AlwaysValidCaptureMetadataValidator`; no new project references

## 3. Completion-enforcement behavior tests (`AIX.Documents.Tests`)

- [x] 3.1 `complete_succeeds_when_capture_ready` — ready document transitions Draft → Complete and `Complete` returns success
- [x] 3.2 `complete_emits_completed_event_when_capture_ready` — successful complete records `DocumentCompleted` and preserves prior domain events
- [x] 3.3 `complete_fails_when_metadata_missing` — fails with `DocumentErrors.MetadataRequired`
- [x] 3.4 `complete_fails_when_metadata_invalid` — with a rejecting validator, fails with `DocumentErrors.MetadataInvalid`
- [x] 3.5 `complete_fails_when_primary_file_missing` — valid metadata, no primary file → fails with `DocumentErrors.PrimaryFileRequired`
- [x] 3.6 `complete_fails_when_only_supporting_files` — valid metadata + supporting file only → fails with `DocumentErrors.PrimaryFileRequired`
- [x] 3.7 `failed_complete_emits_no_completed_event` — a not-ready complete records no `DocumentCompleted` event
- [x] 3.8 `failed_complete_preserves_draft_state` — a not-ready complete leaves `State == Draft`
- [x] 3.9 `complete_fails_when_already_complete` — re-completing a capture-ready completed document fails with `DocumentErrors.AlreadyComplete` (validator not required to evaluate readiness again)
- [x] 3.10 `complete_document_rejects_metadata_and_file_changes` — after a successful enforced complete, `SetCapturedMetadata` and `AttachFile` fail with `DocumentErrors.CannotModifyWhenComplete`

## 4. Verification and handoff

- [x] 4.1 Build `AIX.Documents` + `AIX.Documents.Tests`; confirm no `AIX.Documents` → `AIX.Metadata` production reference and `AIX.Documents.Contracts` unchanged. Run full `dotnet restore AIX.sln && dotnet build AIX.sln && dotnet test AIX.sln` locally (do not run tests during the proposal phase; do not use `dotnet test ... --verbosity quiet | tail`)
- [x] 4.2 Update `ai/backlog/mvp/index.md`, `ai/context/memory.md`, and `ai/context/current-state.md` for slice-020 completion
- [x] 4.3 Point `ai/tasks/current-task.md` at slice-021 (optional, last-priority) or the Wave 3 Domain Review if 021 is deferred
