# Current Task

## Before you start

Load operational memory (read in order):

1. `ai/context/memory.md`
2. `ai/context/current-state.md`
3. `ai/context/active-decisions.md`
4. `ai/context/known-pitfalls.md`

Then continue with this file.

## Current task

**Wave 5 — Security / Runtime Foundation (Authorization MVP). slice-027 (security principal model) and slice-028 (tenant/workspace boundary) are DONE; next is slice-029 (authorization policy foundation).**

**slice-028 — Tenant / workspace boundary: DONE (implemented + verified 2026-06-29; pending sync/archive/commit).** Strongly-typed `TenantId` and `WorkspaceId` (`sealed record … : StronglyTypedId<Guid>` + `New()`), plus a pure `AccessContext : ValueObject` binding an acting `SecurityPrincipal` to a `TenantId` + `WorkspaceId` boundary via a private ctor + static `Result<AccessContext> Create(SecurityPrincipal, TenantId, WorkspaceId)` that validates structural invariants only (reject `Guid.Empty` tenant → `SecurityErrors.TenantIdRequired`; reject `Guid.Empty` workspace → `SecurityErrors.WorkspaceIdRequired`; `ArgumentNullException.ThrowIfNull` for genuinely null principal/tenant/workspace references). New `SecurityErrors` entries `TenantIdRequired` (`Security.Tenant.Id.Required`) and `WorkspaceIdRequired` (`Security.Workspace.Id.Required`). All in the **existing** `AIX.Security` domain assembly — still references **`AIX.SharedKernel` only**; no new project/references; no duplicate `AIX.Security`/`AIX.Security.Domain`/`AIX.Security.Contracts`. Represents *where* a principal acts, not *how* the boundary is resolved: no tenant/workspace resolution from header/hostname/subdomain/claims/tokens/config, no authorization/roles/permissions, no provisioning/registry/persistence/settings/billing/quotas, no clock/timestamps/events, no existence checks. Tests added to existing `AIX.Security.Tests` (`TenantIdTests`, `WorkspaceIdTests`, `AccessContextTests`; `SecurityBoundaryTests` extended to include the new types). **Verification (2026-06-29): build succeeded; full solution 344 passed / 0 failed (only known unrelated `AIX.Metadata` CS8629 warnings); `openspec validate slice-028-tenant-workspace-boundary` passed; `openspec validate --all` 10 passed / 0 failed.** Pending `/opsx-sync` + `/opsx-archive` + commit.

**slice-027 — Security principal model: DONE (implemented + verified 2026-06-28; delta specs synced; pending archive + commit).** Pure `SecurityPrincipal` (`Entity<PrincipalId>`; private ctor + static `Result<SecurityPrincipal> Create(PrincipalId, PrincipalType)`), strongly-typed `PrincipalId` (`StronglyTypedId<Guid>` + `New()`), `PrincipalType` enum (`User`/`Service`), and a dedicated `SecurityErrors` catalog (`Security.Principal.Id.Required`, `Security.Principal.Type.Unknown`) — all in the **existing** `AIX.Security` domain assembly. Validates structural well-formedness only (non-empty identity, defined type via `Enum.IsDefined`; `ArgumentNullException.ThrowIfNull` for a genuinely null identity reference). No authentication/tokens/claims/JWT/OAuth/OIDC/identity-provider; no roles/permissions/authorization; no tenant/workspace/access context; no clock/timestamps/events; no persistence/I/O/search. `AIX.Security` still references **`AIX.SharedKernel` only** — no new project/references, no duplicate `AIX.Security`/`AIX.Security.Domain`/`AIX.Security.Contracts` project. Tests added to existing `AIX.Security.Tests` (`PrincipalIdTests`, `SecurityPrincipalTests`, `SecurityBoundaryTests`; `SecurityPlaceholderTests` retained). **Verification (2026-06-28): restore + build succeeded; full solution 331 passed / 0 failed (only known unrelated `AIX.Metadata` CS8629 warnings; FluentAssertions/Xceed license notice did not fail tests); `openspec validate slice-027-security-principal-model` passed; `openspec validate` 10 passed / 0 failed.** Delta specs synced to `openspec/specs/security-principal-model/spec.md`.

