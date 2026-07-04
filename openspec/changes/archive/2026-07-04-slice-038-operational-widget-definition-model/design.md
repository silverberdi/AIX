## Context

Wave 7 is **Operational UX Foundation**, delivered **domain-first** per Path A from `docs/roadmap/wave-7-readiness-and-dependency-alignment.md` (`ai/planning/wave-7-operational-ux-foundation.md`). slice-037 is **closed** (synced/archived/committed; commit 76bf3a6) and established `AIX.Operational` with `OperationalWorkspace`, supporting value objects, and `OperationalErrors`. slice-038 is the **second** Wave 7 slice: declarative operational widget definitions that describe operational intent surfaces bound to workspace context.

**Current state (relevant facts):**

- `backend/src/AIX.Operational/` **exists** with `OperationalWorkspace`, `OperationalWorkspaceId`, `OperationalWorkspaceName`, `OperationalWorkspacePurpose`, `OperationalWorkspaceScope`, and `OperationalErrors`. Production references **`AIX.SharedKernel` only**; no `AIX.Operational.Contracts`.
- `backend/tests/AIX.Operational.Tests/` exists with validation, factory, and `OperationalBoundaryTests` (34 tests at slice-037 closure).
- Canonical spec: `openspec/specs/operational-workspace-model/spec.md`. OpenSpec validate **19 passed / 0 failed**; no active change before this proposal.
- **Naming discipline:** Avoid UI terms (`Component`, `Screen`, `Dashboard`, `Render`) and execution terms (`Processor`, `Executor`, `Worker`, `Job`). Use **operational** prefix on domain types.
- **Opaque configuration precedent:** `OperationalWorkspaceScope` and `GovernanceScopeReference` wrap trimmed non-empty opaque strings without parsing or cross-BC coupling. Widget configuration follows the same pattern at a larger max length.
- **Same-BC reference precedent:** Widget definitions reference `OperationalWorkspaceId` within `AIX.Operational` — not a cross-BC link. The aggregate does **not** verify workspace existence (structural validation only, matching slice-037).

**Constraints for this change:** The **proposal phase introduces no code**. **Do not modify `backend/src/` or `backend/tests/` until apply.** When applied, scope stays **pure Operational domain only** — widget definition types in `AIX.Operational/Domain/`, tests in `AIX.Operational.Tests`. No persistence, ports, APIs, events, UI, runtime, or cross-BC references. `AIX.Operational` references **`AIX.SharedKernel` only**; no `AIX.Operational.Contracts`.

## Goals / Non-Goals

**Goals:**

- Model a pure **`OperationalWidgetDefinition`** aggregate representing a **declarative operational intent surface** — identity, workspace reference, title, type, and opaque configuration.
- Provide **`OperationalWidgetId`** (`StronglyTypedId<Guid>` with `New()`), **`OperationalWidgetTitle`**, closed-vocabulary **`OperationalWidgetType`**, and opaque **`OperationalWidgetConfiguration`**.
- Bind each widget definition to an **`OperationalWorkspaceId`** (same BC) without existence or authorization checks.
- Validate **structural invariants** at construction via `Result`/`Result<T>` + extended **`OperationalErrors`**.
- Extend boundary tests to cover widget types and guard against UI/execution/cross-BC leakage.
- Resolve Wave 7 open question #4 (widgets independent of renderer/layout metadata) explicitly: configuration remains opaque; no Metadata references.

**Non-Goals:**

- No code or `backend/AIX.sln` edits in the **proposal phase**.
- No UI, Angular, PrimeNG, Avalon, dashboards, layout engines, screen rendering, or component mapping.
- No persistence, EF Core, repositories, APIs, MediatR, DI, Infrastructure, background jobs, queue processors, event bus/outbox.
- No runtime search, governance execution, retention enforcement, audit persistence, or security runtime adapters.
- No operational queues (039), bulk intent (040), or application ports (041).
- No references to Metadata layout types, renderer bindings, `SearchCriteria`, Security `AccessContext`/`TenantId`/`WorkspaceId`, `DocumentId`, or Workflow types.
- No `AIX.Operational.Contracts`, domain events, clocks/timestamps, lifecycle transitions, layout position/size, or global title uniqueness enforcement.
- No changes to any existing BC or contract project beyond extending `AIX.Operational`.
- No reopening slice-021 or slice-026; no opening slice-039 or later.

