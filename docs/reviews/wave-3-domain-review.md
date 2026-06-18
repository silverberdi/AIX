# Wave 3 Domain Review

**Date:** 2026-06-18  
**Scope:** Slices 016–020 (capture metadata contracts, document metadata attachment, capture validation port, document completion readiness, complete-with-capture-enforcement). Slice 021 (capture context contract) assessed for defer/continue only — not implemented.  
**Reviewer role:** Architectural / domain review (no implementation; no production code modified)

---

## Executive summary

Wave 3 delivered the Capture MVP completion path inside the **Documents** bounded context while keeping the Documents/Metadata boundary intact. The work added a passive contract surface (`AIX.Documents.Contracts`), Documents-owned captured metadata on the `Document` aggregate, a behavioral validation port (`ICaptureMetadataValidator`) in `AIX.Documents.Domain`, a pure readiness policy (`DocumentCaptureReadiness`), and enforcement of that policy in `Document.Complete(ICaptureMetadataValidator, IClock)`.

The boundary is **healthy**: the `AIX.Documents` production assembly references only `AIX.Documents.Contracts` + `AIX.SharedKernel`. There is **no production reference to `AIX.Metadata`**; all keyword/schema/value rules are reached only through the injected port, with the concrete Metadata-delegating adapter living **test-only** in `AIX.Documents.Tests`. `AIX.Documents.Contracts` is dependency-free and was **not modified by slices 017–020** (last touched in the slice-016 baseline).

Validation at review time: full solution **218 passed / 0 failed** (`dotnet test AIX.sln`); OpenSpec **5 passed / 0 failed** (`openspec validate --all`). The completion enforcement is clean: `AlreadyComplete` guards first (no validator invocation on a Complete document), not-ready Drafts fail deterministically with no state change and no event, and only a capture-ready Draft transitions and emits `DocumentCompleted`.

**Verdict: PASS.** No Wave 3 domain rework required. Slice 021 is correctly classified as **optional / deferred** — it is not needed before Wave 4 domain work and becomes a prerequisite only when API/UI renderer slices begin.

---

## 1. Boundary Review — Documents / Metadata isolation

### Evaluation

| Area | Assessment |
|------|------------|
| `AIX.Documents` production references | **Correct** — only `AIX.Documents.Contracts` + `AIX.SharedKernel` (`AIX.Documents.csproj`) |
| `AIX.Documents` → `AIX.Metadata` production reference | **Absent** — verified via `.csproj` and source grep (no `AIX.Metadata` usings in `backend/src/AIX.Documents`) |
| `AIX.Documents.Contracts` references | **Zero project references** — dependency-free DTO surface |
| Metadata coupling location | **Test-only** — `MetadataDelegatingCaptureMetadataValidator` in `AIX.Documents.Tests`, which references `AIX.Metadata` |
| Keyword/value rule duplication in Documents | **None** — all delegated through the port |

### Findings

- The production Documents assembly reaches metadata validity **only through `ICaptureMetadataValidator.Validate(...)`**. The single concrete implementation that calls `DocumentType.ValidateMetadataAgainstVersion` is `MetadataDelegatingCaptureMetadataValidator`, which lives in the test project — so the dependency on Metadata domain logic exists at composition/test time, never in shipped Documents code.
- `git diff 9104575(slice-017) → HEAD` over `backend/src/AIX.Documents.Contracts/` is **empty**, confirming the contract surface is passive and unchanged across slices 018–020.
- Strongly-typed ID duplication across BCs (`DocumentTypeId` / `DocumentTypeVersionId` exist as distinct CLR types in both `AIX.Documents.Domain` and `AIX.Metadata.Domain`) is handled by `using` aliases in the test adapter. This is an intentional BC-isolation cost, not a defect.

### Boundary verdict

**Healthy.** The Documents BC does not depend on the Metadata production assembly. The port + test-only adapter pattern keeps centralized validation in Metadata while preserving Documents isolation.

---

## 2. Contract Surface Review — `AIX.Documents.Contracts`

### Evaluation

| Type | Role | Verdict |
|------|------|---------|
| `CapturedMetadataPayload` | Inbound capture payload (standalone values + group instances) | Passive DTO |
| `CapturedMetadataGroupInstance` | Group instance payload | Passive DTO |
| `CaptureValidationResult` | Port return type (`IsValid` + errors) | Passive DTO with factories |
| `CaptureValidationError` | Validation error (code + message) | Passive DTO |

