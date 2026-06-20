using AIX.SharedKernel.Primitives;

namespace AIX.Search.Domain;

/// <summary>
/// Filters discoverable documents by membership in a set of document type identifiers.
/// Shape-compatible with <c>SearchDocument.DocumentTypeId</c> using contract-level primitives.
/// </summary>
public sealed class DocumentTypeCriterion : ISearchCriterion, IEquatable<DocumentTypeCriterion>
{
    /// <summary>The distinct document type identifiers this criterion constrains to.</summary>
    public IReadOnlyList<Guid> DocumentTypeIds { get; }

    private DocumentTypeCriterion(IReadOnlyList<Guid> documentTypeIds) => DocumentTypeIds = documentTypeIds;

    public static Result<DocumentTypeCriterion> Create(IEnumerable<Guid> documentTypeIds)
    {
        if (documentTypeIds is null)
        {
            return Result<DocumentTypeCriterion>.Failure(SearchCriteriaErrors.DocumentTypeIdentitiesRequired);
        }

        var ids = documentTypeIds.Distinct().ToList();

        if (ids.Count == 0)
        {
            return Result<DocumentTypeCriterion>.Failure(SearchCriteriaErrors.DocumentTypeIdentitiesRequired);
        }

        if (ids.Contains(Guid.Empty))
        {
            return Result<DocumentTypeCriterion>.Failure(SearchCriteriaErrors.DocumentTypeIdentityEmpty);
        }

        return Result<DocumentTypeCriterion>.Success(new DocumentTypeCriterion(ids.AsReadOnly()));
    }

    public bool Equals(DocumentTypeCriterion? other) =>
        other is not null && new HashSet<Guid>(DocumentTypeIds).SetEquals(other.DocumentTypeIds);

    public override bool Equals(object? obj) => Equals(obj as DocumentTypeCriterion);

    public override int GetHashCode()
    {
        var hash = 0;
        foreach (var id in DocumentTypeIds)
        {
            hash ^= id.GetHashCode();
        }

        return hash;
    }
}
