## Why

Wave 6 Governance MVP needs a pure audit-event shape before persistence, APIs, or runtime emission can record governance evidence. slice-032 (policy registry) and slice-033 (retention definitions) established declarative policy data; without a structured audit-event model, governance-relevant actions have no canonical evidence contract and audit concerns risk leaking into Documents, Security, or Search domain types.

## What Changes

- Add a pure `GovernanceAuditEvent` domain model in the existing `AIX.Governance` assembly under `Domain/`.
- Add `GovernanceAuditEventId` as a strongly-typed identity (`StronglyTypedId<Guid>`).
- Add closed governance-scoped audit event type vocabulary (`GovernanceAuditEventType` or equivalent).
- Add small opaque value objects for actor and target references (non-empty trimmed strings; no cross-BC type coupling).
- Model canon-aligned fields: event id, event type, occurred-at (caller-supplied `DateTimeOffset`), actor reference, target reference, optional `GovernancePolicyId`, optional reason/details, and optional correlation/causation identifiers.
- Extend `GovernanceErrors` with audit-specific structural validation errors.
- Add unit tests for construction, validation, and boundary isolation in `AIX.Governance.Tests`.
- Extend boundary tests to forbid persistence, messaging, outbox, and cross-BC domain references.

No persistence, APIs, event bus, outbox, domain events, `IClock`, authorization evaluation, or policy execution.

## Capabilities

### New Capabilities

- `audit-event-model`: Pure governance audit-event domain model — structured, immutable evidence shape with opaque actor/target references, caller-supplied timestamps, and governance-scoped event vocabulary; validation of structural well-formedness only.

### Modified Capabilities

<!-- No existing spec requirements change in this slice. -->

## Impact

- **Code:** `backend/src/AIX.Governance/Domain/` (new audit types, `GovernanceErrors` extensions); `backend/tests/AIX.Governance.Tests/` (new tests, boundary test updates).
- **Dependencies:** `AIX.Governance` continues to reference `AIX.SharedKernel` only.
- **Backlog:** Wave 6 slice 3 per `ai/planning/wave-6-governance-mvp.md` and `ai/backlog/mvp/index.md`.
- **Deferred:** Audit persistence, append-only store, event bus/outbox, runtime emission, application ports (`IAuditEventRecorder` in slice-036), APIs, and cross-BC references.
