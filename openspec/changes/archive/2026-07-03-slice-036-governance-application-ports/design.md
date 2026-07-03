## Context

Wave 6 is the **Governance MVP**, delivered **domain-first** by extending the **existing** `AIX.Governance` bounded context (`ai/planning/wave-6-governance-mvp.md`). slice-032 established the declarative policy registry (`GovernancePolicy`, `GovernancePolicyId`, `GovernancePolicyType`, `GovernancePolicyState`), slice-033 added retention definition details (`RetentionPolicyDefinition` and supporting types), slice-034 added the audit evidence model (`GovernanceAuditEvent` and supporting types), and slice-035 added document-type scope binding (`GovernanceScopeBinding`, `GovernanceScopeReference`) — all **complete** under `AIX.Governance.Domain`. slice-036 adds the **last** Wave 6 building block: the minimal **application-layer governance seams** a future runtime calls to resolve applicable policies and express audit-recording intent, defined before any infrastructure exists so adapters plug in without touching the domain.

**Current state (relevant facts):**

- `backend/src/AIX.Governance/Domain/` contains all slice-032–035 types under namespace `AIX.Governance.Domain`. There is **no** `Application/` folder yet.
- `GovernanceScopeBinding` associates a `GovernancePolicyId` with a `GovernanceScopeReference` (opaque document-type scope string). `GovernanceScopeBinding.Create` validates structural invariants only; it does **not** emit `GovernanceScopeBindingCreated` audit events (deferred explicitly to slice-036 application boundary and later runtime layers per slice-035 spec).
- `GovernanceAuditEvent` is a pure evidence model with `Result`-returning factories; it carries no persistence or messaging behavior.
- `AIX.Security/Application/IAuthorizationEvaluator` + `DenyByDefaultAuthorizationEvaluator` (slice-031) is the **direct precedent** for folder-based application layering inside an existing BC assembly.
- `AIX.Governance` references **`AIX.SharedKernel` only**. No cross-BC references.
- `backend/tests/AIX.Governance.Tests/GovernanceBoundaryTests.cs` asserts domain types live in `AIX.Governance.Domain`, SharedKernel-only references, and no forbidden members on domain types. It does **not** yet assert an `Application/` layer.

**Constraints for this change:** The **proposal phase introduces no code**. When applied, scope stays **pure Governance application seams, no new references**: two port interfaces and two pure default implementations in a new `Application/` folder, plus boundary/surface tests in the existing `AIX.Governance.Tests`. No `Infrastructure/`, no `Contracts/` project, no runtime path, no DI registration, no concrete adapters.

## Goals / Non-Goals

**Goals:**

- Define the **minimal application-layer governance seams** in `AIX.Governance`: `IGovernancePolicyResolver` (scope → applicable policy identities) and `IGovernanceAuditEventRecorder` (accept validated audit evidence).
- **Separate boundary contracts from future infrastructure**: ports express *intent* and *resolution*; persistence, messaging, and execution arrive in later slices as adapters behind these same interfaces.
- Provide **pure, deterministic defaults** (`EmptyGovernancePolicyResolver`, `NoOpGovernanceAuditEventRecorder`) that prove the seams compose end-to-end and establish safe baselines (empty resolution until configured; no-op recording until persistence exists).
- Lock in **boundary decisions** so apply cannot drift: folder location, sync (not async) signatures, policy-id return type (not full policies), interfaces-only vs defaults justification, no repository abstraction, no `AIX.Governance.Contracts`, no MediatR.

**Non-Goals:**

- No code or `backend/AIX.sln` edits in the **proposal phase**.
- No persistence, EF Core, repositories, or registry stores.
- No event bus, outbox, message enqueue/publish/dispatch, or external audit sinks.
- No policy execution, retention execution, disposition, legal-hold enforcement, or authorization evaluation.
- No document-type resolution, scope-mapping adapters, or cross-BC domain/contract references.
- No `IGovernanceScopeBindingReader` (deferred — see Decision 2).
- No ASP.NET APIs/controllers, MediatR handlers, DI registration, Infrastructure folder, UI, or concrete runtime adapters.
- No new project (no duplicate `AIX.Governance`, no `AIX.Governance.Domain`, no `AIX.Governance.Contracts`). No new references.
- No modification to existing domain types or factories (including no audit emission from `GovernanceScopeBinding.Create`).

## Decisions

### 1. Extend the **existing** `AIX.Governance` project; introduce an `Application/` folder

The application seams — `IGovernancePolicyResolver`, `IGovernanceAuditEventRecorder`, and their pure defaults — are added to a **new `Application/` folder** in the same project (namespace `AIX.Governance.Application`). Domain types remain in `Domain/` (namespace `AIX.Governance.Domain`). No new project of any kind is created.

**Rationale:** Wave 6 requires extending the existing `AIX.Governance` placeholder. The slice-031 `AIX.Security.Application` precedent establishes folder-based layering inside one assembly. A port is an application concept; `Application/` is the honest home.

