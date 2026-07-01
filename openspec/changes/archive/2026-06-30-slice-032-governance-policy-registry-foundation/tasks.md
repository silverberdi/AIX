## 1. Identity, type vocabulary, and state (`AIX.Governance` Domain)

- [x] 1.1 Add `GovernancePolicyId` in `backend/src/AIX.Governance/Domain/` as `sealed record GovernancePolicyId(Guid Value) : StronglyTypedId<Guid>(Value)` with a static `New()` factory, mirroring `PrincipalId` / `SavedSearchId`. Reference `AIX.SharedKernel` only.
- [x] 1.2 Add `GovernancePolicyType` enum in `backend/src/AIX.Governance/Domain/` with canon-aligned members including at minimum `Retention` (e.g. `Retention`, `Immutability`, `Ocr`, `SearchVisibility`, `Versioning`, `Security`, `FileRequirement`).
- [x] 1.3 Add `GovernancePolicyState` enum in `backend/src/AIX.Governance/Domain/` with `Draft`, `Active`, `Disabled`, and `Archived` members per the policy-engine canon.

## 2. Errors (`AIX.Governance` Domain)

- [x] 2.1 Add a dedicated `GovernanceErrors` catalog (`backend/src/AIX.Governance/Domain/`) with `static readonly Error` fields for malformed policy input: `PolicyIdRequired`, `PolicyCodeRequired`, `PolicyNameRequired`, `PolicyTypeUnknown`, `PolicyStateUnknown` (codes following `Governance.Policy.*` style). Do NOT extend any other context's `*Errors` catalog.

## 3. Governance policy aggregate (`AIX.Governance` Domain)

- [x] 3.1 Add `GovernancePolicy` in `backend/src/AIX.Governance/Domain/` deriving from `Entity<GovernancePolicyId>` with read-only `Code`, `Name`, `Type`, and `State` properties and a private constructor.
- [x] 3.2 Implement static `Result<GovernancePolicy> Create(GovernancePolicyId id, string code, string name, GovernancePolicyType type, GovernancePolicyState state)` validating structural invariants only: reject empty identity (`Guid.Empty`) → `GovernanceErrors.PolicyIdRequired`; reject blank/whitespace code → `PolicyCodeRequired`; reject blank/whitespace name → `PolicyNameRequired`; reject undefined type → `PolicyTypeUnknown`; reject undefined state → `PolicyStateUnknown`; trim code/name on success; use `ArgumentNullException.ThrowIfNull` only for a genuinely null identity reference.
- [x] 3.3 Require explicit initial state at construction (no silent default-to-`Draft` overload). Do NOT add lifecycle transition methods (`Activate`, `Disable`, `Archive`, etc.).
- [x] 3.4 Keep the model pure and declarative: no retention definition fields, no evaluation/execution/assignment/resolution methods, no `IClock`/timestamps/domain events, no persistence hooks, no `Infrastructure/`, no `Contracts/`, no `Application/`, and **no new project references**.

## 4. Tests (existing `backend/tests/AIX.Governance.Tests`)

- [x] 4.1 Add identity tests: `GovernancePolicyId.New()` yields non-empty, distinct ids; value equality behaves per `StronglyTypedId<Guid>` convention.
- [x] 4.2 Add factory validation tests: valid input succeeds with trimmed code/name; `Guid.Empty` identity fails with `PolicyIdRequired`; blank code fails with `PolicyCodeRequired`; blank name fails with `PolicyNameRequired`; undefined type fails with `PolicyTypeUnknown`; undefined state fails with `PolicyStateUnknown`; null identity reference is a programming error (throws).
- [x] 4.3 Add policy type and state coverage tests: a `Retention` policy can be created; policies can be created in each lifecycle state (`Draft`, `Active`, `Disabled`, `Archived`); two policies with the same code but different ids both succeed (no uniqueness enforcement).
- [x] 4.4 Add `GovernanceBoundaryTests` (mirroring `SecurityBoundaryTests`): assert `GovernancePolicy`, `GovernancePolicyId`, `GovernancePolicyType`, `GovernancePolicyState`, and `GovernanceErrors` live in the `AIX.Governance` assembly under `AIX.Governance.Domain`; assert `AIX.Governance` references `AIX.SharedKernel` only (forbidden: `AIX.Documents`, `AIX.Documents.Contracts`, `AIX.Metadata`, `AIX.Metadata.Contracts`, `AIX.Search`, `AIX.Search.Contracts`, `AIX.Security`, `AIX.Security.Contracts`). Keep existing `GovernancePlaceholderTests`.

## 5. Verification (developer-run, local)

- [x] 5.1 Developer runs `cd backend && dotnet restore AIX.sln && dotnet build AIX.sln && dotnet test AIX.sln --verbosity normal`: build succeeds and full solution tests pass.
- [x] 5.2 Confirm no regression elsewhere: `AIX.Governance` references `AIX.SharedKernel` only; no new projects; `AIX.Documents`, `AIX.Metadata`, `AIX.Search`, `AIX.Security`, and contract projects unchanged; slice-021 and slice-026 remain deferred.
- [x] 5.3 Run `openspec validate slice-032-governance-policy-registry-foundation` and `openspec validate` (all changes pass).

## 6. Control docs and handoff

- [x] 6.1 Update `ai/backlog/mvp/index.md` (slice-032 status) and `ai/tasks/current-task.md` (current task + next step).
- [x] 6.2 Update `ai/context/current-state.md` and `ai/context/memory.md` with the governance policy registry model, deferred execution/persistence decisions, and the unchanged `AIX.SharedKernel`-only boundary.
- [x] 6.3 Hand off to slice-033 (retention policy definitions); confirm **slice-021 and slice-026 remain deferred** and are not pulled forward.
- [ ] 6.4 After implementation review and approval, run `/opsx-sync`, validate, then `/opsx-archive`, validate again, and commit the closed slice.
