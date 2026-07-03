# Wave 6 Review — Governance MVP

**Date:** 2026-07-03
**Scope:** Slices 032–036 (governance policy registry foundation, retention policy definitions, audit event model, document-type governance scope binding, governance application ports). Slices 021 and 026 assessed for defer/continue only — not implemented.
**Reviewer role:** Architectural / domain + application review (no implementation; no production code, tests, OpenSpec changes, or specs modified; nothing archived).
**Prerequisite review:** Wave 5 Security / Runtime Foundation **PASS WITH NOTES** (2026-06-30 — `docs/reviews/wave-5-security-runtime-foundation-review.md`).

---

## Verdict

**PASS WITH NOTES.**

Wave 6 achieved its intended Governance MVP foundation without violating architectural guardrails. It introduced governance policy registry, retention definitions, audit evidence, scope binding, and application seams while keeping runtime, infrastructure, persistence, APIs, and cross-BC coupling deferred.

The verdict is **PASS WITH NOTES** rather than a clean PASS because four post-wave housekeeping items should be addressed before planning or starting Wave 7:

1. **Fluent Assertions v8+ commercial license warning** appears during test runs — a licensing decision is needed (buy, pin/downgrade to v7.x, or migrate gradually to xUnit/native assertions).
2. **Pre-existing nullable CS8629 warnings in `AIX.Metadata`** remain visible in the build — not caused by Wave 6, but should be reviewed.
3. **Reflection-based boundary/surface tests are increasing** across bounded contexts — consistency and maintainability deserve a short review pass.
4. **Control docs** (`ai/backlog/mvp/index.md`, `ai/context/current-state.md`, `ai/planning/wave-6-governance-mvp.md`, etc.) should be checked for consistency now that Wave 6 is closed.

None of these notes require Wave 6 rework. They are technical-debt and hygiene items to clear before the next wave.

---

## Executive summary

Wave 6 establishes the **Governance** bounded context as the declarative policy-and-evidence foundation the roadmap requires before persistence, APIs, or runtime search execution. It was delivered **domain/application-first** inside the pre-existing `AIX.Governance` placeholder project (no duplicate project, no `AIX.Governance.Contracts`), as five cohesive, side-effect-free pieces:

- **slice-032** — the pure governance policy registry foundation: `GovernancePolicy` (`Entity<GovernancePolicyId>`), `GovernancePolicyId`, `GovernancePolicyType`, `GovernancePolicyState`, and `GovernanceErrors`. Declarative registry model only; no persistence, no execution.
- **slice-033** — the pure retention definition model: `RetentionPolicyDefinition`, `RetentionDuration`, `RetentionTrigger`, `StorageTierIntent`. Declarative retention vocabulary only; no expiry computation, tier movement, disposition, or enforcement.
- **slice-034** — the pure governance audit evidence model: `GovernanceAuditEvent`, `GovernanceAuditEventId`, `GovernanceAuditEventType`, `GovernanceAuditActorReference`, `GovernanceAuditTargetReference`, `GovernanceAuditCorrelationId`, `GovernanceAuditCausationId`, `GovernanceAuditDetails`. Evidence shape only; no persistence, outbox, event bus, or runtime emission.
- **slice-035** — document-type governance scope binding: `GovernanceScopeBinding`, `GovernanceScopeBindingId`, `GovernanceScopeReference`. Uses opaque governance-owned scope references instead of `DocumentTypeId` or any Metadata/Documents identity; does not validate policy or document-type existence; does not emit audit events.
- **slice-036** — governance application ports: `IGovernancePolicyResolver` + `EmptyGovernancePolicyResolver`, `IGovernanceAuditEventRecorder` + `NoOpGovernanceAuditEventRecorder`. Pure application seams only; no adapters, repositories, DI, MediatR, API, or infrastructure.

The boundary is **healthy and regression-guarded**: `AIX.Governance` references only `AIX.SharedKernel`, with **no** reference to `AIX.Documents`(.Contracts), `AIX.Metadata`(.Contracts), `AIX.Search`(.Contracts), or `AIX.Security`(.Contracts) — asserted by reflection tests over the live assembly graph and namespace guards on domain types.

**Validation at review time:** full solution **516 passed / 0 failed** (`dotnet test AIX.sln`); build **succeeded**; `openspec validate --all` **18 passed / 0 failed**; working tree **clean**; latest commit `4056277 feat(governance): add governance application ports`.

---

