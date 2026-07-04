# Current Task

## Before you start

Load operational memory (read in order):

1. `ai/context/memory.md`
2. `ai/context/current-state.md`
3. `ai/context/active-decisions.md`
4. `ai/context/known-pitfalls.md`

Then continue with this file.

## Current task

**Current task: Wave 7 closed / review-ready — prepare Wave 7 domain/application review.**

- **slice-037 through slice-041 are closed** — synced, archived, and committed (commits 76bf3a6, 919a433, f43929b, 56e372c, 9586cef).
- **Wave 7 — Operational UX Foundation is closed / review-ready.** All planned slices (037–041) are **Done (synced/archived/committed)**.
- **No active OpenSpec changes.**

**`AIX.Operational`** delivers domain models (037–040) plus application ports (041): `OperationalWorkspaceDefinition`, `IOperationalWorkspaceDefinitionReader`, `EmptyOperationalWorkspaceDefinitionReader` under `Application/`. References **`AIX.SharedKernel` only**; no `AIX.Operational.Contracts`. Canonical spec: `openspec/specs/operational-ux-application-ports/spec.md`. Archived change: `openspec/changes/archive/2026-07-04-slice-041-operational-ux-application-ports/`.

**Verified:** full solution **755 passed / 0 failed**; `AIX.Operational.Tests` **238 passed / 0 failed**; post-commit `openspec validate --all` **23 passed / 0 failed**; working tree clean.

### Next step

1. Prepare Wave 7 domain/application review.
2. Do **not** start the next wave implementation.
3. Do **not** create a next-wave OpenSpec proposal unless explicitly requested.

**Guardrails preserved:** no persistence, EF Core, APIs, MediatR, DI, Infrastructure, UI, runtime execution, runtime search, background jobs, queue processors, event bus/outbox, governance runtime, retention execution, audit persistence, or cross-BC domain references. **slice-021 and slice-026 remain Deferred / Optional** — do not reopen. Runtime search stays blocked until explicitly planned.

### Wave 7 status (CLOSED / REVIEW-READY)

| Slice | Status |
|-------|--------|
| slice-037-operational-workspace-model | **Done** (synced/archived/committed; commit 76bf3a6) |
| slice-038-operational-widget-definition-model | **Done** (synced/archived/committed; commit 919a433) |
| slice-039-operational-queue-model | **Done** (synced/archived/committed; commit f43929b) |
| slice-040-bulk-operation-intent-model | **Done** (synced/archived/committed; commit 56e372c) |
| slice-041-operational-ux-application-ports | **Done** (synced/archived/committed; commit 9586cef) |

Planning doc: `ai/planning/wave-7-operational-ux-foundation.md`. Backlog registry: `ai/backlog/mvp/index.md`.