### Next step (Wave 5)

**Hand off to slice-029 — authorization policy foundation** (depends on slice-027, slice-028): a pure allow/deny decision surface (principal + access context + action + resource → `Result`); no role/permission persistence, no policy engine, no middleware. Prepare the slice-029 OpenSpec proposal before any implementation. **slice-021 and slice-026 remain Deferred / Optional and are not pulled forward.** slice-027 and slice-028 still need `/opsx-sync` + `/opsx-archive` + commit (slice-028 task 6.4) once the developer confirms local build/tests pass.

---

### Wave 4 closure (reference)

Wave 4 — the **Search MVP Domain Foundation** — is **fully closed**. All core slices **022–025** are **Done — synced, archived, and committed**:

- **slice-022** — passive `AIX.Search.Contracts` (`SearchDocument`, `SearchDocumentGroupValueInstance`).
- **slice-023** — structured `SearchCriteria` query-intent model in `AIX.Search.Domain`.
- **slice-024** — pure `SearchProjectionBuilder` + `SearchProjectionSource` mapping.
- **slice-025** — pure `SavedSearch` aggregate + `SavedSearchId` + `SavedSearchErrors`.

`AIX.Search` references **`AIX.SharedKernel` + `AIX.Search.Contracts` only** (no `AIX.Documents`/`AIX.Documents.Contracts`/`AIX.Metadata`/`AIX.Metadata.Contracts` production references); `AIX.Search.Contracts` is passive and not reverse-coupled.

**Final Wave 4 validation:** Build succeeded; **full solution tests 320 passed / 0 failed**; `openspec validate` **8 passed / 0 failed**; working tree clean after commits.

**Wave 4 Domain Review: PASS** — `docs/reviews/wave-4-search-domain-review.md`.

**slice-026 — Search match / evaluation policy** remains **Optional / Deferred** and **must not be pulled forward**. **slice-021** remains **Deferred / Optional**.

- Wave 5 planning: `ai/planning/wave-5-security-runtime-foundation.md`
- OpenSpec config: `openspec/config.yaml`
- Backlog registry: `ai/backlog/mvp/index.md`

### Wave 5 reference (planning)

Wave 5 planning document exists: `ai/planning/wave-5-security-runtime-foundation.md`. The existing `backend/src/AIX.Security/` project (previously a placeholder) is now **extended** by slice-027 with the security principal model; later Wave 5 slices continue to **extend this same project**. **Do NOT create a duplicate `AIX.Security` project.** **Do NOT add `AIX.Security.Contracts` unless a concrete cross-BC consumer is justified and approved.**

### Wave 5 planning decision (Security / Runtime Foundation)

**Wave 5 = Security / Runtime Foundation**, roadmap anchor **Authorization MVP** ("enable secure multi-user operation"). Per `docs/roadmap/aix-capability-dependencies.md`, **Search & Retrieval depends on Security**, and **runtime search must not be exposed before Security exists**. Wave 5 builds the minimum Security/Runtime **domain + application** foundation so later waves (persistence, APIs, runtime search) can build on an enforceable access model.

- Stays **domain-first**: extend the existing **`AIX.Security`** bounded context; pure domain + application abstractions only.
- **Slices:** 027 (security principal model) **— Done (pending archive/commit)**; remaining candidates 028 (tenant/workspace boundary), 029 (authorization policy foundation), 030 (search discoverability policy), 031 (runtime application boundary — ports only) are planned/not yet authored. **Recommended order: 027 → 028 → 029 → 030 → 031.**
- **Guardrails (preserved):** no APIs, no EF Core, no persistence, no UI, no MediatR, no runtime search, no matching/evaluation; **slice-026 stays deferred**; no cross-BC domain references (contracts-only links are reviewed decisions; slice-030 reads the passive `AIX.Search.Contracts.SearchDocument` only); contracts remain passive; **no duplicate `AIX.Security` project**; **no `AIX.Security.Contracts`** unless a concrete cross-BC consumer is justified and approved.

