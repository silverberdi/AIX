# Current Task

## Before you start

Load operational memory (read in order):

1. `ai/context/memory.md`
2. `ai/context/current-state.md`
3. `ai/context/active-decisions.md`
4. `ai/context/known-pitfalls.md`

Then continue with this file.

## Current task

**Current task: Prepare slice-040 OpenSpec proposal only.**

- **slice-037 is closed** — synced, archived, and committed (commit 76bf3a6).
- **slice-038 is closed** — synced, archived, and committed (commit 919a433).
- **slice-039 is closed** — synced, archived, and committed (commit f43929b).

Wave 7 — Operational UX Foundation is **in progress** (slices 037–039 closed). **`AIX.Operational`** extended with operational workspace, widget definition, and queue models. slice-040–041 remain **planned only**.

**slice-039 summary (Done — synced/archived/committed; commit f43929b):** Extended `backend/src/AIX.Operational/Domain/` with `OperationalQueue`, `OperationalQueueId`, `OperationalQueueName` (max 200), closed-vocabulary `OperationalQueueKind` (`inbox`/`review`/`triage`), opaque `OperationalQueueScope` (max 4000), declarative `OperationalQueuePriorityIntent` (positive rank; lower = higher intent), and extended `OperationalErrors` (`Operational.Queue.*`). Pure declarative model bound to same-BC `OperationalWorkspaceId` — no UI, persistence, APIs, application ports, events, clocks, mutators, workspace existence checks, widget coupling, membership enumeration, item ordering, or cross-BC references. Tests in `backend/tests/AIX.Operational.Tests` (**135 passed / 0 failed**). **Verified:** full solution **651 passed / 0 failed**; post-commit `openspec validate --all` **21 passed / 0 failed**. Canonical spec at `openspec/specs/operational-queue-model/spec.md`. Archived change at `openspec/changes/archive/2026-07-04-slice-039-operational-queue-model/`.

### Next step

1. **Prepare slice-040 OpenSpec proposal only** — bulk operation intent model (`slice-040-bulk-operation-intent-model`).
2. **Do not implement slice-040** until the proposal is reviewed and approved.
3. **No `/opsx:apply` for slice-040 yet.**
4. **Do not start slice-041.**

**Guardrails preserved:** no persistence, EF Core, APIs, MediatR, DI, Infrastructure, UI, runtime execution, runtime search, background jobs, queue processors, event bus/outbox, governance runtime, retention execution, audit persistence, or cross-BC domain references. **slice-021 and slice-026 remain Deferred / Optional.** Runtime search stays blocked until explicitly planned.

### Wave 7 status (IN PROGRESS)

| Slice | Status |
|-------|--------|
| slice-037-operational-workspace-model | **Done** (synced/archived/committed; commit 76bf3a6) |
| slice-038-operational-widget-definition-model | **Done** (synced/archived/committed; commit 919a433) |
| slice-039-operational-queue-model | **Done** (synced/archived/committed; commit f43929b) |
| slice-040-bulk-operation-intent-model | **Planned** — proposal only |
| slice-041-operational-ux-application-ports | **Optional / Planned last** |

Planning doc: `ai/planning/wave-7-operational-ux-foundation.md`. Backlog registry: `ai/backlog/mvp/index.md`.
