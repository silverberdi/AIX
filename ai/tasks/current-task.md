# Current Task

## Before you start

Load operational memory (read in order):

1. `ai/context/memory.md`
2. `ai/context/current-state.md`
3. `ai/context/active-decisions.md`
4. `ai/context/known-pitfalls.md`

Then continue with this file.

## Current task

**Wave 4 planning — author the first Wave 4 OpenSpec proposal (not started).**

Wave 3 — Capture MVP core is **complete and reviewed**: slices 016–020 are Done and the **Wave 3 Domain Review** is **PASS** (2026-06-18, `docs/reviews/wave-3-domain-review.md`). OpenSpec config cleanup is **complete and committed**. The next task is to author the first Wave 4 OpenSpec proposal — only after confirming the Wave 4 objective and scope — **not** Wave 3 slice work and **not** Wave 4 implementation.

- Domain review: `docs/reviews/wave-3-domain-review.md`
- OpenSpec config: `openspec/config.yaml`
- Backlog registry: `ai/backlog/mvp/index.md`

### Next step

- Author the first Wave 4 OpenSpec proposal **only after** confirming the Wave 4 objective and scope (recorded below and in `ai/context/active-decisions.md`).

### Wave 4 planning decision (recorded 2026-06-19 — not started)

**Wave 4 = Search MVP Domain Foundation.** Decision recorded in `ai/context/active-decisions.md` and `ai/backlog/mvp/index.md`.

- Wave 4 stays **domain-first**: introduce a new **`AIX.Search`** bounded context + **passive search contracts**, plus pure domain/search modeling only.
- **Not** in Wave 4: persistence, EF Core, HTTP APIs, UI, MediatR, search infrastructure, full-text indexing, storage, or authorization filtering.
- **Objective:** model how completed documents become discoverable via structured, metadata-driven search (contracts + pure policies + Saved Search aggregate).
- **Candidate slices:** 022 (Search BC scaffold + projection contract), 023 (structured query/criteria model), 024 (pure search projection builder), 025 (Saved Search aggregate); **026 optional/deferred** (search match/evaluation policy). Slice files **not yet authored**.
- **Authorization filtering deferred to Wave 5**; **no runtime search exposure before security exists**.
- **Slice 021 remains deferred** and is not pulled forward by Wave 4.

This remains **planning only** — do not author Wave 4 slice files or start implementation before Wave 4 is explicitly greenlit through an OpenSpec proposal.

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