**Alternative considered (rejected):** Separate `AIX.Governance.Application` *project* — over-engineering for two interfaces + two trivial classes; fragments the BC. **Alternative (rejected):** Put ports in `Domain/` — blurs domain/application separation.

### 2. Include **two ports**; defer `IGovernanceScopeBindingReader` (Design Q: which ports?)

**Included:**

- `IGovernancePolicyResolver` — resolves which policies apply to a `GovernanceScopeReference`.
- `IGovernanceAuditEventRecorder` — accepts a validated `GovernanceAuditEvent` for future persistence.

**Deferred:**

- `IGovernanceScopeBindingReader` — reading bindings by scope or policy is an implementation detail of a future resolver backed by persistence. Exposing a separate reader port now would split resolution across two contracts, invite repository-shaped APIs (`GetBindingsForScope`), and overbuild the MVP seam. A future infrastructure slice can implement `IGovernancePolicyResolver` by consulting stored bindings without a public reader port.

**Rationale:** The resolver port is the caller-facing question ("what applies here?"); binding storage/lookup is how an adapter answers it, not a separate public contract at this stage.

### 3. Resolver returns **`IReadOnlyCollection<GovernancePolicyId>`**, not `GovernancePolicy` (Design Q: return type)

`IGovernancePolicyResolver` exposes:

```csharp
IReadOnlyCollection<GovernancePolicyId> Resolve(GovernanceScopeReference scopeReference);
```

**Rationale (IDs over full policies):**

- **Resolution vs. materialization:** "Which policies apply?" is distinct from "What are the full policy definitions?" Returning identities keeps the port focused on scope→policy association (aligned with `GovernanceScopeBinding.PolicyId`) without implying the resolver owns a policy registry or materializes full `GovernancePolicy` aggregates.
- **Avoids repository bleed:** Returning `GovernancePolicy` suggests the resolver performs registry lookup/materialization — semantics that belong to a future persistence-backed adapter or a separate materialization concern.
- **Lighter contract for MVP:** Callers that only need applicability (e.g., "is policy X in scope?") work with IDs; full definitions can be loaded by a later port or adapter when persistence exists.
- **Ordering:** Return an ordered collection when determinism matters; empty collection means no policies apply (safe default).

**Alternative considered (rejected):** Return `IReadOnlyCollection<GovernancePolicy>` — couples resolution to full aggregate materialization; premature given no registry store. **Alternative (rejected):** Return a dedicated lightweight DTO — unnecessary new type when `GovernancePolicyId` already expresses the association.

### 4. Audit recorder is **`void Record(GovernanceAuditEvent auditEvent)`**, sync (Design Q: recorder shape)

`IGovernanceAuditEventRecorder` exposes a single sync `Record` method accepting an already-constructed `GovernanceAuditEvent`. A genuinely null event is a programming error (`ArgumentNullException.ThrowIfNull`).

**Rationale:**

