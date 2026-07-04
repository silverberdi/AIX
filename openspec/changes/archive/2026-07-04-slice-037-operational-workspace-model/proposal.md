## Why

Wave 7 — Operational UX Foundation (`ai/planning/wave-7-operational-ux-foundation.md`, `ai/backlog/mvp/index.md`) begins with a **pure domain vocabulary** for SME operational work surfaces. Waves 0–6 are closed; every later Wave 7 slice — operational widget definitions (038), operational queues (039), bulk-operation intent (040), and optional application ports (041) — needs a stable **operational workspace** concept to anchor purpose and scope. slice-037 delivers the lowest-dependency building block: a declarative operational workspace model that establishes the invariant **operational workspaces describe intent and organizational scope, not UI dashboards or tenant-isolation boundaries**.

## What Changes

- **Approve** a new bounded context: **`AIX.Operational`**. `backend/src/AIX.Operational/` does **not** exist today; this slice **authorizes creating it during implementation** as a placeholder project referencing **`AIX.SharedKernel` only** (`AssemblyReference.cs` pattern, mirroring Wave 5/6 placeholder BC creation). **Do not** create `AIX.Operational.Contracts` (no concrete cross-BC passive-contract consumer exists for this slice).
- **Reject** placing operational workspace concepts in `AIX.Search`, `AIX.Security`, `AIX.Governance`, `AIX.Metadata`, `AIX.Documents`, or `AIX.Workflow`.
- Introduce **`OperationalWorkspaceId`** as `StronglyTypedId<Guid>` with a `New()` factory, following `DocumentId` / `GovernancePolicyId` conventions.
- Introduce **`OperationalWorkspaceName`**, **`OperationalWorkspacePurpose`**, and **`OperationalWorkspaceScope`** as value objects with `Result`-returning factories validating structural invariants only. Max lengths: name **200**, purpose **500**, scope **500**. **Scope is opaque** (trimmed non-empty string) — it does **not** reference Security `WorkspaceId`, `TenantId`, or `AccessContext`.
- Introduce **`OperationalWorkspace`** as a pure declarative aggregate carrying validated identity, name, purpose, and scope — constructed through a static `Result<OperationalWorkspace> Create(...)` factory.
- Introduce a dedicated **`OperationalErrors`** catalog for malformed workspace input.
- Add **unit and boundary tests** to a new **`backend/tests/AIX.Operational.Tests`** project (or extend an existing test project if one is discovered), including a forbidden-reference regression test mirroring `GovernanceBoundaryTests` / `SecurityBoundaryTests`.

**Proposal vs. apply:** This proposal phase introduces **no code and no project/solution edits**. When the slice is **applied** (separately, after approval), domain types land under `backend/src/AIX.Operational/Domain/` and tests under the operational test project. Scope stays **pure Operational domain only** — no persistence, no application ports, no APIs, no UI.

**Out of scope** (for both the proposal and the eventual apply):

- UI, Angular, PrimeNG, Avalon, dashboards, layout shells, or renderer runtime.
- Persistence, EF Core, repositories, durable storage, or tenant/workspace runtime mapping.
- APIs/controllers, MediatR, DI, Infrastructure, background jobs, queue processors, event bus/outbox.
- Runtime search, search matching/scoring/ranking/evaluation, governance runtime, retention execution, audit persistence.
- Cross-BC domain references to `AIX.Documents`, `AIX.Metadata`, `AIX.Search`, `AIX.Security`, `AIX.Governance`, or `AIX.Workflow` (and their `*.Contracts` assemblies).
- Operational widget definitions (038), operational queues (039), bulk-operation intent (040), application ports (041).
- Reopening slice-021 or slice-026; opening slice-038 or later.
- **No changes** to any existing bounded context or contract project.

## Capabilities

### New Capabilities

- `operational-workspace-model`: A pure domain model in the `AIX.Operational` bounded context representing a declarative operational workspace — strongly-typed `OperationalWorkspaceId`, validated `OperationalWorkspaceName`, `OperationalWorkspacePurpose`, and opaque `OperationalWorkspaceScope`, and an `OperationalWorkspace` aggregate constructed through a `Result`-returning factory with a dedicated `OperationalErrors` catalog, without UI, persistence, runtime resolution, or cross-BC coupling.

### Modified Capabilities

- _(none — no existing `openspec/specs/` capability changes behavior. The operational workspace model is a net-new capability in a new bounded context.)_

## Impact

| Area | Impact |
|------|--------|
| **Slice** | slice-037-operational-workspace-model (Wave 7, 1st) — `ai/backlog/mvp/index.md`, `ai/planning/wave-7-operational-ux-foundation.md`; dependencies: `AIX.SharedKernel` only |
| **Bounded context** | **New** `AIX.Operational` BC approved; placeholder project + `Domain/` types; no `Infrastructure/`, no `Contracts/`, no `Application/` |
| **Apply-phase projects** | `OperationalWorkspaceId`, `OperationalWorkspaceName`, `OperationalWorkspacePurpose`, `OperationalWorkspaceScope`, `OperationalWorkspace`, `OperationalErrors` added to `AIX.Operational` `Domain/`; slice-037 tests added to `backend/tests/AIX.Operational.Tests` |
| **Production references** | `AIX.Operational` → `AIX.SharedKernel` **only**; **no** `AIX.Operational.Contracts` |
| **Validation** | Malformed input reported via dedicated **`OperationalErrors`** (`Result`/`Error`); structural well-formedness only — max lengths name 200 / purpose 500 / scope 500; no uniqueness, existence, authorization, or tenant/workspace resolution |
| **Out of scope / deferred** | Widgets (038); queues (039); bulk intent (040); application ports (041); persistence/APIs/UI/runtime search; slice-021 and slice-026 remain Deferred / Optional |
| **This change** | Proposal artifacts only (`proposal.md`, `design.md`, `tasks.md`, `specs/operational-workspace-model/spec.md`). No build/test/code impact until applied |
