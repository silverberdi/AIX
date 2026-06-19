# Active Project Decisions

Locked choices for agents and reviewers. Change only via explicit user decision and doc/ADR update.

## Repository and AI workflow

- Use **`ai/`** for agent context and instructions — **never** create **`.ai/`**
- Test-first execution is **mandatory** for behavioral changes
- Slices are the unit of delivery; verify Definition of Done before marking **Done**

## Frontend

- **Angular 21** is the official SPA framework
- **PrimeNG 21** is the official UI component library
- **Avalon** is the official UI theme/template
- **Nx** monorepo for frontend; backend lives under `backend/` (not in Nx graph)
- **No UI implementation** before a UI slice explicitly requires it

## Backend

- **.NET 9** is the official backend runtime
- **PostgreSQL** is the canonical database
- **Modular monolith** before microservices
- **No GraphQL** during MVP unless explicitly decided later
- **No event sourcing** during MVP
- **No generic repository pattern** by default — introduce persistence only when a slice requires it
- **No persistence work** before the corresponding slice
- Bounded contexts reference **`AIX.SharedKernel` only** for shared primitives

## Integration and patterns

- Cross-BC integration via **contracts and events**, not project references between BCs
- **SharedKernel must remain minimal** — no business rules or BC-specific types
- Vertical Slice Architecture with explicit handoff in `ai/tasks/current-task.md`

## Wave 4 — Search MVP Domain Foundation (planning decision, 2026-06-19)

- **Wave 4 is the Search MVP Domain Foundation** (per `docs/roadmap/aix-mvp-sequencing.md` Wave 4 — Search MVP: "make documents discoverable and useful").
- Wave 4 stays **domain-first**: introduce a new **`AIX.Search`** bounded context and **passive search contracts**, plus pure domain/search modeling only.
- Wave 4 will **not** introduce: persistence, EF Core, HTTP APIs, UI, MediatR, search infrastructure, full-text indexing, storage, or **authorization filtering**.
- **Authorization filtering is deferred to Wave 5** (Authorization MVP). Per the capability dependency map, Search depends on Security; therefore **no runtime search exposure may happen before security exists** — Wave 4 delivers the model, not a queryable/exposed runtime.
- `AIX.Search` follows existing isolation rules: it **must not reference the `AIX.Documents` or `AIX.Metadata` domain projects directly**, and references **`AIX.SharedKernel` only** for primitives. Cross-BC inputs must use **approved contracts/ports** (e.g. `AIX.Documents.Contracts` / `AIX.Metadata.Contracts`, read-only), with any **domain coupling behind test-only adapters** (the slice-018 port pattern).
- **`AIX.Documents.Contracts` purity is protected** — Wave 4 must not reverse-couple it or alter its passive, zero-reference surface.
- **Slice 021 remains deferred/optional** and is not pulled forward by Wave 4 (it is the capture-context read model for renderer/API work, distinct from search projections).
- This is a **planning decision only**; Wave 4 implementation is **not** started.
