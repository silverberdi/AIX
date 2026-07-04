# Current Task

## Before you start

Load operational memory (read in order):

1. `ai/context/memory.md`
2. `ai/context/current-state.md`
3. `ai/context/active-decisions.md`
4. `ai/context/known-pitfalls.md`

Then continue with this file.

## Current task

**Current task: slice-041 synced/archived — pending commit; Wave 7 review-ready pending commit.**

- **slice-037 is closed** — synced, archived, and committed (commit 76bf3a6).
- **slice-038 is closed** — synced, archived, and committed (commit 919a433).
- **slice-039 is closed** — synced, archived, and committed (commit f43929b).
- **slice-040 is closed** — synced, archived, and committed (commit 56e372c).
- **slice-041 is synced/archived** — application-layer operational UX ports implemented; delta spec synced; change archived; **pending commit**.

Wave 7 — Operational UX Foundation is **review-ready pending commit** (all slices 037–041 implemented; slice-041 awaits commit hash before Wave 7 is marked fully closed). **`AIX.Operational`** includes `Application/` with `OperationalWorkspaceDefinition`, `IOperationalWorkspaceDefinitionReader`, and `EmptyOperationalWorkspaceDefinitionReader`. Domain types (037–040) unchanged. **No active OpenSpec change** for slice-041. Canonical spec: `openspec/specs/operational-ux-application-ports/spec.md`. Archived change: `openspec/changes/archive/2026-07-04-slice-041-operational-ux-application-ports/`.

**slice-041 summary (Synced/archived — pending commit):** Added `backend/src/AIX.Operational/Application/` (namespace `AIX.Operational.Application`) with passive read model `OperationalWorkspaceDefinition` (composes workspace + widgets + queues + bulk intents; defensive copies; no domain type), sync port `IOperationalWorkspaceDefinitionReader.Read(OperationalWorkspaceId) → OperationalWorkspaceDefinition?`, and pure default `EmptyOperationalWorkspaceDefinitionReader` (returns `null` for every workspace id). No new project references; `AIX.Operational` still references `AIX.SharedKernel` only; no new domain types. Tests in `backend/tests/AIX.Operational.Tests` (**238 passed / 0 failed**). **Verified locally:** full solution **755 passed / 0 failed**; post-archive `openspec validate --all` **23 passed / 0 failed** (no active change).

### Next step

1. Commit slice-041 changes; record commit hash in control docs.
2. Mark slice-041 **Done (synced/archived/committed)** and Wave 7 **closed** after commit hash is recorded.
3. Prepare formal Wave 7 closure/review handoff — do **not** start the next wave without a new proposal.

**Guardrails preserved:** no persistence, EF Core, APIs, MediatR, DI, Infrastructure, UI, runtime execution, runtime search, background jobs, queue processors, event bus/outbox, governance runtime, retention execution, audit persistence, or cross-BC domain references. **slice-021 and slice-026 remain Deferred / Optional.** Runtime search stays blocked until explicitly planned.

### Wave 7 status (REVIEW-READY PENDING COMMIT)

| Slice | Status |
|-------|--------|
| slice-037-operational-workspace-model | **Done** (synced/archived/committed; commit 76bf3a6) |
| slice-038-operational-widget-definition-model | **Done** (synced/archived/committed; commit 919a433) |
| slice-039-operational-queue-model | **Done** (synced/archived/committed; commit f43929b) |
| slice-040-bulk-operation-intent-model | **Done** (synced/archived/committed; commit 56e372c) |
| slice-041-operational-ux-application-ports | **Synced/archived / pending commit** |

All planned Wave 7 slices (037–041) are implemented. Wave 7 formal closure awaits slice-041 commit.

Planning doc: `ai/planning/wave-7-operational-ux-foundation.md`. Backlog registry: `ai/backlog/mvp/index.md`.
