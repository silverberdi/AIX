# Post-Wave 6 Technical Debt Review

## Status

The post-Wave-6 technical debt cleanup is **complete**.

Final validation:

- `dotnet test AIX.sln --no-restore -m:1 --verbosity normal`
  - Result: **516 passed / 0 failed**
- `openspec validate --all`
  - Result: **18 passed / 0 failed**
- Working tree clean

## Scope

This review followed Wave 6 Governance MVP closure (`docs/reviews/wave-6-governance-mvp-review.md`) and did **not** open Wave 7.

Explicit boundaries:

- No product capability was added.
- No persistence, EF Core, API, UI, MediatR, runtime execution, event bus, outbox, or infrastructure work was introduced.
- No OpenSpec change was created.
- slice-021 and slice-026 remain **Deferred / Optional**.

## Changes Completed

### 1. FluentAssertions / Xceed licensing notice

- Addressed by downgrading test projects from FluentAssertions v8 to v7.
- Commit: `bb752b0 chore(tests): downgrade FluentAssertions to v7`
- Backend validation remained green.

### 2. AIX.Metadata CS8629 nullable warnings

- Addressed by replacing unsafe failed-result `.Error.Value` access with explicit failed-result error extraction.
- Commit: `6ec385c fix(metadata): remove nullable error warnings`
- Metadata tests passed: **129 passed / 0 failed**.
- Full backend validation passed: **516 passed / 0 failed**.

### 3. Control/context docs alignment

- Updated control docs to reflect Wave 6 as complete and closed, the debt items as resolved, and the current focus as post-Wave-6 cleanup rather than Wave 7.
- Commit: `bce6346 docs(context): align post-wave-6 control state`

## Boundary / Surface Test Review

Boundary/surface tests were inventoried. Files reviewed included Governance, Security, Search, Metadata renderer contract, and Search contract tests.

**Decision:** do not extract a shared helper yet.

**Rationale:**

- The tests act as local architecture documentation.
- BC-specific rules are easier to understand in place.
- A shared abstraction may hide intent.
- Only `GovernanceBoundaryTests.cs` is notably large, but the size is justified by Wave 6 scope.

Revisit after a future wave if duplication becomes painful.

## Final Decision

- Post-Wave-6 technical debt cleanup is **closed**.
- No further action is required before returning to roadmap review.
- Wave 7 has **not** been started.
- Runtime search remains blocked until explicitly planned.
- slice-021 and slice-026 remain **Deferred / Optional**.
