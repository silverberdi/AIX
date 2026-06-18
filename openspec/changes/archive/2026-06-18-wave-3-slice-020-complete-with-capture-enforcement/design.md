## Context

Slice 019 delivered a pure readiness policy but kept `Complete` advisory-free. The current aggregate surface (relevant excerpts):

```csharp
public DocumentState State { get; private set; }                       // Draft | Complete
public DocumentCapturedMetadata? CapturedMetadata => _capturedMetadata; // null until set
public IReadOnlyList<DocumentFile> Files => _files;                     // file.Role: Primary | Supporting

public Result Complete(IClock clock)                                   // slice-003/004 baseline: no readiness gate
{
    ArgumentNullException.ThrowIfNull(clock);
    if (State == DocumentState.Complete) return Result.Failure(DocumentErrors.AlreadyComplete);
    State = DocumentState.Complete;
    _domainEvents.Add(new DocumentCompleted(...));
    return Result.Success();
}
```

Slice 019 already provides everything the gate needs:

```csharp
public static CaptureReadinessResult DocumentCaptureReadiness.Evaluate(
    Document document, ICaptureMetadataValidator validator);
// CaptureReadinessResult: bool IsReady; IReadOnlyList<Error> Reasons (empty when ready)
// Reasons are deterministically ordered: metadata reason (MetadataRequired | MetadataInvalid) before PrimaryFileRequired
```

`DocumentErrors` is `internal static` and already defines `MetadataRequired`, `MetadataInvalid`, `PrimaryFileRequired`, `AlreadyComplete`, and `CannotModifyWhenComplete`. `Result` (SharedKernel) carries a single `Error?`. `Error` is a `record struct`, so value-equality assertions work. `AIX.Documents` references `AIX.Documents.Contracts` + `AIX.SharedKernel` only; Metadata validation is reached exclusively through the slice-018 port.

## Goals / Non-Goals

**Goals:**

- `Complete` succeeds **only** when `DocumentCaptureReadiness.Evaluate` returns ready; otherwise it fails deterministically with no state change and no `DocumentCompleted` event.
- Reuse the slice-019 policy and slice-018 port verbatim — no new readiness rules, no keyword logic in Documents, no production Metadata reference.
- Preserve every existing `Complete` guarantee: `AlreadyComplete`, post-Complete immutability (`CannotModifyWhenComplete`), prior-event preservation on success.
- Keep the change minimal and surgical; full backend regression passes.

**Non-Goals:**

- New readiness rules or file-requirement schema beyond the existing primary-file rule.
- Persistence, EF Core, repositories, HTTP, MediatR, Angular/PrimeNG/Avalon, multi-tenancy, storage, OCR, search, retention, workflows.
- Modifying `AIX.Documents.Contracts` or the `AIX.Metadata` validation core.
- A production validator adapter / DI registration (the validator is injected as a method parameter, mirroring `SetCapturedMetadata`).

## Decisions

### 1. `Complete` takes the validator port: `Complete(ICaptureMetadataValidator validator, IClock clock)`

Readiness evaluation requires an `ICaptureMetadataValidator`, so `Complete` must receive one. The validator is passed as a method parameter (not a constructor/field), mirroring `SetCapturedMetadata(payload, validator, clock)`. Parameter order is `(validator, clock)` to match the `SetCapturedMetadata` convention of validator-before-clock.

**Rationale:** No DI/production adapter exists yet in MVP domain slices; method injection keeps the aggregate pure and testable and matches the established slice-018 pattern. **Alternative considered:** keep `Complete(IClock)` and have callers pre-check readiness — rejected, because the slice requires `Complete` itself to enforce the invariant (an unenforced gate is exactly what slice 019 left open).

### 2. `Complete` keeps returning `Result` (single `Error`)

On readiness failure, return `Result.Failure(readiness.Reasons[0])` — the first deterministic reason. On success, `Result.Success()`. `AlreadyComplete` stays `Result.Failure(DocumentErrors.AlreadyComplete)`.

**Rationale:** This is the minimal change consistent with the existing `Complete` contract and the existing `CompleteDocumentTests` assertions (`result.IsSuccess`, `result.Error.Should().Be(...)`). Slice-019's deterministic reason ordering (metadata reason before `PrimaryFileRequired`) makes `Reasons[0]` stable, and each single-cause scenario in the acceptance criteria yields exactly one reason, so `result.Error` equals that specific reason (`MetadataRequired` / `MetadataInvalid` / `PrimaryFileRequired`). Callers that need the full set of reasons can still call `DocumentCaptureReadiness.Evaluate` directly.