slice-027 is now **Done** (implemented, verified, synced; pending archive/commit). The next slice (028 — tenant/workspace boundary) remains **planning only** — do not start implementation before it is explicitly greenlit through an OpenSpec proposal.

## Slice 021 — Deferred / Optional (not active work)

**slice-021-capture-context-contract** stays in the backlog as **deferred / optional**. It is **not** part of the core capture completion path (016–020) and does **not** block Wave 3 closure. It becomes necessary **only before** API/UI renderer slices or capture-context read-model work begin. Do not implement, start, or delete it now.

- Slice file (kept): `ai/backlog/mvp/wave-3-capture/slice-021-capture-context-contract.md`

## Wave 3 status (closed)

| Slice | Status |
|-------|--------|
| slice-016-capture-metadata-contracts | **Done** |
| slice-017-document-metadata-attachment | **Done** |
| slice-018-capture-validation-port | **Done** |
| slice-019-document-completion-readiness | **Done** |
| slice-020-complete-with-capture-enforcement | **Done** |
| slice-021-capture-context-contract | **Deferred / Optional** (does not block closure) |
| **Wave 3 Domain Review** | **Done — PASS** (`docs/reviews/wave-3-domain-review.md`) |

## Wave 4 status (CLOSED)

| Slice | Status |
|-------|--------|
| slice-022-search-bc-scaffold-projection-contract | **Done** (synced/archived/committed) |
| slice-023-structured-query-criteria-model | **Done** (synced/archived/committed) |
| slice-024-search-projection-builder | **Done** (synced/archived/committed) |
| slice-025-saved-search-aggregate | **Done** (synced/archived/committed) |
| slice-026-search-match-evaluation-policy | **Deferred / Optional** (not pulled forward) |
| **Wave 4 Domain Review** | **Done — PASS** (`docs/reviews/wave-4-search-domain-review.md`) |

## Execution rules

1. **Wave 5 is domain/application-first** — extend the existing `AIX.Security` BC with pure domain + application abstractions only; **no APIs, EF Core, persistence, MediatR, UI, runtime search, or matching/evaluation**.
2. **Read before edit** — memory files above, the Wave 4 domain review, the Wave 5 planning doc, and relevant `docs/`.
3. **No drift** — no runtime search exposure, no matching/scoring/ranking/evaluation, and **slice-026 stays deferred**.
4. **Do not implement or delete slice 021 or slice 026** — both remain deferred in the backlog.
5. **No duplicate projects** — `AIX.Security` already exists; extend it. Do **not** add `AIX.Security.Contracts` unless a concrete cross-BC consumer is justified and approved.
6. **Planning only until greenlit** — author the slice-027 OpenSpec proposal before any implementation.

## Validation

Developer-run local verification for slice-022 — **confirmed 2026-06-20**:

```bash
cd backend && dotnet restore AIX.sln && dotnet build AIX.sln && dotnet test AIX.sln --verbosity normal
openspec validate slice-022-search-bc-scaffold-projection-contract
```

Result: **Build succeeded**; full solution tests **227 passed / 0 failed**; `openspec validate slice-022-search-bc-scaffold-projection-contract` passed and `openspec validate` passed (**5 passed / 0 failed**). (Baseline after slice-020 was 218 passed; slice-022 adds the `AIX.Search.Contracts.Tests` project.)

Developer-run local verification for slice-023 — **confirmed 2026-06-20**:

