## Why

Wave 6 is the **Governance MVP** (`ai/planning/wave-6-governance-mvp.md`, `ai/backlog/mvp/index.md`). slice-032 delivered the declarative policy registry, slice-033 retention policy definitions, slice-034 the audit event model, and slice-035 document-type governance scope binding — all **pure domain** in the existing `AIX.Governance` assembly. What is still missing is the **application-layer seam** a future runtime, API, or persistence adapter will call to resolve which policies apply to a scope and to express audit-recording intent — without reaching directly into domain factories or inventing ad-hoc abstractions. This change delivers **slice-036 — governance application ports**: the minimal **intent-level application contracts** in `AIX.Governance/Application/`, defined **before** any infrastructure, host, or cross-BC coupling exists, mirroring the slice-031 `IAuthorizationEvaluator` precedent in `AIX.Security.Application`.

## What Changes

- Extend the **existing** `AIX.Governance` bounded context (`backend/src/AIX.Governance/`) with a new **`Application/` folder** (namespace `AIX.Governance.Application`, mirroring `AIX.Security.Application` from slice-031). **No new project** — neither a duplicate `AIX.Governance`, an `AIX.Governance.Domain`, nor an `AIX.Governance.Contracts`.
- Introduce **`IGovernancePolicyResolver`**: a sync application port that accepts a `GovernanceScopeReference` and returns the applicable policy identities (`IReadOnlyCollection<GovernancePolicyId>`). It expresses *which policies apply to a scope* — it does **not** execute policies, evaluate retention, query persistence, or materialize full policy definitions (design Decision 3).
- Introduce **`IGovernanceAuditEventRecorder`**: a sync application port that accepts a validated `GovernanceAuditEvent` and expresses audit-recording intent (`void Record(GovernanceAuditEvent auditEvent)`). It does **not** persist, publish, enqueue, or route to an outbox/event bus (design Decision 4).
- Introduce **two pure, deterministic default implementations** mirroring the slice-031 deny-by-default precedent: `EmptyGovernancePolicyResolver` (returns an empty collection for every scope — safe baseline until bindings/persistence exist) and `NoOpGovernanceAuditEventRecorder` (accepts events without I/O — proves the seam composes end-to-end without test-only fakes). Both are stateless, side-effect-free, and justified as contract proofs + safe defaults (design Decision 5).
- **Intentionally defer** `IGovernanceScopeBindingReader` — binding lookup is an implementation detail of a future resolver backed by persistence; a separate reader port would overbuild the MVP seam (design Decision 2).
- **Keep all existing domain types unchanged**: `GovernancePolicy`, `GovernanceAuditEvent`, `GovernanceScopeBinding`, and all supporting types are **not modified**. Domain factories do **not** emit `GovernanceScopeBindingCreated` audit events; audit evidence for binding operations remains a **runtime/infrastructure** concern wired through `IGovernanceAuditEventRecorder` in a later slice (design Decision 8).
- Add **boundary and surface tests** to the **existing** `backend/tests/AIX.Governance.Tests` project: ports live in `AIX.Governance.Application`, domain types remain in `AIX.Governance.Domain`, `AIX.Governance` still references `AIX.SharedKernel` only, ports expose no persistence/repository/database/EF/bus/outbox/MediatR/HTTP/DI/adapter semantics, and no cross-BC namespace references.

**Proposal vs. apply:** This proposal phase introduces **no code and no project/solution edits**. When the slice is **applied** (separately, after approval), the apply phase adds the `Application/` folder with the two ports and two pure defaults, and adds/updates slice-036 tests in the **existing** `AIX.Governance.Tests`. **No new project references** — `AIX.Governance` stays `AIX.SharedKernel` only.

**Out of scope** (for both the proposal and the eventual apply):