**Alternative considered:** introduce a richer `DocumentCompletionResult` (`IsSuccess` + `IReadOnlyList<Error> Reasons`) mirroring `CaptureReadinessResult` / `CaptureMetadataSetResult`. Rejected for slice 020 to honor "minimal change": the existing `Result`-returning `Complete` plus deterministic first-reason is sufficient for the slice's acceptance criteria, and a new result type would churn every `Complete` call site and assertion for no behavior the slice requires. If a future slice (e.g., an API layer) needs all reasons surfaced from `Complete`, it can adopt the richer result type then.

### 3. Guard order: `AlreadyComplete` before readiness

```csharp
public Result Complete(ICaptureMetadataValidator validator, IClock clock)
{
    ArgumentNullException.ThrowIfNull(validator);
    ArgumentNullException.ThrowIfNull(clock);

    if (State == DocumentState.Complete)
        return Result.Failure(DocumentErrors.AlreadyComplete);   // do not re-evaluate; validator not invoked

    var readiness = DocumentCaptureReadiness.Evaluate(this, validator);
    if (!readiness.IsReady)
        return Result.Failure(readiness.Reasons[0]);             // no state change, no event

    State = DocumentState.Complete;
    _domainEvents.Add(new DocumentCompleted(Guid.NewGuid(), clock.UtcNow, CorrelationId.New(), Id));
    return Result.Success();
}
```

**Rationale:** A document already past capture should not be re-validated; the `AlreadyComplete` guard preserves slice-003 behavior and avoids invoking the validator on a Complete document (consistent with the slice-018 "Complete guard before validation" principle). State mutation and the `DocumentCompleted` event happen only on the success path, satisfying "no event / stays Draft on failure."

### 4. No changes to readiness, `AttachFile`, `SetCapturedMetadata`, or `DocumentErrors`

The three reason errors already exist (slice 019). No new errors are introduced (the failure surface is exactly the readiness reasons). `AttachFile` / `SetCapturedMetadata` post-Complete rejection is untouched, so immutability tests continue to hold after a successful enforced complete.

### 5. Test-helper migration is part of this slice

Changing the `Complete` signature and adding the gate breaks every call site that completes a not-ready document:

| File | Current setup | Required update |
|------|---------------|-----------------|
| `CompleteDocumentTests` | completes a bare Draft via `Complete(clock)` | helper makes the document capture-ready (metadata + primary file via a context/validator) and passes the validator; add the new enforcement scenarios |
| `AttachDocumentFileTests` (`CreateCompleteDocument`) | completes a bare Draft | make capture-ready + pass validator before `Complete` |
| `CaptureDocumentMetadataTests` (`complete_document_rejects_metadata_update`, `complete_document_file_rules_still_enforced`) | completes with metadata but **no primary file** | attach a primary file and pass a validator so the complete still succeeds, preserving the immutability assertions |
| `CaptureMetadataValidationTests` (`complete_document_still_rejects_metadata_regardless_of_validation`) | completes with valid metadata but **no primary file** | attach a primary file and pass a validator |

Use the existing `CaptureValidationContext` + `MetadataDelegatingCaptureMetadataValidator` (or `AlwaysValidCaptureMetadataValidator` where the validity branch is not under test) to build capture-ready documents. No new project references are required (`AIX.Documents.Tests` already references `AIX.Metadata` from slice 018).

## Risks / Trade-offs

| Risk | Mitigation |
|------|------------|
| Signature change to `Complete` ripples across several test files | Enumerated above; each call site is mechanically updated to build a capture-ready document and pass a validator |
| Single-`Error` `Result` hides additional reasons when more than one applies | Deterministic ordering makes `Reasons[0]` stable; full detail remains available via `DocumentCaptureReadiness.Evaluate`; richer result type deferred unless a later slice needs it |
| Enforcement re-validates metadata that `SetCapturedMetadata` already validated | Intentional defense-in-depth; both paths go through the same `ICaptureMetadataValidator` port, so they cannot drift |
| Temptation to add new readiness rules while wiring the gate | Out of scope; `Complete` only calls the unchanged slice-019 policy |

## Migration Plan

Additive domain-only behavior change within MVP slices. After implementation:

1. Run full backend build/test locally (`dotnet restore AIX.sln && dotnet build AIX.sln && dotnet test AIX.sln`).
2. Update `ai/backlog/mvp/index.md`, `ai/context/memory.md`, `ai/context/current-state.md` for slice-020 completion.
3. Point `ai/tasks/current-task.md` at slice-021 (optional, last-priority) or the Wave 3 Domain Review if 021 is deferred.

## Open Questions

- _(none — gate placement, signature, return type, and test-helper migration resolved above.)_
