# Wave 6 Planning — Governance MVP

**Status:** PLANNED — candidate slices 032–036; no implementation, OpenSpec change, or spec sync yet.
**Date:** 2026-06-30
**Roadmap anchor:** Wave 6 — Governance MVP (`docs/roadmap/aix-mvp-sequencing.md`) — "Introduce governance-first behavior."
**Prerequisite:** Wave 5 Security / Runtime Foundation **closed** (Wave 5 Review **PASS WITH NOTES**, 2026-06-30 — `docs/reviews/wave-5-security-runtime-foundation-review.md`).

---

## 0. Where we are

Waves 0–5 are closed:

| Wave | Theme | Status |
|------|-------|--------|
| Wave 0 | Core Document | Closed |
| Wave 1 | Document Type System | Closed |
| Wave 2 | Metadata & Layouts | Closed |
| Wave 3 | Capture MVP | Closed |
| Wave 4 | Search MVP (Domain Foundation) | Closed |
| Wave 5 | Security / Runtime Foundation (Authorization MVP) | Closed |

Wave 5 delivered, **domain/application-first**, inside the extended `AIX.Security` bounded context:

- **`SecurityPrincipal`** + **`PrincipalId`** + **`PrincipalType`** — pure "who is acting" identity (slice-027).
- **`TenantId`** / **`WorkspaceId`** + **`AccessContext`** — tenant/workspace isolation boundary (slice-028).
- **`AuthorizationAction`** / **`AuthorizationResource`** / **`AuthorizationDecision`** — pure authorization decision surface (slice-029).
- **`SearchDiscoverabilityPolicy`** — contract-only Security↔Search discoverability bridge over passive `AIX.Search.Contracts.SearchDocument` (slice-030; **structural-only** — does not yet consult principal/tenant/workspace).
- **`AuthorizationRequest`** + **`IAuthorizationEvaluator`** + **`DenyByDefaultAuthorizationEvaluator`** — fail-closed authorization-evaluation seam (slice-031; **narrowed** — current-principal accessor and discoverability *filter* port deferred).

`slice-021-capture-context-contract` and `slice-026-search-match-evaluation-policy` remain **Deferred / Optional** and must not be pulled forward.

Final validation after Wave 5: full solution **401 passed / 0 failed**; `openspec validate --all` **13 passed / 0 failed**; working tree clean after commits.

**Critical standing constraints carried into Wave 6:**

- *Runtime search must not be exposed* until semantic discoverability, the deferred runtime ports, and a real authorization evaluator are explicitly planned.
- *Governance is declarative modeling only* in this wave — no execution, no persistence, no runtime wiring.
- *The existing `AIX.Governance` placeholder must be extended* — not duplicated.

---

## 1. Why Governance must come before persistence and runtime search

The capability dependency map (`docs/roadmap/aix-capability-dependencies.md`) places **Governance** above Integration (Storage) and lists Governance as depending on Document Core, Metadata, Security, and Search. Concretely:

1. **Persistence without governance bakes in the wrong lifecycle model.** Once documents, indexes, and file blobs are stored, every retention rule, audit obligation, and policy assignment becomes a retrofit. Defining policies, retention definitions, audit shapes, and document-type governance bindings *before* persistence lets the storage/index design treat governance scope as a first-class input — not an afterthought.

2. **Governance is the product differentiator.** AIX is governance-first (`docs/domain/product-constitution.md`). Shipping persistence or runtime search before the governance vocabulary exists would optimize for "files in a database" rather than "governed evidence with declarative policies" — contradicting the product constitution and MVP scope.

3. **Audit and retention are design constraints, not runtime features (yet).** The event-model canon (`docs/domain/event-model-canon.md`) and retention canon (`docs/domain/retention-and-disposition-canon.md`) define *what must be true* about governed documents. Modeling those concepts in pure domain/application form establishes the contract that persistence, workflows, and APIs will later enforce — without prematurely executing disposition, legal hold, or compliance reporting.

4. **Search runtime inherits governance scope.** Search & Retrieval depends on Security (Wave 5) and, per the capability map, on Governance. A runtime index that does not know which policies apply to which document types cannot enforce retention-aware visibility, immutability, or audit obligations. Governance definitions must exist before a safe runtime search/index path can be designed.

5. **Security alone is necessary but not sufficient.** Wave 5 answers "who may act" and "what is discoverable (structurally)." Governance answers "under which policies is this document type governed" and "what audit evidence must be preserved." Persistence and runtime search need both layers composed deliberately.

