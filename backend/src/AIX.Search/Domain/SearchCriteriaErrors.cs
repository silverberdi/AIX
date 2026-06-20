using AIX.SharedKernel.Primitives;

namespace AIX.Search.Domain;

/// <summary>
/// Domain error catalog for malformed search criteria. Errors describe structural well-formedness
/// failures only; they never reflect matching results or existence checks for codes/types/versions.
/// </summary>
public static class SearchCriteriaErrors
{
    public static readonly Error DocumentIdentitiesRequired =
        new("Search.DocumentIdentity.Required", "At least one document identifier is required.");

    public static readonly Error DocumentIdentityEmpty =
        new("Search.DocumentIdentity.Empty", "Document identifiers must not be empty.");

    public static readonly Error DocumentTypeIdentitiesRequired =
        new("Search.DocumentTypeIdentity.Required", "At least one document type identifier is required.");

    public static readonly Error DocumentTypeIdentityEmpty =
        new("Search.DocumentTypeIdentity.Empty", "Document type identifiers must not be empty.");

    public static readonly Error DocumentTypeVersionIdentitiesRequired =
        new("Search.DocumentTypeVersionIdentity.Required", "At least one document type version identifier is required.");

    public static readonly Error DocumentTypeVersionIdentityEmpty =
        new("Search.DocumentTypeVersionIdentity.Empty", "Document type version identifiers must not be empty.");

    public static readonly Error LifecycleStatesRequired =
        new("Search.LifecycleState.Required", "At least one lifecycle state is required.");

    public static readonly Error LifecycleStateEmpty =
        new("Search.LifecycleState.Empty", "Lifecycle state values must not be empty or whitespace.");

    public static readonly Error KeywordCodeRequired =
        new("Search.Keyword.CodeRequired", "Keyword code must not be empty or whitespace.");

    public static readonly Error GroupCodeRequired =
        new("Search.GroupedKeyword.GroupCodeRequired", "Group code must not be empty or whitespace.");
}
