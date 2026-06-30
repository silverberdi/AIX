## Context

Wave 5 is the **Security / Runtime Foundation** (Authorization MVP), delivered **domain-first** by extending the **existing** `AIX.Security` bounded context (`ai/planning/wave-5-security-runtime-foundation.md`). slice-027 established **who** acts (`SecurityPrincipal`, `PrincipalId`, `PrincipalType`), slice-028 established **where** they act (`AccessContext` over `TenantId`/`WorkspaceId`), and slice-029 established the **authorization decision surface** — `AuthorizationAction`, `AuthorizationResource`, `AuthorizationDecision` (explicit `Allow`/`Deny` over already-valid parts, deny carries an `Error` reason) — all **complete, synced, archived, and committed**. slice-030 adds the next building block and the **first explicit Security↔Search bridge**: a pure rule answering *"can this projected `SearchDocument` be discoverable/visible for this `AccessContext`?"*, expressed as an explicit allow/deny `AuthorizationDecision`.

**Current state (relevant facts):**

- `backend/src/AIX.Security/Domain/` contains the slice-027 principal model, slice-028 `AccessContext`, and slice-029 `AuthorizationAction` (`ValueObject` over a validated `Code`), `AuthorizationResource` (`ValueObject` over a validated `ResourceType` + opaque `ResourceId`), `AuthorizationDecision` (`ValueObject` with static `Allow(context, action, resource)` / `Deny(context, action, resource, Error reason)` factories; `IsAllowed`; nullable `DenialReason`), and the dedicated `SecurityErrors` catalog. The project references **`AIX.SharedKernel` only**.
- `AIX.Search.Contracts` is a **passive, data-only** project (no project references) holding `SearchDocument` and `SearchDocumentGroupValueInstance`. `SearchDocument` exposes `DocumentId` (`Guid`), `DocumentTypeId` (`Guid`), `DocumentTypeVersionId` (`Guid`), optional `DocumentTypeCode`/`VersionNumber`/`SchemaBindingKey`, a lifecycle `State` (`string`, "the document's discoverable lifecycle state, e.g. `Completed`"), and read-only `StandaloneValues`/`GroupValues`. It carries **no tenant/workspace, no roles/permissions, no behavior, no ports**.
- `AIX.Search` (domain) is a **separate** project that references `AIX.SharedKernel` + `AIX.Search.Contracts`. The pure `SearchProjectionBuilder` (`AIX.Search/Application/`, a `public static class`) is the established pure-domain-service precedent: it consumes the passive contract and does no I/O, persistence, matching, scoring, or ranking.
- `backend/tests/AIX.Security.Tests/` contains the slice-027/028/029 tests plus `SecurityBoundaryTests` (asserts the security types live in the `AIX.Security` assembly under `AIX.Security.Domain`, and that `AIX.Security` references `AIX.SharedKernel` only and **not** `AIX.Documents`/`AIX.Documents.Contracts`/`AIX.Metadata`/`AIX.Metadata.Contracts`/`AIX.Search`/`AIX.Search.Contracts`) and `AuthorizationSurfaceTests` (asserts the three authorization *types* expose only their declared members and contain no evaluator/port/search members). The test project references `AIX.Security` only.
- `AIX.SharedKernel.Primitives` provides `Result`, `Result<T>`, `Error(string Code, string Message)` (a `readonly record struct`), `ValueObject`, etc. Established convention: structural-well-formedness-only validation via `Result`-returning factories + a dedicated `*Errors` catalog; `ArgumentNullException.ThrowIfNull` only for true null-reference programming errors.

**Constraints for this change:** The **proposal phase introduces no code and no project/solution edits**. When the slice is **applied** (separately), scope stays **pure Security-layer domain + one contract-only reference**: a `SearchDiscoverabilityPolicy` and a new `SecurityErrors` entry in `AIX.Security` `Domain/`, the single `AIX.Search.Contracts` reference on `AIX.Security.csproj`, and tests (plus a `SecurityBoundaryTests` extension and a test-project `AIX.Search.Contracts` reference) in the existing `AIX.Security.Tests`. No `Infrastructure/`, no `Contracts/` project, no `Events/`, no runtime path, **no application port / discoverability-filter interface**: no search execution, no `SearchCriteria` evaluation, no matching/scoring/ranking, no repository/index/DB/external access, no role/permission storage, no claims transformation, no authentication, no tenant/workspace resolution, no existence checks.