**Conclusion:** Governance is the gate after Security. Wave 6 builds the minimum Governance *domain + application* foundation so later waves (persistence, APIs, runtime search, retention execution) can be built **on top of** declarative policy and audit concepts rather than retrofitting governance onto stored data.

---

## 2. Minimum concepts needed before persistence / APIs / search runtime

The smallest set of governance concepts that must exist (as pure domain + application abstractions) before persistence/API/runtime work is safe:

1. **Policy registry foundation** — a typed, declarative registry for governance policies (not executable code, not a rule engine) with lifecycle states per the policy-engine canon (`DRAFT` / `ACTIVE` / `DISABLED` / `ARCHIVED`).
2. **Retention policy definitions** — pure, typed retention policy *definitions* (duration, trigger, tier intent, immutability flag, legal-hold compatibility flag) without execution, disposition workflows, or storage-tier transitions.
3. **Audit event model** — a pure, structured audit-event shape preserving evidence per the event-model canon (identity, type, aggregate reference, actor, timestamps as values — no append-only store, no bus).
4. **Document-type governance scope binding** — a pure association between a document-type reference and the governance policies in scope for that type, without mutating `DocumentType` in `AIX.Metadata` or coupling to Metadata domain types.
5. **Governance application boundary (abstractions only)** — application-layer ports through which a future runtime resolves applicable policies and records audit intent — interfaces only, with test-only fakes proving composition.

Everything above is **domain/application** modeling, consistent with Waves 0–5 discipline. None of it requires EF Core, APIs, MediatR, UI, persistence, event bus, outbox, or policy execution.

---

## 3. Candidate slices for Wave 6

> Naming/numbering continues the registry in `ai/backlog/mvp/index.md`. These are **candidates** — author OpenSpec proposals only after the Wave 6 objective and BC placement are confirmed.

Proposed bounded-context placement: extend the **existing** **`AIX.Governance`** domain assembly (+ passive **`AIX.Governance.Contracts`** only if/when a concrete cross-BC contract consumer is genuinely needed and approved), mirroring the Security BC pattern (pure domain, optional passive contracts, no cross-BC domain references).

**Existing project (do NOT duplicate):** `backend/src/AIX.Governance/` already exists as a **placeholder** (references `AIX.SharedKernel` only; contains `AssemblyReference.cs`), with `backend/tests/AIX.Governance.Tests/` (placeholder smoke tests). All Wave 6 work **must extend this existing project** — do **not** create a duplicate `AIX.Governance` project.

### slice-032 — Governance policy registry foundation

- **Purpose:** Introduce the pure governance policy registry model: strongly-typed policy identity, policy type vocabulary (aligned with the policy-engine canon — at minimum a registry capable of holding typed policies), lifecycle state, and a dedicated `GovernanceErrors` catalog. Policies are declarative, typed, and versionable *definitions* — not executable code.
- **Why now:** Every other Wave 6 slice (retention definitions, scope binding, application ports) needs a stable place to register and reference policies. The registry is the lowest-dependency governance building block and establishes the "policies are data, not scripts" invariant from day one.
- **In scope:** `GovernancePolicyId` (`StronglyTypedId<Guid>` per project convention); `GovernancePolicyType` (canon-aligned vocabulary — e.g. `Retention`, extensible without building a DSL); `GovernancePolicyState` (`Draft` / `Active` / `Disabled` / `Archived` per canon); a pure `GovernancePolicy` aggregate or value object with validated name/code/type/state; `Result`-returning factories enforcing structural invariants (non-empty identity, defined type/state, meaningful code); `GovernanceErrors` catalog entries. Pure domain in the **existing** `AIX.Governance`.
- **Explicitly out of scope:** Policy *execution* or *evaluation* (`RetentionPolicyEvaluator`, disposition, legal-hold enforcement); policy DSL/rule engine/OPA/Casbin; policy persistence/registry storage; tenant-specific policy mutation of base templates; cross-BC references to `DocumentType`, `Document`, or `SearchDocument`; APIs, MediatR, DI, UI; clock-driven activation scheduling; domain events / event bus / outbox.
- **Dependencies:** `AIX.SharedKernel` only.
- **Risks:** Scope creep into a generic rule engine or premature "policy assignment to documents" execution. *Mitigation:* registry holds *definitions* only; assignment binding is slice-035; execution is explicitly deferred to Phase 2+.
- **Recommended order:** **1st.**

### slice-033 — Retention policy definitions

