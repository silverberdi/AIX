## Why

Slices 017–018 let a Draft document hold version-validated captured metadata and attach primary/supporting files, but nothing yet answers the question slice 020 needs to enforce: *is this document capture-ready to complete?* The MVP capture rule is that a document may only complete when it has valid captured metadata **and** a primary file attached. Slice 019 adds a pure, in-memory readiness evaluation for Draft documents so completion enforcement (slice 020) has a single, tested policy to call.

## What Changes

- Introduce a pure `DocumentCaptureReadiness` policy in `AIX.Documents.Domain` that evaluates whether a Draft document satisfies MVP capture rules.
- Expose a readiness entry point — `DocumentCaptureReadiness.Evaluate(document, validator)` — returning a dedicated `CaptureReadinessResult` (ready, or not-ready with deterministic reason(s)).
- Readiness rules, evaluated against in-memory aggregate state plus the injected `ICaptureMetadataValidator`:
  - Captured metadata must be present (not null).
  - Captured metadata must pass version-scoped validation via the injected port.
  - A primary file (`DocumentFileRole.Primary`) must be attached.
- Add not-ready reason errors in `DocumentErrors`: `MetadataRequired`, `MetadataInvalid`, `PrimaryFileRequired`.
- Readiness is **pure evaluation only** — it MUST NOT mutate aggregate state or emit domain events.
- Add behavior tests for ready / not-ready scenarios (missing metadata, invalid metadata, missing primary file, only supporting files, no files, no-mutation guarantee).

**Out of scope for this change:** changing `Complete()` to enforce readiness (slice 020); supporting-file requirement schema; the `capture-completion-rules` Complete-enforcement requirement (slice 020); DI/production validator adapter; persistence, EF Core, repositories, HTTP APIs, MediatR, UI, multi-tenancy, storage, OCR, search, retention, workflows. No changes to `AIX.Documents.Contracts` (unless a tiny justified gap is found) or to `AIX.Metadata` validation core.

## Capabilities

### New Capabilities

- `capture-completion-rules`: Capture completion readiness evaluation for Draft documents — ready only when captured metadata is present, passes version-scoped validation, and a primary file is attached; pure evaluation with no state mutation. (Slice 019 adds the readiness requirements only; the Complete-transition enforcement requirement is deferred to slice 020.)

### Modified Capabilities

- _(none — `capture-metadata-attachment` and `capture-metadata-validation` behavior is unchanged)_

## Impact

| Area | Impact |
|------|--------|
| **Projects** | `AIX.Documents` (Domain — `DocumentCaptureReadiness` policy, `CaptureReadinessResult`, new `DocumentErrors`), `AIX.Documents.Tests` (readiness scenarios) |
| **Reused** | `ICaptureMetadataValidator` (slice 018), test adapters `MetadataDelegatingCaptureMetadataValidator` / `AlwaysValidCaptureMetadataValidator`, `CaptureValidationContext` fixture |
| **Forbidden** | `AIX.Documents` → `AIX.Metadata` production reference (validation stays behind the port); state mutation in readiness evaluation |
| **Unchanged** | `Complete()` / `AttachFile` / `SetCapturedMetadata` semantics, `AIX.Documents.Contracts`, `AIX.Metadata` validation core |
| **Future slices** | Slice 020 `Complete()` enforcement calls this readiness policy |

**Validation:** `cd backend && dotnet restore AIX.sln && dotnet build AIX.sln && dotnet test AIX.sln` (run locally — proposal phase does not run tests).