## Goals / Non-Goals

**Goals:**

- Model a pure **`SearchDiscoverabilityPolicy`** in `AIX.Security` `Domain/` that maps an already-valid `AccessContext` + a passive `AIX.Search.Contracts.SearchDocument` to an explicit slice-029 `AuthorizationDecision`: **Allow** when the projection is discoverable, **Deny (with a reason)** when it is not.
- Make discoverability an **explicit allow/deny decision** that aligns with the existing `AuthorizationDecision` vocabulary, so a non-discoverable document is **denied with a concrete reason** rather than silently treated as a match miss.
- Keep discoverability **independent from query matching** — the policy SHALL NOT see, parse, or evaluate `SearchCriteria`, and SHALL NOT rank/score/page.
- Define the **discoverability vocabulary**: a canonical `search.discover` `AuthorizationAction`, an `AuthorizationResource` shaped from the projection identity/type as **opaque strings**, and a `SecurityErrors.SearchDocumentNotDiscoverable` denial reason.
- Establish the **contract-only Security↔Search bridge**: `AIX.Security` → `AIX.Search.Contracts` (passive, read-only), explicitly approved here; `AIX.Security` does **not** reference the `AIX.Search` domain.
- Lock in the **boundary decisions** so apply cannot drift: model location (existing `AIX.Security` `Domain/`), the single new reference, no new project, no contracts project, no `AIX.Search`/`AIX.Documents`/`AIX.Metadata` references, **no port/interface**, **no evaluator beyond pure discoverability**.

**Non-Goals:**

- No code or `backend/AIX.sln` edits in the **proposal phase**.
- No runtime search, search execution, query pipeline, or result production.
- No `SearchCriteria` matching/evaluation (slice-026, stays Optional/Deferred; **not** pulled forward); no ranking, scoring, relevance, or pagination.
- No application port / discoverability-filter interface (`ISearchDiscoverabilityFilter`, `IAuthorizationPolicy`, current-principal accessor) — deferred to **slice-031**.
- No indexing, storage, persistence, EF Core, repositories, or full-text index; no repository/index/DB/external service access.
- No roles/permissions/claims storage, transformation, or evaluation; no authentication/tokens/credentials/JWT/OAuth/OIDC/SSO/identity-provider; no tenant/workspace provisioning, registry, or resolution; no existence checks.
- No external policy engine (OPA/Casbin), rule engine, policy DSL, or RBAC system.
- No APIs/controllers, MediatR, DI registration, middleware, UI, Infrastructure, or domain Events.
- No new project (no duplicate `AIX.Security`, no `AIX.Security.Domain`, no `AIX.Security.Contracts`). No modification to `AIX.Search` (domain), `SearchDocument`, `SearchCriteria`, `SearchProjectionBuilder`, `SavedSearch`, `AIX.Documents`, or `AIX.Metadata`; no behavior added to `AIX.Search.Contracts`; no reverse coupling from `AIX.Search.Contracts` to `AIX.Security`.

## Decisions

### 1. Extend the **existing** `AIX.Security` project; no new project

`SearchDiscoverabilityPolicy` and the new `SecurityErrors` entry are added to the **existing** `backend/src/AIX.Security/` assembly under its `Domain/` folder (namespace `AIX.Security.Domain`), alongside the slice-027/028/029 types. No new project of any kind is created.

**Rationale:** The backlog and Wave 5 plan are explicit: Wave 5 work **must extend** the existing `AIX.Security`; a duplicate `AIX.Security`, an `AIX.Security.Domain`, or an `AIX.Security.Contracts` would fragment the BC and violate the stated guardrail. slices 027–029 already established this placement.

**Alternative considered (rejected):** Place the policy in a new `Application/` folder (mirroring `AIX.Search/Application/SearchProjectionBuilder`) — acceptable as a **cosmetic** choice, but the Security BC has kept all types in `Domain/` and the policy is a pure domain rule with no I/O; `Domain/` keeps the BC cohesive. Folder name is settled at apply and does not change behavior.

