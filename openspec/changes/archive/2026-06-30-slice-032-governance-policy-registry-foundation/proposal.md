## Why

Wave 6 is the **Governance MVP** (`ai/planning/wave-6-governance-mvp.md`, `ai/backlog/mvp/index.md`). Waves 0–5 are closed; Wave 5 Security / Runtime Foundation is complete (PASS WITH NOTES). Every subsequent Wave 6 slice — retention policy definitions (033), audit event model (034), document-type governance scope binding (035), and governance application ports (036) — needs a stable place to register and reference **declarative governance policies**. slice-032 delivers the lowest-dependency building on that foundation: a pure governance policy registry model that establishes the invariant **policies are typed data, not executable scripts** (`docs/domain/policy-engine-canon.md`, `docs/domain/product-constitution.md`).

## What Changes

- Extend the **existing** `AIX.Governance` bounded context (`backend/src/AIX.Governance/`, currently a placeholder referencing `AIX.SharedKernel` only) with a pure domain policy registry foundation. **No new project is created** — neither a duplicate `AIX.Governance` nor an `AIX.Governance.Contracts` (no concrete cross-BC passive-contract consumer exists for this slice).
- Introduce **`GovernancePolicyId`** as `StronglyTypedId<Guid>` with a `New()` factory, following `DocumentId` / `SavedSearchId` / `PrincipalId` conventions.
- Introduce **`GovernancePolicyType`** as a closed enum aligned with the policy-engine canon vocabulary — at minimum **`Retention`**, with additional canon policy types enumerated for extensibility without a DSL.
- Introduce **`GovernancePolicyState`** with **`Draft`**, **`Active`**, **`Disabled`**, and **`Archived`** lifecycle states per the policy-engine canon.
- Introduce **`GovernancePolicy`** as a pure declarative policy definition aggregate carrying validated identity, code, name, type, and state — constructed through a static `Result<GovernancePolicy> Create(...)` factory enforcing structural invariants only.
- Introduce a dedicated **`GovernanceErrors`** catalog for malformed policy input (empty identity, blank code/name, undefined type/state).
- Add **unit and boundary tests** to the **existing** `backend/tests/AIX.Governance.Tests` project, including a forbidden-reference regression test mirroring `SecurityBoundaryTests` / `SavedSearchBoundaryTests`.

**Proposal vs. apply:** This proposal phase introduces **no code and no project/solution edits**. When the slice is **applied** (separately, after approval), domain types land under `backend/src/AIX.Governance/Domain/` and tests under the existing test project. Scope stays **pure Governance domain only** — no persistence, no execution, no application ports, no APIs.

**Out of scope** (for both the proposal and the eventual apply):

- Policy **execution** or **evaluation** (retention evaluator, disposition, legal-hold enforcement, rule engine, OPA/Casbin, policy DSL).
- Retention policy **definition details** beyond the type vocabulary (deferred to slice-033).
- Persistence, EF Core, repositories, database registry, tenant-specific policy mutation/overrides.
- Document-type governance binding (slice-035), audit event model (slice-034), application ports (slice-036).
- Domain events, event bus, outbox, APIs/controllers, MediatR, DI, middleware, UI.
- Runtime search, semantic discoverability, real authorization evaluator, slice-021, slice-026.
- Cross-BC domain references to `AIX.Documents`, `AIX.Metadata`, `AIX.Search`, or `AIX.Security` (and their `*.Contracts` assemblies).
- **No changes** to `AIX.Documents`, `AIX.Metadata`, `AIX.Search`, `AIX.Security`, or any of their contract projects.

## Capabilities

### New Capabilities

- `governance-policy-registry`: A pure domain model in the `AIX.Governance` bounded context representing a declarative governance policy definition — strongly-typed `GovernancePolicyId`, canon-aligned `GovernancePolicyType` and `GovernancePolicyState`, and a `GovernancePolicy` aggregate with validated code, name, type, and state — constructed through a `Result`-returning factory that validates structural invariants via a dedicated `GovernanceErrors` catalog, without execution, evaluation, persistence, or cross-BC coupling.

### Modified Capabilities

- _(none — no existing `openspec/specs/` capability changes behavior. The governance policy registry is a net-new capability in a previously-placeholder bounded context.)_

## Impact

| Area | Impact |
|------|--------|
| **Slice** | slice-032-governance-policy-registry-foundation (Wave 6, 1st) — `ai/backlog/mvp/index.md`, `ai/planning/wave-6-governance-mvp.md`; dependencies: `AIX.SharedKernel` only |
| **Bounded contexts** | Extends the **existing** `AIX.Governance` BC with pure domain types under `Domain/`; no `Infrastructure/`, no `Contracts/`, no `Application/` |
| **Apply-phase projects** | `GovernancePolicyId`, `GovernancePolicyType`, `GovernancePolicyState`, `GovernancePolicy`, `GovernanceErrors` added to `AIX.Governance` `Domain/`; slice-032 tests added to the **existing** `backend/tests/AIX.Governance.Tests` |
| **Production references** | `AIX.Governance` → `AIX.SharedKernel` **only** (unchanged); **no new references** |
| **Validation** | Malformed policy input reported via a **dedicated `GovernanceErrors`** catalog (`Result`/`Error`); structural well-formedness only — no uniqueness, existence, or lifecycle-transition enforcement |
| **Out of scope / deferred** | Retention definitions (033); audit events (034); scope binding (035); application ports (036); persistence/APIs/runtime search; slice-021 and slice-026 remain Deferred / Optional |
| **This change** | Proposal artifacts only (`proposal.md`, `design.md`, `tasks.md`, `specs/governance-policy-registry/spec.md`). No build/test/code impact until applied |
