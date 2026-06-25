## MODIFIED Requirements

### Requirement: Bounded-context isolation is preserved

This change SHALL preserve existing bounded-context isolation. `AIX.Search` SHALL reference `AIX.SharedKernel` and its own passive `AIX.Search.Contracts` project only, and SHALL NOT reference the `AIX.Documents` or `AIX.Metadata` domain projects nor `AIX.Documents.Contracts` / `AIX.Metadata.Contracts`; `AIX.Search.Contracts` SHALL remain passive; and `AIX.Documents.Contracts` SHALL remain passive and SHALL NOT be reverse-coupled. The criteria value objects themselves SHALL remain decoupled from `SearchDocument` (they do not reference, embed, or extend it).

#### Scenario: Search references SharedKernel and its own contracts only

- **WHEN** the `AIX.Search` project is built
- **THEN** it SHALL reference `AIX.SharedKernel` and `AIX.Search.Contracts` only, and SHALL NOT reference the `AIX.Documents` or `AIX.Metadata` domain projects nor `AIX.Documents.Contracts` / `AIX.Metadata.Contracts`

#### Scenario: Contracts remain passive and not reverse-coupled

- **WHEN** this change is implemented
- **THEN** `AIX.Search.Contracts` SHALL remain a passive projection contract and `AIX.Documents.Contracts` SHALL remain a passive contracts surface that gains no reference to `AIX.Search`