- **Purpose:** Model pure retention policy *definitions* as typed governance policies registered in the slice-032 registry — retention duration, retention trigger, storage-tier intent, immutability flag, and legal-hold compatibility flag per the retention-and-disposition canon — without executing retention, disposition, or tier transitions.
- **Why now:** Retention is the canonical first governance policy type (`RETENTION` in the policy-engine canon) and the primary driver for later persistence/storage design. Defining the shape now lets storage and document lifecycle waves inherit correct constraints.
- **In scope:** A pure `RetentionPolicyDefinition` (or equivalent) composing/registry-linked to `GovernancePolicy`; strongly-typed or validated value objects for duration, trigger, and abstract storage-tier intent (`Hot` / `Cool` / `Cold` / `Archive` per canon); boolean flags for immutability and legal-hold compatibility; `Result`-returning validation; `GovernanceErrors` extensions. Definitions only — no clocks, no "expires at" computation against real documents.
- **Explicitly out of scope:** Retention *execution* (applying policies to documents, computing expiry dates against real aggregates); disposition/destruction workflows; legal-hold *enforcement*; automatic physical deletion (explicitly forbidden by canon); storage-provider integration; persistence; APIs/UI/MediatR; cross-BC domain references.
- **Dependencies:** slice-032 (policy registry foundation).
- **Risks:** Accidentally implementing retention *evaluation* or disposition scheduling under the "definition" banner. *Mitigation:* no inputs from live documents; no `IClock`-driven expiry against aggregates; tests assert definition validation only.
- **Recommended order:** **2nd.**

### slice-034 — Audit event model

- **Purpose:** Introduce a pure, structured audit-event model that preserves evidence per the event-model canon — suitable for governance audit trails without an append-only store, event bus, or runtime emission pipeline.
- **Why now:** Governance without audit shape is incomplete. Defining the audit event model early establishes the evidence contract that persistence, APIs, and compliance reporting will later append to — and keeps audit concerns out of document/search domain types.
- **In scope:** `AuditEventId` (`StronglyTypedId<Guid>`); `AuditEventType` (validated, non-empty vocabulary — governance-scoped initially); pure `AuditEvent` value object with canon-aligned fields (`EventId`, `EventType`, aggregate type reference, aggregate id reference, actor reference, `OccurredAt` as a supplied value — not `IClock` in domain factories unless already established pattern), optional `CorrelationId` / `CausationId`, and an opaque structured payload; `Result`-returning factory; `GovernanceErrors` extensions. Actor/aggregate references are **opaque strings or strongly-typed governance-owned IDs** — no `PrincipalId`/`DocumentId` cross-BC coupling.
- **Explicitly out of scope:** Audit *persistence* (append-only store, EF, repositories); event bus, outbox, RabbitMQ; read-access auditing *execution*; compliance reporting runtime; automatic emission from document/search aggregates; cross-BC domain references (`AIX.Security`, `AIX.Documents`, `AIX.Metadata` domain types); APIs/MediatR/DI/UI.
- **Dependencies:** `AIX.SharedKernel` only (may logically follow slice-032 but does not require it for structural modeling; recommended after registry so audit types can reference governance policy ids where useful).
- **Risks:** (a) Coupling audit events to `SecurityPrincipal` or `Document` domain types; (b) building an event-sourcing or messaging substrate. *Mitigation:* opaque references only; no bus/outbox; boundary tests like Wave 4/5.
- **Recommended order:** **3rd** (after registry; parallel-safe with slice-033 but sequenced after retention definitions to keep registry→policy-type→audit layering clear).

### slice-035 — Document-type governance scope binding

