## 1. Operational workspace definition application read model (`AIX.Operational` Application)

- [x] 1.1 Add a new `backend/src/AIX.Operational/Application/` folder (namespace `AIX.Operational.Application`). Add `OperationalWorkspaceDefinition` as a passive application read model / snapshot (sealed immutable class or record — NOT a domain entity or value object) composing `OperationalWorkspace`, `IReadOnlyCollection<OperationalWidgetDefinition>`, `IReadOnlyCollection<OperationalQueue>`, and `IReadOnlyCollection<BulkOperationIntent>`. The type MUST be declarative only — NOT a repository, store, planner, processor, or UI concept. It references existing domain types from `AIX.Operational.Domain` but lives in `AIX.Operational.Application`.
- [x] 1.2 Add a static factory (e.g. `Create(...)`) that accepts already-valid domain instances, uses `ArgumentNullException.ThrowIfNull` for null workspace or collection references (programming errors), takes defensive copies into read-only collections, and does NOT re-validate child entity invariants or enforce cross-entity workspace-id consistency in this slice.
- [x] 1.3 Keep the read model pure: immutable/sealed, no I/O, no persistence, no mutators, no domain events, no search matching/scoring/ranking/evaluation, no queue processing, no bulk execution, and no cross-BC references. No behavior beyond construction/accessors.

## 2. Operational workspace definition reader boundary (`AIX.Operational` Application)

- [x] 2.1 Add the application port `IOperationalWorkspaceDefinitionReader` to `Application/` exposing a single sync method `OperationalWorkspaceDefinition? Read(OperationalWorkspaceId workspaceId)`. Both the interface and return type live in `AIX.Operational.Application`. The name MUST denote reading a composed operational workspace definition — NOT defining/registering (`*Registrar`), NOT a repository/store (`*Repository`/`*Store`), NOT a runtime provider/planner/processor/worker, and NOT a broad service (`*Service`).
- [x] 2.2 Keep the port a pure read boundary: a single `Read(OperationalWorkspaceId)` member returning an optional composed snapshot, no other methods/properties, no `Define`/`Register`/`Save`/`Load`/`Persist`/`Execute`/`Plan`/`Process`/`Publish`/`Enqueue`/`Dispatch`/`Outbox`/`Bus`/`Query`/`Search`/`Match`/`Rank`/`Score`/`Render` member, and no HTTP/MediatR/DI/transport concern. `ArgumentNullException.ThrowIfNull` for a null workspace identity reference (programming error). Sync only — no `Task`/`async`/`CancellationToken`. No `Result<T>` return on the port.

## 3. Empty default workspace definition reader (`AIX.Operational` Application)

- [x] 3.1 Add `EmptyOperationalWorkspaceDefinitionReader : IOperationalWorkspaceDefinitionReader` to `Application/` as a `public sealed class`. It MUST be stateless with no constructor dependencies.
- [x] 3.2 Implement `Read`: `ArgumentNullException.ThrowIfNull(workspaceId)`, then return `null` for EVERY workspace identity. It MUST NOT query persistence, compose definitions from a store, or perform I/O.
- [x] 3.3 Keep it pure: no repository/database/cache/external-service access; no existence checks against a store; no `IClock`, no timestamps, no domain events; no `Infrastructure/`, no `Contracts/` project; no DI registration.

## 4. References and isolation (`AIX.Operational` project)

- [x] 4.1 Add NO new production reference. Confirm `backend/src/AIX.Operational/AIX.Operational.csproj` still references `AIX.SharedKernel` only, and does NOT reference `AIX.Documents`, `AIX.Documents.Contracts`, `AIX.Metadata`, `AIX.Metadata.Contracts`, `AIX.Search`, `AIX.Search.Contracts`, `AIX.Security`, `AIX.Security.Contracts`, `AIX.Governance`, or any other bounded context. Create no new project (no duplicate `AIX.Operational`, no `AIX.Operational.Domain`, no `AIX.Operational.Contracts`). Do NOT add write/define ports, repository/store interfaces, separate widget/queue/bulk reader ports, or planner/provider ports.
- [x] 4.2 Do NOT modify existing domain types or factories (`OperationalWorkspace.Create`, `OperationalWidgetDefinition.Create`, `OperationalQueue.Create`, `BulkOperationIntent.Create`, and all other slice-037–040 types remain unchanged). Do NOT add any new type under `AIX.Operational.Domain/` in this slice.

## 5. Tests (existing `backend/tests/AIX.Operational.Tests`)

