## 1. Governance policy resolver boundary (`AIX.Governance` Application)

- [x] 1.1 Add a new `backend/src/AIX.Governance/Application/` folder (namespace `AIX.Governance.Application`). Add the application port `IGovernancePolicyResolver` exposing a single sync method `IReadOnlyCollection<GovernancePolicyId> Resolve(GovernanceScopeReference scopeReference)`. The name MUST denote resolving applicable policy identities for a scope — NOT executing policies (`*Executor`), NOT a broad service (`*Service`), and NOT a repository/store (`*Repository`/`*Store`).
- [x] 1.2 Keep the port a pure boundary contract: a single `Resolve(GovernanceScopeReference)` member returning policy identities (not full `GovernancePolicy` aggregates), no other methods/properties, no `Execute`/`Evaluate`/`Apply`/`Save`/`Load`/`Persist`/`Repository`/`Store`/`Publish`/`Enqueue`/`Dispatch`/`Outbox`/`Bus`/`Query`/`GetBindings` member, and no HTTP/MediatR/DI/transport concern. `ArgumentNullException.ThrowIfNull` for a null scope reference (programming error). Sync only — no `Task`/`async`/`CancellationToken`.

## 2. Governance audit event recorder boundary (`AIX.Governance` Application)

- [x] 2.1 Add `IGovernanceAuditEventRecorder` to `Application/` exposing a single sync method `void Record(GovernanceAuditEvent auditEvent)`. The name MUST denote accepting governance audit evidence for future recording — NOT persisting (`*Store`/`*Repository`), NOT publishing (`*Publisher`), and NOT a broad service (`*Service`).
- [x] 2.2 Keep the port a pure intent contract: a single `Record(GovernanceAuditEvent)` member, no `Result` return (recording intent only), no `Save`/`Persist`/`Publish`/`Enqueue`/`Dispatch`/`Outbox`/`Bus`/`Append` member, and no HTTP/MediatR/DI/transport concern. `ArgumentNullException.ThrowIfNull` for a null event (programming error). Sync only.

## 3. Empty default policy resolver (`AIX.Governance` Application)

- [x] 3.1 Add `EmptyGovernancePolicyResolver : IGovernancePolicyResolver` to `Application/` as a `public sealed class`. It MUST be stateless with no constructor dependencies.
- [x] 3.2 Implement `Resolve`: `ArgumentNullException.ThrowIfNull(scopeReference)`, then return an empty read-only collection (e.g. `Array.Empty<GovernancePolicyId>()`) for EVERY scope. It MUST NOT execute policies, evaluate retention, perform I/O, or materialize `GovernancePolicy` aggregates.
- [x] 3.3 Keep it pure: no repository/database/cache/external-service access; no binding lookup; no existence checks; no `IClock`, no timestamps, no domain events; no `Infrastructure/`, no `Contracts/` project; no DI registration.

## 4. No-op default audit recorder (`AIX.Governance` Application)

- [x] 4.1 Add `NoOpGovernanceAuditEventRecorder : IGovernanceAuditEventRecorder` to `Application/` as a `public sealed class`. It MUST be stateless with no constructor dependencies.
- [x] 4.2 Implement `Record`: `ArgumentNullException.ThrowIfNull(auditEvent)`, then complete without I/O (no-op). It MUST NOT persist, publish, enqueue, or dispatch the event.
- [x] 4.3 Keep it pure: no repository/database/bus/outbox/external-service access; no mutable event collection; no `Infrastructure/`, no `Contracts/` project; no DI registration.

## 5. References and isolation (`AIX.Governance` project)

- [x] 5.1 Add NO new production reference. Confirm `backend/src/AIX.Governance/AIX.Governance.csproj` still references `AIX.SharedKernel` only, and does NOT reference `AIX.Documents`, `AIX.Documents.Contracts`, `AIX.Metadata`, `AIX.Metadata.Contracts`, `AIX.Search`, `AIX.Search.Contracts`, `AIX.Security`, or `AIX.Security.Contracts`. Create no new project (no duplicate `AIX.Governance`, no `AIX.Governance.Domain`, no `AIX.Governance.Contracts`). Do NOT add `IGovernanceScopeBindingReader` or any repository interface.
- [x] 5.2 Do NOT modify existing domain types or factories (`GovernanceScopeBinding.Create` and all other slice-032–035 types remain unchanged; no audit emission from domain factories).

