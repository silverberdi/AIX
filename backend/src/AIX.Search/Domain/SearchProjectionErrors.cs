using AIX.SharedKernel.Primitives;

namespace AIX.Search.Domain;

/// <summary>
/// Domain error catalog for malformed search projection input. Dedicated to the projection builder's
/// input value object and kept separate from <see cref="SearchCriteriaErrors"/> (owned by the slice-023
/// criteria model). Errors describe structural well-formedness failures only; they never reflect
/// existence checks for codes/types/versions or any matching/evaluation result.
/// </summary>
public static class SearchProjectionErrors
{
    public static readonly Error DocumentIdRequired =
        new("Search.Projection.DocumentId.Required", "Document identity is required and must not be empty.");

    public static readonly Error DocumentTypeIdRequired =
        new("Search.Projection.DocumentTypeId.Required", "Document type identity is required and must not be empty.");

    public static readonly Error DocumentTypeVersionIdRequired =
        new("Search.Projection.DocumentTypeVersionId.Required", "Document type version identity is required and must not be empty.");

    public static readonly Error LifecycleStateRequired =
        new("Search.Projection.LifecycleState.Required", "Lifecycle state is required and must not be empty or whitespace.");
}