- Callers construct audit events via existing `Result`-returning domain factories; structural validation already happened. The port expresses *recording intent*, not re-validation.
- `void` avoids implying success/failure of persistence (no store exists yet). A `Result` return would falsely suggest the recorder validates or persists.
- Sync because there is no I/O in this slice; future persistence adapters may wrap async internally but the port stays sync/pure here (matching slice-031's sync `Evaluate`).

**Alternative considered (rejected):** `Task RecordAsync(...)` — no async I/O exists; premature. **Alternative (rejected):** `Result Record(...)` — implies validation/persistence semantics the port does not own.

### 5. Ship **two pure default implementations** (Design Q: interfaces only vs defaults?)

- `EmptyGovernancePolicyResolver : IGovernancePolicyResolver` — returns `Array.Empty<GovernancePolicyId>()` (or equivalent) for every scope. Stateless, no ctor deps, no I/O.
- `NoOpGovernanceAuditEventRecorder : IGovernanceAuditEventRecorder` — `Record` is a no-op (discards the event). Stateless, no ctor deps, no I/O.

**Rationale (mirrors slice-031 `DenyByDefaultAuthorizationEvaluator`):**

- Proves each seam composes end-to-end (scope/event in → port out) without polluting the test project with test-only fakes.
- Establishes **safe baselines**: empty resolution = no policies apply until configured; no-op recording = defer persistence without losing compile-time wiring.
- Pure and side-effect-free — introduces none of the forbidden infrastructure concerns.

**Alternative considered (rejected):** Interfaces only — defensible for maximal minimalism, but leaves seams unproven and forces every consumer/test to supply ad-hoc fakes; slice-031 and Wave 6 planning explicitly justify pure defaults. **Alternative (rejected):** In-memory collecting recorder — introduces mutable state and test harness semantics that belong in test doubles, not production defaults.

### 6. Ports are **sync**, not async (Design Q: sync vs async)

Both ports use synchronous signatures. No `Task`/`ValueTask`/`CancellationToken` parameters.

**Rationale:** No I/O implementation exists in this slice. Async ports imply future database/bus calls and encourage premature `CancellationToken` plumbing. Future infrastructure adapters can implement the sync port synchronously over async stores if needed, or a later slice can introduce async variants with concrete justification.

### 7. **No repository abstraction** in this slice (Design Q: why no repository?)

Repository interfaces (`IGovernancePolicyRepository`, `IGovernanceScopeBindingRepository`, `IGovernanceAuditEventStore`) are **deferred** to a future persistence/infrastructure slice.

**Rationale:** Repositories imply storage semantics (load/save/query) that contradict the domain-first Wave 6 goal. Ports express *caller intent* (resolve, record); persistence adapters implement those intents behind the same interfaces later. Introducing repositories now would pre-empt schema/EF decisions and leak `Save`/`Load` vocabulary into the application layer prematurely.

### 8. **No audit emission from domain factories**; recording is a runtime concern (Design Q: why no emission despite `GovernanceScopeBindingCreated`?)

`GovernanceScopeBinding.Create` continues to produce only the binding model. It does **not** construct or emit `GovernanceAuditEvent` records (including `GovernanceScopeBindingCreated`). Audit evidence for binding operations will be recorded by a **future runtime/application orchestrator** that calls `IGovernanceAuditEventRecorder.Record(...)` after a successful bind — wired in an infrastructure/API slice, not in this domain/application-ports slice.

**Rationale:** Emitting audit events from domain factories couples pure models to recording side effects and violates the slice-035 deferral. The audit *model* exists (slice-034); the audit *recording seam* exists (this slice); the *wiring* that connects binding operations to recording is orchestration — explicitly out of scope until a runtime slice.

### 9. **No `AIX.Governance.Contracts`** (Design Q: why no contracts project?)

No passive DTO/contract project is created. `AIX.Governance` continues to reference `AIX.SharedKernel` only.

**Rationale:** Contract projects exist when a concrete cross-BC consumer needs passive types without domain coupling. No other BC consumes governance ports or types yet. Future API/infrastructure slices can reference `AIX.Governance` directly or introduce contracts when a justified consumer appears.

### 10. **No MediatR / application services** (Design Q: why no MediatR?)

No commands, queries, handlers, or orchestration services are introduced. The deliverable is **port interfaces + pure defaults only**.

**Rationale:** MediatR implies a request/dispatch pipeline, DI registration, and application orchestration — all deferred to API/runtime slices. Ports are the stable seams; handlers arrive when there is a host to dispatch through.

### 11. Port naming: **`IGovernanceAuditEventRecorder`** (not `IAuditEventRecorder`)

The audit port is prefixed with `Governance` to avoid ambiguity with future non-governance audit recorders in other BCs and to align with `GovernanceAuditEvent` vocabulary.

### 12. Boundary tests extend `GovernanceBoundaryTests` and add surface tests

Extend `GovernanceBoundaryTests` to assert application types live in `AIX.Governance.Application` within the `AIX.Governance` assembly. Add surface tests asserting:

- `IGovernancePolicyResolver` exposes only `Resolve(GovernanceScopeReference)` returning policy IDs.
- `IGovernanceAuditEventRecorder` exposes only `Record(GovernanceAuditEvent)`.
- No forbidden member names on port surfaces: `Save`, `Load`, `Persist`, `Repository`, `Store`, `Publish`, `Enqueue`, `Dispatch`, `Outbox`, `Bus`, `Execute`, `Evaluate`, `Apply`, `Query`, `GetBindings`, etc.
- Port referenced types do not include forbidden BC namespace prefixes.

## Risks / Trade-offs

| Risk | Mitigation |
|------|------------|
| Ports imply persistence (`SaveAuditEvent`, `LoadPolicies`) | Strict naming (`Resolve`, `Record`); boundary tests forbid repository/persistence vocabulary; design locks void/ID return shapes |
| Resolver returning IDs forces a second lookup for full policies | Acceptable trade-off; materialization deferred to persistence slice; keeps resolution contract minimal |
| No-op recorder silently drops audit events in production if left as default | Document that defaults are baselines only; future DI wiring must replace them; tests assert no-op does not throw but does not persist |
| Empty resolver hides misconfiguration (no policies apply) | Safe-by-default for MVP; explicit empty collection is observable; future adapters return real IDs |
| Future async persistence mismatches sync ports | Revisit in infrastructure slice; adapters can block or introduce async variants with justification |
| Accidental `IGovernanceScopeBindingReader` creep | Explicitly deferred in proposal, design, and spec; resolver subsumes the caller question |

## Migration Plan

Not applicable — greenfield application layer inside an existing assembly. Apply phase adds files only; no data migration, no breaking API changes (no public API exists yet).

## Open Questions

- _(none blocking proposal)_ — Future infrastructure slice will choose EF schema, whether resolver reads bindings only or also filters by `GovernancePolicyState.Active`, and whether async port variants are needed when real I/O adapters land.
