## Context

Slice 017 attached captured metadata on the `Document` aggregate (Draft only) as Documents-owned `DocumentCapturedMetadata`. Slice 018 added the `ICaptureMetadataValidator` behavioral port in `AIX.Documents.Domain` and gated `SetCapturedMetadata` so only version-validated payloads are stored. Slice 004 established file attachment with `DocumentFileRole.Primary` / `Supporting` and `Document.Files`.

**Current aggregate surface (relevant):**

```csharp
public DocumentState State { get; private set; }                       // Draft | Complete
public DocumentCapturedMetadata? CapturedMetadata => _capturedMetadata; // null until set
public IReadOnlyList<DocumentFile> Files => _files;                     // file.Role: Primary | Supporting
```

`DocumentErrors` is `internal static` in `AIX.Documents.Domain`. `DocumentCapturedMetadata` exposes `StandaloneValues` and `GroupInstances`, which can be reconstructed into a `CapturedMetadataPayload` for re-validation. `AIX.Documents` references `AIX.Documents.Contracts` and `AIX.SharedKernel` only; the Metadata validation rules are reached exclusively through the slice-018 port (test adapter `MetadataDelegatingCaptureMetadataValidator`).

## Goals / Non-Goals

**Goals:**

- A pure, in-memory readiness policy for Draft documents: valid captured metadata + primary file attached.
- Reuse the slice-018 `ICaptureMetadataValidator` port for the metadata-validity check (no keyword logic in Documents, no production Metadata reference).
- Deterministic not-ready reasons distinguishing missing vs invalid metadata vs missing primary file.
- No mutation of aggregate state and no domain events during evaluation.
- Full backend regression continues to pass; `Complete()` behavior unchanged from the slice-018 baseline.

**Non-Goals:**

- Changing `Complete()` to enforce readiness (slice 020).
- Supporting-file requirement rules / schema-driven file rules (deferred).
- Production validator adapter, DI registration, `AIX.Documents` → `AIX.Metadata` reference.
- Modifying `AIX.Documents.Contracts` or `AIX.Metadata` validation core.
- Persistence, EF Core, repositories, HTTP, MediatR, Angular/PrimeNG/Avalon.

## Decisions

### 1. Readiness lives in a pure policy type: `DocumentCaptureReadiness`

Add a static policy class `DocumentCaptureReadiness` in `AIX.Documents.Domain` with:

```csharp
public static CaptureReadinessResult Evaluate(
    Document document,
    ICaptureMetadataValidator validator);
```

**Rationale:** The slice file calls for a `DocumentCaptureReadiness` evaluator (static class or domain service) with an `Evaluate(document, validator, ...)` shape. Keeping it as a standalone policy in the same assembly gives access to `internal DocumentErrors` and the aggregate's public `State` / `CapturedMetadata` / `Files`, while keeping `Complete()` and the aggregate untouched (pure separation, no mutation surface added to `Document`).

**Alternative considered:** An instance method `Document.EvaluateCaptureReadiness(validator)`. Rejected for slice 019 to keep the aggregate API frozen at the slice-018 baseline and emphasize the policy/specification pattern; slice 020 can still call the static policy from inside `Complete()`.

### 2. Result type: `CaptureReadinessResult`

A Documents-owned result type carrying readiness plus deterministic reasons:

```csharp
public sealed class CaptureReadinessResult
{
    public bool IsReady { get; }
    public IReadOnlyList<Error> Reasons { get; }   // empty when ready

    public static CaptureReadinessResult Ready();
    public static CaptureReadinessResult NotReady(params Error[] reasons);
}
```

**Rationale:** SharedKernel `Result` carries a single `Error`; readiness can fail for more than one reason (e.g., metadata missing *and* primary file missing) and the acceptance criteria want each failure attributable. A dedicated result type mirrors the slice-018 `CaptureMetadataSetResult` precedent and keeps a clean boolean `IsReady` for slice 020 to branch on.

**Alternative considered:** Return `Result` (single error) or a bare `bool`. Rejected — loses multi-reason detail and the explicit not-ready reasons the slice/spec require.

### 3. Evaluation order and rules

`Evaluate(document, validator)`:

