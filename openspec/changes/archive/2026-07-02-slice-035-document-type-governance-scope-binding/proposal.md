## Why

Wave 6 Governance MVP has declarative policy definitions (slice-032), retention details (slice-033), and an audit evidence shape (slice-034), but no canonical way to express *where* a policy applies. Document types are modeled in `AIX.Metadata`; governance must answer "which policies apply to this document-type scope?" without importing Metadata or Documents domain types. slice-035 introduces a pure governance-owned scope-binding model so later persistence, resolution ports (slice-036), and runtime can associate policies to document-type scope while preserving bounded-context isolation.

## What Changes

- Add `GovernanceScopeBindingId` as a strongly-typed identity (`StronglyTypedId<Guid>`) with a `New()` factory.
- Add `GovernanceScopeReference` as an opaque value object wrapping a trimmed non-empty string — governance-owned document-type scope, not `DocumentTypeId` or any external type.
- Add `GovernanceScopeBinding` as a pure domain model associating one `GovernancePolicyId` with one `GovernanceScopeReference`, with static `Create(...)` returning `Result<GovernanceScopeBinding>`.
- Extend `GovernanceErrors` with scope-binding structural errors (`ScopeBindingIdRequired`, `ScopeReferenceRequired`); reuse existing `PolicyIdRequired` for empty `GovernancePolicyId`.
- Add unit tests for construction, validation, and boundary isolation in `AIX.Governance.Tests`.
- Extend boundary tests to forbid persistence, messaging, cross-BC references, and runtime concerns.

**Explicitly out of scope:** Persistence, EF Core, repositories, APIs, MediatR, DI, UI, domain events, event bus, outbox, runtime emission, `IClock`, policy execution, retention execution, authorization evaluation, audit event emission, policy existence checks, document-type existence checks, scope resolution, `IsEnabled`/binding lifecycle state, and any reference to `AIX.Documents`, `AIX.Documents.Contracts`, `AIX.Metadata`, `AIX.Metadata.Contracts`, `AIX.Search`, `AIX.Search.Contracts`, `AIX.Security`, or `AIX.Security.Contracts`.

## Capabilities

### New Capabilities

- `document-type-governance-scope-binding`: Pure governance scope-binding domain model — associates a `GovernancePolicyId` with an opaque `GovernanceScopeReference` representing document-type scope; structural validation only.

### Modified Capabilities

<!-- No existing spec requirements change in this slice. -->

## Impact

- **Code:** `backend/src/AIX.Governance/Domain/` (new scope-binding types, `GovernanceErrors` extensions); `backend/tests/AIX.Governance.Tests/` (new tests, boundary test updates).
- **Dependencies:** `AIX.Governance` continues to reference `AIX.SharedKernel` only.
- **Backlog:** Wave 6 slice 4 per `ai/planning/wave-6-governance-mvp.md` and `ai/backlog/mvp/index.md`.
- **Deferred to slice-036:** Application ports (`IGovernancePolicyResolver`, `IAuditEventRecorder`), policy resolution for a scope, audit recording intent, and per-operation required-field rules.
- **Deferred beyond Wave 6:** Binding persistence, APIs, runtime policy application to documents, document-level policy snapshots, binding lifecycle transitions, and audit emission on binding changes.