### Findings

- The four contract types contain **no business rules**, no SharedKernel dependency, and no Metadata dependency — suitable for cross-BC and future frontend consumption.
- Defensive copies (slice-016) preserve immutability of payloads. Confirmed by the dedicated forbidden-reference / boundary tests in `AIX.Documents.Contracts.Tests` (**8 passed**).
- **Not modified by slices 018–020.** The port (`ICaptureMetadataValidator`) was deliberately placed in `AIX.Documents.Domain`, **not** in Contracts, so the contract surface remained passive as required.

### Contract verdict

**Passive and unchanged.** Correct placement of behavior (port in Domain) vs. data (DTOs in Contracts).

---

## 3. Design Review — `ICaptureMetadataValidator` placement

### Evaluation

`ICaptureMetadataValidator` is a behavioral port defined in `AIX.Documents.Domain`:

```5:11:backend/src/AIX.Documents/Domain/ICaptureMetadataValidator.cs
public interface ICaptureMetadataValidator
{
    CaptureValidationResult Validate(
        DocumentTypeId documentTypeId,
        DocumentTypeVersionId versionId,
        CapturedMetadataPayload payload);
}
```

### Findings

- Placing the **port in Domain** (not Contracts) is the correct call: the interface is a domain-owned dependency-inversion seam consumed by `Document` and `DocumentCaptureReadiness`, while its input/output types come from the passive Contracts package. Putting a behavioral abstraction in a passive contract package would have leaked intent and risked coupling consumers to a service shape.
- The port returns the Contracts `CaptureValidationResult`, so the seam stays data-only across the boundary; the *behavior* (how validity is decided) is supplied by the adapter.
- The aggregate and readiness policy both depend on the abstraction, never on a concrete validator — clean dependency inversion.

### Design verdict

**Acceptable and idiomatic.** `ICaptureMetadataValidator` in `AIX.Documents.Domain` is the right seam; no change recommended.

---

## 4. Validation Review — `Document.Complete(ICaptureMetadataValidator, IClock)` enforcement

### Evaluation

```85:110:backend/src/AIX.Documents/Domain/Document.cs
    public Result Complete(ICaptureMetadataValidator validator, IClock clock)
    {
        ArgumentNullException.ThrowIfNull(validator);
        ArgumentNullException.ThrowIfNull(clock);

        if (State == DocumentState.Complete)
        {
            return Result.Failure(DocumentErrors.AlreadyComplete);
        }

        var readiness = DocumentCaptureReadiness.Evaluate(this, validator);
        if (!readiness.IsReady)
        {
            return Result.Failure(readiness.Reasons[0]);
        }

        State = DocumentState.Complete;

        _domainEvents.Add(new DocumentCompleted(
            Guid.NewGuid(),
            clock.UtcNow,
            CorrelationId.New(),
            Id));

        return Result.Success();
    }
```

### Findings

- **Guard order is correct.** `AlreadyComplete` runs *first*; a Complete document never invokes the validator or evaluates readiness (matches the `capture-completion-rules` spec scenario "Already-complete document still rejected").
- **Deterministic failure.** Not-ready Drafts return `Result.Failure(readiness.Reasons[0])`, where reasons are collected in a fixed order (metadata reason before primary-file reason) by the readiness policy. No early return inside the policy means reasons are stable.
- **No side effects on failure.** State stays Draft and no `DocumentCompleted` event is recorded on a failed attempt — verified by the 10 completion-enforcement scenarios and the spec.
- **Validation reached only through the port.** `DocumentCaptureReadiness.Evaluate` calls `validator.Validate(...)`; metadata validity is never recomputed inside Documents.
- **Null-checks** on both `validator` and `clock` are present and consistent with `Create` / `SetCapturedMetadata` / `AttachFile`.

### Validation verdict

**Clean.** Enforcement reuses the readiness policy and port without duplicating rules, and preserves existing completion/immutability guarantees.

---

## 5. Readiness & Completion Cohesion Review

### Evaluation