## Wave 6 commits

| Commit | Message |
|--------|---------|
| `6d86ec7` | feat(governance): add policy registry foundation |
| `9d9d37e` | feat(governance): add retention policy definitions |
| `e78ffa2` | feat(governance): add audit event model |
| `3fe3097` | feat(governance): add document type scope binding |
| `4056277` | feat(governance): add governance application ports |

---

## What was reviewed

| Artifact | Reviewed |
|----------|----------|
| `backend/src/AIX.Governance/AIX.Governance.csproj` | Project references (boundary) |
| `backend/src/AIX.Governance/Domain/GovernancePolicy.cs`, `GovernancePolicyId.cs`, `GovernancePolicyType.cs`, `GovernancePolicyState.cs`, `GovernanceErrors.cs` | slice-032 |
| `backend/src/AIX.Governance/Domain/RetentionPolicyDefinition.cs`, `RetentionDuration.cs`, `RetentionTrigger.cs`, `StorageTierIntent.cs` | slice-033 |
| `backend/src/AIX.Governance/Domain/GovernanceAuditEvent.cs`, `GovernanceAuditEventId.cs`, `GovernanceAuditEventType.cs`, `GovernanceAuditActorReference.cs`, `GovernanceAuditTargetReference.cs`, `GovernanceAuditCorrelationId.cs`, `GovernanceAuditCausationId.cs`, `GovernanceAuditDetails.cs` | slice-034 |
| `backend/src/AIX.Governance/Domain/GovernanceScopeBinding.cs`, `GovernanceScopeBindingId.cs`, `GovernanceScopeReference.cs` | slice-035 |
| `backend/src/AIX.Governance/Application/IGovernancePolicyResolver.cs`, `EmptyGovernancePolicyResolver.cs`, `IGovernanceAuditEventRecorder.cs`, `NoOpGovernanceAuditEventRecorder.cs` | slice-036 |
| `backend/tests/AIX.Governance.Tests/*` (16 test files) | All Wave 6 behavior + boundary/surface guards |
| `openspec/specs/governance-policy-registry`, `retention-policy-definitions`, `audit-event-model`, `document-type-governance-scope-binding`, `governance-application-ports` | Synced specs |
| `ai/planning/wave-6-governance-mvp.md`, `ai/backlog/mvp/index.md`, `ai/context/current-state.md` | Planning / status |
| `docs/reviews/wave-5-security-runtime-foundation-review.md` | Format / precedent |

---

## Architecture decisions

| Decision | Rationale |
|----------|-----------|
| Extended existing `AIX.Governance` project only | Avoids duplicate bounded-context projects; follows Waves 4–5 precedent |
| `AIX.Governance` references `AIX.SharedKernel` only | Keeps governance isolated; no cross-BC domain or contract coupling |
| No `AIX.Governance.Contracts` project | No passive contract consumer exists yet; governance vocabulary is internal |
| Governance domain remains pure and declarative | Policies, retention, audit, and bindings are modeled, not executed |
| Retention definitions modeled but not executed | Establishes vocabulary before expiry, tier movement, or disposition waves |
| Audit events modeled but not emitted or persisted | Evidence shape precedes outbox, bus, and storage adapters |
| Scope binding uses opaque `GovernanceScopeReference` | Avoids coupling to `DocumentTypeId` or Metadata/Documents types |
| Application ports exist before infrastructure | Future adapters can plug in without changing domain |
| Resolver returns `GovernancePolicyId`, not full `GovernancePolicy` aggregates | Resolver expresses identity lookup intent, not aggregate hydration |
| Audit recorder expresses recording intent only | `Record` is a seam; no persist/publish/enqueue semantics |
| Default implementations are pure safe baselines | `EmptyGovernancePolicyResolver` (empty collection); `NoOpGovernanceAuditEventRecorder` (no-op) |

---

## Boundary assessment

### Evaluation

| Area | Assessment |
|------|------------|
| `AIX.Governance` production references | **Correct** — only `AIX.SharedKernel` (`AIX.Governance.csproj`) |
| `AIX.Governance` → `AIX.Documents` / `AIX.Documents.Contracts` | **Absent** — asserted by `GovernanceBoundaryTests` |
| `AIX.Governance` → `AIX.Metadata` / `AIX.Metadata.Contracts` | **Absent** — asserted by `GovernanceBoundaryTests` |
| `AIX.Governance` → `AIX.Search` / `AIX.Search.Contracts` | **Absent** — asserted by `GovernanceBoundaryTests` |
| `AIX.Governance` → `AIX.Security` / `AIX.Security.Contracts` | **Absent** — asserted by `GovernanceBoundaryTests` |
| Scope binding identity coupling | **Opaque** — `GovernanceScopeReference` wraps a validated string; no `DocumentTypeId` |
| New project / `AIX.Governance.Contracts` | **Not created** — existing placeholder extended, as required |
| Domain vs. application layering | **Correct** — pure model in `Domain/`; ports + defaults in `Application/` |