- **Persistence & data access**: no EF Core, repositories, registries backed by a datastore, or database storage of policies, bindings, or audit events.
- **Messaging & integration**: no event bus, outbox, message enqueue/publish/dispatch, or external audit sinks.
- **Runtime execution**: no policy execution, retention execution, disposition, legal-hold enforcement, or authorization evaluation.
- **Cross-BC coupling**: no references to `AIX.Documents`, `AIX.Documents.Contracts`, `AIX.Metadata`, `AIX.Metadata.Contracts`, `AIX.Search`, `AIX.Search.Contracts`, `AIX.Security`, or `AIX.Security.Contracts`; no document-type resolution or scope-mapping adapters.
- **Hosting & framework concerns**: no ASP.NET APIs/controllers, MediatR handlers, DI container registration, Infrastructure folder, UI, or concrete runtime adapters.
- **Contracts project**: no `AIX.Governance.Contracts` (no concrete cross-BC passive-contract consumer is justified yet).
- **Application services**: no MediatR commands/queries, no orchestration layer beyond the two intent ports.
- **Deferred slices**: slice-021 and slice-026 remain Deferred / Optional; runtime search stays blocked until explicitly planned.

## Capabilities

### New Capabilities

- `governance-application-ports`: Minimal application-layer governance seams in the `AIX.Governance` bounded context. Defines `IGovernancePolicyResolver` (scope → applicable `GovernancePolicyId` collection), `IGovernanceAuditEventRecorder` (accept validated `GovernanceAuditEvent` for future persistence), and pure deterministic defaults (`EmptyGovernancePolicyResolver`, `NoOpGovernanceAuditEventRecorder`). The ports express resolution and audit-recording *intent* only; they know nothing of HTTP, MediatR, EF, databases, repositories, buses, outboxes, or UI. They execute no policies, persist nothing, and reference no other bounded context.

### Modified Capabilities

- _(none — no existing `openspec/specs/` capability changes behavior. The governance application ports are a net-new capability in the `AIX.Governance` BC. They compose the slice-032–035 domain models without altering the `governance-policy-registry`, `retention-policy-definitions`, `audit-event-model`, or `document-type-governance-scope-binding` specs.)_

## Impact

| Area | Impact |
|------|--------|
| **Slice** | slice-036-governance-application-ports (Wave 6, last) — `ai/backlog/mvp/index.md`, `ai/planning/wave-6-governance-mvp.md` (slice-036 "Governance application boundary"); dependencies: slices 032–035 |
| **Bounded contexts** | Extends the **existing** `AIX.Governance` BC with a pure `Application/` layer (ports + two pure defaults); **no runtime**. No new projects |
| **Apply-phase code** | `IGovernancePolicyResolver`, `IGovernanceAuditEventRecorder`, `EmptyGovernancePolicyResolver`, `NoOpGovernanceAuditEventRecorder` added to `AIX.Governance/Application/`; slice-036 boundary/surface tests added/updated in the **existing** `AIX.Governance.Tests`. No code in the proposal phase |
| **Production references** | **None added.** `AIX.Governance` stays `AIX.SharedKernel` only. MUST NOT reference Documents, Metadata, Search, Security, or their contract projects |
| **Test references** | None added (`AIX.Governance.Tests` already references `AIX.Governance`) |
| **Boundary / ports** | `IGovernancePolicyResolver.Resolve(GovernanceScopeReference) → IReadOnlyCollection<GovernancePolicyId>`; `IGovernanceAuditEventRecorder.Record(GovernanceAuditEvent) → void`. Sync, pure intent contracts separated from future infrastructure adapters |
| **Vocabulary** | Reuses existing `GovernanceScopeReference`, `GovernancePolicyId`, and `GovernanceAuditEvent` domain types; no new domain types |
| **Out of scope / deferred** | `IGovernanceScopeBindingReader`; repositories; persistence; event bus/outbox; APIs/MediatR/DI; policy/retention execution; cross-BC adapters; `AIX.Governance.Contracts`; slice-021/slice-026 |
| **This change** | Proposal artifacts only (`proposal.md`, `design.md`, `tasks.md`, `spec.md`). No build/test/code impact until applied |
