## 1. Identity and principal type (`AIX.Security` Domain)

- [x] 1.1 Add a strongly-typed `PrincipalId` in `backend/src/AIX.Security/Domain/` as `sealed record PrincipalId(Guid Value) : StronglyTypedId<Guid>(Value)` with a static `New()` factory, mirroring `DocumentId` / `SavedSearchId`. Reference `AIX.SharedKernel` only.
- [x] 1.2 Add a `PrincipalType` enum in `backend/src/AIX.Security/Domain/` with at least `User` and `Service` members, expressing the kind of actor only (no authentication-mechanism semantics).

## 2. Errors (`AIX.Security` Domain)

- [x] 2.1 Add a dedicated `SecurityErrors` catalog (`backend/src/AIX.Security/Domain/`) with `static readonly Error` fields for malformed principal input (e.g. `PrincipalIdRequired` = `Security.Principal.Id.Required`, `PrincipalTypeUnknown` = `Security.Principal.Type.Unknown`), following the `SavedSearchErrors` code/message style. Do NOT extend any other context's `*Errors` catalog.

## 3. Security principal model (`AIX.Security` Domain)

- [x] 3.1 Add the `SecurityPrincipal` domain model in `backend/src/AIX.Security/Domain/` with a private constructor and read-only exposure of `Id` (`PrincipalId`) and `Type` (`PrincipalType`). Deriving from `Entity<PrincipalId>` is the expected shape (matching `SavedSearch`), but a self-contained domain object is acceptable if it does not change observable behavior.
- [x] 3.2 Implement a static `Result<SecurityPrincipal> Create(...)` factory validating structural invariants only: reject an empty identity (`Guid.Empty`) with `SecurityErrors.PrincipalIdRequired`; reject an undefined `PrincipalType` value with `SecurityErrors.PrincipalTypeUnknown`; use `ArgumentNullException.ThrowIfNull` only for a genuinely null reference (programming error). Return the principal on success.
- [x] 3.3 Keep the model pure: no authentication/tokens/claims/passwords/credentials/JWT/OAuth/OIDC/identity-provider data; no roles/permissions/claims-transformation/authorization; no tenant/workspace/access-context; no `IClock`, no timestamps, no domain-event emission, nothing under `Events/`; no `Infrastructure/`, no `Contracts/`, no I/O, no persistence, no search/discoverability; and **no new project references** (only `AIX.SharedKernel` primitives are used).

## 4. Tests (existing `backend/tests/AIX.Security.Tests`)

- [x] 4.1 Add factory validation tests: valid identity + defined type succeeds; `Guid.Empty` identity fails with `SecurityErrors.PrincipalIdRequired`; an undefined/out-of-range `PrincipalType` cast fails with `SecurityErrors.PrincipalTypeUnknown`; a genuinely null reference is a programming error (throws).
- [x] 4.2 Add identity tests: `PrincipalId.New()` yields non-empty, distinct ids; identity equality behaves per the `StronglyTypedId<Guid>` convention.
- [x] 4.3 Add principal-type coverage tests: a `User` principal and a `Service` principal can both be created and each carries its respective `PrincipalType`.
- [x] 4.4 Add a boundary/regression test (mirroring `SavedSearchBoundaryTests`) asserting: `SecurityPrincipal`, `PrincipalId`, `PrincipalType`, and `SecurityErrors` live in the `AIX.Security` assembly under the `AIX.Security.Domain` namespace; and `AIX.Security` references `AIX.SharedKernel` only (no `AIX.Documents`/`AIX.Documents.Contracts`/`AIX.Metadata`/`AIX.Metadata.Contracts`/`AIX.Search`/`AIX.Search.Contracts`). Keep the existing `SecurityPlaceholderTests` (or supersede it explicitly).

## 5. Verification (developer-run, local)

- [x] 5.1 Developer runs `cd backend && dotnet restore AIX.sln && dotnet build AIX.sln && dotnet test AIX.sln --verbosity normal`: build succeeds and full solution tests pass (slice-027 adds the `AIX.Security.Tests` principal tests to the prior 320-passing baseline). Note any known pre-existing warnings (e.g. `AIX.Metadata` CS8629) as unrelated. **Confirmed 2026-06-28: restore + build succeeded; full solution 331 passed / 0 failed; only known unrelated `AIX.Metadata` CS8629 warnings; FluentAssertions/Xceed license notice appeared but did not fail tests.**
- [x] 5.2 Confirm no regression elsewhere: `AIX.Security` references `AIX.SharedKernel` only; no new project references; `AIX.Search`/`AIX.Search.Contracts`/`SearchDocument`/`SearchCriteria`/`SavedSearch`, `AIX.Documents`, and `AIX.Metadata` are unchanged; no duplicate/extra project was created. **Confirmed: `AIX.Security` references `AIX.SharedKernel` only; boundary/regression test (`SecurityBoundaryTests`) guards this; no new projects or references added.**
- [x] 5.3 Run `openspec validate slice-027-security-principal-model` (passes) and `openspec validate` (all changes pass). **Confirmed 2026-06-28: slice validation passed; full `openspec validate` 10 passed / 0 failed.**

## 6. Control docs and handoff

- [x] 6.1 Update `ai/backlog/mvp/index.md` (slice-027 status) and `ai/tasks/current-task.md` (current task + next step).
- [x] 6.2 Update `ai/context/current-state.md` and `ai/context/memory.md` with the `SecurityPrincipal` model, `PrincipalId`, `PrincipalType`, `SecurityErrors`, the deferred authentication/tenancy/authorization/events decisions, and the unchanged `AIX.SharedKernel`-only boundary.
- [x] 6.3 Hand off to slice-028 (tenant/workspace boundary); confirm **slice-021 and slice-026 remain deferred** and are not pulled forward.
- [ ] 6.4 Run `/opsx-sync` then `/opsx-archive` for slice-027, then `openspec validate`, and commit (after the developer confirms local build/tests pass).
