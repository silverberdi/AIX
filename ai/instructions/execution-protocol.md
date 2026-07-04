# OpenSpec / Cursor Slice Lifecycle Protocol

This document defines the canonical lifecycle for vertical slices executed through OpenSpec and Cursor agents. Follow it to keep control docs aligned and avoid repeating long guardrails in every prompt.

## `/opsx` commands are Cursor slash commands

Commands such as `/opsx:propose`, `/opsx:apply`, `/opsx:sync`, `/opsx:archive`, and `/opsx:explore` are **Cursor slash commands** defined in `.cursor/commands/`. They are **not** shell commands.

- Do **not** run `/opsx:*` via the terminal.
- Shell commands such as `openspec validate` and `dotnet test` are developer-run verification steps, not substitutes for the Cursor workflow commands.

## Valid lifecycle states

Each slice progresses through these states in order:

```
Planned → Proposed → Applied (in implementation) → Implemented → Synced → Archived → Committed → Handoff
```

| State | Meaning |
|-------|---------|
| **Planned** | Slice exists in backlog/planning; no OpenSpec change yet. |
| **Proposed** | OpenSpec change created (`/opsx:propose`); proposal reviewed and approved before apply. |
| **Applied / In implementation** | `/opsx:apply` in progress; code and tests being written. |
| **Implemented** | Code complete; local build/tests confirmed by the developer. |
| **Synced** | `/opsx:sync` merged delta specs into canonical `openspec/specs/`. |
| **Archived** | `/opsx:archive` moved the change to `openspec/changes/archive/`. |
| **Committed** | Git commit recorded; control docs include the commit hash. |
| **Handoff** | Next slice set to **planning/proposal only**; current slice fully closed. |

## Hard rules

1. **Never apply before proposal/review/approval.** No `/opsx:apply` until the OpenSpec change is proposed and explicitly approved.
2. **Never sync or archive before implementation review and validation.** Developer must confirm local build/tests pass; run `openspec validate` for the change before sync/archive.
3. **Never start the next slice while closing the current slice.** Finish sync → archive → commit → control-doc handoff for slice *N* before proposing or applying slice *N+1*.
4. **Archive is not the final state.** After archive, commit and update control docs with the commit hash, then hand off to the next slice in planning-only mode.

## Mandatory documentation updates

Update control docs at each lifecycle checkpoint. Do not skip a checkpoint.

### After apply (implementation complete, pre-sync)

Update when implementation is verified locally:

- `ai/backlog/mvp/index.md` — slice status reflects implemented/pending sync
- `ai/tasks/current-task.md` — current work and next steps
- `ai/context/current-state.md` — wave/slice progress
- `ai/context/memory.md` — durable slice summary

### After sync

In addition to the above (reflect synced state):

- Confirm canonical specs under `openspec/specs/` match the merged delta

### After archive

In addition to the above (reflect archived state):

- Note archived change path under `openspec/changes/archive/`
- Mark the OpenSpec change as archived (no active change for this slice)
- Update archived `tasks.md` checkboxes when applicable (`openspec/changes/archive/<date>-<change>/tasks.md`)

### After commit

In addition to the above:

- Record the **commit hash** in control docs
- Move the closed slice to **Done (synced/archived/committed)**
- Set the **next slice to planning/proposal only** — do not start implementation
- Clear stale language such as "pending archive", "pending commit", or "active change"

## Required control-doc files

| File | Role |
|------|------|
| `ai/backlog/mvp/index.md` | Slice registry and statuses |
| `ai/tasks/current-task.md` | Live execution focus and guardrails |
| `ai/context/current-state.md` | Wave/slice progress snapshot |
| `ai/context/memory.md` | Durable operational memory |
| `openspec/changes/archive/.../tasks.md` | Archived task checklist (when applicable) |

## Planning vs live execution status

These files are **planning/alignment snapshots**, not live execution status:

- `ai/planning/wave-*.md`
- `docs/roadmap/wave-*-readiness*.md`

**Live execution status** is owned by:

- `ai/tasks/current-task.md`
- `ai/backlog/mvp/index.md`

Do not infer current implementation status from planning or readiness documents alone.

## Handoff checklist (after commit)

- [ ] Closed slice marked Done with commit hash
- [ ] No active OpenSpec change for the closed slice
- [ ] `openspec validate --all` passes
- [ ] Next slice listed as **planning/proposal only**
- [ ] No `/opsx:apply` authorized for the next slice until proposal approval