## Decisions

### 1. **Extend `AIX.Operational`** — do not create a new BC or contracts project

**Decision:** Add widget definition types to the existing `AIX.Operational` `Domain/` folder. Do **not** create a duplicate operational project, `AIX.Operational.Contracts`, or `Application/`/`Infrastructure/` folders.

**Rationale:** slice-037 approved `AIX.Operational` as the Wave 7 home. Widget definitions are operational UX foundation concepts belonging in the same BC as workspaces.

**Alternative considered (rejected):** Separate `AIX.Operational.Widgets` project — rejected; unnecessary fragmentation for a small cohesive domain model.

### 2. `OperationalWidgetDefinition` is an `Entity<OperationalWidgetId>` — not a `ValueObject`

`OperationalWidgetDefinition` derives from `Entity<OperationalWidgetId>` with read-only `WorkspaceId`, `Title`, `Type`, and `Configuration`.

**Rationale:** Widget definitions are distinguished by stable identity over time (queues and bulk intent in later slices may reference widget context). Mirrors `OperationalWorkspace` and `SavedSearch` entity patterns.

**Alternative considered (rejected):** `ValueObject` — rejected because later slices need a persistent identity anchor for operational definitions.

### 3. Widget binds to `OperationalWorkspaceId` — same-BC reference, no existence check

The aggregate carries `OperationalWorkspaceId WorkspaceId`. Factory rejects `Guid.Empty` workspace identity → `OperationalErrors.WidgetWorkspaceIdRequired`. It does **not** verify the workspace exists in any registry.

**Rationale:** Workspace and widget share the same BC; strongly-typed same-BC reference expresses organizational binding without cross-BC coupling. Existence checks require persistence not in scope.

**Alternative considered (rejected):** Opaque workspace reference string — rejected; weakens type safety within the BC where `OperationalWorkspaceId` already exists.

### 4. Title, type, and configuration are separate value objects

- **`OperationalWidgetTitle`**: trimmed non-empty string; **`MaxLength = 200`** (aligned with `OperationalWorkspaceName.MaxLength`).
- **`OperationalWidgetType`**: closed vocabulary value object with normalized lowercase codes:
  - `summary` — declarative summary/count intent
  - `list` — declarative list intent
  - `action-set` — declarative grouped-action intent  
  Static well-known instances (`Summary`, `List`, `ActionSet`) plus `Create(string code)` that normalizes (trim, lowercase) and validates against the known set. Unknown codes → `OperationalErrors.WidgetTypeUnsupported`.
- **`OperationalWidgetConfiguration`**: trimmed non-empty **opaque** string payload (`ValueObject`), mirroring `OperationalWorkspaceScope` — **not** parsed as JSON, **not** coupled to Metadata layout codes or renderer bindings; **`MaxLength = 4000`**.

**Rationale:** Resolves Wave 7 open question #4 (widgets independent of renderer metadata). Type vocabulary captures operational intent categories without UI framework terms. Opaque configuration allows future adapters to carry structured payloads without this slice interpreting them.

**Alternative considered (rejected):** Open string type vocabulary — rejected; too easy to drift into UI-specific type names before governance exists.

**Alternative considered (rejected):** C# `enum` for widget type — rejected; enums encourage switch-based rendering logic and complicate future extension without code changes.

### 5. Factory composes pre-validated value objects — aggregate does not re-validate strings inline

`OperationalWidgetDefinition.Create(OperationalWidgetId id, OperationalWorkspaceId workspaceId, OperationalWidgetTitle title, OperationalWidgetType type, OperationalWidgetConfiguration configuration)` accepts **already-valid** value objects. `ArgumentNullException.ThrowIfNull` for null references; rejects `Guid.Empty` widget identity → `OperationalErrors.WidgetIdRequired`; rejects `Guid.Empty` workspace identity → `OperationalErrors.WidgetWorkspaceIdRequired`.

**Rationale:** Value objects own invariant validation. Aggregate factory validates identities and composes parts — same pattern as `OperationalWorkspace.Create(...)`.

**Alternative considered (rejected):** Single factory accepting raw strings on the aggregate — rejected; splits validation responsibility.

### 6. **No lifecycle transitions, mutators, or domain events**

`OperationalWidgetDefinition` exposes no `Retitle`, `Reconfigure`, `RebindWorkspace`, or similar methods. No `Events/` folder additions.

