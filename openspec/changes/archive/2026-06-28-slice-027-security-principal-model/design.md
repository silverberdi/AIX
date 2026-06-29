## Context

Wave 5 is the **Security / Runtime Foundation** (Authorization MVP), delivered **domain-first** by extending the **existing** `AIX.Security` bounded context (`ai/planning/wave-5-security-runtime-foundation.md`, planning dated 2026-06-26). Per `docs/roadmap/aix-capability-dependencies.md`, **Search & Retrieval depends on Security** and **runtime search must not be exposed before Security exists**; Wave 4 deliberately shipped the Search domain model only. slice-027 is the **lowest-dependency** Wave 5 building block: a stable "who is acting?" identity that every later Wave 5 concept (tenant/workspace boundary 028, authorization policy 029, search discoverability 030, runtime ports 031) builds on.

**Current state (relevant facts):**

- `backend/src/AIX.Security/` **already exists** as a placeholder: it references **`AIX.SharedKernel` only**, contains `AssemblyReference.cs` (`public static class AssemblyReference;` in namespace `AIX.Security`), and has empty placeholder folders (`Application/`, `Contracts/`, `Domain/`, `Events/`, `Infrastructure/`). slice-027 **extends this project** — it does **not** create a duplicate `AIX.Security`, an `AIX.Security.Domain`, or an `AIX.Security.Contracts`.
- `backend/tests/AIX.Security.Tests/` **already exists**, references `AIX.Security`, and contains only `SecurityPlaceholderTests` (asserts the assembly name). slice-027 tests are added **here** — no new test project.
- `AIX.SharedKernel.Primitives` provides `Result`, `Result<T>`, `Error(string Code, string Message)`, `StronglyTypedId<TValue>` (abstract `record`), `Entity<TId>` (`Id` with `protected init`), `ValueObject`, `IClock`/`SystemClock`, and `DomainEvent`/`CorrelationId`.
- Established conventions: strongly-typed IDs are `sealed record XId(Guid Value) : StronglyTypedId<Guid>` with a static `New()` (e.g. `DocumentId`, `UserId`, `SavedSearchId`). Domain models that validate input use a private constructor + static `Result<T> Create(...)` factory and report malformed input via a dedicated `*Errors` catalog of `static readonly Error` fields (e.g. `SavedSearchErrors`, `DocumentErrors`); `ArgumentNullException.ThrowIfNull` is used only for true null-reference programming errors. Simple closed sets are modeled as plain C# `enum`s (e.g. `DocumentFileRole`, `DocumentState`).
- Boundary discipline (`ai/context/active-decisions.md`, `ai/context/known-pitfalls.md`, Wave 5 plan §5): BCs reference `AIX.SharedKernel` only; cross-BC integration is contracts-only and a reviewed decision, never a BC-to-BC domain project reference; "no premature abstraction" — do not add ports/seams/contracts without a concrete consumer. Wave 4 established the boundary-test pattern (`SavedSearchBoundaryTests`) to guard these invariants.

**Constraints for this change:** The **proposal phase introduces no code and no project/solution edits**. When the slice is **applied** (separately), scope stays **pure Security-layer domain only** — `PrincipalId`, the principal-type definition, `SecurityPrincipal`, and `SecurityErrors` in `AIX.Security` `Domain/`, plus tests in the existing `AIX.Security.Tests`. No `Infrastructure/`, no `Contracts/`, no `Events/`, no runtime path: no authentication/tokens/claims/credentials/JWT/OAuth/OIDC/identity-provider, no persistence/EF/API/UI/MediatR/DI/middleware, no tenancy, no roles/permissions, no search/discoverability/matching. The artifacts here fix the model's identity, type, fields, validation, and boundary decisions so the apply step cannot drift.

## Goals / Non-Goals

**Goals:**