1. Null-check `document`, `validator`.
2. Collect reasons against in-memory state (do not early-return on the first failure, so multiple reasons surface deterministically):
   - If `document.CapturedMetadata is null` → add `DocumentErrors.MetadataRequired` (skip the validity check — nothing to validate).
   - Else reconstruct a `CapturedMetadataPayload` from `CapturedMetadata` and call `validator.Validate(DocumentTypeId, DocumentTypeVersionId, payload)`; if `!result.IsValid` → add `DocumentErrors.MetadataInvalid`.
   - If no file has `Role == DocumentFileRole.Primary` → add `DocumentErrors.PrimaryFileRequired`.
3. `reasons.Count == 0` → `CaptureReadinessResult.Ready()`, else `CaptureReadinessResult.NotReady(reasons)`.

**Rationale:** Matches all acceptance criteria: ready only when metadata present + valid + primary file present; not-ready for missing metadata, invalid metadata, missing primary (even with valid metadata), only-supporting-files, and no-files. Deterministic order (metadata reasons before file reason) keeps assertions stable.

### 4. Complete-state handling

Readiness evaluation targets Draft documents. For a `Complete` document, evaluation does not throw; per the spec it is not the readiness gate (Complete documents are already past capture). Slice 019 keeps `Complete()` unchanged, so `Complete` enforcement is explicitly deferred to slice 020. Tests assert readiness does not mutate state regardless of input.

### 5. Re-validation via the port (no trust shortcut)

Even though slice-018 only stores validated metadata, readiness independently re-checks validity through the injected `ICaptureMetadataValidator`. This keeps the policy self-contained and testable (a failing validator yields `MetadataInvalid`) and provides defense-in-depth for slice 020's enforcement. No keyword/value logic is added to Documents — the port owns it.

### 6. New domain errors

Add to `DocumentErrors` (internal):

| Error | Code | Message |
|-------|------|---------|
| `MetadataRequired` | `Documents.Capture.MetadataRequired` | Captured metadata is required before completion. |
| `MetadataInvalid` | `Documents.Capture.MetadataInvalid` | Captured metadata is not valid for the bound document type version. |
| `PrimaryFileRequired` | `Documents.Capture.PrimaryFileRequired` | A primary file must be attached before completion. |

(`CaptureNotReady` is omitted — `CaptureReadinessResult.IsReady` plus per-reason errors covers the slice intent without a redundant aggregate code; slice 020 can introduce a completion-blocked error if needed.)

### 7. Test infrastructure reuse

Reuse the slice-018 test assets in `AIX.Documents.Tests`:

- `CaptureValidationContext` to build a `DocumentType` + `KeywordRegistry` + version and a delegating validator.
- `MetadataDelegatingCaptureMetadataValidator` for the real validity path; `AlwaysValidCaptureMetadataValidator` to set metadata in fixtures where the validity branch is not under test.
- A small failing-validator stub (or a context configured to fail) for the `not_ready_when_metadata_invalid` scenario.

No new project references are required; `AIX.Documents.Tests` already references `AIX.Metadata` (test-only, from slice 018).

## Risks / Trade-offs

| Risk | Mitigation |
|------|------------|
| Readiness re-validation drifts from `SetCapturedMetadata` validation | Both go through the same `ICaptureMetadataValidator` port / Metadata entry point |
| Adding a new result type proliferates result shapes | Scoped, mirrors `CaptureMetadataSetResult`; slice 020 reuses it |
| Mapping `DocumentCapturedMetadata` → `CapturedMetadataPayload` duplicates shape logic | Mapping is mechanical (standalone values + group instances); keep it in one private helper |
| Temptation to enforce readiness in `Complete()` now | Out of scope; explicitly deferred to slice 020; tests assert `Complete()` unchanged |

## Migration Plan

Not applicable — additive domain-only policy within MVP slices. After implementation:

1. Run full backend build/test locally.
2. Update `ai/backlog/mvp/index.md`, `ai/context/memory.md`, `ai/context/current-state.md`.
3. Point `ai/tasks/current-task.md` at slice-020.

## Open Questions

- _(none — policy placement, result type, evaluation order, and error set resolved above.)_