- [x] 5.1 Add `OperationalWorkspaceDefinition` tests: type lives in `AIX.Operational.Application`; factory carries workspace and defensive-copy collections; null workspace or null collection reference throws (programming error); surface exposes no save/load/persist/process/execute/search/render members; immutability/caller-collection isolation as appropriate.
- [x] 5.2 Add `EmptyOperationalWorkspaceDefinitionReader` tests: reading any well-formed workspace identity returns `null`; reading two equal identities yields equal (`null`) results; a null workspace identity reference throws (programming error); a fresh instance behaves identically (stateless, no I/O).
- [x] 5.3 Add boundary/surface tests for `IOperationalWorkspaceDefinitionReader`: it exposes only `OperationalWorkspaceDefinition? Read(OperationalWorkspaceId)` and no forbidden member (`Define`/`Register`/`Save`/`Load`/`Persist`/`Execute`/`Plan`/`Process`/`Publish`/`Enqueue`/`Dispatch`/`Outbox`/`Bus`/`Query`/`Search`/`Match`/`Rank`/`Score`/`Render`/`Repository`/`Store`); referenced types do not include forbidden BC namespace prefixes.
- [x] 5.4 Assert no write/define port, repository/store port, or separate widget/queue/bulk reader/provider/planner port exists in the `AIX.Operational` assembly.
- [x] 5.5 Extend `OperationalBoundaryTests` to assert `OperationalWorkspaceDefinition`, `IOperationalWorkspaceDefinitionReader`, and `EmptyOperationalWorkspaceDefinitionReader` all live in the `AIX.Operational` assembly under `AIX.Operational.Application`. Assert existing domain types remain under `AIX.Operational.Domain` and that **no new domain type** is introduced by slice-041. Leave the SharedKernel-only reference assertion unchanged.

## 6. Verification (developer-run, local)

- [x] 6.1 Developer runs `cd backend && dotnet restore AIX.sln && dotnet build AIX.sln && dotnet test AIX.sln --verbosity normal`: build succeeds and full solution tests pass (slice-041 adds the new application port tests and extended boundary tests to the prior passing baseline). Note any known pre-existing warnings as unrelated.
- [x] 6.2 Confirm no regression elsewhere: `AIX.Operational` references `AIX.SharedKernel` only; Documents/Metadata/Search/Security/Governance (+ contracts) are NOT referenced; slice-037–040 domain types and factories are unchanged; no new domain type was added; no duplicate/extra project was created; no repository/MediatR/DI/Infrastructure/API/runtime processor was added; slice-021 and slice-026 remain Deferred / Optional.
- [x] 6.3 Run `openspec validate slice-041-operational-ux-application-ports` (passes) and `openspec validate --all` (all specs pass).

## 7. Control docs — after apply (implementation complete, pre-sync)

- [x] 7.1 Update `ai/backlog/mvp/index.md` — slice-041 status reflects implemented/pending sync.
- [x] 7.2 Update `ai/tasks/current-task.md` — current work and next steps after apply.
- [x] 7.3 Update `ai/context/current-state.md` — Wave 7 / slice-041 progress, `AIX.Operational` now includes `Application/` layer.
- [x] 7.4 Update `ai/context/memory.md` — durable summary of `OperationalWorkspaceDefinition` (application read model in `AIX.Operational.Application`), `IOperationalWorkspaceDefinitionReader`, `EmptyOperationalWorkspaceDefinitionReader`, SharedKernel-only reference, no new domain types, deferred write/repository/runtime concerns.

## 8. Sync, archive, and validation

- [x] 8.1 Run `/opsx:sync` to merge delta spec into canonical `openspec/specs/operational-ux-application-ports/spec.md`.
- [x] 8.2 Confirm canonical spec under `openspec/specs/` matches the merged delta.
- [x] 8.3 Run `/opsx:archive` for slice-041; note archived change path under `openspec/changes/archive/`.
- [x] 8.4 Mark archived `tasks.md` checkboxes when applicable.
- [x] 8.5 Developer runs `openspec validate --all` after sync/archive.

## 9. Control docs — after sync and archive

- [x] 9.1 Update `ai/backlog/mvp/index.md` — slice-041 synced/archived state.
- [x] 9.2 Update `ai/tasks/current-task.md` — reflect synced/archived status; prepare Wave 7 closure handoff if slice-041 is the last slice.
- [x] 9.3 Update `ai/context/current-state.md` and `ai/context/memory.md` — synced/archived paths, canonical spec location, no active OpenSpec change for slice-041.

## 10. Commit and handoff

- [ ] 10.1 Commit slice-041 changes (after developer confirms local build/tests pass).
- [ ] 10.2 Record the **commit hash** in control docs (`ai/backlog/mvp/index.md`, `ai/tasks/current-task.md`, `ai/context/current-state.md`, `ai/context/memory.md`).
- [ ] 10.3 Mark slice-041 **Done (synced/archived/committed)**; confirm no active OpenSpec change remains for this slice.
- [ ] 10.4 If slice-041 completes Wave 7, set Wave 7 to closed/review-ready in control docs; do **not** start the next wave's implementation without a new proposal.
- [ ] 10.5 Confirm **slice-021 and slice-026 remain Deferred / Optional** and are not pulled forward; runtime search stays blocked until explicitly planned.
