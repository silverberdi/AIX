using AIX.Search.Contracts;
using AIX.Search.Domain;

namespace AIX.Search.Application;

/// <summary>
/// Pure, deterministic projection builder mapping an already-valid <see cref="SearchProjectionSource"/>
/// into an <see cref="SearchDocument"/>. It performs a faithful structural copy only: it does no I/O,
/// persistence, indexing, query execution, matching, scoring, ranking, or re-validation, and never
/// mutates its input. Identities and lifecycle state map straight through; optional descriptors map
/// when present and stay absent when missing; standalone and grouped values are copied preserving
/// order and null values, with no merge/dedup/normalize. Given equal input it always yields an equal
/// <see cref="SearchDocument"/>. Validation lives at the input value object's factory, so the builder
/// is total and returns a <see cref="SearchDocument"/> rather than a <c>Result</c>.
/// </summary>
public static class SearchProjectionBuilder
{
    public static SearchDocument Build(SearchProjectionSource source)
    {
        ArgumentNullException.ThrowIfNull(source);

        var standaloneValues = new Dictionary<string, string?>(source.StandaloneValues);

        var groupValues = new List<SearchDocumentGroupValueInstance>(source.GroupValues.Count);
        foreach (var group in source.GroupValues)
        {
            groupValues.Add(new SearchDocumentGroupValueInstance(
                group.GroupCode,
                group.InstanceKey,
                group.Values));
        }

        return new SearchDocument(
            source.DocumentId,
            source.DocumentTypeId,
            source.DocumentTypeVersionId,
            source.State,
            source.DocumentTypeCode,
            source.VersionNumber,
            source.SchemaBindingKey,
            standaloneValues,
            groupValues);
    }
}