```8:43:backend/src/AIX.Documents/Domain/DocumentCaptureReadiness.cs
    public static CaptureReadinessResult Evaluate(
        Document document,
        ICaptureMetadataValidator validator)
    {
        ...
        var reasons = new List<Error>();

        if (document.CapturedMetadata is null)
        {
            reasons.Add(DocumentErrors.MetadataRequired);
        }
        else
        {
            var payload = ToPayload(document.CapturedMetadata);
            var validation = validator.Validate(...);
            if (!validation.IsValid)
            {
                reasons.Add(DocumentErrors.MetadataInvalid);
            }
        }

        if (!document.Files.Any(file => file.Role == DocumentFileRole.Primary))
        {
            reasons.Add(DocumentErrors.PrimaryFileRequired);
        }

        return reasons.Count == 0
            ? CaptureReadinessResult.Ready()
            : CaptureReadinessResult.NotReady([.. reasons]);
    }
```

### Findings

- **Single responsibility per rule.** Three readiness rules (metadata present → metadata version-valid → primary file attached) are expressed once, in one pure static method. `Document.Complete` enforces; `DocumentCaptureReadiness` decides. No rule logic is duplicated between them.
- **Pure policy.** `Evaluate` performs no mutation and emits no events — it is safe to call speculatively (e.g., a future "can complete?" query) without side effects.
- **Cohesive result types.** `CaptureReadinessResult` (`IsReady` + `Reasons`) and `CaptureMetadataSetResult` (success / validation-failure / domain-failure) are small, intention-revealing, and not over-generalized. `DocumentErrors` centralizes capture error codes under the `Documents.Capture.*` namespace.
- **Not over-engineered.** No premature abstraction (no rule-engine, no strategy registry, no speculative interfaces). The metadata-then-file ordering is hard-coded deterministically rather than configurable — appropriate for MVP.

### Minor observations (non-blocking)

- `DocumentCaptureReadiness.ToPayload` re-projects `DocumentCapturedMetadata` back into a `CapturedMetadataPayload` for re-validation at completion. This re-validation on every `Complete` is intentional (guards against registry drift between capture and completion) but means the same payload is validated twice across a capture→complete flow. Acceptable for MVP; worth a note when an application/persistence layer caches validation.
- `CaptureReadinessResult` and `CaptureMetadataSetResult` are both hand-rolled result wrappers distinct from SharedKernel `Result`. This is reasonable (they carry richer payloads than `Result`), but the proliferation of bespoke result types is worth monitoring if more appear.

### Cohesion verdict

**Cohesive, not over-engineered.** Clear separation between enforcement (aggregate) and decision (policy); result types are minimal and purposeful.

---

## 6. Aggregate Health Review — `Document`

### Evaluation

| Area | Assessment |
|------|------------|
| Aggregate root | **`Document`** — owns identity, state, files, captured metadata, domain events |
| State machine | **Draft → Complete** (`DocumentState`); one-way; re-complete rejected |
| Captured metadata ownership | **Documents-owned** — `DocumentCapturedMetadata` mapped from payload via defensive `From` factory; no Metadata types stored |
| File rules | Primary uniqueness, duplicate-id rejection, size/name/content-type validation; Complete rejects mutation |
| Immutability after Complete | **Preserved** — `SetCapturedMetadata` / `AttachFile` return `CannotModifyWhenComplete` |
| Domain events | `DocumentCreated`, `DocumentFileAttached`, `DocumentMetadataCaptured`, `DocumentCompleted` |
| Encapsulation | Private fields + read-only projections; private ctor + `Create` factory |

### Findings

- The aggregate keeps a clean transactional boundary: captured metadata is a Documents-owned value object (`DocumentCapturedMetadata` + `DocumentCapturedMetadataGroupInstance`), never a Metadata domain type. Mapping happens via defensive copies, so external payloads cannot mutate aggregate state.
- `SetCapturedMetadata` validates-before-store and returns a three-way result (`Success` / `ValidationFailure` carrying multiple errors / `DomainFailure`) — appropriate richness for a capture surface.
- Complete-state immutability is enforced uniformly across both mutators.
- `CorrelationId.New()` is generated per event inside the aggregate (inherited Wave 0–2 pattern). Not a Wave 3 regression; flagged historically and still acceptable for domain-only waves.

### Aggregate verdict

**Healthy.** `Document` remains the single root for the capture lifecycle; metadata is owned locally; state transitions and immutability are enforced consistently.

---

## 7. Scope Containment Review — no infrastructure leakage

### Evaluation

