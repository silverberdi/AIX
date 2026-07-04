## 1. Inspect solution and bounded context placement

- [x] 1.1 Inspect whether `backend/src/AIX.Operational/` exists in the solution. If absent and `AIX.Operational` is approved (per proposal/design), authorize creating it during this slice — do **not** create a duplicate under another name.
- [x] 1.2 Inspect `backend/AIX.sln` and existing test project layout (`backend/tests/`) to determine whether `AIX.Operational.Tests` exists or must be created. Follow conventions from `AIX.Governance.Tests` / `AIX.Security.Tests`.
- [x] 1.3 Confirm no `AIX.Operational.Contracts` project exists and that this slice does **not** introduce one.

## 2. Create `AIX.Operational` placeholder (if absent)

- [x] 2.1 If approved and absent, add `backend/src/AIX.Operational/AIX.Operational.csproj` (`net9.0`) referencing **`AIX.SharedKernel` only**.
- [x] 2.2 Add `AssemblyReference.cs` (`namespace AIX.Operational; public static class AssemblyReference;`).
- [x] 2.3 Register `AIX.Operational` in `backend/AIX.sln` under the `src` solution folder. Do **not** add `AIX.Operational.Contracts`.
- [x] 2.4 If absent, add `backend/tests/AIX.Operational.Tests/AIX.Operational.Tests.csproj` referencing `AIX.Operational` and test packages consistent with existing BC test projects.

## 3. Identity (`AIX.Operational` Domain)

- [x] 3.1 Add `OperationalWorkspaceId` in `backend/src/AIX.Operational/Domain/` as `sealed record OperationalWorkspaceId(Guid Value) : StronglyTypedId<Guid>(Value)` with a static `New()` factory, mirroring `GovernancePolicyId` / `PrincipalId`.

## 4. Value objects (`AIX.Operational` Domain)

- [x] 4.1 Add `OperationalWorkspaceName` as a `ValueObject` with private ctor, `public const int MaxLength = 200`, and static `Result<OperationalWorkspaceName> Create(string value)` — reject null/empty/whitespace → `OperationalErrors.WorkspaceNameRequired`; reject length > 200 → `OperationalErrors.WorkspaceNameTooLong`; trim on success; value equality over normalized name.
- [x] 4.2 Add `OperationalWorkspacePurpose` as a `ValueObject` with `public const int MaxLength = 500` and static `Result<OperationalWorkspacePurpose> Create(string value)` — reject blank → `OperationalErrors.WorkspacePurposeRequired`; reject length > 500 → `OperationalErrors.WorkspacePurposeTooLong`; trim on success; value equality over normalized purpose.
- [x] 4.3 Add `OperationalWorkspaceScope` as a `ValueObject` wrapping an opaque trimmed non-empty string with `public const int MaxLength = 500` and static `Result<OperationalWorkspaceScope> Create(string value)` — reject blank → `OperationalErrors.WorkspaceScopeRequired`; reject length > 500 → `OperationalErrors.WorkspaceScopeTooLong`; **no** Security `WorkspaceId`/`TenantId`/`AccessContext` references; value equality over opaque value.

## 5. Errors (`AIX.Operational` Domain)

- [x] 5.1 Add dedicated `OperationalErrors` catalog with `static readonly Error` fields: `WorkspaceIdRequired`, `WorkspaceNameRequired`, `WorkspaceNameTooLong`, `WorkspacePurposeRequired`, `WorkspacePurposeTooLong`, `WorkspaceScopeRequired`, `WorkspaceScopeTooLong` (codes following `Operational.Workspace.*` style). Do **not** extend any other context's `*Errors` catalog.

## 6. Operational workspace aggregate (`AIX.Operational` Domain)

- [x] 6.1 Add `OperationalWorkspace` deriving from `Entity<OperationalWorkspaceId>` with read-only `Name`, `Purpose`, and `Scope` properties and a private constructor.
- [x] 6.2 Implement static `Result<OperationalWorkspace> Create(OperationalWorkspaceId id, OperationalWorkspaceName name, OperationalWorkspacePurpose purpose, OperationalWorkspaceScope scope)` — `ArgumentNullException.ThrowIfNull` for null references; reject `Guid.Empty` identity → `OperationalErrors.WorkspaceIdRequired`; compose already-valid value objects without re-validating their invariants inline.
- [x] 6.3 Keep the model pure: no `Rename`/`Revise*` mutators, no domain events, no `IClock`/timestamps, no `Application/`, no `Infrastructure/`, no `Contracts/`, and **no new production project references** beyond `AIX.SharedKernel`.

## 7. Tests (`backend/tests/AIX.Operational.Tests`)

- [x] 7.1 Add `OperationalWorkspaceIdTests`: `New()` yields non-empty distinct ids; value equality per `StronglyTypedId<Guid>` convention; `OperationalWorkspaceId` is not interchangeable with Security `WorkspaceId` types (type-level distinction).
- [x] 7.2 Add value-object tests for `OperationalWorkspaceName`, `OperationalWorkspacePurpose`, and `OperationalWorkspaceScope`: valid input succeeds with trimming; blank input fails with correct `OperationalErrors`; input exceeding max length (name > 200; purpose/scope > 500) fails; value equality for equal normalized values.
- [x] 7.3 Add `OperationalWorkspaceTests`: factory succeeds with valid composed parts; `Guid.Empty` identity fails with `WorkspaceIdRequired`; null part references throw; two workspaces with same name but different ids both succeed (no uniqueness enforcement).
- [x] 7.4 Add `OperationalBoundaryTests` (mirroring `GovernanceBoundaryTests`): assert workspace types and `OperationalErrors` live in `AIX.Operational` under `AIX.Operational.Domain`; assert `AIX.Operational` references `AIX.SharedKernel` only (forbidden: `AIX.Documents`, `AIX.Documents.Contracts`, `AIX.Metadata`, `AIX.Metadata.Contracts`, `AIX.Search`, `AIX.Search.Contracts`, `AIX.Security`, `AIX.Security.Contracts`, `AIX.Governance`); assert no `AIX.Operational.Contracts` project in solution; guard against forbidden UI/persistence/execution surface names on workspace types.

## 8. Verification (developer-run, local)

- [x] 8.1 Developer runs `cd backend && dotnet restore AIX.sln && dotnet build AIX.sln && dotnet test AIX.sln --verbosity normal`: build succeeds and full solution tests pass.
- [x] 8.2 Confirm no regression elsewhere: `AIX.Operational` references `AIX.SharedKernel` only; no `AIX.Operational.Contracts`; existing BCs unchanged; slice-021 and slice-026 remain deferred.
- [x] 8.3 Run `openspec validate slice-037-operational-workspace-model` and `openspec validate --all`.

## 9. Control docs and handoff

- [x] 9.1 Update `ai/backlog/mvp/index.md` (slice-037 status) and `ai/tasks/current-task.md` after implementation is verified.
- [x] 9.2 Update `ai/context/current-state.md` and `ai/context/memory.md` with the operational workspace model and `AIX.SharedKernel`-only boundary.
- [x] 9.3 Prepare handoff guardrails for slice-038; confirm slice-021 and slice-026 remain deferred and slice-038+ are not started prematurely.
- [x] 9.4 Sync, archive, and validation complete. Canonical spec at `openspec/specs/operational-workspace-model/spec.md`. Archived change at `openspec/changes/archive/2026-07-04-slice-037-operational-workspace-model/`. `dotnet test backend/AIX.sln` passed (550 passed / 0 failed); post-archive `openspec validate --all` passed (19 passed / 0 failed). Pending commit only.
