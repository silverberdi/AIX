## Why

Wave 7 — Operational UX Foundation (`ai/planning/wave-7-operational-ux-foundation.md`, `ai/backlog/mvp/index.md`) delivered four **pure domain** models in `AIX.Operational` — operational workspace (slice-037), widget definition (slice-038), queue (slice-039), and bulk operation intent (slice-040). Each model validates and composes through domain factories, and widgets, queues, and bulk intents bind to a shared `OperationalWorkspaceId`. What is still missing is the **application-layer read seam** a future runtime, API, or persistence adapter will call to obtain a **composed operational workspace definition** (workspace plus its related declarative parts) without inventing ad-hoc orchestration or leaking UI, persistence, or cross-BC concerns. This change delivers **slice-041 — operational UX application ports** (optional / last in Wave 7): the minimal **passive application contracts** in `AIX.Operational/Application/`, defined **before** any infrastructure, host, or cross-BC coupling exists, mirroring the slice-036 `IGovernancePolicyResolver` / `EmptyGovernancePolicyResolver` precedent in `AIX.Governance.Application`.

## What Changes

- Extend the **existing** `AIX.Operational` bounded context (`backend/src/AIX.Operational/`) with a new **`Application/` folder** (namespace `AIX.Operational.Application`, mirroring `AIX.Governance.Application` and `AIX.Security.Application`). **No new project** — neither a duplicate `AIX.Operational`, an `AIX.Operational.Domain`, nor an `AIX.Operational.Contracts`.
- Introduce a passive **`OperationalWorkspaceDefinition`** application read model in `backend/src/AIX.Operational/Application/` (namespace `AIX.Operational.Application`) — a declarative composition snapshot of an `OperationalWorkspace` plus read-only collections of `OperationalWidgetDefinition`, `OperationalQueue`, and `BulkOperationIntent` (immutable/sealed, defensive copies; no behavior, no I/O). This is the **compose/read** return contract for `IOperationalWorkspaceDefinitionReader`; it does **not** define, mutate, persist, or validate cross-entity existence, and it is **not** a domain entity or value object.
- Introduce **`IOperationalWorkspaceDefinitionReader`**: a sync application port that accepts an `OperationalWorkspaceId` and returns `OperationalWorkspaceDefinition?` — a composed snapshot when available, or `null` when no definition is known yet. It expresses *read intent for a composed operational surface* — it does **not** query persistence, enumerate live work items, match search criteria, plan or execute bulk operations, or process queues at runtime (design Decision 3).
- Introduce **one pure, deterministic default implementation** mirroring the slice-036 empty-resolver precedent: `EmptyOperationalWorkspaceDefinitionReader` (returns `null` for every workspace id — safe baseline until persistence-backed adapters exist). Stateless, side-effect-free, no constructor dependencies (design Decision 5).
- **Intentionally defer** write/define application ports (`DefineWorkspace`, `RegisterWidget`, etc.) — structural definition remains domain `Create()` factories; durable storage and orchestrated writes belong to future persistence/API slices (design Decision 2).
- **Intentionally defer** separate widget, queue, and bulk-intent reader ports, repository/store abstractions, search/query ports, and runtime planner/provider ports — the single composition reader subsumes the caller-facing read question for Wave 7 (design Decision 4).
- **Keep all existing domain types and factories unchanged.** No new domain type is added in this slice. No mutators, no domain events, no cross-entity existence checks added to existing aggregates.
- Add **boundary and surface tests** to the **existing** `backend/tests/AIX.Operational.Tests` project: `IOperationalWorkspaceDefinitionReader`, `EmptyOperationalWorkspaceDefinitionReader`, and `OperationalWorkspaceDefinition` all live in `AIX.Operational.Application`; existing domain types remain in `AIX.Operational.Domain`; `AIX.Operational` still references `AIX.SharedKernel` only; the port exposes no persistence/repository/database/EF/bus/outbox/MediatR/HTTP/DI/runtime-processor semantics; and no cross-BC namespace references.

**Proposal vs. apply:** This proposal phase introduces **no code and no project/solution edits**. When the slice is **applied** (separately, after approval), the apply phase adds the `Application/` folder with the read model, port, and pure default (all under namespace `AIX.Operational.Application`), and adds/updates slice-041 tests in the **existing** `AIX.Operational.Tests`. **No new project references** — `AIX.Operational` stays `AIX.SharedKernel` only. No `AIX.Operational.Contracts` and no separate project.