**Rationale:** Declarative snapshot only; mutation semantics belong to persistence/application layers or explicit later slices.

### 7. **No global title uniqueness** — structural validation only

Factories validate non-empty trimmed strings, length bounds, and known type codes. They do **not** enforce uniqueness across widgets, workspaces, or registries.

**Rationale:** Uniqueness requires a registry/store not in scope. Matches slice-037 workspace name deferral.

### 8. **Extend `OperationalErrors`** — do not create a separate catalog

Add widget entries to the existing `OperationalErrors` static class:

- `WidgetIdRequired` (`Operational.Widget.Id.Required`)
- `WidgetWorkspaceIdRequired` (`Operational.Widget.WorkspaceId.Required`)
- `WidgetTitleRequired` (`Operational.Widget.Title.Required`)
- `WidgetTitleTooLong` (`Operational.Widget.Title.TooLong`)
- `WidgetTypeRequired` (`Operational.Widget.Type.Required`)
- `WidgetTypeUnsupported` (`Operational.Widget.Type.Unsupported`)
- `WidgetConfigurationRequired` (`Operational.Widget.Configuration.Required`)
- `WidgetConfigurationTooLong` (`Operational.Widget.Configuration.TooLong`)

**Rationale:** Single operational error catalog per BC; widget errors are namespaced under `Operational.Widget.*`.

### 9. Extend boundary tests — no new production or test project references beyond Operational

Extend `OperationalBoundaryTests` to include widget types. Assert:

1. **Type placement:** widget types live in `AIX.Operational` under `AIX.Operational.Domain`.
2. **Production reference isolation:** `AIX.Operational` still references **`AIX.SharedKernel` only**.
3. **Test project reference isolation:** `AIX.Operational.Tests` references **`AIX.Operational` plus test packages only** — do **not** add `AIX.Security`, `AIX.Search`, `AIX.Metadata`, `AIX.Documents`, `AIX.Governance`, `AIX.Workflow`, or any `*.Contracts` project references. Boundary tests inspect assembly/project references via reflection and solution file content without importing forbidden types.
4. **No forbidden surface:** guard widget types against UI (`Dashboard`, `Component`, `Screen`, `Render`, `Panel`), persistence (`Repository`, `Persist`, `Save`, `Load`), execution (`Processor`, `Executor`, `Job`, `Worker`), and cross-BC namespace references.
5. **No `AIX.Operational.Contracts` project** in solution.

**Rationale:** Wave 4/5/6 boundary tests are load-bearing. Widget modeling is especially prone to UI/renderer conflation. Test projects must not pull in forbidden BC assemblies to prove isolation.

## Risks / Trade-offs

| Risk | Mitigation |
|------|------------|
| Widget type vocabulary too narrow for future UX | Closed starter set (`summary`, `list`, `action-set`); extend via future slices with explicit OpenSpec approval |
| Opaque configuration feels abstract without UI validation | Accepted trade-off for Path A; runtime adapters deferred to future waves |
| Confusion between widget "type" and UI component types | `OperationalWidgetType` uses operational intent codes; spec and boundary tests forbid UI terms |
| Accidental Metadata layout coupling | Decision 4; opaque configuration; spec forbids layout/renderer references |
| Accidental cross-BC reference | Decision 9 + extended boundary tests; `AIX.SharedKernel`-only references |
| Pulling slice-039+ forward | Guardrails in proposal/tasks; hand off only after slice-038 closed |
| Workspace existence assumed at domain layer | Factory validates identity only; spec scenario confirms no registry lookup |

## Migration Plan

Not applicable for the proposal. When the slice is **applied** (separately, after approval):

1. Add widget domain types to `backend/src/AIX.Operational/Domain/`.
2. Extend `OperationalErrors` with widget entries.
3. Add widget validation, factory, and boundary tests to `AIX.Operational.Tests`.
4. Developer runs `dotnet restore/build/test` on `backend/AIX.sln`.
5. Update control docs and hand off to slice-039 planning/implementation only after slice-038 is closed; confirm slice-021 and slice-026 remain deferred.

## Open Questions

- **None blocking.** Aggregate vs. value object, same-BC workspace reference, closed type vocabulary, opaque configuration, max-length constants (title 200; configuration 4000), and no-contracts decision are fixed by Decisions 1–9.
- **Cosmetic only:** exact error message wording — settled at apply without changing model intent.