- **Purpose:** Model the pure association between a document-type reference and the governance policies in scope for documents of that type — the governance-side answer to "which policies apply here?" without mutating `DocumentType` in `AIX.Metadata` or importing Metadata domain types.
- **Why now:** Document types (Wave 1) and metadata schemas (Wave 2) define *what* can be captured; governance must define *how those types are governed*. Binding scope at the governance BC keeps Metadata and Documents free of retention/audit policy logic and prepares persistence to store policy snapshots per document.
- **In scope:** An opaque `DocumentTypeReference` (validated non-empty code or id string — governance-owned, not `AIX.Metadata.Domain.DocumentTypeId`); a pure `GovernanceScopeBinding` (or equivalent) associating one document-type reference with one or more `GovernancePolicyId` values; validation that referenced policy ids are structurally well-formed; rules aligned with canon ("only `Active` policies may be assigned to new document types" — enforced as a domain invariant on the binding model using policy state carried on the binding input or resolved definitions supplied at bind time, not via cross-BC lookup); `Result`-returning factories; `GovernanceErrors` extensions. Pure domain in `AIX.Governance`.
- **Explicitly out of scope:** Mutating or extending `AIX.Metadata` `DocumentType` aggregate; cross-BC domain references to `AIX.Metadata` or `AIX.Documents`; `AIX.Metadata.Contracts` reference unless a concrete passive consumer is justified and approved in review; policy execution; document-level policy snapshots on real documents; persistence; APIs/UI/MediatR.
- **Dependencies:** slice-032 (registry); slice-033 recommended (at least one concrete policy type proves the binding model); slice-034 optional (audit of binding changes is a later concern).
- **Risks:** (a) Sneaking in a `AIX.Metadata` domain reference to get a "real" `DocumentTypeId`; (b) implementing document-level policy application. *Mitigation:* opaque `DocumentTypeReference`; binding is type-level scope only; boundary tests forbid Metadata/Documents/Search domain references.
- **Recommended order:** **4th.**

### slice-036 — Governance application boundary

- **Purpose:** Define the **application-layer ports** through which a future runtime resolves applicable governance policies for a scope and expresses audit-recording intent — abstractions only, no host.
- **Why now:** It crystallizes the seam between pure Governance domain models and a (later) runtime/persistence/API layer, so subsequent waves implement adapters without touching the domain. Mirrors the slice-031 authorization-evaluation seam precedent.
- **In scope:** Port interfaces in `AIX.Governance/Application/` (e.g. `IGovernancePolicyResolver` — given a document-type reference, return applicable policy definitions; `IAuditEventRecorder` — accept a validated `AuditEvent` for future persistence — **intent port only, no I/O**); a test-only fake/adapter proving the seam composes end-to-end (slice-018 / slice-031 precedent). Default in-domain stubs that are pure and deterministic (e.g. empty resolver, no-op recorder) if needed to prove the contract.
- **Explicitly out of scope:** EF Core, repositories, event bus, outbox, HTTP APIs/controllers, MediatR pipeline, DI container/host wiring, real adapters, retention/disposition execution, legal-hold execution, compliance reporting, cross-BC domain references. Any new production project reference requires explicit review (default: `AIX.SharedKernel` only).
- **Dependencies:** slice-032–035.
- **Risks:** Ports that imply persistence or messaging (e.g. `SaveAuditEvent` hitting a database). *Mitigation:* ports express *intent* and *resolution* contracts only; test-only fakes; no `Infrastructure/` folder.
- **Recommended order:** **5th (last).**

### Recommended Wave 6 order

```
slice-032  →  slice-033  →  slice-034  →  slice-035  →  slice-036
policy        retention      audit event    document-type    governance
registry      policy         model          governance       application
foundation    definitions                   scope binding    boundary (ports only)
```

| Slice | Depends on | Priority |
|-------|------------|----------|
| slice-032-governance-policy-registry-foundation | SharedKernel | Core |
| slice-033-retention-policy-definitions | 032 | Core |
| slice-034-audit-event-model | SharedKernel (032 recommended) | Core |
| slice-035-document-type-governance-scope-binding | 032, 033 | Core |
| slice-036-governance-application-boundary | 032–035 | Last (ports only) |

---

## 4. In scope vs. deferred

### In scope for Wave 6 (domain-first Governance foundation)

- Governance **policy registry** — typed, declarative policy definitions with lifecycle state (pure domain).
- **Retention policy definitions** — canon-aligned shape without execution.
- **Audit event model** — structured evidence shape without store or bus.
- **Document-type governance scope binding** — type-level policy association via opaque references (pure domain).
- **Governance application boundary** as **port interfaces only**, with test-only fakes proving composition.

### Explicitly deferred (NOT in Wave 6)