```bash
cd backend && dotnet restore AIX.sln && dotnet build AIX.sln && dotnet test AIX.sln --verbosity normal
openspec validate slice-023-structured-query-criteria-model
```

Result: **Build succeeded**; full solution tests **265 passed / 0 failed**; `openspec validate slice-023-structured-query-criteria-model` passed and `openspec validate` passed (**6 passed / 0 failed**). Build retains the **known pre-existing 12 CS8629 warnings in `AIX.Metadata`** (unrelated to slice-023). No changes to `AIX.Documents`/`AIX.Metadata` behavior or `SearchDocument` passivity. (Baseline after slice-022 was 227 passed; slice-023 adds the `AIX.Search.Tests` criteria-model tests.)

Developer-run local verification for slice-024 — **confirmed 2026-06-22**:

```bash
cd backend && dotnet restore AIX.sln && dotnet build AIX.sln && dotnet test AIX.sln --verbosity normal
openspec validate slice-024-search-projection-builder
```

Result: **Build succeeded**; full solution tests **288 passed / 0 failed**; `openspec validate slice-024-search-projection-builder` passed and `openspec validate` passed (**7 passed / 0 failed**). Build retains the **known pre-existing `AIX.Metadata` CS8629 warnings** (unrelated to slice-024). No changes to `AIX.Documents`/`AIX.Metadata` behavior or `SearchDocument` passivity; `AIX.Search` references `AIX.SharedKernel` + `AIX.Search.Contracts` only (no Documents/Metadata production references). (Baseline after slice-023 was 265 passed; slice-024 adds the `AIX.Search.Tests` projection-builder tests.)

Developer-run local verification for slice-027 — **confirmed 2026-06-28**:

```bash
cd backend && dotnet restore AIX.sln && dotnet build AIX.sln && dotnet test AIX.sln --verbosity normal
openspec validate slice-027-security-principal-model
openspec validate
```

Result: Restore succeeded; **Build succeeded**; full solution tests **331 passed / 0 failed**; `openspec validate slice-027-security-principal-model` passed and `openspec validate` passed (**10 passed / 0 failed**). Build retains only the **known pre-existing `AIX.Metadata` CS8629 warnings** (unrelated to slice-027); a FluentAssertions/Xceed license notice appeared during tests but did not fail them. `AIX.Security` references `AIX.SharedKernel` only (no new project references; no duplicate `AIX.Security`/`AIX.Security.Domain`/`AIX.Security.Contracts` project); `AIX.Search`/`AIX.Search.Contracts`/`SearchDocument`/`SearchCriteria`/`SavedSearch`, `AIX.Documents`, and `AIX.Metadata` unchanged. (Baseline after slice-025 was 320 passed; slice-027 adds the `AIX.Security.Tests` principal tests.)

Developer-run local verification for slice-028 — **confirmed 2026-06-29**:

```bash
cd backend && dotnet build AIX.sln && dotnet test AIX.sln --verbosity normal
openspec validate slice-028-tenant-workspace-boundary
openspec validate --all
```

Result: **Build succeeded**; full solution tests **344 passed / 0 failed**; `openspec validate slice-028-tenant-workspace-boundary` passed and `openspec validate --all` passed (**10 passed / 0 failed**). Build retains only the **known pre-existing `AIX.Metadata` CS8629 warnings** (unrelated to slice-028). `AIX.Security` references `AIX.SharedKernel` only (no new project references; no duplicate `AIX.Security`/`AIX.Security.Domain`/`AIX.Security.Contracts` project); the slice-027 principal model and `AIX.Search`/`AIX.Search.Contracts`/`SearchDocument`/`SearchCriteria`/`SavedSearch`, `AIX.Documents`, and `AIX.Metadata` unchanged. (Baseline after slice-027 was 331 passed; slice-028 adds the `AIX.Security.Tests` `TenantId`/`WorkspaceId`/`AccessContext` tests — +13.)