### Findings

- The csproj declares exactly the one intended reference:

```9:11:backend/src/AIX.Governance/AIX.Governance.csproj
  <ItemGroup>
    <ProjectReference Include="..\AIX.SharedKernel\AIX.SharedKernel.csproj" />
  </ItemGroup>
```

- Isolation is not just declared but **regression-guarded** over the live assembly graph:

```63:78:backend/tests/AIX.Governance.Tests/GovernanceBoundaryTests.cs
    public void governance_references_sharedkernel_only()
    {
        var assembly = typeof(GovernancePolicy).Assembly;
        var referencedNames = assembly.GetReferencedAssemblies().Select(a => a.Name).ToList();

        assembly.GetName().Name.Should().Be("AIX.Governance");
        referencedNames.Should().Contain("AIX.SharedKernel");
        referencedNames.Should().NotContain("AIX.Documents");
        referencedNames.Should().NotContain("AIX.Documents.Contracts");
        referencedNames.Should().NotContain("AIX.Metadata");
        referencedNames.Should().NotContain("AIX.Metadata.Contracts");
        referencedNames.Should().NotContain("AIX.Search");
        referencedNames.Should().NotContain("AIX.Search.Contracts");
        referencedNames.Should().NotContain("AIX.Security");
        referencedNames.Should().NotContain("AIX.Security.Contracts");
    }
```

- `GovernanceScopeReference` is explicitly governance-owned and opaque — no Metadata document-type identity coupling:

```5:8:backend/src/AIX.Governance/Domain/GovernanceScopeReference.cs
/// <summary>
/// Opaque governance-owned scope reference for document-type policy binding. Wraps a validated non-empty
/// trimmed string without coupling to Metadata document-type or other bounded-context identity types.
/// </summary>
```

- Layering is asserted directly: domain types live in `AIX.Governance.Domain`; application ports live in `AIX.Governance.Application` (`governance_domain_types_live_in_the_governance_domain_assembly`, `governance_application_port_types_live_in_the_governance_application_layer`).
- Namespace and member guards on retention, audit, and scope-binding types assert no forbidden BC namespaces and no persistence/outbox/messaging/execution members on domain types.

### Boundary verdict

**Healthy.** The Governance BC depends only on SharedKernel; no forbidden cross-BC references exist; scope binding uses opaque references; domain and application layers are correctly separated. All claims are test-enforced, not merely conventional.

---

## Domain / application model assessment

### Evaluation

| Piece | Role | Verdict |
|-------|------|---------|
| `GovernancePolicy` (+ `GovernancePolicyId`, `GovernancePolicyType`, `GovernancePolicyState`, `GovernanceErrors`) | Declarative policy registry | **Complete & pure** |
| `RetentionPolicyDefinition` (+ `RetentionDuration`, `RetentionTrigger`, `StorageTierIntent`) | Declarative retention vocabulary | **Complete & pure** |
| `GovernanceAuditEvent` (+ IDs, actor/target refs, correlation/causation, details) | Audit evidence model | **Complete & pure** |
| `GovernanceScopeBinding` (+ `GovernanceScopeBindingId`, `GovernanceScopeReference`) | Scope-to-policy binding | **Correct & decoupled** |
| `IGovernancePolicyResolver` / `EmptyGovernancePolicyResolver` | Policy-identity resolution seam | **Correct & empty baseline** |
| `IGovernanceAuditEventRecorder` / `NoOpGovernanceAuditEventRecorder` | Audit recording seam | **Correct & no-op baseline** |

### Findings

- **Policy registry correctness.** `GovernancePolicy` is a declarative aggregate with structural validation via `Result` and `GovernanceErrors`. Boundary tests assert no execution or lifecycle-transition members (`Evaluate`, `Execute`, `Apply`, `Activate`, etc.) on the public surface.