- Model a pure **`SecurityPrincipal`** in `AIX.Security` `Domain/` that represents **who is acting** — a valid identity plus a valid principal type.
- Give it a **strongly-typed identity** `PrincipalId` consistent with the repo's `StronglyTypedId<Guid>` precedent (`New()` factory).
- Define a **principal type** with at least `User` and `Service`, expressing actor *kind* only.
- Validate **structural invariants** at construction via `Result`/`Result<T>` + a dedicated **`SecurityErrors`** catalog (non-empty identity, defined type).
- Lock in the **boundary decisions** so apply cannot drift: model location (existing `AIX.Security` `Domain/`), `AIX.SharedKernel`-only references, no new project, no contracts, no cross-BC reference.
- Decide explicitly that **authentication, tokens, claims, tenancy, roles, permissions, persistence, and runtime are excluded**, and that the model represents *who* acts, not *how* they authenticated.

**Non-Goals:**

- No code or `backend/AIX.sln` edits in the **proposal phase**.
- No authentication, tokens, claims, passwords, credentials, JWT, OAuth, OIDC, SSO, identity-provider integration, or user-directory sync.
- No authorization policy, roles, permissions storage, or claims transformation (slice-029).
- No tenant/workspace modeling or access context (slice-028).
- No search discoverability, runtime search, matching/evaluation, or coupling to `AIX.Search` / `AIX.Search.Contracts` (slice-030; slice-026 stays deferred).
- No persistence, EF Core, repositories, APIs/controllers, MediatR, DI, middleware, or UI.
- No new project (no duplicate `AIX.Security`, no `AIX.Security.Domain`, no `AIX.Security.Contracts`).

## Decisions

### 1. Extend the **existing** `AIX.Security` project; no new project

The model is added to the **existing** `backend/src/AIX.Security/` assembly under its `Domain/` folder (namespace `AIX.Security.Domain`). No new project of any kind is created.

**Rationale:** The backlog and Wave 5 plan are explicit: `AIX.Security` already exists as a placeholder and Wave 5 work **must extend it**; creating a duplicate `AIX.Security`, an `AIX.Security.Domain`, or an `AIX.Security.Contracts` would fragment the BC and violate the stated guardrail. The placeholder already has a `Domain/` folder reserved for exactly this.

**Alternative considered (rejected):** A separate `AIX.Security.Domain` project. Rejected — the user's guardrails forbid it, and the codebase places a BC's domain types directly in the BC assembly's `Domain/` folder (e.g. `AIX.Search/Domain/`, `AIX.Documents/Domain/`).

### 2. Identity: strongly-typed `PrincipalId : StronglyTypedId<Guid>`

Introduce `public sealed record PrincipalId(Guid Value) : StronglyTypedId<Guid>(Value)` with a static `PrincipalId New() => new(Guid.NewGuid())`, mirroring `DocumentId`, `UserId`, and `SavedSearchId`. A `Guid.Empty` value is rejected as a malformed identity (see Decision 4).

**Rationale:** Strongly-typed IDs are the established project convention and prevent primitive-obsession / id-mixups. Using the same `StronglyTypedId<Guid>` base keeps the model consistent and (later) persistence/serialization-friendly without committing to persistence now. This is exactly what the Wave 5 plan calls for ("`PrincipalId` (`StronglyTypedId<Guid>` per project convention, mirroring `SavedSearchId`/`DocumentId`)").

**Alternative considered (rejected):** A bare `Guid` identity — inconsistent with the codebase and loses type safety. **Alternative (rejected):** a human-readable/username string id — that is an authentication/directory concern (a *credential*/handle), not the domain identity, and is explicitly out of scope.

### 3. Principal type is a plain `enum` with at least `User` and `Service`

Model the principal type as a plain C# `enum` (e.g. `PrincipalType { User, Service }`) in `AIX.Security` `Domain/`. It expresses the **kind of actor** — a human user vs. a non-human service identity — and nothing about authentication mechanism.

