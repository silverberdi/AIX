> **Proposal phase:** These tasks describe apply-phase work only. **Do not modify `backend/src/` or `backend/tests/` until `/opsx:apply` after proposal approval.** No UI, API, persistence, runtime, cross-BC references, or `AIX.Operational.Contracts`. `AIX.Operational` references **`AIX.SharedKernel` only**.

## 1. Inspect solution and bounded context placement

- [x] 1.1 Confirm `backend/src/AIX.Operational/` exists (created by slice-037, extended by slice-038) and references **`AIX.SharedKernel` only**. Do **not** create a duplicate operational project or introduce `AIX.Operational.Contracts`.
- [x] 1.2 Confirm `backend/tests/AIX.Operational.Tests/` exists and references **`AIX.Operational` plus test packages only** — do **not** add `AIX.Security`, `AIX.Search`, `AIX.Metadata`, `AIX.Documents`, `AIX.Governance`, `AIX.Workflow`, or any `*.Contracts` references. Extend the existing test project; do **not** create a separate test project unless absent.
- [x] 1.3 Confirm slice-037/038 types (`OperationalWorkspace`, `OperationalWorkspaceId`, `OperationalWidgetDefinition`, `OperationalErrors`) are present and unchanged except for intentional `OperationalErrors` extensions in this slice.

## 2. Identity (`AIX.Operational` Domain)

- [x] 2.1 Add `OperationalQueueId` in `backend/src/AIX.Operational/Domain/` as `sealed record OperationalQueueId(Guid Value) : StronglyTypedId<Guid>(Value)` with a static `New()` factory, mirroring `OperationalWorkspaceId`.

## 3. Value objects (`AIX.Operational` Domain)

- [x] 3.1 Add `OperationalQueueName` as a `ValueObject` with private ctor, `public const int MaxLength = 200`, and static `Result<OperationalQueueName> Create(string value)` — reject null/empty/whitespace → `OperationalErrors.QueueNameRequired`; reject length > 200 → `OperationalErrors.QueueNameTooLong`; trim on success; value equality over normalized name.
- [x] 3.2 Add `OperationalQueueKind` as a `ValueObject` with a closed vocabulary of normalized lowercase codes: `inbox` (general intake grouping intent), `review` (review grouping intent), `triage` (assessment grouping intent). Expose static well-known instances (`Inbox`, `Review`, `Triage`) and static `Result<OperationalQueueKind> Create(string code)` — reject blank → `OperationalErrors.QueueKindRequired`; reject unknown codes → `OperationalErrors.QueueKindUnsupported`; normalize trim + lowercase on success; **no** UI- or execution-oriented terms in kind names or codes; **`triage` is assessment grouping intent only**, not automatic triage/classification behavior.
- [x] 3.3 Add `OperationalQueueScope` as a `ValueObject` wrapping an opaque trimmed non-empty string with `public const int MaxLength = 4000` and static `Result<OperationalQueueScope> Create(string value)` — reject blank → `OperationalErrors.QueueScopeRequired`; reject length > 4000 → `OperationalErrors.QueueScopeTooLong`; **no** `SearchCriteria`, document identities, or member collections; value equality over opaque value.
- [x] 3.4 Add `OperationalQueuePriorityIntent` as the **only** place where relative priority is modeled — a `ValueObject` wrapping a positive integer rank with static `Result<OperationalQueuePriorityIntent> Create(int rank)` — reject rank < 1 → `OperationalErrors.QueuePriorityIntentInvalid`; expose read-only `Rank`; lower rank values express higher operational intent priority; priority intent is **declarative only** — **no** runtime scheduling, item ordering, automatic triage/classification algorithms, or scheduler/dispatcher/handler semantics; value equality over rank.

## 4. Errors (`AIX.Operational` Domain)

- [x] 4.1 Extend `OperationalErrors` with `static readonly Error` fields: `QueueIdRequired`, `QueueWorkspaceIdRequired`, `QueueNameRequired`, `QueueNameTooLong`, `QueueKindRequired`, `QueueKindUnsupported`, `QueueScopeRequired`, `QueueScopeTooLong`, `QueuePriorityIntentInvalid` (codes following `Operational.Queue.*` style). Do **not** extend any other context's `*Errors` catalog.

## 5. Operational queue aggregate (`AIX.Operational` Domain)