- **Retention definition correctness.** `RetentionPolicyDefinition` composes duration, trigger, and storage-tier intent as pure data. Boundary tests assert no execution, scheduling, disposition, tier movement, or expiry computation members. Retention types do not reference forbidden BC namespaces.

- **Audit evidence correctness.** `GovernanceAuditEvent` models actor, target, correlation, causation, and details as governance-owned evidence. Boundary tests assert no persistence, outbox, or messaging members (`Save`, `Publish`, `Emit`, `Outbox`, `Bus`, etc.) and no forbidden BC namespace references.

- **Scope binding correctness.** `GovernanceScopeBinding` binds a `GovernanceScopeReference` to policy identities without resolving document types, validating policy existence, or emitting audit events. Boundary tests assert no persistence, resolution, messaging, or runtime members on scope-binding types.

- **Application port correctness.** `IGovernancePolicyResolver` exposes a single `Resolve(GovernanceScopeReference) → IReadOnlyCollection<GovernancePolicyId>` method — policy identities only, not full aggregates:

```10:17:backend/src/AIX.Governance/Application/IGovernancePolicyResolver.cs
public interface IGovernancePolicyResolver
{
    /// <summary>
    /// Resolves applicable policy identities for <paramref name="scopeReference"/>. A genuinely null
    /// <paramref name="scopeReference"/> is a programming error.
    /// </summary>
    IReadOnlyCollection<GovernancePolicyId> Resolve(GovernanceScopeReference scopeReference);
}
```

  `EmptyGovernancePolicyResolver` is stateless, performs no I/O, and returns `Array.Empty<GovernancePolicyId>()` for every scope.

- **Audit recorder correctness.** `IGovernanceAuditEventRecorder` exposes a single `Record(GovernanceAuditEvent)` method returning `void` — recording intent only:

```9:16:backend/src/AIX.Governance/Application/IGovernanceAuditEventRecorder.cs
public interface IGovernanceAuditEventRecorder
{
    /// <summary>
    /// Records <paramref name="auditEvent"/> as governance audit evidence. A genuinely null
    /// <paramref name="auditEvent"/> is a programming error.
    /// </summary>
    void Record(GovernanceAuditEvent auditEvent);
}
```

  `NoOpGovernanceAuditEventRecorder` accepts events and performs no side effects. `GovernanceApplicationPortSurfaceTests` assert both ports expose only their single intended method, carry no forbidden members, reference no forbidden namespaces, and that no scope-binding reader port was introduced.

### Model verdict

**Complete and cohesive for a domain/application foundation.** Each concept is pure, declarative, and guarded by boundary/surface tests. Application ports are minimal seams with safe default implementations suitable for test doubles and future adapter replacement.

---

## Deferred-work assessment

### Was anything implemented prematurely?

| Concern | Present in Wave 6? |
|---------|-------------------|
| Persistence / EF Core / repositories | **No** |
| HTTP APIs / controllers / endpoints / MediatR | **No** |
| UI | **No** |
| Dependency injection registration / host wiring | **No** |
| `Infrastructure/` folder | **No** |
| Event bus / outbox / messaging | **No** |
| Runtime policy execution / retention enforcement | **No** |
| Authorization evaluation | **No** |
| Document-type resolution / Metadata coupling | **No** |
| Audit event emission or persistence | **No** |
| Cross-bounded-context references | **No** |
| Duplicate `AIX.Governance` or `AIX.Governance.Contracts` project | **No** |

### Guardrails respected

All standing Wave 6 guardrails were respected:

- No persistence, EF Core, repositories, APIs, MediatR, DI registration, Infrastructure folder, UI, event bus, or outbox.
- No runtime policy execution, retention execution, authorization evaluation, or document-type resolution.
- No cross-bounded-context references.
- No duplicate Governance project or Governance Contracts project.
- **slice-021** (capture context contract) and **slice-026** (search match / evaluation policy) remain **Deferred / Optional** — not pulled forward.

### Deferred-work verdict

**Clean and disciplined.** Wave 6 delivered exactly the declarative governance foundation specified in planning. Runtime, infrastructure, and cross-BC integration remain correctly deferred to later waves.

---

## Post-Wave 6 observations / technical debt

