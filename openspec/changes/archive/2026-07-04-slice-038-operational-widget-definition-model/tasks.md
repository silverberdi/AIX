> **Proposal phase:** These tasks describe apply-phase work only. **Do not modify `backend/src/` or `backend/tests/` until `/opsx:apply` after proposal approval.** No UI, API, persistence, runtime, cross-BC references, or `AIX.Operational.Contracts`. `AIX.Operational` references **`AIX.SharedKernel` only**.

## 1. Inspect solution and bounded context placement

- [x] 1.1 Confirm `backend/src/AIX.Operational/` exists (created by slice-037) and references **`AIX.SharedKernel` only**. Do **not** create a duplicate operational project or introduce `AIX.Operational.Contracts`.
- [x] 1.2 Confirm `backend/tests/AIX.Operational.Tests/` exists and references **`AIX.Operational` plus test packages only** — do **not** add `AIX.Security`, `AIX.Search`, `AIX.Metadata`, `AIX.Documents`, `AIX.Governance`, `AIX.Workflow`, or any `*.Contracts` references. Extend the existing test project; do **not** create a separate test project unless absent.
- [x] 1.3 Confirm slice-037 types (`OperationalWorkspace`, `OperationalWorkspaceId`, `OperationalErrors`) are present and unchanged except for intentional `OperationalErrors` extensions in this slice.

## 2. Identity (`AIX.Operational` Domain)

- [x] 2.1 Add `OperationalWidgetId` in `backend/src/AIX.Operational/Domain/` as `sealed record OperationalWidgetId(Guid Value) : StronglyTypedId<Guid>(Value)` with a static `New()` factory, mirroring `OperationalWorkspaceId`.

## 3. Value objects (`AIX.Operational` Domain)

- [x] 3.1 Add `OperationalWidgetTitle` as a `ValueObject` with private ctor, `public const int MaxLength = 200`, and static `Result<OperationalWidgetTitle> Create(string value)` — reject null/empty/whitespace → `OperationalErrors.WidgetTitleRequired`; reject length > 200 → `OperationalErrors.WidgetTitleTooLong`; trim on success; value equality over normalized title.
- [x] 3.2 Add `OperationalWidgetType` as a `ValueObject` with a closed vocabulary of normalized lowercase codes: `summary` (declarative summary/count intent), `list` (declarative list intent), `action-set` (declarative grouped-action intent). Expose static well-known instances (`Summary`, `List`, `ActionSet`) and static `Result<OperationalWidgetType> Create(string code)` — reject blank → `OperationalErrors.WidgetTypeRequired`; reject unknown codes → `OperationalErrors.WidgetTypeUnsupported`; normalize trim + lowercase on success; **no** UI-oriented terms in type names or codes.
- [x] 3.3 Add `OperationalWidgetConfiguration` as a `ValueObject` wrapping an opaque trimmed non-empty string with `public const int MaxLength = 4000` and static `Result<OperationalWidgetConfiguration> Create(string value)` — reject blank → `OperationalErrors.WidgetConfigurationRequired`; reject length > 4000 → `OperationalErrors.WidgetConfigurationTooLong`; **no** layout metadata, renderer binding, or JSON parsing; value equality over opaque value.

## 4. Errors (`AIX.Operational` Domain)

- [x] 4.1 Extend `OperationalErrors` with `static readonly Error` fields: `WidgetIdRequired`, `WidgetWorkspaceIdRequired`, `WidgetTitleRequired`, `WidgetTitleTooLong`, `WidgetTypeRequired`, `WidgetTypeUnsupported`, `WidgetConfigurationRequired`, `WidgetConfigurationTooLong` (codes following `Operational.Widget.*` style). Do **not** extend any other context's `*Errors` catalog.

## 5. Operational widget definition aggregate (`AIX.Operational` Domain)

- [x] 5.1 Add `OperationalWidgetDefinition` deriving from `Entity<OperationalWidgetId>` with read-only `WorkspaceId` (`OperationalWorkspaceId`), `Title`, `Type`, and `Configuration` properties and a private constructor.
- [x] 5.2 Implement static `Result<OperationalWidgetDefinition> Create(OperationalWidgetId id, OperationalWorkspaceId workspaceId, OperationalWidgetTitle title, OperationalWidgetType type, OperationalWidgetConfiguration configuration)` — `ArgumentNullException.ThrowIfNull` for null references; reject `Guid.Empty` widget identity → `OperationalErrors.WidgetIdRequired`; reject `Guid.Empty` workspace identity → `OperationalErrors.WidgetWorkspaceIdRequired`; compose already-valid value objects without re-validating their invariants inline; **no** workspace existence check.
- [x] 5.3 Keep the model pure: no `Retitle`/`Reconfigure*` mutators, no domain events, no `IClock`/timestamps, no `Application/`, no `Infrastructure/`, no `Contracts/`, and **no new production project references** beyond `AIX.SharedKernel`.