**Rationale:** This is a small, closed, mutually-exclusive set with no behavior — exactly what the repo models with a plain `enum` (`DocumentFileRole`, `DocumentState`, `KeywordDataType`). The user requires at least `User` and `Service`; an `enum` is the simplest faithful representation and keeps validation to "is the value a defined member?". The default underlying `0` value falls on `User`; construction still validates that the supplied value is a defined enum member (Decision 4) to reject out-of-range casts.

**Alternative considered (rejected):** A `ValueObject`/smart-enum (type with behavior). Rejected — no behavior or extra data is needed this slice; that would be premature abstraction. **Alternative (rejected):** modeling auth-method-derived subtypes (e.g. `JwtUser`, `OAuthService`). Rejected outright — that conflates *who* with *how they authenticated*, which is explicitly out of scope.

### 4. `SecurityPrincipal` is constructed via a `Result<SecurityPrincipal>` factory that validates structural invariants only

`SecurityPrincipal` has a private constructor + static `Result<SecurityPrincipal> Create(PrincipalId id, PrincipalType type)` (the exact parameter shape is finalized at apply; the validated invariants are fixed):

- **Identity**: non-null and **not `Guid.Empty`** — a `Guid.Empty` `PrincipalId` is malformed → failed `Result` (`SecurityErrors.PrincipalIdRequired`). `ArgumentNullException.ThrowIfNull` is used only if a genuinely null reference is passed (programming error).
- **Principal type**: must be a **defined** `PrincipalType` member — an undefined/out-of-range value is malformed → failed `Result` (`SecurityErrors.PrincipalTypeUnknown`).

On success the factory returns `Result<SecurityPrincipal>.Success(principal)` exposing read-only `Id` (`PrincipalId`) and `Type` (`PrincipalType`). Validation asserts **structural well-formedness only**.

**Rationale:** Mirrors the proven `SavedSearch.Create` / `Document` style (private ctor + `Result<T>` factory + dedicated `*Errors`; `Result` for expected-invalid input, exceptions only for programming errors), consistent with the engineering principles. Whether `SecurityPrincipal` derives from `Entity<PrincipalId>` or is a self-contained domain object is an apply-time detail — the precedent (`SavedSearch : Entity<SavedSearchId>`) makes `Entity<PrincipalId>` the natural choice and does not change observable behavior.

**Alternative considered (rejected):** Throw exceptions for invalid identity/type. Rejected — expected-invalid input is reported via `Result`, per project precedent. **Alternative (rejected):** accept any `Guid`/cast value without validation. Rejected — the slice's whole point is enforcing the structural invariants ("a principal must have a valid PrincipalId and a valid principal type").

### 5. Dedicated `SecurityErrors` catalog; no other catalog is extended

Add `public static class SecurityErrors` in `AIX.Security` `Domain/` with `static readonly Error` fields for malformed principal input (e.g. `PrincipalIdRequired` = `Security.Principal.Id.Required`, `PrincipalTypeUnknown` = `Security.Principal.Type.Unknown`). Error codes follow the `Context.Concept.Field.Problem` style used by `SavedSearchErrors` (`Search.SavedSearch.Name.Required`).

**Rationale:** Each BC owns its error catalog; `SecurityErrors` keeps Security errors self-contained and does **not** extend `SearchCriteriaErrors`, `SavedSearchErrors`, `DocumentErrors`, or any other catalog (no cross-coupling). Final field names are indicative; the codes/messages are finalized at apply.

### 6. The model is pure: no auth, no tokens/claims, no clock, no events

`SecurityPrincipal` carries **only** identity + type. It does **not** model or reference tokens, claims, passwords, credentials, JWT/OAuth/OIDC, identity providers, sessions, login, or "how" the principal authenticated. It takes **no `IClock`**, carries **no timestamps**, emits **no `DomainEvent`s**, and nothing is added under `AIX.Security/Events/`.

