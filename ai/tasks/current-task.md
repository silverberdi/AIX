# Current Task

## Before you start

Load operational memory (read in order):

1. `ai/context/memory.md`
2. `ai/context/current-state.md`
3. `ai/context/active-decisions.md`
4. `ai/context/known-pitfalls.md`

Then continue with this file.

## Current task

**Current task: slice-039 synced/archived — pending commit.**

- **slice-037 is closed** — synced, archived, and committed (commit 76bf3a6).
- **slice-038 is closed** — synced, archived, and committed (commit 919a433).
- **slice-039 is synced/archived** — implementation complete; canonical spec merged; change archived; pending commit.

Wave 7 — Operational UX Foundation is **in progress** (slices 037–038 closed; slice-039 synced/archived pending commit). **`AIX.Operational`** extended with operational workspace, widget definition, and queue models. slice-040–041 remain **planned only**.

**slice-039 summary (Synced/archived — pending commit):** Extended `backend/src/AIX.Operational/Domain/` with `OperationalQueue`, `OperationalQueueId`, `OperationalQueueName` (max 200), closed-vocabulary `OperationalQueueKind` (`inbox`/`review`/`triage`), opaque `OperationalQueueScope` (max 4000), declarative `OperationalQueuePriorityIntent` (positive rank; lower = higher intent), and extended `OperationalErrors` (`Operational.Queue.*`). Pure declarative model bound to same-BC `OperationalWorkspaceId` — no UI, persistence, APIs, application ports, events, clocks, mutators, workspace existence checks, widget coupling, membership enumeration, item ordering, or cross-BC references. Tests in `backend/tests/AIX.Operational.Tests` (**135 passed / 0 failed**). **Verified:** full solution **651 passed / 0 failed**; post-archive `openspec validate --all` **21 passed / 0 failed**. Canonical spec at `openspec/specs/operational-queue-model/spec.md`. Archived change at `openspec/changes/archive/2026-07-04-slice-039-operational-queue-model/`. No active OpenSpec change for slice-039.

### Next step

1. **Commit** slice-039 and record commit hash in control docs.
2. **Complete handoff** (tasks 8.4–8.5): mark slice-039 Done; set slice-040 to planning/proposal only.
3. **Do not start slice-040** until slice-039 is fully closed.

**Guardrails preserved:** no persistence, EF Core, APIs, MediatR, DI, Infrastructure, UI, runtime execution, runtime search, background jobs, queue processors, event bus/outbox, governance runtime, retention execution, audit persistence, or cross-BC domain references. **slice-021 and slice-026 remain Deferred / Optional.** Runtime search stays blocked until explicitly planned.

### Wave 7 status (IN PROGRESS)

| Slice | Status |
|-------|--------|
| slice-037-operational-workspace-model | **Done** (synced/archived/committed; commit 76bf3a6) |
| slice-038-operational-widget-definition-model | **Done** (synced/archived/committed; commit 919a433) |
| slice-039-operational-queue-model | **Synced/archived** — pending commit |
| slice-040-bulk-operation-intent-model | **Planned** |
| slice-041-operational-ux-application-ports | **Optional / Planned last** |

Planning doc: `ai/planning/wave-7-operational-ux-foundation.md`. Backlog registry: `ai/backlog/mvp/index.md`.