### 2. **Option A**: a pure `SearchDiscoverabilityPolicy` returning `AuthorizationDecision` (chosen over B and C)

Introduce `public static class SearchDiscoverabilityPolicy` exposing a single pure method `AuthorizationDecision Evaluate(AccessContext context, SearchDocument document)`. It returns the slice-029 `AuthorizationDecision` directly: `AuthorizationDecision.Allow(...)` when the projection is discoverable, `AuthorizationDecision.Deny(..., SecurityErrors.SearchDocumentNotDiscoverable)` when it is not. (`SearchDocumentDiscoverabilityPolicy` is an acceptable name; `SearchDiscoverabilityPolicy` is the default. A `static` method mirrors the `SearchProjectionBuilder` precedent; an instance `sealed class` is an acceptable cosmetic alternative.)

`Evaluate` is **explicitly limited to discoverability/visibility** — it is **not** general authorization and **not** search matching. It is named in the spec/docs as the *discoverability* decision so it is never mistaken for slice-031's authorization evaluator or slice-026's match evaluation.

**Rationale (Option A over B/C):**
- **Option A (chosen):** A pure policy that returns the existing `AuthorizationDecision` reuses slice-029's allow/deny vocabulary (no parallel decision type), delivers the explicit *deny-not-silent* contract, gives slice-031 a stable, tested seam to wrap behind a runtime port, and is exactly what `ai/backlog/mvp/index.md` (lines 77/87/91) designates slice-030 to be. It is the user-preferred shape.
- **Option B (rejected — dedicated `SearchDiscoverabilityDecision` type):** `AuthorizationDecision` already models *exactly* an explicit allow/deny tied to context + action + resource with a denial reason; a parallel `SearchDiscoverabilityDecision` would duplicate it with no added behavior and fragment the decision vocabulary. It can be revisited only if a later slice proves discoverability needs fields `AuthorizationDecision` cannot carry.
- **Option C (rejected — defer the evaluator to slice-031, define only vocabulary):** Defining only the action/resource/error vocabulary and deferring the policy would make slice-030 too thin and split a cohesive concept across two slices; the backlog explicitly assigns the *policy* (not just vocabulary) to slice-030, and a pure, side-effect-free policy is squarely a domain concern that does **not** require the runtime boundary. The runtime *port* (filter interface) is what genuinely belongs in slice-031 — and that **is** deferred here (Decision 6).

### 3. The Security↔Search bridge is **contract-only**: `AIX.Security` → `AIX.Search.Contracts` (passive, read-only)

`AIX.Security` gains **one** new production reference: a `ProjectReference` to the passive, data-only `AIX.Search.Contracts`. The policy consumes `AIX.Search.Contracts.SearchDocument` as a **read-only projection shape** — it reads fields, never mutates the projection, adds no behavior to the contract, and does not reverse-couple the contract to Security. `AIX.Security` continues to **NOT** reference the `AIX.Search` **domain** project, nor `AIX.Documents`/`AIX.Documents.Contracts`/`AIX.Metadata`/`AIX.Metadata.Contracts`.

**Rationale:** This is the first explicit Security↔Search touchpoint and the user requires it be **contract-only**, justified explicitly. The justification is concrete: the policy's whole purpose is to decide discoverability *of a `SearchDocument`*, so it has a real, concrete consumer of the passive projection shape — unlike slice-029, which had no cross-BC consumer (so it added no reference). Referencing the **passive contract** (not the `AIX.Search` domain) keeps the dependency on a stable, behavior-free data shape, exactly the modular-monolith pattern already used by `AIX.Search` → `AIX.Search.Contracts`. `AIX.Search.Contracts` has no project references, so no dependency cycle is possible. `ai/backlog/mvp/index.md` line 87 pre-approves this ("slice-030 reads the passive `AIX.Search.Contracts.SearchDocument` shape only").