| Item | Observation | Recommended action |
|------|-------------|-------------------|
| Fluent Assertions v8+ license warning | Commercial license notice appears during test runs | Decide: buy license, pin/downgrade to v7.x, or migrate gradually to xUnit/native assertions |
| `AIX.Metadata` CS8629 nullable warnings | Pre-existing warnings in `DocumentType.cs` and `VersionSchemaComposition.cs` | Review and fix in a dedicated hygiene pass (not caused by Wave 6) |
| Reflection-based boundary/surface tests | Pattern is growing across BCs (Security, Search, Governance) | Short review for consistency, duplication, and maintainability |
| Control docs consistency | Wave 6 closure may leave planning/status docs stale | Verify `ai/backlog/mvp/index.md`, `ai/context/current-state.md`, `ai/planning/wave-6-governance-mvp.md`, and related control docs |

---

## Risks and recommendations

All risks are **non-blocking**; none requires Wave 6 rework.

1. **Opaque scope references defer integration.** `GovernanceScopeReference` intentionally does not map to `DocumentTypeId`. *Recommendation:* when a future wave bridges Metadata and Governance, treat the mapping as an explicit adapter concern at the application/infrastructure boundary — not a domain-type change in `AIX.Governance`.

2. **Resolver and recorder are intentionally inert.** `EmptyGovernancePolicyResolver` and `NoOpGovernanceAuditEventRecorder` are safe baselines, not production behavior. *Recommendation:* any runtime or persistence wave must register real adapters behind the same ports without widening the port surface.

3. **Retention and audit are modeled but not enforced.** Downstream consumers must not assume retention expiry, disposition, or audit persistence exist. *Recommendation:* treat Wave 6 types as design constraints and vocabulary only until explicit execution/infrastructure slices ship.

4. **Technical debt pass before Wave 7.** *Recommendation:* do **not** start Wave 7 immediately. Perform a short post-Wave 6 hygiene pass covering Fluent Assertions licensing, Metadata nullable warnings, control docs consistency, and boundary-test pattern review.

### Architectural concerns requiring immediate attention

**None.** Wave 6 is complete. Proceed to the post-Wave 6 technical debt pass before planning Wave 7.

---

## Explicitly NOT implemented (by design)

The following are **absent on purpose** and must not be assumed to exist by any downstream consumer:

- **No policy execution** — policies are registered declaratively; nothing evaluates, applies, or enforces them at runtime.
- **No retention execution** — no expiry computation, tier movement, disposition, legal hold, or content destruction.
- **No audit persistence or emission** — audit events are modeled as evidence; nothing saves, publishes, enqueues, or dispatches them.
- **No document-type resolution** — `GovernanceScopeReference` is opaque; no `DocumentTypeId` coupling or Metadata lookup.
- **No policy or binding validation against live registries** — bindings do not verify that referenced policies or scopes exist.
- **No authorization evaluation** — governance does not consult `AIX.Security` or make access decisions.
- **No persistence** — no EF Core, repositories, or datastore for policies, bindings, or audit events.
- **No APIs, no UI, no MediatR, no DI registration.**
- **No event bus, outbox, or messaging infrastructure.**
- **No `AIX.Governance.Contracts` project** and **no duplicate `AIX.Governance` project** — the existing placeholder was extended.
- **slice-021** (capture context contract) and **slice-026** (search match/evaluation policy) — deferred / optional, not pulled forward.

---

## Validation at review time

```bash
cd backend && dotnet build AIX.sln   # succeeded
cd backend && dotnet test AIX.sln    # 516 passed / 0 failed
openspec validate --all              # 18 passed / 0 failed
git status --short                   # clean working tree
```

Latest commit: `4056277 feat(governance): add governance application ports`

OpenSpec specs validated (18): prior Wave 0–5 specs plus Wave 6 additions — `governance-policy-registry`, `retention-policy-definitions`, `audit-event-model`, `document-type-governance-scope-binding`, `governance-application-ports`.

Boundary checks:

- `AIX.Governance.csproj` references only `AIX.SharedKernel`.
- `GovernanceBoundaryTests` assert the assembly graph excludes all other BC assemblies and that domain/application types live in the correct namespaces.
- `GovernanceBoundaryTests` assert domain types expose no execution, persistence, outbox, or messaging members where applicable.
- `GovernanceApplicationPortSurfaceTests` assert resolver and recorder ports expose only their single intended method, carry no forbidden members, and reference no forbidden namespaces.

> Note: as in prior waves, `AIX.Metadata` emits pre-existing CS8629 nullable warnings unrelated to Wave 6; the Fluent Assertions/Xceed license notice is informational. Neither affects the Wave 6 verdict.

---

## Final conclusion — recommended next step

