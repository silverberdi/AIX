# Current Task

## Before you start

Load operational memory (read in order):

1. `ai/context/memory.md`
2. `ai/context/current-state.md`
3. `ai/context/active-decisions.md`
4. `ai/context/known-pitfalls.md`

Then continue with this file.

## Current task

**Current task: Wave 8 — Persistence Foundation pre-proposal alignment.**

- **Wave 8 planning document committed** at `5e44484` — `docs(planning): add wave 8 persistence foundation plan` (`ai/planning/wave-8-persistence-foundation.md`).
- **Post-Wave 7 cleanup / alignment complete** (commit f8f0379 — `docs(context): align post-wave-7 planning state`).
- **Wave 7 — Operational UX Foundation is closed and reviewed.** Wave 7 review: `docs/reviews/wave-7-operational-ux-foundation-review.md` (commit bcab40a). Post-Wave 7 roadmap/context review: `docs/reviews/post-wave-7-roadmap-context-review.md` (commit 9268999).
- **slice-037 through slice-041 are closed** — synced, archived, and committed (commits 76bf3a6, 919a433, f43929b, 56e372c, 9586cef).
- **No active OpenSpec changes.**

**`AIX.Operational`** delivers domain models (037–040) plus application ports (041): `OperationalWorkspaceDefinition`, `IOperationalWorkspaceDefinitionReader`, `EmptyOperationalWorkspaceDefinitionReader` under `Application/`. References **`AIX.SharedKernel` only**; no `AIX.Operational.Contracts`. Canonical spec: `openspec/specs/operational-ux-application-ports/spec.md`. Archived change: `openspec/changes/archive/2026-07-04-slice-041-operational-ux-application-ports/`.

**Verified:** full solution **755 passed / 0 failed**; `AIX.Operational.Tests` **238 passed / 0 failed**; `openspec validate --all` **23 passed / 0 failed**; working tree clean after commit 5e44484.

### Next step

1. **After this alignment:** create first OpenSpec proposal for **slice-042-persistence-foundation-decision**.
2. **Stop before proposal in this conversation** — do not create the OpenSpec proposal here.
3. **No implementation authorized** — no EF Core packages, no migrations, no DbContext, no adapters, no backend code.

**Guardrails preserved:** no UI/API/persistence/runtime code without an approved OpenSpec proposal; no cross-BC references without explicit contract decision; no persistence, EF Core, APIs, MediatR, DI, Infrastructure, UI, runtime execution, runtime search, background jobs, queue processors, event bus/outbox, governance runtime, retention execution, audit persistence, or cross-BC domain references. **slice-021 and slice-026 remain Deferred / Optional** — do not reopen. Runtime search stays blocked until explicitly planned.

### Wave 7 status (CLOSED / REVIEWED)

| Slice | Status |
|-------|--------|
| slice-037-operational-workspace-model | **Done** (synced/archived/committed; commit 76bf3a6) |
| slice-038-operational-widget-definition-model | **Done** (synced/archived/committed; commit 919a433) |
| slice-039-operational-queue-model | **Done** (synced/archived/committed; commit f43929b) |
| slice-040-bulk-operation-intent-model | **Done** (synced/archived/committed; commit 56e372c) |
| slice-041-operational-ux-application-ports | **Done** (synced/archived/committed; commit 9586cef) |

**Wave 7 review:** `docs/reviews/wave-7-operational-ux-foundation-review.md` (commit bcab40a). **Post-Wave 7 review:** `docs/reviews/post-wave-7-roadmap-context-review.md` (commit 9268999).

Planning doc: `ai/planning/wave-7-operational-ux-foundation.md`. Wave 8 planning doc: `ai/planning/wave-8-persistence-foundation.md`. Backlog registry: `ai/backlog/mvp/index.md`.