**Alternative considered (rejected):** Keep `AIX.Security` `AIX.SharedKernel`-only and have the policy take primitives (`Evaluate(AccessContext, string state, string documentId)`), pushing the `SearchDocument` extraction to the slice-031 runtime boundary — rejected as the default: it defers the bridge the backlog/user assign to slice-030, makes the policy ignorant of the very shape it governs, and scatters discoverability across slices. It remains a fallback only if review forbids any cross-BC reference. **Alternative (rejected):** reference the `AIX.Search` **domain** project — rejected; that is forbidden cross-BC domain coupling. The dependency must be on the passive contract only.

### 4. Discoverability vocabulary: canonical `search.discover` action + opaque-string resource

The policy owns a canonical `AuthorizationAction` for the discoverability action — code `search.discover` — built once via the slice-029 `AuthorizationAction.Create("search.discover")` (a known-good literal whose `Result` is success). It shapes an `AuthorizationResource` from the projection via `AuthorizationResource.Create(resourceType, resourceId)` using **opaque strings**: a constant resource type (e.g. `search.document`) and a resource reference rendered from the projection's `DocumentId` as text (e.g. `Guid.ToString("D")`). Because both inputs are guaranteed non-empty, the `Result` is success and is unwrapped to its value.

**Rationale:** Reusing slice-029's `AuthorizationAction`/`AuthorizationResource` keeps the discoverability decision in the established vocabulary and avoids new descriptor types. Shaping the resource from the projection identity as **opaque strings** (Decision: `ResourceId` is text, never a `DocumentId`/`SavedSearchId` domain type) preserves the slice-029 rule that the Security BC imports **no** cross-BC identity types — only the passive `SearchDocument` data shape (Decision 3). The action code is an open string (not an enum), matching slice-029's open action vocabulary.

**Alternative considered (rejected):** Use the projection's `DocumentTypeCode`/`DocumentTypeId` as the resource type — acceptable but couples the resource shape to interpreting the projection's type semantics; a constant `search.document` type keeps the resource a minimal, stable descriptor of *what kind of thing* is being gated. **Alternative (rejected):** expose `search.discover` as a public constant on the policy — acceptable cosmetic detail, settled at apply; the canonical action need not be public to satisfy the spec.

### 5. The discoverability gate is a **pure, deterministic, structural** rule; semantic visibility is deferred

The discoverability rule operates **only** on data that exists today. `SearchDocument` carries **no** tenant/workspace and there are **no** roles/permissions anywhere, so a semantic visibility rule (tenant/workspace isolation, role-based visibility) is **not computable** in this slice. The honest, available gate is **structural**: a projection is discoverable only when it presents a **well-formed (non-empty) lifecycle `State`**; a projection whose `State` is null/empty/whitespace is **not in any discoverable state** → `Deny` with `SecurityErrors.SearchDocumentNotDiscoverable`. Otherwise → `Allow`. The supplied `AccessContext` is carried onto the resulting `AuthorizationDecision.Context` (it is the *subject* of the discoverability question) even though the current rule cannot compare it against tenancy the projection does not expose.

**Rationale:** This mirrors the codebase's consistent *"structural well-formedness only"* discipline (slices 027–029) and is **honest**: it does not pretend to perform tenant/role authorization for which no data exists. The slice's value is not rule richness but (a) making discoverability a **first-class explicit allow/deny decision** (vs. the implicit "all projections visible" assumption), (b) the **deny-with-reason, never silent-miss** contract, (c) the **contract-only bridge**, and (d) a stable, tested seam for slice-031's runtime discoverability filter. **Semantic discoverability** (compare the projection's tenant/workspace to the `AccessContext`; role/permission-based visibility) is **explicitly deferred** to when the projection and/or runtime boundary carry that data.

**Alternative considered (rejected):** Hard-code `State == "Completed"` as the discoverable gate — rejected; it bakes `AIX.Search`'s lifecycle *vocabulary* into Security (a soft coupling smell) and is near-vacuous today (Wave 4 builds projections only for completed documents). A *non-empty-state* gate avoids importing Search's vocabulary while still establishing the explicit decision and deny path. **Alternative (rejected):** attempt tenant/workspace isolation now — impossible without the projection carrying tenancy and out of scope (no `SearchDocument` modification). **Alternative (rejected):** always `Allow` (a pure pass-through) — rejected; it would provide no deny path and fail the *deny-not-silent* requirement, leaving the policy with no observable discoverability semantics.

