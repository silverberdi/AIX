using AIX.SharedKernel.Primitives;

namespace AIX.Search.Domain;

/// <summary>
/// Filters discoverable documents by membership in a set of bound document type version identifiers.
/// Shape-compatible with <c>SearchDocument.DocumentTypeVersionId</c> using contract-level primitives.
/// </summary>
public sealed class DocumentTypeVersionCriterion : ISearchCriterion, IEquatable<DocumentTypeVersionCriterion>
{
    /// <summary>The distinct document type version identifiers this criterion constrains to.</summary>
    public IReadOnlyList<Guid> DocumentTypeVersionIds { get; }

    private DocumentTypeVersionCriterion(IReadOnlyList<Guid> documentTypeVersionIds) =>
        DocumentTypeVersionIds = documentTypeVersionIds;

    public static Result<DocumentTypeVersionCriterion> Create(IEnumerable<Guid> documentTypeVersionIds)
    {
        if (documentTypeVersionIds is null)
        {
            return Result<DocumentTypeVersionCriterion>.Failure(
                SearchCriteriaErrors.DocumentTypeVersionIdentitiesRequired);
        }

        var ids = documentTypeVersionIds.Distinct().ToList();

        if (ids.Count == 0)
        {
            return Result<DocumentTypeVersionCriterion>.Failure(
                SearchCriteriaErrors.DocumentTypeVersionIdentitiesRequired);
        }

        if (ids.Contains(Guid.Empty))
        {
            return Result<DocumentTypeVersionCriterion>.Failure(
                SearchCriteriaErrors.DocumentTypeVersionIdentityEmpty);
        }

        return Result<DocumentTypeVersionCriterion>.Success(
            new DocumentTypeVersionCriterion(ids.AsReadOnly()));
    }

    public bool Equals(DocumentTypeVersionCriterion? other) =>
        other is not null && new HashSet<Guid>(DocumentTypeVersionIds).SetEquals(other.DocumentTypeVersionIds);

    public override bool Equals(object? obj) => Equals(obj as DocumentTypeVersionCriterion);

    public override int GetHashCode()
    {
        var hash = 0;
        foreach (var id in DocumentTypeVersionIds)
        {
            hash ^= id.GetHashCode();
        }

        return hash;
    }
}
