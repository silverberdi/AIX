using System.Collections.ObjectModel;
using AIX.SharedKernel.Primitives;

namespace AIX.Search.Domain;

/// <summary>
/// Immutable, Search-owned input model consumed by the projection builder. Carries an already-completed
/// document's required identities and lifecycle state, optional schema descriptors, and captured
/// standalone + grouped keyword values using contract-level primitives only — so the builder needs no
/// production reference to <c>AIX.Documents</c> / <c>AIX.Metadata</c> (domain or contracts). The shape is
/// deliberately compatible with the captured-metadata and schema-identity contracts so a (test-only or
/// future) adapter can populate it. Well-formedness is validated at the <see cref="Create"/> factory;
/// the builder then maps an already-valid instance without re-validating. Validation asserts structural
/// well-formedness only and performs no existence checks or matching/evaluation.
/// </summary>
public sealed class SearchProjectionSource
{
    /// <summary>The document's stable identity (required, non-empty).</summary>
    public Guid DocumentId { get; }

    /// <summary>The document type identity (required, non-empty).</summary>
    public Guid DocumentTypeId { get; }

    /// <summary>The bound document type version identity (required, non-empty).</summary>
    public Guid DocumentTypeVersionId { get; }

    /// <summary>The document's discoverable lifecycle state (required, non-empty/non-whitespace).</summary>
    public string State { get; }

    /// <summary>Optional document type code descriptor.</summary>
    public string? DocumentTypeCode { get; }

    /// <summary>Optional bound version number descriptor.</summary>
    public int? VersionNumber { get; }

    /// <summary>Optional stable schema binding key descriptor (e.g. <c>INV/v2</c>).</summary>
    public string? SchemaBindingKey { get; }

    /// <summary>Captured standalone keyword values keyed by keyword code (null values preserved).</summary>
    public IReadOnlyDictionary<string, string?> StandaloneValues { get; }

    /// <summary>Captured grouped keyword values as ordered, repeatable group instances.</summary>
    public IReadOnlyList<SearchProjectionGroupValueInstance> GroupValues { get; }

    private SearchProjectionSource(
        Guid documentId,
        Guid documentTypeId,
        Guid documentTypeVersionId,
        string state,
        string? documentTypeCode,
        int? versionNumber,
        string? schemaBindingKey,
        IReadOnlyDictionary<string, string?> standaloneValues,
        IReadOnlyList<SearchProjectionGroupValueInstance> groupValues)
    {
        DocumentId = documentId;
        DocumentTypeId = documentTypeId;
        DocumentTypeVersionId = documentTypeVersionId;
        State = state;
        DocumentTypeCode = documentTypeCode;
        VersionNumber = versionNumber;
        SchemaBindingKey = schemaBindingKey;
        StandaloneValues = standaloneValues;
        GroupValues = groupValues;
    }

    public static Result<SearchProjectionSource> Create(
        Guid documentId,
        Guid documentTypeId,
        Guid documentTypeVersionId,
        string state,
        string? documentTypeCode = null,
        int? versionNumber = null,
        string? schemaBindingKey = null,
        IReadOnlyDictionary<string, string?>? standaloneValues = null,
        IReadOnlyList<SearchProjectionGroupValueInstance>? groupValues = null)
    {
        if (documentId == Guid.Empty)
        {
            return Result<SearchProjectionSource>.Failure(SearchProjectionErrors.DocumentIdRequired);
        }

        if (documentTypeId == Guid.Empty)
        {
            return Result<SearchProjectionSource>.Failure(SearchProjectionErrors.DocumentTypeIdRequired);
        }

        if (documentTypeVersionId == Guid.Empty)
        {
            return Result<SearchProjectionSource>.Failure(SearchProjectionErrors.DocumentTypeVersionIdRequired);
        }

        if (string.IsNullOrWhiteSpace(state))
        {
            return Result<SearchProjectionSource>.Failure(SearchProjectionErrors.LifecycleStateRequired);
        }

        var copiedStandalone = new ReadOnlyDictionary<string, string?>(
            standaloneValues is null
                ? new Dictionary<string, string?>()
                : new Dictionary<string, string?>(standaloneValues));

        var copiedGroups = new ReadOnlyCollection<SearchProjectionGroupValueInstance>(
            groupValues is null
                ? []
                : [.. groupValues]);

        return Result<SearchProjectionSource>.Success(
            new SearchProjectionSource(
                documentId,
                documentTypeId,
                documentTypeVersionId,
                state,
                documentTypeCode,
                versionNumber,
                schemaBindingKey,
                copiedStandalone,
                copiedGroups));
    }
}
