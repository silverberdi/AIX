# Current Task

## Before you start

Load operational memory (read in order):

1. `ai/context/memory.md`
2. `ai/context/current-state.md`
3. `ai/context/active-decisions.md`
4. `ai/context/known-pitfalls.md`

Then continue with this file.

## Current task

**Wave 4 preparation / planning — OpenSpec config cleanup.**

Wave 3 — Capture MVP core is **complete and reviewed**: slices 016–020 are Done and the **Wave 3 Domain Review** is **PASS** (2026-06-18, `docs/reviews/wave-3-domain-review.md`). The next task is Wave 4 preparation, beginning with OpenSpec config cleanup — **not** Wave 3 slice work and **not** Wave 4 implementation.

- Domain review: `docs/reviews/wave-3-domain-review.md`
- OpenSpec config: `openspec/config.yaml`
- Planning change: `openspec/changes/wave-3-capture-mvp-planning/`
- Backlog registry: `ai/backlog/mvp/index.md`

### Scope of Wave 4 preparation (OpenSpec config cleanup)

- Confirm `openspec/config.yaml` context reflects current reality (Wave 3 core complete; slice 021 deferred; Wave 4 planning is next, not yet started).
- Decide whether to archive the completed planning change `wave-3-capture-mvp-planning` (its tasks are done); archive only when explicitly ready and `openspec validate --all` passes.
- Tidy any stale change/spec references before Wave 4 planning artifacts are authored.

## Slice 021 — Deferred / Optional (not active work)

**slice-021-capture-context-contract** stays in the backlog as **deferred / optional**. It is **not** part of the core capture completion path (016–020) and does **not** block Wave 3 closure. It becomes necessary **only before** API/UI renderer slices or capture-context read-model work begin. Do not implement, start, or delete it now.

- Slice file (kept): `ai/backlog/mvp/wave-3-capture/slice-021-capture-context-contract.md`

## Wave 3 status (closed)

| Slice | Status |
|-------|--------|
| slice-016-capture-metadata-contracts | **Done** |
| slice-017-document-metadata-attachment | **Done** |
| slice-018-capture-validation-port | **Done** |
| slice-019-document-completion-readiness | **Done** |
| slice-020-complete-with-capture-enforcement | **Done** |
| slice-021-capture-context-contract | **Deferred / Optional** (does not block closure) |
| **Wave 3 Domain Review** | **Done — PASS** (`docs/reviews/wave-3-domain-review.md`) |

## Execution rules

1. **Do not start Wave 4 implementation** — this is preparation/planning only.
2. **Read before edit** — memory files above, the domain review, and relevant `docs/`.
3. **No drift** — no persistence, APIs, EF Core, MediatR, UI, or unrelated BCs.
4. **Do not implement or delete slice 021** — it remains deferred in the backlog.
5. **Minimal change** — config/planning hygiene only.

## Validation

```bash
openspec validate --all
```

(Backend build/tests unchanged from slice-020: full solution **218 passed / 0 failed**.)
