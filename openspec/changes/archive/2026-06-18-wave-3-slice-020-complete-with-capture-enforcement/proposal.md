## Why

Slice 019 added a pure `DocumentCaptureReadiness.Evaluate(document, validator)` policy that reports whether a Draft document satisfies the MVP capture rules (captured metadata present and version-valid, plus a primary file attached) — but it deliberately left `Document.Complete` unchanged, so a document can still be completed today even when it is not capture-ready. Slice 020 closes that gap: completion becomes an enforced invariant that only succeeds when the slice-019 readiness policy passes. This turns "capture readiness" from an advisory query into the actual gate on the Draft → Complete transition, which is the core MVP capture guarantee (no document is marked Complete without valid metadata and a primary file).

## What Changes

- Make `Document.Complete` enforce capture readiness before transitioning Draft → Complete, by calling `DocumentCaptureReadiness.Evaluate(this, validator)` from slice 019.
- Change the `Complete` signature to accept the `ICaptureMetadataValidator` port (slice 018) so readiness can be evaluated: `Complete(ICaptureMetadataValidator validator, IClock clock)`.
- Behavior:
  - **Capture-ready Draft** → transitions to Complete and emits `DocumentCompleted` (unchanged success behavior).
  - **Not-ready Draft** → returns a deterministic failure carrying the readiness reason, **stays Draft**, and does **not** emit `DocumentCompleted`.
  - **Already Complete** → still fails with `DocumentErrors.AlreadyComplete` (guard runs before readiness; a Complete document is not re-evaluated and the validator is not invoked).
- Preserve all existing post-Complete guarantees: metadata and file mutations remain rejected with `DocumentErrors.CannotModifyWhenComplete`; prior domain events are preserved on a successful complete.
- Update existing `Complete` call sites and test helpers (`CompleteDocumentTests`, plus the complete-document setups in `AttachDocumentFileTests`, `CaptureDocumentMetadataTests`, `CaptureMetadataValidationTests`) so the documents they complete are made capture-ready and a validator is supplied.
- Add behavior tests for: successful completion when ready; failure when metadata missing; failure when metadata invalid; failure when primary file missing; failure when only supporting files attached; no `DocumentCompleted` event emitted on failure; Draft state preserved on failure; already-Complete still fails; post-Complete immutability preserved.

**Out of scope for this change:** changing the readiness rules beyond using the slice-019 policy; persistence, EF Core, repositories, HTTP APIs, MediatR, UI (Angular/PrimeNG/Avalon), multi-tenancy, storage providers, OCR, search, retention, workflows; file-requirement schema beyond the existing primary-file rule; modifying the `AIX.Metadata` validation core; modifying `AIX.Documents.Contracts` (unless a tiny justified gap is found); adding a production `AIX.Documents` → `AIX.Metadata` reference (validation stays behind the slice-018 port).

## Capabilities

### New Capabilities

- _(none)_

### Modified Capabilities

- `capture-completion-rules`: Adds the Complete-transition enforcement requirement that slice 019 deferred — `Document.Complete` now gates the Draft → Complete transition on the readiness policy (success only when capture-ready; deterministic failure with no state change and no `DocumentCompleted` event otherwise), while reusing the existing slice-019 readiness rules and slice-018 validator port unchanged.

## Impact

| Area | Impact |
|------|--------|
| **Projects** | `AIX.Documents` (Domain — `Document.Complete` enforces readiness; new signature takes `ICaptureMetadataValidator`), `AIX.Documents.Tests` (new completion-enforcement scenarios; updated complete-document test helpers across multiple files) |
| **Reused** | `DocumentCaptureReadiness.Evaluate` + `CaptureReadinessResult` (slice 019), `DocumentErrors.MetadataRequired` / `MetadataInvalid` / `PrimaryFileRequired` (slice 019), `ICaptureMetadataValidator` (slice 018), test adapters `MetadataDelegatingCaptureMetadataValidator` / `AlwaysValidCaptureMetadataValidator`, `CaptureValidationContext` fixture |
| **Forbidden** | `AIX.Documents` → `AIX.Metadata` production reference; changing readiness rules; state change / event emission on a failed complete |
| **Unchanged** | Readiness rules and result shape (slice 019), `AttachFile` / `SetCapturedMetadata` semantics, `AIX.Documents.Contracts`, `AIX.Metadata` validation core, `AlreadyComplete` / `CannotModifyWhenComplete` behavior |
| **Future slices** | Slice 021 (optional capture-context contract) or Wave 3 Domain Review |

**Validation:** `cd backend && dotnet restore AIX.sln && dotnet build AIX.sln && dotnet test AIX.sln` (run locally — proposal phase does not run tests; do not use `dotnet test ... --verbosity quiet | tail`).
