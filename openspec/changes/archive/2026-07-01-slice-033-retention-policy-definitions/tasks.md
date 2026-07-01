## 1. Retention vocabulary types (`AIX.Governance` Domain)

- [x] 1.1 Add `RetentionTrigger` enum in `backend/src/AIX.Governance/Domain/` with document-agnostic lifecycle anchors (at minimum `Creation`, `Completion`, `LastModification` per design).
- [x] 1.2 Add `StorageTierIntent` enum in `backend/src/AIX.Governance/Domain/` with canon-aligned members `Hot`, `Cool`, `Cold`, and `Archive`.
- [x] 1.3 Add `RetentionDuration` in `backend/src/AIX.Governance/Domain/` deriving from `ValueObject` with read-only `TotalDays` and static `Result<RetentionDuration> Create(int totalDays)` rejecting zero and negative values.

## 2. Errors (`AIX.Governance` Domain)

- [x] 2.1 Extend `GovernanceErrors` in `backend/src/AIX.Governance/Domain/` with retention-specific entries: `RetentionPolicyTypeMismatch`, `RetentionDurationInvalid`, `RetentionTriggerUnknown`, `StorageTierIntentUnknown` (codes following `Governance.Retention.*` style). Reuse existing `PolicyIdRequired` for empty policy identity on identity-based factories. Do NOT extend any other context's `*Errors` catalog.

## 3. Retention policy definition (`AIX.Governance` Domain)

- [x] 3.1 Add `RetentionPolicyDefinition` in `backend/src/AIX.Governance/Domain/` deriving from `ValueObject` with read-only `PolicyId` (`GovernancePolicyId`), `Duration` (`RetentionDuration`), `Trigger` (`RetentionTrigger`), `StorageTierIntent`, `IsImmutable`, and `IsLegalHoldCompatible`.
- [x] 3.2 Implement primary factory `Result<RetentionPolicyDefinition> Create(GovernancePolicy policy, RetentionDuration duration, RetentionTrigger trigger, StorageTierIntent storageTierIntent, bool isImmutable, bool isLegalHoldCompatible)` validating `policy.Type == GovernancePolicyType.Retention`; reject non-retention types → `RetentionPolicyTypeMismatch`; use `ArgumentNullException.ThrowIfNull` only for a genuinely null policy reference.
- [x] 3.3 Implement secondary factory `Result<RetentionPolicyDefinition> Create(GovernancePolicyId policyId, GovernancePolicyType policyType, RetentionDuration duration, RetentionTrigger trigger, StorageTierIntent storageTierIntent, bool isImmutable, bool isLegalHoldCompatible)` validating non-empty identity → reuse `PolicyIdRequired`; undefined `policyType` → `PolicyTypeUnknown`; defined but non-retention `policyType` (`policyType != GovernancePolicyType.Retention`) → `RetentionPolicyTypeMismatch`; `GovernancePolicyType.Retention` accepted; undefined trigger/tier via `Enum.IsDefined`.
- [x] 3.4 Keep the model pure and declarative: no expiry computation, no `IClock`, no execution/scheduling/disposition/tier-movement methods, no persistence hooks, no domain events, no `Infrastructure/`, no `Contracts/`, no `Application/`, and **no new project references**.

## 4. Tests (existing `backend/tests/AIX.Governance.Tests`)

- [x] 4.1 Add `RetentionDurationTests`: positive day count succeeds; zero fails with `RetentionDurationInvalid`; negative fails with `RetentionDurationInvalid`.
- [x] 4.2 Add `RetentionPolicyDefinitionTests` — happy paths: create from a valid retention `GovernancePolicy`; create from valid `GovernancePolicyId` + `GovernancePolicyType.Retention` with all tier intents (`Hot`, `Cool`, `Cold`, `Archive`); immutability and legal-hold flags stored as supplied (true/false).
- [x] 4.3 Add `RetentionPolicyDefinitionTests` — validation failures: non-retention `GovernancePolicy` fails with `RetentionPolicyTypeMismatch`; non-retention `policyType` on secondary factory fails with `RetentionPolicyTypeMismatch`; empty policy id fails with `PolicyIdRequired`; undefined trigger fails with `RetentionTriggerUnknown`; undefined storage tier intent fails with `StorageTierIntentUnknown`; null policy reference throws.
- [x] 4.4 Extend `GovernanceBoundaryTests`: assert `RetentionPolicyDefinition`, `RetentionDuration`, `RetentionTrigger`, `StorageTierIntent`, and extended `GovernanceErrors` live in `AIX.Governance` under `AIX.Governance.Domain`; assert `AIX.Governance` still references `AIX.SharedKernel` only (forbidden BC/contract references unchanged from slice-032); assert `RetentionPolicyDefinition` exposes no public execution, scheduling, disposition, legal-hold enforcement, expiry computation, deletion, or storage tier movement behavior (forbidden declared member names such as `Evaluate`, `Execute`, `Apply`, `Compute`, `Schedule`, `Disposition`, `DisposeContent`, `Destroy`, `Delete`, `DeleteContent`, `Enforce`, `Move`, `MoveTier`, `Transition`, `TransitionTier`, `Expire`). Keep existing `GovernancePlaceholderTests` and slice-032 tests.

## 5. Verification (developer-run, local)

- [x] 5.1 Developer runs `cd backend && dotnet restore AIX.sln && dotnet build AIX.sln && dotnet test AIX.sln --verbosity normal`: build succeeds and full solution tests pass.
- [x] 5.2 Confirm no regression elsewhere: `AIX.Governance` references `AIX.SharedKernel` only; no new projects; `AIX.Documents`, `AIX.Metadata`, `AIX.Search`, `AIX.Security`, and contract projects unchanged; slice-021 and slice-026 remain deferred.
- [x] 5.3 Run `openspec validate slice-033-retention-policy-definitions` and `openspec validate` (all changes pass).

## 6. Control docs and handoff

- [x] 6.1 Update `ai/backlog/mvp/index.md` (slice-033 status) and `ai/tasks/current-task.md` (current task + next step).
- [x] 6.2 Update `ai/context/current-state.md` and `ai/context/memory.md` with the retention policy definition model, deferred execution/persistence decisions, and the unchanged `AIX.SharedKernel`-only boundary.
- [x] 6.3 Hand off to slice-034 (audit event model); confirm **slice-021 and slice-026 remain deferred** and are not pulled forward.
- [ ] 6.4 After implementation review and approval, run `/opsx-sync`, validate, then `/opsx-archive`, validate again, and commit the closed slice.