### 6. **No application port / discoverability-filter interface** this slice (deferred to slice-031)

This slice introduces **no** `ISearchDiscoverabilityFilter`, `IAuthorizationPolicy`, runtime guard, current-principal accessor, or any abstraction that *produces* decisions at runtime. It defines only the **pure policy** and its vocabulary.

**Rationale:** The user's guardrails and the Wave 5 plan defer runtime application ports to **slice-031** unless the proposal proves they belong here — and they do not: a discoverability *filter* interface has **no consumer** in this slice (no runtime, no DI, no caller, no result set to filter), so introducing it would be premature abstraction (the same reasoning that deferred ports/events in slices 025/027/028/029) and imply DI/runtime wiring with nothing to wire. Defining the pure policy first lets slice-031 introduce the filter port (and test-only fakes) over a stable, tested discoverability decision.

**Alternative considered (rejected):** Introduce `interface ISearchDiscoverabilityFilter { IEnumerable<SearchDocument> Filter(AccessContext, IEnumerable<SearchDocument>); }` now — rejected; it implies a runtime result-set pipeline (close to runtime search) and belongs to slice-031. The **pure policy** is the domain concept; the **filter port** is the runtime concept.

### 7. The policy is pure and deterministic: no I/O, no storage, no clock, no events, no matching

`SearchDiscoverabilityPolicy` reads **only** its two inputs and returns an `AuthorizationDecision`. It does **not** access any repository, index, database, cache, or external service; does **not** persist or look up anything; does **not** read/transform claims/roles/permissions; does **not** authenticate; does **not** resolve tenancy or verify existence; does **not** inspect, parse, or evaluate `SearchCriteria`; does **not** rank, score, page, or execute search; takes **no `IClock`**, carries **no timestamps**, emits **no `DomainEvent`s**; and **does not mutate** the `SearchDocument` (the projection stays passive). Construction is deterministic — equal inputs produce equal decisions. Genuinely null `context`/`document` references are programming errors (`ArgumentNullException.ThrowIfNull`).

**Rationale:** The policy answers *"is this projection discoverable for this context, per a pure rule?"* — not *"run a search"* (runtime, later), *"does this match the query?"* (slice-026), or *"is the principal authorized in general?"* (slice-031 evaluator). Keeping it pure makes it trivially testable and a safe seam for the runtime boundary.

### 8. Denial reason is a domain `Error` from the existing `SecurityErrors` catalog

A non-discoverable projection's `Deny` reason is the new `SecurityErrors.SearchDocumentNotDiscoverable` (`Security.Search.Document.NotDiscoverable`), supplied to `AuthorizationDecision.Deny(...)`. The catalog is the Security BC's own; no other context's `*Errors` catalog is touched.

**Rationale:** `Error` is the project's established way to convey a domain reason and backs slice-029's `AuthorizationDecision.DenialReason`. A dedicated discoverability reason (rather than the generic `AuthorizationDenied`) makes the *deny-not-silent* outcome self-describing. The code is **Security-owned** — it names a Security decision *about* a search document; it is not Security reaching into Search's catalog.

### 9. **No `AIX.Security.Contracts`** this slice (no concrete consumer of Security's own types)

This slice introduces **no** contract project and **no** passive contract type owned by Security. The discoverability policy stays internal to `AIX.Security`.

**Rationale:** An `AIX.Security.Contracts` is justified only by a concrete cross-BC consumer of *Security's own* types — slice-030 has none (the bridge here runs the other way: Security *reads* the existing `AIX.Search.Contracts`). Adding one now is premature and against the guardrails. (Note: consuming `AIX.Search.Contracts` is a *reference*, not a reason to create a Security contracts project.)

### 10. Boundary protections (regression guards): the single new reference is asserted, all forbidden ones remain forbidden