**Rationale:** The model answers **"who is acting?"**, not "how did they prove it?" — authentication is an entirely separate, deferred concern with no owning slice yet. There is no persistence/runtime/dispatcher in slice-027, so timestamps and events would be premature surface area with no consumer (the same "no premature abstraction" reasoning that deferred `SavedSearch` events in slice-025). The shape leaves room to add these later when a concrete consumer exists.

**Alternative considered (rejected):** Add a `DisplayName`/`Username`/`AuthenticatedAt` now. Rejected — display names and usernames are directory/authentication concerns, and `AuthenticatedAt` is an authentication-event concern; all are out of scope and would couple the pure identity model to deferred concerns.

### 7. No tenancy, roles, permissions, or search coupling

`SecurityPrincipal` carries **no** tenant/workspace, role, permission, claim, group, or ownership data, and has **no** reference to `AIX.Search` / `AIX.Search.Contracts` / `SearchDocument` / `SearchCriteria` / `SavedSearch`. It performs no authorization decision and no discoverability evaluation.

**Rationale:** Tenancy is slice-028, authorization/roles/permissions is slice-029, and search discoverability is slice-030 — each an explicitly-scoped later slice that depends on this one. Modeling them now would either be unused placeholders or pull later slices forward. The user's scope excludes them outright, and `AIX.Search.*`/`SearchDocument`/`SearchCriteria`/`SavedSearch` must not be modified or referenced.

### 8. **No `AIX.Security.Contracts`** this slice (no concrete cross-BC consumer)

This slice introduces **no** contract project and **no** passive contract type. The principal model stays internal to `AIX.Security`.

**Rationale:** A contract is justified only by a **concrete cross-BC consumer**. slice-027 has none — no other BC consumes a principal in this slice (discoverability, the first cross-BC Security↔Search touchpoint, is slice-030 and is deferred). Adding a contract now is premature abstraction and is explicitly discouraged by the user's guardrails and the Wave 5 plan ("no `AIX.Security.Contracts` unless a concrete cross-BC consumer is justified and approved"). If/when slice-030 needs to pass a principal across a boundary, a passive contract can be proposed then.

**Alternative considered (rejected):** Pre-emptively add `AIX.Security.Contracts.PrincipalRef` for later slices. Rejected — speculative, unconsumed, and against the stated guardrails.

### 9. Boundary protections (regression guards): `AIX.SharedKernel`-only, no cross-BC references

`AIX.Security` continues to reference **`AIX.SharedKernel` only**; this slice adds **no new project references** and MUST NOT reference `AIX.Documents`, `AIX.Documents.Contracts`, `AIX.Metadata`, `AIX.Metadata.Contracts`, `AIX.Search`, or `AIX.Search.Contracts`. The apply slice re-asserts this with a boundary/forbidden-reference test mirroring `SavedSearchBoundaryTests` (the principal types live in the `AIX.Security` assembly under `AIX.Security.Domain`, and the assembly references `AIX.SharedKernel` only).

**Rationale:** These are the load-bearing isolation invariants for the modular monolith (`ai/context/active-decisions.md`, Wave 5 plan §5). Guarding them with a test now prevents accidental cross-BC coupling as later Wave 5 slices land.

### 10. Domain-first, no runtime exposure

No authentication path, persistence, API/UI, DI, middleware, or runtime. The model is a pure domain type only.

**Rationale:** Wave 5 is domain/application-first by decision; slice-027 deliberately ships no runtime so later waves can build adapters over a stable, tested identity model.

## Risks / Trade-offs

