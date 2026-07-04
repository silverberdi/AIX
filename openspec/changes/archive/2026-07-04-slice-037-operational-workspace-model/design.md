## Context

Wave 7 is **Operational UX Foundation**, delivered **domain-first** per Path A from `docs/roadmap/wave-7-readiness-and-dependency-alignment.md` (`ai/planning/wave-7-operational-ux-foundation.md`, dated 2026-07-04). Waves 0–6 are closed. slice-037 is the **lowest-dependency** Wave 7 building block: a stable declarative operational workspace model that every later Wave 7 slice builds on.

**Current state (relevant facts):**

- `backend/src/AIX.Operational/` **does not exist**. No operational bounded context, test project, or OpenSpec canonical spec exists yet. slice-037 **creates** the BC during apply — it does **not** extend an existing operational project and must **not** duplicate a differently-named placeholder if one appears later without approval.
- `AIX.SharedKernel.Primitives` provides `Result`, `Result<T>`, `Error`, `StronglyTypedId<TValue>`, `Entity<TId>`, and `ValueObject`. Established conventions: strongly-typed IDs are `sealed record XId(Guid Value) : StronglyTypedId<Guid>` with `New()`; value objects use private ctor + static `Result<T> Create(...)` + dedicated `*Errors` catalog; aggregates compose validated value objects; `ArgumentNullException.ThrowIfNull` only for programming errors.
- **Security naming collision:** `AIX.Security` already owns `WorkspaceId` for **tenant isolation** (`slice-028`). Wave 7 operational workspaces are a **different concept** — organizational units for operational work surfaces. The `Operational` prefix on all domain types and an **opaque** `OperationalWorkspaceScope` (not `Security.WorkspaceId`) prevent accidental coupling.
- **Opaque scope precedent:** `GovernanceScopeReference` (`slice-035`) wraps a trimmed non-empty opaque string without referencing `DocumentTypeId` or other BC types. `OperationalWorkspaceScope` follows the same pattern.
- Boundary discipline (Wave 4/5/6 precedent): BCs reference `AIX.SharedKernel` only unless a reviewed contract consumer exists; boundary tests guard forbidden references.

**Constraints for this change:** The **proposal phase introduces no code**. When applied, scope stays **pure Operational domain only** — workspace model types in `AIX.Operational/Domain/`, tests in a dedicated test project. No persistence, ports, APIs, events, UI, or cross-BC references.

## Goals / Non-Goals

**Goals:**

- **Approve `AIX.Operational`** as the bounded context owning Wave 7 operational UX foundation concepts.
- Model a pure **`OperationalWorkspace`** aggregate representing a **declarative operational work surface** — identity, name, purpose, and opaque scope.
- Provide **`OperationalWorkspaceId`** (`StronglyTypedId<Guid>` with `New()`), **`OperationalWorkspaceName`**, **`OperationalWorkspacePurpose`**, and **`OperationalWorkspaceScope`** (opaque string value object).
- Validate **structural invariants** at construction via `Result`/`Result<T>` + dedicated **`OperationalErrors`**.
- Lock boundary decisions: new `AIX.Operational` project, `AIX.SharedKernel`-only references, no contracts, no cross-BC coupling, boundary regression test.
- Resolve Wave 7 open question #1 (BC name) and #3 (workspace scope opacity) explicitly.

**Non-Goals:**

- No code or `backend/AIX.sln` edits in the **proposal phase**.
- No UI, Angular, PrimeNG, Avalon, dashboards, layout engines, or renderer runtime.
- No persistence, EF Core, repositories, APIs, MediatR, DI, Infrastructure, background jobs, queue processors, event bus/outbox.
- No runtime search, governance execution, retention enforcement, audit persistence, or security runtime adapters.
- No operational widgets (038), queues (039), bulk intent (040), or application ports (041).
- No references to Security `WorkspaceId`, `TenantId`, `AccessContext`, `SearchCriteria`, `DocumentId`, `GovernanceScopeReference`, Metadata layout types, or Workflow types.
- No `AIX.Operational.Contracts`, domain events, clocks/timestamps, lifecycle transitions, or global name uniqueness enforcement.
- No changes to any existing BC or contract project.
- No reopening slice-021 or slice-026; no opening slice-038 or later.

## Decisions

### 1. **Approve `AIX.Operational` as the bounded context** — reject alternatives