`AIX.Security` references become **`AIX.SharedKernel` + `AIX.Search.Contracts` only**. The apply slice **extends the existing `SecurityBoundaryTests`** to: (a) include `SearchDiscoverabilityPolicy` in the assembly/namespace assertion (lives in `AIX.Security` under `AIX.Security.Domain`); and (b) update the reference assertion to **require** `AIX.SharedKernel` **and** `AIX.Search.Contracts`, while continuing to assert `AIX.Security` does **NOT** reference `AIX.Search` (domain), `AIX.Documents`, `AIX.Documents.Contracts`, `AIX.Metadata`, or `AIX.Metadata.Contracts` (the test is renamed to reflect the now-allowed contract reference). The `AIX.Security.Tests` project gains a `AIX.Search.Contracts` reference so tests can build `SearchDocument` inputs (this does not affect the production assembly's references, which the boundary test inspects directly).

**Rationale:** These are the load-bearing isolation invariants for the modular monolith. The boundary test is updated **deliberately and minimally** to admit the one approved contract-only reference and to keep guarding everything else, so the explicit bridge cannot silently widen into `AIX.Search` domain coupling.

### 11. Domain-first, no runtime exposure

No runtime search, persistence, API/UI, DI, middleware, or port. The policy is a pure domain rule only.

**Rationale:** Wave 5 is domain/application-first by decision; slice-030 ships a pure, tested discoverability policy so slice-031 can build the runtime discoverability filter (and the authorization port) over a stable surface, and so runtime search stays deferred until Security is enforceable.

## Risks / Trade-offs

| Risk | Mitigation |
|------|------------|
| The contract-only reference widens into `AIX.Search` **domain** coupling | Decision 3 + Decision 10: reference is to the **passive `AIX.Search.Contracts`** only; `SecurityBoundaryTests` asserts `AIX.SharedKernel` + `AIX.Search.Contracts` only and explicitly **forbids** `AIX.Search`/`AIX.Documents`/`AIX.Metadata` (+ their contracts) |
| Scope creep into **`SearchCriteria` matching / slice-026** | Decisions 5 & 7 + spec scenarios: the policy takes only `AccessContext` + `SearchDocument`, never `SearchCriteria`; no parsing/evaluation of query criteria; discoverability is independent of matching; tasks forbid any criteria/match code |
| Scope creep into runtime search / ranking / scoring / pagination | Decision 7 + out-of-scope list: no execution, no result set, no rank/score/page; the policy returns a single decision per projection |
| Scope creep into an application **port / filter interface** (`ISearchDiscoverabilityFilter`) | Decision 6: no interface/port; runtime ports are deferred to slice-031; boundary/surface tests guard against it |
| Non-discoverable documents silently dropped as "no match" | Decisions 2 & 8: explicit `Deny` carrying `SecurityErrors.SearchDocumentNotDiscoverable`; spec scenario requires deny-with-reason, never a silent miss |
| Baking `AIX.Search`'s lifecycle **vocabulary** (`"Completed"`) into Security | Decision 5: the gate is a **non-empty-state** structural check, not a literal state-value comparison; Security imports no Search vocabulary |
| Coupling the resource descriptor to cross-BC identity types (`DocumentId` domain type) | Decision 4: `AuthorizationResource` is shaped from **opaque strings** (text-rendered id), not domain identity types; reuses slice-029's opaque-string rule |
| Mutating the passive `SearchDocument` or adding behavior to `AIX.Search.Contracts` | Decision 7: read-only consumption; the policy never mutates the projection; no behavior added to the contract; no reverse coupling |
| Reverse coupling `AIX.Search.Contracts` → `AIX.Security` | Decision 3: only `AIX.Security` → `AIX.Search.Contracts`; the contract project keeps **no** references (no cycle possible) |
| Creating a duplicate or extra project (`AIX.Security` dup, `AIX.Security.Domain`, `AIX.Security.Contracts`) | Decisions 1 & 9: extend the existing project's `Domain/`; no contracts project (no consumer of Security's own types) |
| Pulling **slice-026** (match evaluation) forward | Out-of-scope list + Decision 5: matching/evaluation/scoring/ranking stay slice-026 (Optional/Deferred) and are not implemented |
| Premature port/timestamps/events with no consumer | Decisions 6 & 7: no port, no `IClock`, no timestamps, no domain events (same discipline as slices 025/027/028/029) |

## Migration Plan