**Out of scope** (for both the proposal and the eventual apply):

- **Persistence & data access**: no EF Core, repositories, stores, or durable storage of workspaces, widgets, queues, or bulk intents.
- **Write/define orchestration**: no application ports for defining, registering, updating, or deleting operational definitions (domain factories only).
- **Runtime execution**: no bulk operation execution, queue processing, job scheduling, document mutation, search matching/scoring/ranking/evaluation, or background workers.
- **UI & API**: no Angular screens, dashboards, renderers, HTTP controllers/endpoints, MediatR handlers, or DI registration.
- **Cross-BC coupling**: no references to `AIX.Documents`, `AIX.Documents.Contracts`, `AIX.Metadata`, `AIX.Metadata.Contracts`, `AIX.Search`, `AIX.Search.Contracts`, `AIX.Security`, `AIX.Governance`, or their contract projects; no `SearchCriteria`, `AccessContext`, or foreign identity types.
- **Contracts project**: no `AIX.Operational.Contracts` (no concrete cross-BC passive-contract consumer is justified yet).
- **Deferred slices**: slice-021 and slice-026 remain Deferred / Optional; runtime search stays blocked until explicitly planned.

## Capabilities

### New Capabilities

- `operational-ux-application-ports`: Minimal application-layer operational UX seams in the `AIX.Operational` bounded context. Defines `OperationalWorkspaceDefinition` (passive application read model / snapshot in `AIX.Operational.Application`, composing slice-037–040 domain types without adding a domain type), `IOperationalWorkspaceDefinitionReader` (workspace id → composed definition or `null`), and a pure deterministic default (`EmptyOperationalWorkspaceDefinitionReader`). The port expresses composed-definition *read intent* only; it knows nothing of HTTP, MediatR, EF, databases, repositories, buses, outboxes, UI, queue processors, bulk executors, or search runtime. It persists nothing, executes nothing, and references no other bounded context.

### Modified Capabilities

- _(none — no existing `openspec/specs/` capability changes behavior. The operational application ports are a net-new capability in the `AIX.Operational` BC. They compose the slice-037–040 domain models without altering the `operational-workspace-model`, `operational-widget-definition-model`, `operational-queue-model`, or `bulk-operation-intent-model` specs.)_

## Impact

| Area | Impact |
|------|--------|
| **Slice** | slice-041-operational-ux-application-ports (Wave 7, optional / last) — `ai/backlog/mvp/index.md`, `ai/planning/wave-7-operational-ux-foundation.md`; dependencies: slices 037–040 |
| **Bounded contexts** | Extends the **existing** `AIX.Operational` BC with a pure `Application/` layer (application read model + one port + one pure default); **no new domain types**; **no runtime**. No new projects |
| **Apply-phase code** | `OperationalWorkspaceDefinition`, `IOperationalWorkspaceDefinitionReader`, `EmptyOperationalWorkspaceDefinitionReader` added under `AIX.Operational/Application/` (namespace `AIX.Operational.Application`); slice-041 boundary/surface tests added/updated in the **existing** `AIX.Operational.Tests`. No code in the proposal phase |
| **Production references** | **None added.** `AIX.Operational` stays `AIX.SharedKernel` only. MUST NOT reference Documents, Metadata, Search, Security, Governance, or their contract projects |
| **Test references** | None added (`AIX.Operational.Tests` already references `AIX.Operational`) |
| **Boundary / ports** | `IOperationalWorkspaceDefinitionReader.Read(OperationalWorkspaceId) → OperationalWorkspaceDefinition?`. Sync, pure read contract separated from future infrastructure adapters |
| **Vocabulary** | Reuses existing slice-037–040 domain types; adds `OperationalWorkspaceDefinition` application read model only (not a domain type) |
| **Out of scope / deferred** | Write/define ports; widget/queue/bulk separate readers; repositories; persistence; event bus/outbox; APIs/MediatR/DI; queue processors; bulk execution; search runtime; `AIX.Operational.Contracts`; slice-021/slice-026 |
| **This change** | Proposal artifacts only (`proposal.md`, `design.md`, `tasks.md`, `spec.md`). No build/test/code impact until applied |