| Concern | Present in Wave 3 domain work? |
|---------|-------------------------------|
| Persistence / EF Core / repositories | **No** |
| HTTP APIs / controllers | **No** (skeleton API projects unchanged) |
| MediatR / application handlers | **No** |
| UI / Angular / PrimeNG / Avalon | **No** |
| External services (OCR, storage, search) | **No** |

### Findings

- Slices 016–020 touched only `AIX.Documents.Contracts`, `AIX.Documents` (Domain + Events), and `AIX.Documents.Tests`. No persistence, transport, or UI concern entered the domain.
- The placeholder BC test assemblies (Governance, Storage, Search, Workflow, Security, ReferenceData, Integrations, Platform, Platform.Api, Business.Api) remain single smoke tests — untouched by Wave 3.

### Scope verdict

**Clean.** No infrastructure/API/UI/persistence leaked into Wave 3 domain work.

---

## 8. Slice 021 Assessment — defer or continue?

### Slice 021 — Capture Context Contract (summary)

Defines a `DocumentCaptureContext` DTO in `AIX.Documents.Contracts` bundling document identity, the projected `DocumentSchema` (from `AIX.Metadata.Contracts`), and the captured metadata snapshot, plus an assembly helper in `AIX.Documents`. Explicitly **last-priority within Wave 3** and **optional**.

### Assessment

| Question | Answer |
|----------|--------|
| Is slice 021 part of the core capture completion path (016–020)? | **No.** The completion path is complete and enforced without it. |
| Does any Wave 3 domain requirement depend on it? | **No.** Capture, validation, readiness, and completion are fully delivered. |
| Does it block the Wave 3 Domain Review? | **No** (the slice file itself states this). |
| When does it become necessary? | **Only before API/UI renderer slices** — it assembles a read model for renderers/HTTP, which are out of scope until Wave 4+ UI work. |
| Does it introduce new boundary risk? | **Minor, manageable.** It would make `AIX.Documents.Contracts` reference `AIX.Metadata.Contracts` (read-only). That is a contracts-to-contracts dependency (no Metadata *domain* reference), which is acceptable — but it would end the current "zero project references" purity of `AIX.Documents.Contracts`. Worth a deliberate decision at that time. |

### Recommendation

**Defer slice 021.** It is genuinely optional and is **not** required before Wave 4 *domain* work. Pull it forward only when the first capture renderer/API slice is scheduled, and treat the `AIX.Documents.Contracts` → `AIX.Metadata.Contracts` reference as an explicit, reviewed decision at that point.

---

## 9. Validation at review time

```bash
cd backend && dotnet test AIX.sln
# Passed: 218/218, Failed: 0
#   AIX.Documents.Tests           59
#   AIX.Metadata.Tests           129
#   AIX.SharedKernel.Tests        12
#   AIX.Documents.Contracts.Tests  8
#   10 placeholder BC smoke tests  10
```

```bash
openspec validate --all
# Totals: 5 passed, 0 failed (5 items)
#   spec/capture-completion-rules
#   spec/capture-contracts
#   spec/capture-metadata-attachment
#   spec/capture-metadata-validation
#   change/wave-3-capture-mvp-planning
```

Boundary checks:

- `AIX.Documents.csproj` references only `AIX.Documents.Contracts` + `AIX.SharedKernel`.
- No `AIX.Metadata` usings in `backend/src/AIX.Documents` (production).
- `git diff` over `backend/src/AIX.Documents.Contracts/` from slice-017 baseline → HEAD is empty.

> Note: running `dotnet test` inside the default sandbox fails with an MSBuild `SocketException (13): Permission denied` (named-pipe build nodes are blocked). Re-running outside the sandbox produces the **218/0** result above. This is an environment artifact, not a test failure.

---

## 10. Final Verdict

| Dimension | Verdict |
|-----------|---------|
| Documents/Metadata boundary | **Healthy** — no production Metadata reference; port + test-only adapter |
| `AIX.Documents.Contracts` passivity | **Passive & unchanged** by slices 018–020 |
| `ICaptureMetadataValidator` placement | **Acceptable** in `AIX.Documents.Domain` |
| `Document.Complete` enforcement | **Clean** — guard-first, deterministic, no side effects on failure |
| Readiness/completion cohesion | **Cohesive, not over-engineered** |
| Aggregate health | **Healthy** — `Document` owns the capture lifecycle |
| Scope containment | **Clean** — no persistence/API/UI/infra leakage |
| Slice 021 | **Optional / deferred** — not required before Wave 4 domain work |