**Decision:** Create a **new** bounded context named **`AIX.Operational`** during apply. Reject `AIX.Operations` (implies execution/runtime), `AIX.OperationalUx` (implies UI coupling), and placement in existing BCs (`Search`, `Security`, `Governance`, `Metadata`, `Documents`, `Workflow`).

**Rationale:** Wave 7 planning (`ai/planning/wave-7-operational-ux-foundation.md` §6) analyzed BC fit and recommends `AIX.Operational`. Operational work-surface concepts are orthogonal to search query intent, security access control, governance policy execution, metadata schemas, document lifecycle, and workflow approvals. A dedicated BC follows the Wave 4/5/6 pattern of purpose-built contexts.

**Alternative considered (rejected):** Extend `AIX.Security` with operational workspace — rejected because Security `WorkspaceId` already models tenant isolation; mixing operational UX organization into Security would conflate two distinct ubiquitous-language terms.

### 2. `OperationalWorkspace` is an `Entity<OperationalWorkspaceId>` — not a `ValueObject`

`OperationalWorkspace` derives from `Entity<OperationalWorkspaceId>` with read-only `Name`, `Purpose`, and `Scope` (validated value objects).

**Rationale:** Workspaces are distinguished by stable identity over time (widgets, queues, and bulk intent in later slices will reference workspace context). Mirrors `GovernancePolicy`, `SavedSearch`, and `SecurityPrincipal` entity patterns.

**Alternative considered (rejected):** `ValueObject` — rejected because later slices need a persistent identity anchor for operational definitions bound to a workspace.

### 3. Name, purpose, and scope are separate value objects — scope is **opaque**

- **`OperationalWorkspaceName`**: trimmed non-empty string; **`MaxLength = 200`** (aligned with `SavedSearch.MaxNameLength`).
- **`OperationalWorkspacePurpose`**: trimmed non-empty string describing declarative operational intent (open vocabulary, not an enum — avoids premature categorization before widgets/queues exist); **`MaxLength = 500`**.
- **`OperationalWorkspaceScope`**: trimmed non-empty **opaque** string (`ValueObject`), mirroring `GovernanceScopeReference` — **not** parsed, **not** coupled to Security `WorkspaceId`/`TenantId`/`AccessContext`; **`MaxLength = 500`**.

**Rationale:** Resolves Wave 7 open question #3 (opaque scope safest). Adapters at application/infrastructure layers (future waves) map Security tenant/workspace context to opaque scope strings; this slice models intent only.

**Alternative considered (rejected):** Structured scope referencing `TenantId` + `WorkspaceId` — rejected; would couple Operational BC to Security domain types and confuse Security `WorkspaceId` with operational workspace identity.

### 4. Factory composes pre-validated value objects — aggregate does not re-validate strings inline

`OperationalWorkspace.Create(OperationalWorkspaceId id, OperationalWorkspaceName name, OperationalWorkspacePurpose purpose, OperationalWorkspaceScope scope)` accepts **already-valid** value objects. `ArgumentNullException.ThrowIfNull` for null references; rejects `Guid.Empty` identity → `OperationalErrors.WorkspaceIdRequired`.

**Rationale:** Value objects own their invariant validation (`OperationalErrors` entries for name/purpose/scope). The aggregate factory validates identity and composes parts — same composition pattern as `AccessContext.Create(SecurityPrincipal, TenantId, WorkspaceId)` and `GovernanceScopeBinding.Create(..., GovernanceScopeReference)`.

**Alternative considered (rejected):** Single factory accepting raw strings on the aggregate — rejected; splits validation responsibility and weakens value-object reuse in later slices.

### 5. **No lifecycle transitions, mutators, or domain events**

`OperationalWorkspace` exposes no `Rename`, `RevisePurpose`, `RebindScope`, or similar methods. No `Events/` folder additions.

**Rationale:** This slice establishes the declarative snapshot only. Mutation semantics belong to persistence/application layers or explicit later slices.

### 6. **No global name uniqueness** — structural validation only

Factories validate non-empty trimmed strings and length bounds (`OperationalWorkspaceName` max 200; `OperationalWorkspacePurpose` and `OperationalWorkspaceScope` max 500). They do **not** enforce uniqueness across workspaces, tenants, or registries.

**Rationale:** Uniqueness requires a registry/store not in scope. Matches `GovernancePolicy` code-uniqueness deferral.

### 7. Dedicated `OperationalErrors` catalog; no other catalog extended

Add `public static class OperationalErrors` with entries such as:

