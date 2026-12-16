# AIX — Architecture and delivery reference

**Kind:** companion to the canonical architecture; proposed delivery milestones.
**Baseline:** `a545c55`. This file describes target behavior and evidence to collect, not runtime already shipped or authorization to implement a change. For live state, read [current task](../tasks/current-task.md) and the [MVP registry](../backlog/mvp/index.md).

## Architecture boundaries

Sources: [system overview](../../docs/architecture/system-overview.md), [backend architecture](../../docs/architecture/backend-architecture.md), [runtime](../../docs/architecture/runtime-architecture.md), [tenant runtime canon](../../docs/architecture/multi-tenant-runtime-canon.md), and [modularization canon](../../docs/architecture/modularization-canon.md). Those sources prevail if a diagram disagrees.

```mermaid
flowchart LR
    Client["API test client first; Angular later"]
    Platform["Platform API: authentication and tenant registry"]
    Registry[("Platform DB: identity, registry and references")]
    Business["Business API: server-side tenant resolution and authorization"]
    Modules["In-process business modules: Documents, Metadata, Security, Governance"]
    Storage["Tenant-scoped storage adapter"]
    A[("Tenant A business DB")]
    B[("Tenant B business DB")]
    Files[("Tenant-isolated file storage")]
    Client -->|authenticate| Platform
    Platform --> Registry
    Client -->|validated identity and context| Business
    Business -->|resolve authorized tenant| Registry
    Business --> Modules
    Modules -->|use resolved tenant only| A
    Modules -->|use resolved tenant only| B
    Modules --> Storage --> Files
```

Business records and file contents must not go in the Platform DB. The client never selects a connection string, storage path, or provider credential. Modules stay inside the modular monolith; links within business represent contracts or in-process calls, not internal HTTP or a new service topology. The arrows to A and B show alternatives selected by server-side tenant resolution, never fan-out of the same request. The storage adapter must enforce tenant boundaries even if underlying infrastructure is shared.

## First document journey — backend before Angular

```mermaid
sequenceDiagram
    actor Operator as Authorized user of tenant A
    participant API as Business API
    participant Capture as Document capture
    participant Store as Tenant A DB and files
    Operator->>API: Submit file and metadata for a configured type version
    API->>API: Resolve tenant and authorize action
    API->>Capture: Validate metadata and primary file
    alt Request is valid and authorized
        Capture->>Store: Persist bytes and versioned metadata
        Capture->>Store: Record attributable evidence
        Store-->>API: Confirm durable capture
        API-->>Operator: Return document identifier
        Note over API,Store: Restart API before recovery check
        Operator->>API: Find or open the document
        API->>Store: Read within authorized tenant scope
        API-->>Operator: Return the persisted document
    else Request is invalid or unauthorized
        API-->>Operator: Reject without confirming a completed capture
    end
```

Acceptance also requires a second tenant: its user cannot discover or open tenant A's document, even with the exact identifier. The recovered file and type version must match the captured version. Tests should exercise real persistence and authorized API calls, not mocks standing in for the end-to-end journey. A design proposal must specify what happens if the file write, DB write, or audit write fails partway; the diagram does not select a distributed transaction strategy. Do not conflate the current no-op recorder or a search projection with working audit/search.

## Milestones and evidence

```mermaid
flowchart LR
    H0["Reconcile live context and backlog"] --> H1["Capture a valid document durably"]
    H1 --> H2["Recover after restart with tenant isolation"]
    H2 --> H3["Find by metadata and verify audit evidence"]
    H3 --> H4["Build initial Angular flow on proven API"]
    H3 --> Capacity["Measure synthetic ingestion, search and tenant contention"]
```

| Milestone | Minimum evidence |
| --- | --- |
| Context | SHA, current-task and backlog agree; identify what already exists and retain the historical wave/slice references. |
| Capture | Real tenant DB and file storage; invalid metadata or absent primary file cannot yield a completed capture. |
| Recovery and boundary | Restart/reopen, original bytes and type version; a denied cross-tenant request cannot list, retrieve, or download the document. |
| Search and audit | Find the stored item by supported metadata, with tenant-scoped results and durable, attributable evidence. |
| Angular | Consume the already tested API; keep a simple operator flow and no mocked success in acceptance. |
| Capacity | Separate document count, historical import, bytes, concurrent access and tenant contention; report dataset, hardware, latency and errors. No fixed customer capacity is promised. |

## How OpenSpec should use this reference

- **Proposal:** cite the applicable diagram and milestone, name one independently verifiable outcome, state dependencies and what is deferred.
- **Design:** explicitly preserve tenant isolation, type/version semantics and access rules; identify the consistency boundary, state what remains planned, and call out any proposed change to the architecture canon.
- **Specs:** attach observable behavior and negative scenarios. Use the evidence above only where relevant to the change.
- **Tasks:** use small, testable work items tied to the proposal and canonical backlog; state commands, fixtures, evidence and what would block acceptance. Do not infer implementation approval from a diagram or convert historical waves into queued work.
