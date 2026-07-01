## Why

Wave 6 is the **Governance MVP** (`ai/planning/wave-6-governance-mvp.md`, `ai/backlog/mvp/index.md`). slice-032 delivered the pure declarative policy registry (`GovernancePolicy`, `GovernancePolicyId`, `GovernancePolicyType`, `GovernancePolicyState`, `GovernanceErrors`) with `Retention` as a supported policy type but **no retention definition details**. slice-033 is the **second Wave 6 slice** and closes that gap: it models retention intent as declarative governance data per `docs/domain/retention-and-disposition-canon.md` and `docs/domain/policy-engine-canon.md`, establishing the shape persistence, storage, and document lifecycle waves must inherit — without executing retention, disposition, or tier movement.

## What Changes

- Extend the **existing** `AIX.Governance` bounded context (`backend/src/AIX.Governance/`, `AIX.SharedKernel` only) with pure retention policy **definition** types under `Domain/`. **No new project** — neither a duplicate `AIX.Governance` nor an `AIX.Governance.Contracts`.
- Introduce **`RetentionPolicyDefinition`** (or equivalent) as a pure domain model linked to a `GovernancePolicy` / `GovernancePolicyId` whose type is **`GovernancePolicyType.Retention`**.
- Introduce value objects or enums for:
  - **Retention duration** — positive, validated; rejects zero or negative values.
  - **Retention trigger** — closed vocabulary; document-agnostic lifecycle anchors (no `DocumentId`, no Documents BC types).
  - **Storage tier intent** — enum with canon-aligned values: **`Hot`**, **`Cool`**, **`Cold`**, **`Archive`**.
- Include declarative boolean flags for **immutability** and **legal-hold compatibility** (stored only; no enforcement).
- Extend **`GovernanceErrors`** only as needed for malformed retention definition input.
- Validate **structural well-formedness only** via `Result` / `Result<T>` — no registry existence checks, no expiry computation against real documents, no clocks.
- Add unit and **boundary tests** to the **existing** `backend/tests/AIX.Governance.Tests`, extending `GovernanceBoundaryTests` to prove no cross-BC references or execution surface were added.

**Proposal vs. apply:** This proposal phase introduces **no code and no project/solution edits**. When the slice is **applied** (separately, after approval), domain types land under `backend/src/AIX.Governance/Domain/` and tests under the existing test project.

**Out of scope** (for both the proposal and the eventual apply):

- Applying retention policies to documents; computing expiration dates against real documents or aggregates.
- Document references, `DocumentId`, `DocumentType`, Metadata, Search, or Security domain references.
- Disposition or deletion workflows; legal-hold **enforcement**; storage provider integration; storage tier **movement**.
- Runtime scheduling; policy execution or evaluation; policy DSL, rule engine, OPA, Casbin.
- Persistence, EF Core, repositories, database registry; APIs, controllers, MediatR, DI, middleware, UI.
- Domain events, event bus, outbox; audit event model (slice-034); document-type governance scope binding (slice-035); application ports (slice-036).
- Runtime search, semantic discoverability; slice-021 or slice-026.
- **No changes** to `AIX.Documents`, `AIX.Metadata`, `AIX.Search`, `AIX.Security`, or any `*.Contracts` project.

## Capabilities

### New Capabilities

- `retention-policy-definitions`: Pure retention policy definition model in `AIX.Governance` — `RetentionPolicyDefinition` (or equivalent) linked to a retention-typed `GovernancePolicy` / `GovernancePolicyId`, with validated duration, trigger, storage-tier intent (`Hot`/`Cool`/`Cold`/`Archive`), immutability flag, and legal-hold compatibility flag — constructed through `Result`-returning factories with `GovernanceErrors` extensions, without execution, expiry computation, disposition, or cross-BC coupling.

### Modified Capabilities

- _(none — slice-032 `governance-policy-registry` requirements remain satisfied; retention details were explicitly deferred to this slice and are modeled as a separate capability rather than a behavioral change to the registry spec.)_

## Impact

| Area | Impact |
|------|--------|
| **Slice** | slice-033-retention-policy-definitions (Wave 6, 2nd) — `ai/backlog/mvp/index.md`, `ai/planning/wave-6-governance-mvp.md`; depends on slice-032 |
| **Bounded contexts** | Extends **existing** `AIX.Governance` `Domain/` only; no `Infrastructure/`, `Contracts/`, or `Application/` |
| **Apply-phase types** | `RetentionPolicyDefinition`, `RetentionDuration`, `RetentionTrigger`, `StorageTierIntent` (or equivalent names); `GovernanceErrors` extensions; tests in `backend/tests/AIX.Governance.Tests` |
| **Production references** | `AIX.Governance` → `AIX.SharedKernel` **only** (unchanged); **no new references** |
| **Validation** | Structural well-formedness only — positive duration, defined trigger/tier, retention policy type; no existence, uniqueness, expiry, or runtime checks |
| **Out of scope / deferred** | Retention execution, disposition, legal-hold enforcement, persistence, APIs; audit events (034); scope binding (035); application ports (036); slice-021 and slice-026 remain Deferred / Optional |
| **This change** | Proposal artifacts only (`proposal.md`, `design.md`, `tasks.md`, `specs/retention-policy-definitions/spec.md`). No build/test/code impact until applied |