- [x] 5.1 Add `OperationalQueue` deriving from `Entity<OperationalQueueId>` with read-only `WorkspaceId` (`OperationalWorkspaceId`), `Name`, `Kind`, `Scope`, and `PriorityIntent` properties and a private constructor.
- [x] 5.2 Implement static `Result<OperationalQueue> Create(OperationalQueueId id, OperationalWorkspaceId workspaceId, OperationalQueueName name, OperationalQueueKind kind, OperationalQueueScope scope, OperationalQueuePriorityIntent priorityIntent)` — `ArgumentNullException.ThrowIfNull` for null references; reject `Guid.Empty` queue identity → `OperationalErrors.QueueIdRequired`; reject `Guid.Empty` workspace identity → `OperationalErrors.QueueWorkspaceIdRequired`; compose already-valid value objects without re-validating their invariants inline; **no** workspace existence check; **no** widget reference; **no** membership collection.
- [x] 5.3 Keep the model pure: no `Rename`/`Rescope*`/`Reprioritize*` mutators, no domain events, no `IClock`/timestamps, no item ordering within queue, no `Application/`, no `Infrastructure/`, no `Contracts/`, and **no new production project references** beyond `AIX.SharedKernel`.

## 6. Tests (`backend/tests/AIX.Operational.Tests`)

- [x] 6.1 Add `OperationalQueueIdTests`: `New()` yields non-empty distinct ids; value equality per `StronglyTypedId<Guid>` convention; `OperationalQueueId` remains a distinct strongly typed Guid identity in `AIX.Operational.Domain`.
- [x] 6.2 Add value-object tests for `OperationalQueueName`, `OperationalQueueKind`, `OperationalQueueScope`, and `OperationalQueuePriorityIntent`: valid input succeeds with trimming/normalization; blank input fails with correct `OperationalErrors`; name > 200 and scope > 4000 fail; unknown kind codes fail with `QueueKindUnsupported`; known kind codes (`inbox`, `review`, `triage`) succeed with normalization; rank < 1 fails with `QueuePriorityIntentInvalid`; rank >= 1 succeeds; value equality for equal normalized values.
- [x] 6.3 Add `OperationalQueueTests`: factory succeeds with valid composed parts; `Guid.Empty` queue identity fails with `QueueIdRequired`; `Guid.Empty` workspace identity fails with `QueueWorkspaceIdRequired`; null part references throw; two queues with same name but different ids both succeed (no uniqueness enforcement); factory succeeds without verifying workspace existence; queue carries priority intent without item ordering surface.
- [x] 6.4 Extend `OperationalBoundaryTests`: assert queue types and extended `OperationalErrors` live in `AIX.Operational` under `AIX.Operational.Domain`; assert `AIX.Operational` production assembly references `AIX.SharedKernel` only (forbidden: `AIX.Documents`, `AIX.Documents.Contracts`, `AIX.Metadata`, `AIX.Metadata.Contracts`, `AIX.Search`, `AIX.Search.Contracts`, `AIX.Security`, `AIX.Security.Contracts`, `AIX.Governance`, `AIX.Workflow`); assert `AIX.Operational.Tests` project references `AIX.Operational` plus test packages only; assert no `AIX.Operational.Contracts` project in solution; guard queue types against forbidden UI/persistence/execution surface names, cross-BC namespace references, `SearchCriteria`/membership collection surface, and widget coupling requirements.

## 7. Verification (developer-run, local)

- [x] 7.1 Developer runs `cd backend && dotnet restore AIX.sln && dotnet build AIX.sln && dotnet test AIX.sln --verbosity normal`: build succeeds and full solution tests pass.
- [x] 7.2 Confirm no regression elsewhere: `AIX.Operational` references `AIX.SharedKernel` only; `AIX.Operational.Tests` references `AIX.Operational` plus test packages only; no `AIX.Operational.Contracts`; existing BCs unchanged; slice-021 and slice-026 remain deferred.
- [x] 7.3 Run `openspec validate slice-039-operational-queue-model` and `openspec validate --all`.

## 8. Control docs, lifecycle, and handoff

- [x] 8.1 Post-apply: after implementation is verified locally, update `ai/backlog/mvp/index.md`, `ai/tasks/current-task.md`, `ai/context/current-state.md`, and `ai/context/memory.md` to mark slice-039 implemented; pending sync/archive.
- [x] 8.2 Post-sync: after `/opsx:sync`, confirm canonical spec at `openspec/specs/operational-queue-model/spec.md` and update control docs to mark slice-039 synced; pending archive/commit.
- [x] 8.3 Post-archive: after `/opsx:archive`, confirm active change is removed, archived change exists under `openspec/changes/archive/`, mark archived `tasks.md` archive step complete, run `openspec validate --all`, and update control docs to mark slice-039 synced/archived; pending commit.
- [x] 8.4 Post-commit: after git commit, record the commit hash in control docs and mark slice-039 Done — synced/archived/committed (commit f43929b).
- [x] 8.5 Handoff: next focus is slice-040 planning/proposal only; slice-021 and slice-026 remain deferred, runtime search remains blocked, and slice-040/041 are not implemented prematurely.
