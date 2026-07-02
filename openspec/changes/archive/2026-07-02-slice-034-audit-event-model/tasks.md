## 1. Audit identity and vocabulary (`AIX.Governance` Domain)

- [x] 1.1 Add `GovernanceAuditEventId` in `backend/src/AIX.Governance/Domain/` as `sealed record` deriving from `StronglyTypedId<Guid>` with `New()` factory.
- [x] 1.2 Add `GovernanceAuditEventType` enum in `backend/src/AIX.Governance/Domain/` with governance-scoped members: `PolicyCreated`, `PolicyStateChanged`, `RetentionDefinitionCreated`, `GovernanceScopeBindingCreated`.

## 2. Opaque reference and optional field value objects (`AIX.Governance` Domain)

- [x] 2.1 Add `GovernanceAuditActorReference` deriving from `ValueObject` with static `Result<GovernanceAuditActorReference> Create(string value)` rejecting null/empty/whitespace-only input; expose trimmed opaque value.
- [x] 2.2 Add `GovernanceAuditTargetReference` deriving from `ValueObject` with the same validation pattern as actor reference.
- [x] 2.3 Add optional `GovernanceAuditCorrelationId`, `GovernanceAuditCausationId`, and `GovernanceAuditDetails` value objects with `Create` factories; reject blank correlation/causation when supplied; details may be empty string when wrapper is provided.

## 3. Errors (`AIX.Governance` Domain)

- [x] 3.1 Extend `GovernanceErrors` in `backend/src/AIX.Governance/Domain/` with audit-specific entries: `AuditEventIdRequired`, `AuditEventTypeUnknown`, `AuditOccurredAtRequired`, `AuditActorReferenceRequired`, `AuditTargetReferenceRequired`, `AuditCorrelationIdRequired`, `AuditCausationIdRequired` (codes following `Governance.Audit.*` style). Reuse existing `PolicyIdRequired` for empty optional `GovernancePolicyId`. Do NOT extend any other context's `*Errors` catalog.

## 4. Governance audit event (`AIX.Governance` Domain)

- [x] 4.1 Add `GovernanceAuditEvent` in `backend/src/AIX.Governance/Domain/` deriving from `ValueObject` with read-only `EventId`, `EventType`, `OccurredAt`, `Actor`, `Target`, optional `PolicyId`, optional `CorrelationId`, optional `CausationId`, and optional `Details`.
- [x] 4.2 Implement static `Result<GovernanceAuditEvent> Create(...)` accepting caller-supplied `DateTimeOffset occurredAt`; reject `default(DateTimeOffset)` → `AuditOccurredAtRequired`; reject empty event id → `AuditEventIdRequired`; reject undefined event type via `Enum.IsDefined`; validate actor/target references via their factories; reject empty optional `GovernancePolicyId` when supplied → reuse `PolicyIdRequired`; use `ArgumentNullException.ThrowIfNull` only for genuinely null required reference objects (not for expected validation failures).
- [x] 4.3 Keep the model pure and evidence-only: no `DateTimeOffset.UtcNow` or `IClock`; no persist/publish/emit/enqueue/dispatch/append/outbox/bus members; no authorization or policy execution; no domain events; no `Infrastructure/`, no `Contracts/`, no `Application/`, and **no new project references**.

## 5. Tests (existing `backend/tests/AIX.Governance.Tests`)

- [x] 5.1 Add `GovernanceAuditEventIdTests` (consistent with `GovernancePolicyIdTests`): `GovernanceAuditEventId.New()` yields a non-empty `Guid`; two generated ids are distinct; ids with the same underlying `Guid` value are equal.
- [x] 5.2 Add `GovernanceAuditActorReferenceTests` and `GovernanceAuditTargetReferenceTests`: non-whitespace values succeed with trimmed output; null/empty/whitespace fail with appropriate `GovernanceErrors`.
- [x] 5.3 Add `GovernanceAuditEventTests` — happy paths: create with required fields only; create with optional `GovernancePolicyId`, correlation, causation, and details; each defined `GovernanceAuditEventType` accepted.
- [x] 5.4 Add `GovernanceAuditEventTests` — validation failures: empty event id → `AuditEventIdRequired`; undefined event type → `AuditEventTypeUnknown`; default occurred-at → `AuditOccurredAtRequired`; blank actor → `AuditActorReferenceRequired`; blank target → `AuditTargetReferenceRequired`; empty optional policy id → `PolicyIdRequired`; blank correlation/causation when supplied → respective audit errors.
- [x] 5.5 Extend `GovernanceBoundaryTests`: register new audit types and extended `GovernanceErrors` in assembly/namespace assertions; assert `AIX.Governance` still references `AIX.SharedKernel` only; assert audit types expose no persistence, outbox, or messaging members (forbidden names such as `Save`, `Publish`, `Emit`, `Enqueue`, `Dispatch`, `Persist`, `Append`, `Outbox`, `Bus`); traverse referenced types from audit types and forbid `AIX.Documents`, `AIX.Metadata`, `AIX.Search`, `AIX.Security` namespace prefixes. Keep existing slice-032/033 tests.

## 6. Verification (developer-run, local)

- [x] 6.1 Developer runs `cd backend && dotnet restore AIX.sln && dotnet build AIX.sln && dotnet test AIX.sln --verbosity normal`: build succeeds and full solution tests pass.
- [x] 6.2 Confirm no regression elsewhere: `AIX.Governance` references `AIX.SharedKernel` only; no new projects; `AIX.Documents`, `AIX.Metadata`, `AIX.Search`, `AIX.Security`, and contract projects unchanged; slice-021 and slice-026 remain deferred.
- [x] 6.3 Run `openspec validate slice-034-audit-event-model` and `openspec validate` (all changes pass).

## 7. Control docs and handoff

- [x] 7.1 Update `ai/backlog/mvp/index.md` (slice-034 status) and `ai/tasks/current-task.md` (current task + next step).
- [x] 7.2 Update `ai/context/current-state.md` and `ai/context/memory.md` with the audit event model, deferred persistence/messaging decisions, and the unchanged `AIX.SharedKernel`-only boundary.
- [x] 7.3 Hand off to slice-035 (document-type governance scope binding); confirm **slice-021 and slice-026 remain deferred** and are not pulled forward.
- [ ] 7.4 After implementation review and approval, run `/opsx-sync`, validate, then `/opsx-archive`, validate again, and commit the closed slice.
