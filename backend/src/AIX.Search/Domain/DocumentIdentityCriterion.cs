using AIX.SharedKernel.Primitives;

namespace AIX.Search.Domain;

/// <summary>
/// Filters discoverable documents by membership in a set of document identifiers.
/// Shape-compatible with <c>SearchDocument.DocumentId</c> using contract-level primitives.
/// </summary>
public sealed class DocumentIdentityCriterion : ISearchCriterion, IEquatable<DocumentIdentityCriterion>
{
    /// <summary>The distinct document identifiers this criterion constrains to.</summary>
    public IReadOnlyList<Guid> DocumentIds { get; }

    private DocumentIdentityCriterion(IReadOnlyList<Guid> documentIds) => DocumentIds = documentIds;

    public static Result<DocumentIdentityCriterion> Create(IEnumerable<Guid> documentIds)
    {
        if (documentIds is null)
        {
            return Result<DocumentIdentityCriterion>.Failure(SearchCriteriaErrors.DocumentIdentitiesRequired);
        }

        var ids = documentIds.Distinct().ToList();

        if (ids.Count == 0)
        {
            return Result<DocumentIdentityCriterion>.Failure(SearchCriteriaErrors.DocumentIdentitiesRequired);
        }

        if (ids.Contains(Guid.Empty))
        {
            return Result<DocumentIdentityCriterion>.Failure(SearchCriteriaErrors.DocumentIdentityEmpty);
        }

        return Result<DocumentIdentityCriterion>.Success(new DocumentIdentityCriterion(ids.AsReadOnly()));
    }

    public bool Equals(DocumentIdentityCriterion? other) =>
        other is not null && new HashSet<Guid>(DocumentIds).SetEquals(other.DocumentIds);

    public override bool Equals(object? obj) => Equals(obj as DocumentIdentityCriterion);

    public override int GetHashCode()
    {
        var hash = 0;
        foreach (var id in DocumentIds)
        {
            hash ^= id.GetHashCode();
        }

        return hash;
    }
}