- **Persistence** of policies, bindings, or audit events; EF Core; repositories; registries backed by a datastore.
- **HTTP APIs**, controllers, endpoints, request/response contracts.
- **MediatR** / application-handler pipeline.
- **Any UI.**
- **Event bus, outbox, messaging** — audit events are modeled, not emitted or stored.
- **Retention/disposition execution** — applying policies to documents, computing expiry, tier transitions, destruction workflows.
- **Legal-hold execution** — flags may be modeled on retention definitions; enforcement is deferred.
- **Compliance reporting runtime.**
- **OPA/Casbin/rule engine/policy DSL** — policies are declarative typed data, not executable scripts (per policy-engine canon and product constitution).
- **Cross-BC domain references** — `AIX.Governance` must not reference `AIX.Documents`/`AIX.Metadata`/`AIX.Search`/`AIX.Security` *domain* projects.
- **Runtime search** — execution, matching, scoring, ranking, paging, indexing (slice-026 stays deferred).
- **slice-021** (capture context contract) — remains **Deferred / Optional**.
- **slice-026** (search match/evaluation policy) — remains **Deferred / Optional**.
- **Wave 5 deferred runtime ports** — `ICurrentPrincipalAccessor`, `ISearchDiscoverabilityFilter`, runtime adapters, DI host, real authorization evaluator — remain deferred unless explicitly planned in a future wave.
- **Immutability, OCR, search-visibility, versioning, security, file-requirement policy types** beyond retention — may be enumerated in the registry vocabulary but full definition slices are deferred to Governance Expansion (Phase 2).
- **`AIX.Governance.Contracts`** — do not add unless a concrete cross-BC passive contract consumer is justified and approved.

---

## 5. Guardrails preserved (carried from Waves 0–5)

These remain in force for all Wave 6 work:

- **No APIs** unless explicitly approved.
- **No EF Core** unless explicitly approved.
- **No persistence** / repositories / datastores.
- **No MediatR** unless explicitly approved.
- **No UI.**
- **No runtime search** and **no search execution/matching/scoring/ranking/paging/indexing** — runtime search stays blocked until semantic discoverability, deferred runtime ports, and a real authorization evaluator are explicitly planned.
- **No event bus** or **outbox**.
- **No retention/disposition execution**, **no legal-hold execution**, **no compliance reporting runtime**.
- **No OPA/Casbin/rule engine/policy DSL.**
- **No cross-BC domain references.** `AIX.Governance` references **`AIX.SharedKernel` only** by default. Any cross-BC link must be **contract-only**, **passive**, **reviewed**, and **test-guarded** — and `AIX.Governance.Contracts` must not be created without a concrete justified consumer.
- **No duplicate `AIX.Governance` project** — extend the existing placeholder.
- **Domain-first & `Result`-based** validation (no throwing for expected-invalid input), strongly-typed IDs per convention, pure models with no I/O — consistent with Waves 0–5.
- **Contracts remain passive** if introduced — data-only, dependency-free, behavior-free, not reverse-coupled; boundary/forbidden-reference tests guard this (Wave 4/5 pattern).
- **slice-021** and **slice-026** remain **Deferred / Optional** — not pulled forward.

---

## 6. How Wave 6 builds on Waves 0–5

| Prior wave | What Wave 6 inherits | How Wave 6 uses it |
|------------|---------------------|-------------------|
| **Wave 0** — Document aggregate, state, files | Document as governed evidence; lifecycle states | Governance scope binding references document types and will eventually govern documents by type — without importing `AIX.Documents` domain |
| **Wave 1** — DocumentType aggregate, versioning | Configurable document modeling | slice-035 binds governance policies to document-type references (opaque), extending type configuration with policy scope |
| **Wave 2** — Metadata schemas, layouts | Declarative field/layout model | Governance stays separate from schema — policies govern types, not field definitions |
| **Wave 3** — Capture, completion readiness | Operational ingestion | Audit event model prepares evidence shape for capture/completion events later — no capture changes in Wave 6 |
| **Wave 4** — Search domain foundation | `SearchDocument`, `SearchCriteria`, `SavedSearch` | No Search BC changes; governance definitions inform future search-visibility policy type (deferred) |
| **Wave 5** — Security foundation | Principal, tenant/workspace, authorization surface, discoverability bridge | Governance complements Security: Security answers access; Governance answers policy scope and audit evidence. No `AIX.Security` domain reference in Wave 6 — composition happens at runtime in a later wave |

Wave 6 follows the same delivery pattern as Wave 5: extend the existing placeholder BC, pure domain first, application ports last, test-guarded boundaries, OpenSpec per slice when implementation begins.

---

## 7. What Wave 6 unlocks later

Wave 6 is the enabling layer; it deliberately ships no runtime, but it makes the following **buildable and coherent**:

