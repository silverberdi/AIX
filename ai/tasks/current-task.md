# Current Task

## Before you start

Load operational memory (read in order):

1. `ai/context/memory.md`
2. `ai/context/current-state.md`
3. `ai/context/active-decisions.md`
4. `ai/context/known-pitfalls.md`

Then continue with this file.

## Current task

**Current task: slice-041 OpenSpec proposal only (optional / last in Wave 7).**

- **slice-037 is closed** — synced, archived, and committed (commit 76bf3a6).
- **slice-038 is closed** — synced, archived, and committed (commit 919a433).
- **slice-039 is closed** — synced, archived, and committed (commit f43929b).
- **slice-040 is closed** — synced, archived, and committed (commit 56e372c).

Wave 7 — Operational UX Foundation is **in progress** (slices 037–040 closed; slice-041 optional/planned last). **`AIX.Operational`** extended with operational workspace, widget definition, queue, and bulk operation intent models. **No `/opsx:apply` for slice-041 yet.**

**slice-040 summary (Done — synced/archived/committed; commit 56e372c):** Extended `backend/src/AIX.Operational/Domain/` with `BulkOperationIntent`, `BulkOperationIntentId`, closed-vocabulary `BulkOperationKind` (`assign`/`classify`/`tag`/`annotate`), opaque `BulkOperationTargetScope` (max 4000), declarative `BulkOperationTargetGroupingIntent` (`explicit-selection`/`scope-match`/`queue-context`), declarative `BulkOperationSafetyIntent` (positive `MaxTargetCount`, `RequiresConfirmation`, `RequiresPreview`), optional `BulkOperationReason` (max 500), and extended `OperationalErrors` (`Operational.BulkIntent.*`). Pure declarative model bound to same-BC `OperationalWorkspaceId`. Tests in `backend/tests/AIX.Operational.Tests` (**215 passed / 0 failed**). **Verified:** full solution **732 passed / 0 failed**; post-commit `openspec validate --all` **22 passed / 0 failed**; working tree clean. Canonical spec at `openspec/specs/bulk-operation-intent-model/spec.md`. Archived change at `openspec/changes/archive/2026-07-04-slice-040-bulk-operation-intent-model/`.

### Next step

1. **Prepare slice-041 OpenSpec proposal only** — optional / last in Wave 7.
2. **Do not implement slice-041** until proposal is reviewed and approved.
3. **No `/opsx:apply` for slice-041 yet.**

**Guardrails preserved:** no persistence, EF Core, APIs, MediatR, DI, Infrastructure, UI, runtime execution, runtime search, background jobs, queue processors, event bus/outbox, governance runtime, retention execution, audit persistence, or cross-BC domain references. **slice-021 and slice-026 remain Deferred / Optional.** Runtime search stays blocked until explicitly planned.

### Wave 7 status (IN PROGRESS)

| Slice | Status |
|-------|--------|
| slice-037-operational-workspace-model | **Done** (synced/archived/committed; commit 76bf3a6) |
| slice-038-operational-widget-definition-model | **Done** (synced/archived/committed; commit 919a433) |
| slice-039-operational-queue-model | **Done** (synced/archived/committed; commit f43929b) |
| slice-040-bulk-operation-intent-model | **Done** (synced/archived/committed; commit 56e372c) |
| slice-041-operational-ux-application-ports | **Optional / Planned last** — proposal only |

Planning doc: `ai/planning/wave-7-operational-ux-foundation.md`. Backlog registry: `ai/backlog/mvp/index.md`.
