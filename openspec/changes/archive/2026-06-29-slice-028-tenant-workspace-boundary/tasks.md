## 1. Tenant and workspace identities (`AIX.Security` Domain)

- [x] 1.1 Add a strongly-typed `TenantId` in `backend/src/AIX.Security/Domain/` as `sealed record TenantId(Guid Value) : StronglyTypedId<Guid>(Value)` with a static `New()` factory, mirroring `PrincipalId` / `SavedSearchId`. Reference `AIX.SharedKernel` only.
- [x] 1.2 Add a strongly-typed `WorkspaceId` in `backend/src/AIX.Security/Domain/` as `sealed record WorkspaceId(Guid Value) : StronglyTypedId<Guid>(Value)` with a static `New()` factory. Keep it distinct from `TenantId` so the two are not interchangeable.

## 2. Errors (`AIX.Security` Domain)

- [x] 2.1 Extend the existing `SecurityErrors` catalog (`backend/src/AIX.Security/Domain/`) with `static readonly Error` fields for malformed boundary input: `TenantIdRequired` = `Security.Tenant.Id.Required`, `WorkspaceIdRequired` = `Security.Workspace.Id.Required`, and (if a null acting principal is reported as a domain error rather than thrown) `PrincipalRequired` = `Security.AccessContext.Principal.Required`. Follow the existing `Context.Concept.Field.Problem` code/message style. Do NOT extend any other context's `*Errors` catalog.

## 3. Access context model (`AIX.Security` Domain)

- [x] 3.1 Add the access-context model (`AccessContext`) in `backend/src/AIX.Security/Domain/` as a `ValueObject` with a private constructor and read-only exposure of `Principal` (`SecurityPrincipal`), `TenantId`, and `WorkspaceId`. Compose the existing slice-027 `SecurityPrincipal` without modifying it. (`SecurityContext` is an acceptable name if preferred; `AccessContext` is the default — avoids collision with BCL `System.Security.SecurityContext`.)
- [x] 3.2 Implement a static `Result<AccessContext> Create(SecurityPrincipal principal, TenantId tenantId, WorkspaceId workspaceId)` factory validating structural invariants only: reject an empty tenant identity (`Guid.Empty`) with `SecurityErrors.TenantIdRequired`; reject an empty workspace identity (`Guid.Empty`) with `SecurityErrors.WorkspaceIdRequired`; treat a genuinely null `principal` reference as a programming error via `ArgumentNullException.ThrowIfNull` (or report `SecurityErrors.PrincipalRequired` per Decision 4–5). Return the context on success.
- [x] 3.3 Keep the model pure: no tenant/workspace resolution from HTTP headers, hostnames, subdomains, claims, tokens, or configuration; no authorization/roles/permissions/policy/allow-deny decision; no provisioning/registry/settings/billing/quotas; no authentication/tokens/claims/credentials; no `IClock`, no timestamps, no domain-event emission, nothing under `Events/`; no `Infrastructure/`, no `Contracts/`, no I/O, no persistence, no existence checks, no search/discoverability; and **no new project references** (only `AIX.SharedKernel` primitives are used).

## 4. Tests (existing `backend/tests/AIX.Security.Tests`)

- [x] 4.1 Add `TenantId` / `WorkspaceId` identity tests: `New()` yields non-empty, distinct ids; identity equality behaves per the `StronglyTypedId<Guid>` convention; `TenantId` and `WorkspaceId` are distinct types and not interchangeable.
- [x] 4.2 Add access-context factory validation tests: a valid principal + non-empty tenant + non-empty workspace succeeds and the context carries each; a `Guid.Empty` tenant fails with `SecurityErrors.TenantIdRequired`; a `Guid.Empty` workspace fails with `SecurityErrors.WorkspaceIdRequired`; a genuinely null principal is handled per Decision 4–5 (throws as a programming error, or fails with `SecurityErrors.PrincipalRequired`).
- [x] 4.3 Add a no-decision/no-resolution regression test: an `AccessContext` exposes only `Principal`/`TenantId`/`WorkspaceId` and performs no authorization decision and no tenant/workspace resolution or existence check (assert by surface — no decision/resolution members exist).
- [x] 4.4 Extend the existing `SecurityBoundaryTests` to include `TenantId`, `WorkspaceId`, and the access-context type in its assertions: they live in the `AIX.Security` assembly under the `AIX.Security.Domain` namespace; and `AIX.Security` references `AIX.SharedKernel` only (no `AIX.Documents`/`AIX.Documents.Contracts`/`AIX.Metadata`/`AIX.Metadata.Contracts`/`AIX.Search`/`AIX.Search.Contracts`).

## 5. Verification (developer-run, local)

- [x] 5.1 Developer runs `cd backend && dotnet restore AIX.sln && dotnet build AIX.sln && dotnet test AIX.sln --verbosity normal`: build succeeds and full solution tests pass (slice-028 adds the `AIX.Security.Tests` boundary tests to the prior passing baseline). Note any known pre-existing warnings (e.g. `AIX.Metadata` CS8629) as unrelated.
- [x] 5.2 Confirm no regression elsewhere: `AIX.Security` references `AIX.SharedKernel` only; no new project references; `AIX.Search`/`AIX.Search.Contracts`/`SearchDocument`/`SearchCriteria`/`SavedSearch`, `AIX.Documents`, and `AIX.Metadata` are unchanged; the slice-027 principal model is unchanged; no duplicate/extra project was created.
- [x] 5.3 Run `openspec validate slice-028-tenant-workspace-boundary` (passes) and `openspec validate` (all changes pass).

## 6. Control docs and handoff

- [x] 6.1 Update `ai/backlog/mvp/index.md` (slice-028 status) and `ai/tasks/current-task.md` (current task + next step).
- [x] 6.2 Update `ai/context/current-state.md` and `ai/context/memory.md` with the `TenantId`, `WorkspaceId`, and `AccessContext` model, the new `SecurityErrors` entries, the deferred resolution/authorization/provisioning/persistence/events decisions, and the unchanged `AIX.SharedKernel`-only boundary.
- [x] 6.3 Hand off to slice-029 (authorization policy foundation); confirm **slice-021 and slice-026 remain deferred** and are not pulled forward.
- [x] 6.4 Run `/opsx-sync` then `/opsx-archive` for slice-028, then `openspec validate`, and commit (after the developer confirms local build/tests pass).