- **Persistence wave (later):** Policy definitions, scope bindings, and audit event shapes become storable entities with known invariants. Document aggregates can carry policy snapshots at creation/completion time per the policy-engine canon ("documents preserve references/snapshots to the policies applied when governed").
- **Storage wave (later):** Retention definitions supply tier intent, immutability, and legal-hold compatibility flags that storage lifecycle design must respect — without Wave 6 inventing storage behavior ad hoc.
- **API wave (later):** APIs become thin adapters over Wave 6 ports (`IGovernancePolicyResolver`, `IAuditEventRecorder`) and Wave 5 authorization ports — governance-aware endpoints without embedding policy logic in controllers.
- **Runtime search wave (later):** With governance scope defined per document type, search-visibility policies (deferred policy type) and enriched `SearchDocument` projections can be designed to respect governance + security together. Runtime search remains blocked until Wave 5 notes (semantic discoverability, runtime ports, real evaluator) are addressed **and** governance scope exists.
- **Governance Expansion — Phase 2 (later):** Retention execution, legal hold, disposition workflows, compliance reporting, and additional policy types (immutability, OCR, versioning, file requirements) build on the registry and audit model delivered here.
- **Integrations (later):** Integration Platform depends on Governance per the capability map; passive contracts and audit evidence shapes from Wave 6 are prerequisites for external connectors that must prove compliance.

**Net:** Wave 6 converts "governance-first" from a product principle into a **tested domain vocabulary** — policies, retention definitions, audit evidence, and type-level scope — so persistence, storage, APIs, and runtime features can be added later as adapters over stable, pure models.

---

## 8. What remains deferred

| Item | Status | Notes |
|------|--------|-------|
| **slice-021** — capture context contract | Deferred / Optional | Required only before API/UI renderer or capture-context read-model work |
| **slice-026** — search match/evaluation policy | Deferred / Optional | Matching/scoring/ranking belongs to a later explicitly-scheduled slice |
| **Wave 5 deferred ports** — current-principal accessor, discoverability filter, runtime adapters | Deferred | Schedule explicitly in runtime/API wave; not pulled forward into Wave 6 |
| **Semantic discoverability** — tenant/workspace/principal-aware `SearchDiscoverabilityPolicy` | Deferred | Wave 5 review note; prerequisite for safe runtime search |
| **Real authorization evaluator** (beyond deny-by-default) | Deferred | Replace `DenyByDefaultAuthorizationEvaluator` in a future Security/runtime wave |
| **Runtime search execution** | Blocked | Lift only when Security notes + governance scope + explicit wave plan exist |
| **Persistence / EF Core / repositories** | Deferred | Wave 6 models only |
| **Retention/disposition execution** | Deferred | Phase 2 — Governance Expansion |
| **Legal-hold execution** | Deferred | Flag may be modeled; enforcement is Phase 2+ |
| **Compliance reporting runtime** | Deferred | Phase 2+ |
| **Event bus / outbox** | Deferred | Audit events modeled, not emitted |
| **Additional policy types** (immutability, OCR, search visibility, versioning, security, file requirement) | Deferred | Registry vocabulary may admit them; definition slices are post-MVP governance expansion |
| **`AIX.Governance.Contracts`** | Deferred unless approved | No passive contract consumer identified yet for Wave 6 |
| **APIs / UI / MediatR** | Deferred | Consistent with Waves 0–5 |

---

## Appendix: references

- `docs/reviews/wave-5-security-runtime-foundation-review.md` — Wave 5 PASS WITH NOTES; standing constraints for runtime search and deferred ports.
- `docs/roadmap/aix-mvp-sequencing.md` — Wave 6 = Governance MVP ("introduce governance-first behavior").
- `docs/roadmap/aix-capability-dependencies.md` — Governance depends on Document Core, Metadata, Security, Search; Storage and Integrations depend on Governance.
- `docs/roadmap/aix-mvp-capability-board.md` — Wave 6 capabilities: Policy Registry, Audit Events, Retention Definitions.
- `docs/domain/policy-engine-canon.md` — declarative typed policies; lifecycle states; policy types.
- `docs/domain/retention-and-disposition-canon.md` — retention definition shape; no automatic physical deletion.
- `docs/domain/event-model-canon.md` — audit event structure and immutability intent.
- `docs/domain/product-constitution.md` — governance-first; policy-driven; declarative typed policies.
- `ai/backlog/mvp/index.md` — slice registry (slice numbering continues at 032).
- `ai/planning/wave-5-security-runtime-foundation.md` — format and delivery-pattern precedent.
- `backend/src/AIX.Governance/` — existing placeholder BC to extend (do not duplicate).
- `backend/tests/AIX.Security.Tests/SecurityBoundaryTests.cs` — boundary-test pattern to replicate for `AIX.Governance`.