## 6. Tests (existing `backend/tests/AIX.Governance.Tests`)

- [x] 6.1 Add `EmptyGovernancePolicyResolver` tests: resolving any well-formed scope returns an empty collection; resolving two equal scopes yields equal (empty) results; a null scope reference throws (programming error); a fresh instance behaves identically (stateless, no I/O).
- [x] 6.2 Add `NoOpGovernanceAuditEventRecorder` tests: recording a valid `GovernanceAuditEvent` completes without throwing; recording does not persist or mutate state; a null event throws (programming error); a fresh instance behaves identically (stateless).
- [x] 6.3 Add boundary/surface tests for `IGovernancePolicyResolver`: it exposes only `IReadOnlyCollection<GovernancePolicyId> Resolve(GovernanceScopeReference)` and no forbidden member (`Execute`/`Evaluate`/`Apply`/`Save`/`Load`/`Persist`/`Repository`/`Store`/`Publish`/`Enqueue`/`Dispatch`/`Outbox`/`Bus`/`Query`/`GetBindings`); referenced types do not include forbidden BC namespace prefixes.
- [x] 6.4 Add boundary/surface tests for `IGovernanceAuditEventRecorder`: it exposes only `void Record(GovernanceAuditEvent)` and no forbidden member (`Save`/`Persist`/`Publish`/`Enqueue`/`Dispatch`/`Outbox`/`Bus`/`Append`); referenced types do not include forbidden BC namespace prefixes.
- [x] 6.5 Assert no `IGovernanceScopeBindingReader` (or equivalent binding-lookup port) exists in the `AIX.Governance` assembly.
- [x] 6.6 Extend `GovernanceBoundaryTests` to assert application port types (`IGovernancePolicyResolver`, `IGovernanceAuditEventRecorder`, `EmptyGovernancePolicyResolver`, `NoOpGovernanceAuditEventRecorder`) live in the `AIX.Governance` assembly under `AIX.Governance.Application`, while domain types remain under `AIX.Governance.Domain`. Leave the SharedKernel-only reference assertion unchanged.

## 7. Verification (developer-run, local)

- [x] 7.1 Developer runs `cd backend && dotnet restore AIX.sln && dotnet build AIX.sln && dotnet test AIX.sln --verbosity normal`: build succeeds and full solution tests pass (slice-036 adds the new application port tests and extended boundary tests to the prior passing baseline). Note any known pre-existing warnings as unrelated.
- [x] 7.2 Confirm no regression elsewhere: `AIX.Governance` references `AIX.SharedKernel` only; Documents/Metadata/Search/Security (+ contracts) are NOT referenced; all slice-032–035 domain types and factories are unchanged; no duplicate/extra project was created; no repository/MediatR/DI/Infrastructure/API was added; slice-021 and slice-026 remain Deferred / Optional.
- [x] 7.3 Run `openspec validate slice-036-governance-application-ports` (passes) and `openspec validate` (all changes pass).

## 8. Control docs and handoff

- [x] 8.1 Update `ai/backlog/mvp/index.md` (slice-036 status) and `ai/tasks/current-task.md` (current task + next step after Wave 6 completion).
- [x] 8.2 Update `ai/context/current-state.md` and `ai/context/memory.md` with the `IGovernancePolicyResolver` and `IGovernanceAuditEventRecorder` application ports, the pure `EmptyGovernancePolicyResolver` and `NoOpGovernanceAuditEventRecorder` defaults, the unchanged `AIX.SharedKernel`-only reference, and the deferred binding-reader/repository/persistence/runtime concerns.
- [x] 8.3 Record Wave 6 status (slice-036 is the last Wave 6 slice); confirm **slice-021 and slice-026 remain Deferred / Optional** and are not pulled forward.
- [x] 8.4 Run `/opsx-sync` then `/opsx-archive` for slice-036, then `openspec validate`, and commit (after the developer confirms local build/tests pass).