| Risk | Mitigation |
|------|------------|
| Scope creep into authentication (tokens/claims/credentials/JWT/OAuth/OIDC/identity provider) during apply | Decision 6 fixes the model to identity + type only; spec scenarios forbid auth concerns; tasks forbid `Infrastructure/`/auth code. The model represents *who*, not *how* |
| Creating a duplicate or extra project (`AIX.Security` dup, `AIX.Security.Domain`, `AIX.Security.Contracts`) | Decisions 1 & 8: extend the existing project's `Domain/` folder; no contract without a concrete consumer; boundary test asserts the types live in the `AIX.Security` assembly |
| Pulling tenancy (028) / roles & permissions (029) / discoverability (030) forward | Decision 7: no tenant/role/permission/search data; spec states these are out of scope and deferred to their slices |
| Accidental cross-BC reference from `AIX.Security` (esp. to `AIX.Search`) | Decision 9 + a boundary/forbidden-reference test (slice-022/023/024/025 precedent); `AIX.SharedKernel`-only references; no new references added |
| Out-of-range `PrincipalType` (cast from an undefined int) treated as valid | Decision 4: construction validates the value is a defined enum member → `SecurityErrors.PrincipalTypeUnknown` |
| `Guid.Empty` identity slipping through | Decision 4: `Create` rejects `Guid.Empty` → `SecurityErrors.PrincipalIdRequired`; `New()` always generates a non-empty id |
| Premature timestamps/events with no consumer | Decision 6: no `IClock`, no timestamps, no domain events, nothing under `Events/` (same discipline as slice-025) |
| Extending the wrong errors catalog | Decision 5: a dedicated `SecurityErrors`; no other `*Errors` catalog is touched |

## Migration Plan

Not applicable for the proposal. When the slice is **applied** (separately, after approval):

1. Add `PrincipalId` (`sealed record … : StronglyTypedId<Guid>` with `New()`) and the `PrincipalType` enum (`User`, `Service`, at minimum) to `backend/src/AIX.Security/Domain/`, referencing `AIX.SharedKernel` only.
2. Add the dedicated `SecurityErrors` catalog (`Domain/`) with malformed-principal errors (`PrincipalIdRequired`, `PrincipalTypeUnknown`).
3. Add the `SecurityPrincipal` domain model (`Domain/`): private ctor + static `Result<SecurityPrincipal> Create(...)` validating non-empty identity + defined type; read-only `Id`/`Type`; no clock/timestamps/events; no `Infrastructure/`, no `Contracts/`, no new project references.
4. Add slice-027 tests to the **existing** `backend/tests/AIX.Security.Tests` project: factory validation (valid id + type succeeds; `Guid.Empty` id fails; undefined type fails; null reference is a programming error), identity behavior (`New()` distinct; equality where applicable), principal-type coverage (at least `User` and `Service` accepted), and a boundary/regression test asserting the principal types live in the `AIX.Security` assembly under `AIX.Security.Domain` and that `AIX.Security` references `AIX.SharedKernel` only (no `AIX.Documents`/`AIX.Documents.Contracts`/`AIX.Metadata`/`AIX.Metadata.Contracts`/`AIX.Search`/`AIX.Search.Contracts`).
5. Run local `dotnet restore/build/test` on `backend/AIX.sln` (developer-run); confirm no regression elsewhere and that `AIX.Security` still references `AIX.SharedKernel` only.
6. Update control docs (`ai/backlog/mvp/index.md`, `ai/tasks/current-task.md`, `ai/context/current-state.md`, `ai/context/memory.md`) and hand off to slice-028 (tenant/workspace boundary) — confirm slice-021 and slice-026 remain deferred and are not pulled forward.

## Open Questions

- **None blocking.** The model's identity (`PrincipalId : StronglyTypedId<Guid>`), the principal-type representation (plain `enum` with at least `User`/`Service`), the validated invariants (non-empty id, defined type), the `Result`/`SecurityErrors` style, and the boundary/no-contract decisions are all fixed by the decisions above.
- **Cosmetic only:** final type/member naming (`SecurityPrincipal`, `PrincipalId`, `PrincipalType.User`/`Service`, `SecurityErrors.*`), exact error codes/messages, and whether `SecurityPrincipal` derives from `Entity<PrincipalId>` vs. a self-contained domain object — none affect the model intent or observable behavior and are settled at apply.