**Wave 6 is complete.** It delivers exactly what the roadmap requires after Security and before persistence/runtime: a declarative governance policy registry, retention vocabulary, audit evidence model, opaque scope binding, and application seams — all pure, test-guarded, and free of premature runtime/infrastructure/persistence/API implementation.

**Do not start Wave 7 immediately.** First perform a short post-Wave 6 technical debt pass focused on:

1. Fluent Assertions licensing decision.
2. Nullable CS8629 warnings in `AIX.Metadata`.
3. Control docs consistency.
4. Boundary/surface test pattern review.

After that pass, Wave 7 may be planned with these standing constraints carried forward:

- **Governance execution stays deferred** until an explicitly-planned wave adds real resolver/recorder adapters, policy enforcement, retention execution, and audit persistence — behind the same ports.
- **Scope binding stays opaque** until an explicit Metadata↔Governance bridge is designed as an adapter, not a domain coupling.
- **Runtime search stays blocked** per Wave 5 constraints until semantic discoverability, deferred runtime ports, and a real authorization evaluator are explicitly planned.
- **slice-021 and slice-026 remain deferred / optional** and are not pulled forward.
- **Boundary guardrails persist:** no cross-BC domain references; no duplicate `AIX.Governance` project and no `AIX.Governance.Contracts` without a justified, approved consumer.

### Verdict summary

| Dimension | Verdict |
|-----------|---------|
| `AIX.Governance` bounded-context integrity | **Healthy** — SharedKernel only; layering correct |
| Policy registry correctness | **Sound** — pure declarative model, no execution |
| Retention definition correctness | **Sound** — vocabulary only, no enforcement |
| Audit evidence model correctness | **Sound** — evidence shape only, no emission/persistence |
| Scope binding correctness | **Sound** — opaque references, no cross-BC coupling |
| Application ports | **Correct** — minimal seams with safe empty/no-op defaults |
| Forbidden cross-BC references | **None** — test-guarded |
| Premature runtime/infrastructure/persistence/API | **None** |
| slice-021 / slice-026 deferral | **Correctly held** |
| Post-wave technical debt | **Documented** — hygiene pass recommended before Wave 7 |

**PASS WITH NOTES — Wave 6 Governance MVP review complete.** No rework required; perform the post-Wave 6 technical debt pass before planning Wave 7.

---

## Appendix: explicit answers to review questions

| Question | Answer |
|----------|--------|
| Is `AIX.Governance` bounded-context integrity intact? | **Yes.** References only `AIX.SharedKernel`; correct Domain/Application layering; test-guarded. |
| Is the policy registry model correct? | **Yes.** Pure declarative `GovernancePolicy` aggregate and supporting types; no execution or persistence. |
| Are retention definitions correct? | **Yes.** Pure declarative model; no expiry, tier movement, or disposition execution. |
| Is the audit event model correct? | **Yes.** Pure evidence model; no emission, persistence, outbox, or bus. |
| Is scope binding correct and decoupled? | **Yes.** Opaque `GovernanceScopeReference`; no `DocumentTypeId` or Metadata coupling. |
| Are application ports correct? | **Yes.** Resolver returns policy IDs only; recorder expresses intent only; safe defaults provided. |
| Any forbidden cross-BC domain references? | **No.** Asserted by `GovernanceBoundaryTests` and port surface tests. |
| Any premature runtime/infrastructure/persistence/API implementation? | **No.** All deferred. |
| Do slice-021 and slice-026 remain deferred/optional? | **Yes.** Not pulled forward. |
| Should Wave 7 start immediately? | **No.** Complete the post-Wave 6 technical debt pass first. |

### Appendix: review inputs

- `backend/src/AIX.Governance/*` (Domain + Application), `AIX.Governance.csproj`, `AssemblyReference.cs`
- `backend/tests/AIX.Governance.Tests/*` (all 16 files)
- `openspec/specs/{governance-policy-registry,retention-policy-definitions,audit-event-model,document-type-governance-scope-binding,governance-application-ports}/spec.md`
- `ai/planning/wave-6-governance-mvp.md`, `ai/backlog/mvp/index.md`, `ai/context/current-state.md`
- `docs/reviews/wave-5-security-runtime-foundation-review.md` (format reference)

Validation:

```bash
cd backend && dotnet build AIX.sln   # succeeded
cd backend && dotnet test AIX.sln    # 516 passed / 0 failed
openspec validate --all              # 18 passed / 0 failed
```