## 6. Tests (`backend/tests/AIX.Operational.Tests`)

- [x] 6.1 Add `OperationalWidgetIdTests`: `New()` yields non-empty distinct ids; value equality per `StronglyTypedId<Guid>` convention; `OperationalWidgetId` remains a distinct strongly typed Guid identity in `AIX.Operational.Domain`, with its own type name, namespace, assembly, sealed record shape, and `StronglyTypedId<Guid>` base convention.
- [x] 6.2 Add value-object tests for `OperationalWidgetTitle`, `OperationalWidgetType`, and `OperationalWidgetConfiguration`: valid input succeeds with trimming/normalization; blank input fails with correct `OperationalErrors`; title > 200 and configuration > 4000 fail; unknown type codes fail with `WidgetTypeUnsupported`; known type codes (`summary`, `list`, `action-set`) succeed with normalization; value equality for equal normalized values.
- [x] 6.3 Add `OperationalWidgetDefinitionTests`: factory succeeds with valid composed parts; `Guid.Empty` widget identity fails with `WidgetIdRequired`; `Guid.Empty` workspace identity fails with `WidgetWorkspaceIdRequired`; null part references throw; two definitions with same title but different ids both succeed (no uniqueness enforcement); factory succeeds without verifying workspace existence.
- [x] 6.4 Extend `OperationalBoundaryTests`: assert widget types and extended `OperationalErrors` live in `AIX.Operational` under `AIX.Operational.Domain`; assert `AIX.Operational` production assembly references `AIX.SharedKernel` only (forbidden: `AIX.Documents`, `AIX.Documents.Contracts`, `AIX.Metadata`, `AIX.Metadata.Contracts`, `AIX.Search`, `AIX.Search.Contracts`, `AIX.Security`, `AIX.Security.Contracts`, `AIX.Governance`, `AIX.Workflow`); assert `AIX.Operational.Tests` project references `AIX.Operational` plus test packages only — do **not** add forbidden BC or `*.Contracts` project references; inspect assembly/project references via reflection and solution file content without importing forbidden types; assert no `AIX.Operational.Contracts` project in solution; guard widget types against forbidden UI/persistence/execution surface names and cross-BC namespace references.

## 7. Verification (developer-run, local)

- [x] 7.1 Developer runs `cd backend && dotnet restore AIX.sln && dotnet build AIX.sln && dotnet test AIX.sln --verbosity normal`: build succeeds and full solution tests pass.
- [x] 7.2 Confirm no regression elsewhere: `AIX.Operational` references `AIX.SharedKernel` only; `AIX.Operational.Tests` references `AIX.Operational` plus test packages only; no `AIX.Operational.Contracts`; existing BCs unchanged; slice-021 and slice-026 remain deferred.
- [x] 7.3 Run `openspec validate slice-038-operational-widget-definition-model` and `openspec validate --all`.

## 8. Control docs, lifecycle, and handoff

- [x] 8.1 Post-apply: after implementation is verified locally, update `ai/backlog/mvp/index.md`, `ai/tasks/current-task.md`, `ai/context/current-state.md`, and `ai/context/memory.md` to mark slice-038 implemented; pending sync/archive.
- [x] 8.2 Post-sync: after `/opsx:sync`, confirm canonical spec at `openspec/specs/operational-widget-definition-model/spec.md` and update control docs to mark slice-038 synced; pending archive/commit.
- [x] 8.3 Post-archive: after `/opsx:archive`, confirm active change is removed, archived change exists under `openspec/changes/archive/`, mark archived `tasks.md` archive step complete, run `openspec validate --all`, and update control docs to mark slice-038 synced/archived; pending commit.
- [x] 8.4 Post-commit: after git commit, record the commit hash in control docs and mark slice-038 Done — synced/archived/committed (commit 919a433).
- [x] 8.5 Handoff: set the next focus to slice-039 planning/proposal only; confirm slice-021 and slice-026 remain deferred, runtime search remains blocked, and slice-039+ are not implemented prematurely.
