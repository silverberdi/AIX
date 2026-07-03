## 1. Scope binding identity and scope reference (`AIX.Governance` Domain)

- [x] 1.1 Add `GovernanceScopeBindingId` in `backend/src/AIX.Governance/Domain/` as `sealed record` deriving from `StronglyTypedId<Guid>` with `New()` factory, mirroring `GovernancePolicyId` / `GovernanceAuditEventId`.
- [x] 1.2 Add `GovernanceScopeReference` deriving from `ValueObject` with static `Result<GovernanceScopeReference> Create(string value)` rejecting null/empty/whitespace-only input; expose trimmed opaque value. No `DocumentTypeId` or cross-BC types.

## 2. Errors (`AIX.Governance` Domain)

- [x] 2.1 Extend `GovernanceErrors` in `backend/src/AIX.Governance/Domain/` with scope-binding entries: `ScopeBindingIdRequired`, `ScopeReferenceRequired` (codes following `Governance.ScopeBinding.*` style). Reuse existing `PolicyIdRequired` for empty `GovernancePolicyId`. Do NOT extend any other context's `*Errors` catalog.

## 3. Governance scope binding (`AIX.Governance` Domain)

- [x] 3.1 Add `GovernanceScopeBinding` in `backend/src/AIX.Governance/Domain/` deriving from `Entity<GovernanceScopeBindingId>` with read-only `PolicyId` and `ScopeReference` properties and a private constructor.
- [x] 3.2 Implement static `Result<GovernanceScopeBinding> Create(GovernanceScopeBindingId bindingId, GovernancePolicyId policyId, GovernanceScopeReference scopeReference)` validating structural invariants only: reject empty binding id → `ScopeBindingIdRequired`; reject empty policy id → `PolicyIdRequired`; validate scope reference via its factory (or accept pre-validated reference); use `ArgumentNullException.ThrowIfNull` only for genuinely null identity/reference objects.
- [x] 3.3 Keep the model pure and declarative: no `IsEnabled`/binding state; no policy existence or document-type existence checks; no scope resolution; no audit event construction or emission (`GovernanceScopeBindingCreated` deferred to slice-036); no policy/retention execution; no `DateTimeOffset`/`IClock`; no persist/resolve/execute/emit members; no `Infrastructure/`, no `Contracts/`, no `Application/`, and **no new project references**.

## 4. Tests (existing `backend/tests/AIX.Governance.Tests`)

- [x] 4.1 Add `GovernanceScopeBindingIdTests` (consistent with `GovernancePolicyIdTests`): `GovernanceScopeBindingId.New()` yields a non-empty `Guid`; two generated ids are distinct; ids with the same underlying `Guid` value are equal.
- [x] 4.2 Add `GovernanceScopeReferenceTests`: non-whitespace opaque strings succeed with trimmed output; null/empty/whitespace fail with `ScopeReferenceRequired`.
- [x] 4.3 Add `GovernanceScopeBindingTests` — happy path: create with valid binding id, policy id, and scope reference; model exposes all three values.
- [x] 4.4 Add `GovernanceScopeBindingTests` — validation failures: empty binding id → `ScopeBindingIdRequired`; empty policy id → `PolicyIdRequired`; invalid scope reference propagates `ScopeReferenceRequired`.
- [x] 4.5 Add `GovernanceScopeBindingTests` — confirm binding creation does not construct or reference `GovernanceAuditEvent` (no audit emission in this slice).
- [x] 4.6 Extend `GovernanceBoundaryTests`: register new scope-binding types and extended `GovernanceErrors` in assembly/namespace assertions; assert `AIX.Governance` still references `AIX.SharedKernel` only; assert scope-binding types expose no persistence, resolution, messaging, or runtime members (forbidden names such as `Save`, `Publish`, `Emit`, `Resolve`, `Execute`, `Enqueue`, `Dispatch`, `Persist`, `Append`, `Outbox`, `Bus`); traverse referenced types from scope-binding types and forbid `AIX.Documents`, `AIX.Metadata`, `AIX.Search`, `AIX.Security` namespace prefixes. Keep existing slice-032/033/034 tests.

## 5. Verification (developer-run, local)

- [x] 5.1 Developer runs `cd backend && dotnet restore AIX.sln && dotnet build AIX.sln && dotnet test AIX.sln --verbosity normal`: build succeeds and full solution tests pass.
- [x] 5.2 Confirm no regression elsewhere: `AIX.Governance` references `AIX.SharedKernel` only; no new projects; `AIX.Documents`, `AIX.Metadata`, `AIX.Search`, `AIX.Security`, and contract projects unchanged; slice-021 and slice-026 remain deferred.
- [x] 5.3 Run `openspec validate slice-035-document-type-governance-scope-binding` and `openspec validate` (all changes pass).

## 6. Control docs and handoff

- [x] 6.1 Update `ai/backlog/mvp/index.md` (slice-035 status) and `ai/tasks/current-task.md` (current task + next step).
- [x] 6.2 Update `ai/context/current-state.md` and `ai/context/memory.md` with the scope binding model, opaque scope reference decision, deferred audit emission/resolution, and the unchanged `AIX.SharedKernel`-only boundary.
- [x] 6.3 Hand off to slice-036 (governance application boundary / ports); confirm **slice-021 and slice-026 remain deferred** and are not pulled forward.
- [x] 6.4 After implementation review and approval, run `/opsx-sync`, validate, then `/opsx-archive`, validate again, and commit the closed slice.