- `WorkspaceIdRequired` (`Operational.Workspace.Id.Required`)
- `WorkspaceNameRequired` (`Operational.Workspace.Name.Required`)
- `WorkspaceNameTooLong` (`Operational.Workspace.Name.TooLong`)
- `WorkspacePurposeRequired` (`Operational.Workspace.Purpose.Required`)
- `WorkspacePurposeTooLong` (`Operational.Workspace.Purpose.TooLong`)
- `WorkspaceScopeRequired` (`Operational.Workspace.Scope.Required`)
- `WorkspaceScopeTooLong` (`Operational.Workspace.Scope.TooLong`)

**Rationale:** Each BC owns its error catalog. Operational errors stay self-contained.

### 8. Create `AIX.Operational` placeholder + test project during apply; **no** `AIX.Operational.Contracts`

During apply:

1. Add `backend/src/AIX.Operational/AIX.Operational.csproj` referencing `AIX.SharedKernel` only.
2. Add `AssemblyReference.cs` (`namespace AIX.Operational; public static class AssemblyReference;`).
3. Register project in `backend/AIX.sln` under the `src` solution folder.
4. Add `backend/tests/AIX.Operational.Tests/` referencing `AIX.Operational` (+ test packages per existing test project conventions).

**Rationale:** Mirrors Governance/Security placeholder creation precedent. No contract project because no cross-BC passive consumer exists in this slice (same rule as Wave 6 Governance).

### 9. Boundary tests prevent cross-BC coupling and UI/runtime leakage

Add `OperationalBoundaryTests` asserting:

1. **Type placement:** workspace types and `OperationalErrors` live in `AIX.Operational` under `AIX.Operational.Domain`.
2. **Reference isolation:** `AIX.Operational` references **`AIX.SharedKernel` only** — forbidden: `AIX.Documents`, `AIX.Documents.Contracts`, `AIX.Metadata`, `AIX.Metadata.Contracts`, `AIX.Search`, `AIX.Search.Contracts`, `AIX.Security`, `AIX.Security.Contracts`, `AIX.Governance`, `AIX.Workflow`.
3. **No forbidden surface:** guard against public members implying UI (`Dashboard`, `Component`, `Screen`, `Render`), persistence (`Repository`, `Persist`, `Save`, `Load`), execution (`Processor`, `Executor`, `Job`, `Worker`), or cross-BC types on workspace types.
4. **No `AIX.Operational.Contracts` project** exists in the solution.

**Rationale:** Wave 4/5/6 boundary tests are load-bearing. Operational UX is especially prone to UI and Security workspace conflation.

## Risks / Trade-offs

| Risk | Mitigation |
|------|------------|
| Confusion between Security `WorkspaceId` and `OperationalWorkspace` | `Operational` prefix on all types; opaque scope; design Decision 1 & 3; spec forbids Security type references |
| Scope creep into UI dashboards or Angular layout | Decisions 6 & 9; spec scenarios forbid UI/rendering; tasks forbid UI projects |
| Accidental cross-BC reference (Search, Security, Governance, Metadata, Documents) | Decision 9 + forbidden-reference boundary test; `AIX.SharedKernel`-only references |
| Creating duplicate operational BC under a different name | Task 1.1 inspects solution; proposal approves `AIX.Operational` only once |
| Premature `AIX.Operational.Contracts` | Decision 8; explicit verification task |
| Pulling slice-038+ forward | Guardrails in proposal/tasks; hand off only after slice-037 closed |
| Opaque scope feels abstract without UI validation | Accepted trade-off for Path A; runtime adapters deferred to future waves |

## Migration Plan

Not applicable for the proposal. When the slice is **applied** (separately, after approval):

1. Inspect `backend/src/AIX.Operational/` and solution layout; create placeholder project if absent.
2. Add domain types to `backend/src/AIX.Operational/Domain/`.
3. Add `AIX.Operational.Tests` with validation, equality, factory, and boundary tests.
4. Developer runs `dotnet restore/build/test` on `backend/AIX.sln`.
5. Update control docs and hand off to slice-038 planning/implementation only after slice-037 is closed; confirm slice-021 and slice-026 remain deferred.

## Open Questions

- **None blocking.** BC name (`AIX.Operational`), opaque scope, entity vs. value object, no-contracts decision, and max-length constants (`OperationalWorkspaceName` 200; `OperationalWorkspacePurpose` and `OperationalWorkspaceScope` 500) are fixed by Decisions 1–8.
- **Cosmetic only:** exact error message wording — settled at apply without changing model intent.
