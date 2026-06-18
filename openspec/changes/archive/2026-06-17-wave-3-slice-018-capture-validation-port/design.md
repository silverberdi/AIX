## Context

Slice 016 delivered passive capture contracts (`CapturedMetadataPayload`, `CaptureValidationResult`, `CaptureValidationError`) in `AIX.Documents.Contracts`. Slice 017 attached captured metadata on `Document` while Draft — replace semantics, `DocumentMetadataCaptured` event, Complete guard — but explicitly accepted any structurally valid payload without schema validation.

Slice 015 established centralized version-scoped validation in `AIX.Metadata` via `VersionSchemaValidator` and `DocumentType.ValidateMetadataAgainstVersion`, returning `SchemaValidationResult` with multiple deterministic errors. `CapturedMetadataPayload` mirrors `VersionMetadataPayload` structurally.

**Current aggregate surface (relevant):**

```csharp
public Result SetCapturedMetadata(CapturedMetadataPayload payload, IClock clock)
```

No `AIX.Documents.Application` project exists. `AIX.Documents` references `AIX.Documents.Contracts` and `AIX.SharedKernel` only.

## Goals / Non-Goals

**Goals:**

- Define `ICaptureMetadataValidator` in `AIX.Documents.Domain` — not in Contracts.
- Validate before store on `SetCapturedMetadata`; preserve slice-017 success behavior when validation passes.
- Reject invalid payloads without mutating `_capturedMetadata`, emitting events, or changing version binding.
- Return multiple validation errors via `CaptureValidationResult` on validation failure.
- Test adapter in `AIX.Documents.Tests` delegating to Metadata validation; no keyword logic duplicated in Documents.
- Full backend regression passes.

**Non-Goals:**

- Production Metadata adapter or `AIX.Documents` → `AIX.Metadata` project reference.
- Application-layer DI registration.
- Completion readiness (019), `Complete()` enforcement (020).
- Modifying `AIX.Documents.Contracts` or `AIX.Metadata` validation core (unless bugfix).
- Persistence, EF Core, repositories, HTTP, MediatR, Angular/PrimeNG/Avalon.

## Decisions

### 1. Port placement: `AIX.Documents.Domain`

Define `ICaptureMetadataValidator` in `AIX.Documents.Domain` (e.g. `ICaptureMetadataValidator.cs`).

**Rationale:** No `AIX.Documents.Application` project exists; the aggregate method requires the port at call time (same injection pattern as `IClock`). Introducing an Application project for a single interface is over-scoped.

**Alternative considered:** New `AIX.Documents.Application` assembly. Rejected — unnecessary project for one port in MVP domain slices.

### 2. Port contract

```csharp
public interface ICaptureMetadataValidator
{
    CaptureValidationResult Validate(
        DocumentTypeId documentTypeId,
        DocumentTypeVersionId versionId,
        CapturedMetadataPayload payload);
}
```

**Rationale:** Matches backlog and planning: version identity + contract payload → contract result. Production adapters (future) load `DocumentType` + `KeywordRegistry`; test adapter holds them directly.

### 3. Result type: `CaptureMetadataSetResult`

`SetCapturedMetadata` returns `CaptureMetadataSetResult` (Documents-owned), not `Result`:

| Outcome | `CaptureMetadataSetResult` | Metadata mutated? | Event emitted? |
|---------|---------------------------|-------------------|----------------|
| Success | `Succeeded` | Yes (replace) | Yes |
| Validation failure | `FailedValidation` + `CaptureValidationResult` | No | No |
| Complete guard | `FailedDomain` + `DocumentErrors.CannotModifyWhenComplete` | No | No |

Factory methods: `Success()`, `ValidationFailure(CaptureValidationResult)`, `DomainFailure(Error)`.

**Rationale:** SharedKernel `Result` holds a single `Error`; slice requires multiple deterministic validation errors. A dedicated result type keeps validation errors on the contract type without overloading `Result`.

**Alternative considered:** `Result<CaptureValidationResult>`. Rejected — domain failures (Complete) and validation failures need distinct channels.

### 4. Aggregate behavior order

`SetCapturedMetadata(CapturedMetadataPayload payload, ICaptureMetadataValidator validator, IClock clock)`:

1. Null-check `payload`, `validator`, `clock`.
2. If `State == Complete` → `DomainFailure(CannotModifyWhenComplete)` — **do not call validator** (regression: `complete_document_still_rejects_metadata_regardless_of_validation`).
3. `var validation = validator.Validate(DocumentTypeId, DocumentTypeVersionId, payload)`.
4. If `!validation.IsValid` → `ValidationFailure(validation)`; existing `_capturedMetadata` unchanged.
5. Map payload → `DocumentCapturedMetadata`, replace state, emit `DocumentMetadataCaptured`, return `Success()`.

**Rationale:** Complete guard precedes validation per test expectations and avoids unnecessary Metadata work on immutable documents.

### 5. Test infrastructure

| Component | Location | Role |
|-----------|----------|------|
| `AlwaysValidCaptureMetadataValidator` | `AIX.Documents.Tests` | Returns `CaptureValidationResult.Success()` — slice-017 regression tests |
| `MetadataDelegatingCaptureMetadataValidator` | `AIX.Documents.Tests` | Holds `DocumentType` + `KeywordRegistry`; maps `CapturedMetadataPayload` → `VersionMetadataPayload`; calls `ValidateMetadataAgainstVersion`; maps `SchemaValidationResult` → `CaptureValidationResult` |
| `CaptureValidationResultMapper` | `AIX.Documents.Tests` | Maps `Error` → `CaptureValidationError` preserving order |

Add `AIX.Metadata` project reference to `AIX.Documents.Tests` only.

**Rationale:** Cross-BC integration exercised in tests without forbidden production reference. Error mapping lives in test adapter layer, not Documents domain.

### 6. Contracts unchanged

No changes to `AIX.Documents.Contracts`. Existing `CaptureValidationResult` / `CaptureValidationError` satisfy the port return type.

### 7. Unchanged behaviors

- `Create`, `AttachFile`, `Complete` logic unchanged.
- On validation success: same replace semantics, event shape, and version binding rules as slice 017.

## Risks / Trade-offs

| Risk | Mitigation |
|------|------------|
| Breaking `SetCapturedMetadata` signature | Update all call sites in `AIX.Documents.Tests`; document in proposal as **BREAKING** |
| Test adapter drifts from future production adapter | Adapter maps to same Metadata entry point (`ValidateMetadataAgainstVersion`) planning specifies for production |
| Developers add validation logic to Documents | Spec and tasks forbid keyword parsing duplication; port delegates all rules |
| `CaptureMetadataSetResult` proliferates result types | Scoped to this operation; readiness (019) can reuse port without new result type |

## Migration Plan

Not applicable — domain-only behavior change within MVP slices. After implementation:

1. Run full backend build/test.
2. Update `ai/backlog/mvp/index.md`, `ai/context/memory.md`, `ai/context/current-state.md`.
3. Point `ai/tasks/current-task.md` at slice-019.

## Open Questions

- _(none — port placement, result type, and test adapter approach resolved above)_
