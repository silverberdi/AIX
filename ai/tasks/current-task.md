# Current Task

## Before you start

Load operational memory (read in order):

1. `ai/context/memory.md`
2. `ai/context/current-state.md`
3. `ai/context/active-decisions.md`
4. `ai/context/known-pitfalls.md`

Then continue with this file.

## Current task

**Current task: slice-040 synced/archived — pending commit.**

- **slice-037 is closed** — synced, archived, and committed (commit 76bf3a6).
- **slice-038 is closed** — synced, archived, and committed (commit 919a433).
- **slice-039 is closed** — synced, archived, and committed (commit f43929b).
- **slice-040 is synced/archived** — canonical spec merged; change archived; pending commit.

Wave 7 — Operational UX Foundation is **in progress** (slices 037–039 closed; slice-040 synced/archived pending commit). **`AIX.Operational`** extended with operational workspace, widget definition, queue, and bulk operation intent models. slice-041 remains **planned only**.

**slice-040 summary (Synced/archived — pending commit):** Extended `backend/src/AIX.Operational/Domain/` with `BulkOperationIntent`, `BulkOperationIntentId`, closed-vocabulary `BulkOperationKind` (`assign`/`classify`/`tag`/`annotate`), opaque `BulkOperationTargetScope` (max 4000), declarative `BulkOperationTargetGroupingIntent` (`explicit-selection`/`scope-match`/`queue-context`), declarative `BulkOperationSafetyIntent` (positive `MaxTargetCount`, `RequiresConfirmation`, `RequiresPreview`), optional `BulkOperationReason` (max 500), and extended `OperationalErrors` (`Operational.BulkIntent.*`). Pure declarative model bound to same-BC `OperationalWorkspaceId` — no UI, persistence, APIs, application ports, events, clocks, mutators, workspace existence checks, widget/queue typed coupling, target enumeration, status/lifecycle, or cross-BC references. Tests in `backend/tests/AIX.Operational.Tests` (**215 passed / 0 failed**). **Verified locally:** full solution **732 passed / 0 failed**; post-archive `openspec validate --all` **22 passed / 0 failed** (no active change). Canonical spec at `openspec/specs/bulk-operation-intent-model/spec.md`. Archived change at `openspec/changes/archive/2026-07-04-slice-040-bulk-operation-intent-model/`.

### Next step

1. **Commit** — record commit hash in control docs.
2. **Hand off to slice-041 planning/proposal only** — do not implement slice-041 yet.

**Guardrails preserved:** no persistence, EF Core, APIs, MediatR, DI, Infrastructure, UI, runtime execution, runtime search, background jobs, queue processors, event bus/outbox, governance runtime, retention execution, audit persistence, or cross-BC domain references. **slice-021 and slice-026 remain Deferred / Optional.** Runtime search stays blocked until explicitly planned.

### Wave 7 status (IN PROGRESS)

| Slice | Status |
|-------|--------|
| slice-037-operational-workspace-model | **Done** (synced/archived/committed; commit 76bf3a6) |
| slice-038-operational-widget-definition-model | **Done** (synced/archived/committed; commit 919a433) |
| slice-039-operational-queue-model | **Done** (synced/archived/committed; commit f43929b) |
| slice-040-bulk-operation-intent-model | **Synced/archived** — pending commit |
| slice-041-operational-ux-application-ports | **Optional / Planned last** |

Planning doc: `ai/planning/wave-7-operational-ux-foundation.md`. Backlog registry: `ai/backlog/mvp/index.md`.
