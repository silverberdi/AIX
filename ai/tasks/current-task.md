# Current Task

## Before you start

Load operational memory (read in order):

1. `ai/context/memory.md`
2. `ai/context/current-state.md`
3. `ai/context/active-decisions.md`
4. `ai/context/known-pitfalls.md`

Then continue with this file.

## Active slice

**slice-021-capture-context-contract** — Wave 3 — Capture MVP (**optional, last priority**)

Slice 021 is optional and last-priority within Wave 3 (required only before future API/UI renderer work). If it is deferred, proceed to the **Wave 3 Domain Review** instead.

- Slice file: `ai/backlog/mvp/wave-3-capture/slice-021-capture-context-contract.md`
- Planning reference: `openspec/changes/wave-3-capture-mvp-planning/design.md`
- Wave 3 folder: `ai/backlog/mvp/wave-3-capture/`

## Context

Wave 2 and **Wave 2 Domain Review** are **Done** (review verified 2026-05-23, **PASS**). Slice 016 introduced passive capture contracts in `AIX.Documents.Contracts`. Slice 017 attached captured metadata on the `Document` aggregate (Draft only). Slice 018 added the `ICaptureMetadataValidator` port and wired `SetCapturedMetadata` to version-scoped validation (validates before store; Complete guard before validation). Slice 019 added the pure `DocumentCaptureReadiness.Evaluate(document, validator)` policy returning `CaptureReadinessResult` (ready, or not-ready with deterministic reasons: `MetadataRequired` / `MetadataInvalid` / `PrimaryFileRequired`), with no state mutation and `Complete()` left unchanged. Slice 020 made `Complete(ICaptureMetadataValidator, IClock)` **enforce** that readiness policy (AlreadyComplete guard first; not-ready → deterministic failure with no state change / no event; capture-ready → Complete + `DocumentCompleted`). The core capture path 016–020 is now **Done**; slice 021 is last-priority and optional.

### Wave 3 slice order

| Slice | Status |
|-------|--------|
| slice-016-capture-metadata-contracts | **Done** |
| slice-017-document-metadata-attachment | **Done** |
| slice-018-capture-validation-port | **Done** |
| slice-019-document-completion-readiness | **Done** |
| slice-020-complete-with-capture-enforcement | **Done** |
| slice-021-capture-context-contract | **Next** (optional, last priority) |

## Execution rules

1. **Test-first** — add or extend behavior tests before or alongside domain code.
2. **Read before edit** — memory files above, slice file, and relevant `docs/`.
3. **Bounded scope** — touch only projects listed in the active slice.
4. **No drift** — no persistence, APIs, EF Core, MediatR, UI, or unrelated BCs unless the slice requires it.
5. **Minimal change** — satisfy the slice only.

## Validation

```bash
cd backend && dotnet restore AIX.sln && dotnet build AIX.sln && dotnet test AIX.sln
```

## After each Wave 3 slice

1. Update `ai/context/memory.md`, `ai/context/current-state.md`, and `ai/backlog/mvp/index.md`.
2. Point this file at the next Wave 3 slice.