Not applicable for the proposal. When the slice is **applied** (separately, after approval):

1. Add the **single** `<ProjectReference Include="..\AIX.Search.Contracts\AIX.Search.Contracts.csproj" />` to `backend/src/AIX.Security/AIX.Security.csproj` (alongside the existing `AIX.SharedKernel` reference). Add **no** other reference.
2. Extend the existing `SecurityErrors` catalog (`Domain/`) with `SearchDocumentNotDiscoverable` (`Security.Search.Document.NotDiscoverable`, message e.g. "Search document is not discoverable for the access context."). Do not touch any other context's catalog.
3. Add `SearchDiscoverabilityPolicy` to `backend/src/AIX.Security/Domain/` (`public static class`, or instance `sealed class` as a cosmetic alternative): a pure `AuthorizationDecision Evaluate(AccessContext context, SearchDocument document)` that `ArgumentNullException.ThrowIfNull`s both references; shapes the canonical `search.discover` `AuthorizationAction` and an opaque-string `AuthorizationResource` from the projection identity; returns `AuthorizationDecision.Allow(...)` when `document.State` is non-empty/whitespace, else `AuthorizationDecision.Deny(..., SecurityErrors.SearchDocumentNotDiscoverable)`. No `SearchCriteria`, no matching/scoring/ranking, no I/O, no clock/timestamps/events, no port/interface, no mutation of the projection.
4. Add slice-030 tests to the **existing** `backend/tests/AIX.Security.Tests` (add a `AIX.Search.Contracts` project reference there so tests can build `SearchDocument` inputs): a discoverable projection → `Allow` with no denial reason, carrying its `AccessContext`, the `search.discover` action, and the opaque-string resource (type `search.document`, reference = the document id text); a projection with null/empty/whitespace `State` → `Deny` carrying `SecurityErrors.SearchDocumentNotDiscoverable` and the same context/action/resource; null `context`/`document` throw; equal inputs yield equal decisions; a surface/no-leak test (the policy exposes only the discoverability `Evaluate`; no `SearchCriteria` parameter, no match/score/rank/repository/index/store member; consumes only the passive contract, not `AIX.Search` domain).
5. **Extend `SecurityBoundaryTests`**: include `SearchDiscoverabilityPolicy` in the assembly/namespace assertion; update the reference assertion to require `AIX.SharedKernel` + `AIX.Search.Contracts` and forbid `AIX.Search`/`AIX.Documents`/`AIX.Documents.Contracts`/`AIX.Metadata`/`AIX.Metadata.Contracts` (rename the test accordingly).
6. Run local `dotnet restore/build/test` on `backend/AIX.sln` (developer-run); confirm no regression elsewhere, that `AIX.Search.Contracts`/`SearchDocument` are **unchanged**, and that `AIX.Security` references **`AIX.SharedKernel` + `AIX.Search.Contracts` only**.
7. Update control docs (`ai/backlog/mvp/index.md`, `ai/tasks/current-task.md`, `ai/context/current-state.md`, `ai/context/memory.md`) and hand off to slice-031 (runtime application boundary) — confirm **slice-021 and slice-026 remain Deferred/Optional** and are not pulled forward.

## Open Questions

- **None blocking.** The choice of **Option A** (a pure policy returning `AuthorizationDecision`), the **contract-only `AIX.Security` → `AIX.Search.Contracts`** bridge (read-only, passive), the **structural non-empty-state discoverability gate** with **semantic visibility deferred**, the **deny-with-reason** contract, the canonical `search.discover` action + opaque-string resource, the new `SecurityErrors.SearchDocumentNotDiscoverable`, and the **no-port / no-criteria / no-matching / no-new-project** decisions are all fixed by the decisions above.
- **Cosmetic only (settled at apply):** policy type name (`SearchDiscoverabilityPolicy` vs. `SearchDocumentDiscoverabilityPolicy`), `static` vs. instance `sealed class`, folder (`Domain/` vs. a new `Application/`), the constant resource type literal (`search.document`), the `DocumentId` text format, whether `search.discover` is exposed as a public constant, and the exact `SecurityErrors` message text — none affect the model intent or observable behavior.