### Review verdict

**PASS — Wave 3 domain review complete.** The Capture MVP completion path is sound, boundaries are intact, and no Wave 3 rework is required.

### Explicit answers to review questions

| Question | Answer |
|----------|--------|
| Does the Documents/Metadata boundary remain healthy? | **Yes.** `AIX.Documents` references only Contracts + SharedKernel. |
| Does `AIX.Documents` reference the `AIX.Metadata` production assembly? | **No.** Verified by `.csproj` and source grep; Metadata coupling is test-only. |
| Is `AIX.Documents.Contracts` still passive and unchanged by slices 018–020? | **Yes.** Dependency-free; empty diff since the slice-016 baseline. |
| Is `ICaptureMetadataValidator` placement in `AIX.Documents.Domain` still acceptable? | **Yes.** Correct domain-owned port seam; behavior stays out of the passive contract package. |
| Is `Document.Complete(ICaptureMetadataValidator, IClock)` enforcement clean? | **Yes.** `AlreadyComplete` first, deterministic not-ready failure, no state/event side effects on failure, validation only via the port. |
| Are readiness and completion rules cohesive and not over-engineered? | **Yes.** One pure policy decides; the aggregate enforces; minimal purposeful result types. |
| Did persistence/API/UI/infrastructure leak into Wave 3 domain work? | **No.** Only Contracts/Domain/Events/Tests in `AIX.Documents` changed. |
| Is the `Document` aggregate boundary still correct? | **Yes.** Single root owning state, files, captured metadata, and events; immutability after Complete preserved. |
| Should slice 021 be done before Wave 4? | **No — defer.** Optional; required only when API/UI renderer slices begin. |

### Risks found (all non-blocking)

1. **Double validation across capture→complete** — metadata is validated at `SetCapturedMetadata` and re-validated at `Complete` (registry-drift guard). Acceptable; note for the future application/persistence layer.
2. **Bespoke result types** — `CaptureReadinessResult` and `CaptureMetadataSetResult` are separate from SharedKernel `Result`. Reasonable today; monitor for proliferation.
3. **Duplicate strongly-typed IDs across BCs** — `DocumentTypeId` / `DocumentTypeVersionId` exist in both Documents and Metadata; handled via aliases in the test adapter. Intentional isolation cost (inherited).
4. **Per-event `CorrelationId.New()` inside the aggregate** — inherited Wave 0–2 pattern; revisit when an application/messaging layer owns correlation.
5. **Slice-021 contract dependency decision** — when implemented, `AIX.Documents.Contracts` would gain a read-only reference to `AIX.Metadata.Contracts`, ending its zero-reference purity. Treat as an explicit reviewed decision.

### Architectural concerns requiring immediate attention

**None.** Proceed to Wave 4 planning. Slice 021 may be skipped until an API/UI renderer slice requires the capture context read model.

---

## Appendix: Review inputs

Code and documents reviewed:

- `ai/context/current-state.md`, `ai/context/memory.md`
- `ai/backlog/mvp/wave-3-capture/slice-016…021-*.md`
- `backend/src/AIX.Documents/Domain/*` (`Document`, `DocumentCaptureReadiness`, `ICaptureMetadataValidator`, `CaptureReadinessResult`, `CaptureMetadataSetResult`, `DocumentErrors`, `DocumentCapturedMetadata`, `DocumentState`)
- `backend/src/AIX.Documents/Events/*`
- `backend/src/AIX.Documents/AIX.Documents.csproj`, `backend/src/AIX.Documents.Contracts/*`
- `backend/tests/AIX.Documents.Tests/*` (`CaptureValidationContext`, `MetadataDelegatingCaptureMetadataValidator`, `AIX.Documents.Tests.csproj`)
- `openspec/changes/archive/2026-06-18-wave-3-slice-020-complete-with-capture-enforcement/specs/capture-completion-rules/spec.md`
- `docs/reviews/wave-2-domain-review.md` (format reference)

Validation:

```bash
cd backend && dotnet test AIX.sln    # 218 passed / 0 failed
openspec validate --all              # 5 passed / 0 failed
```
