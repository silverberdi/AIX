using System.Collections.ObjectModel;

namespace AIX.Search.Contracts;

/// <summary>
/// Passive, immutable projection describing the discoverable shape of a completed document.
/// Owns its own field shape using contract-level primitives; it does not embed or re-export
/// other bounded contexts' contract types and exposes no behavior, ports, query, or matching logic.
/// </summary>
public sealed class SearchDocument
{
    /// <summary>The document's stable identity.</summary>
    public Guid DocumentId { get; }

    /// <summary>The document type identity.</summary>
    public Guid DocumentTypeId { get; }

    /// <summary>Optional document type code descriptor.</summary>
    public string? DocumentTypeCode { get; }

    /// <summary>The bound document type version identity, making the projection version-aware.</summary>
    public Guid DocumentTypeVersionId { get; }

    /// <summary>Optional bound version number descriptor.</summary>
    public int? VersionNumber { get; }

    /// <summary>Optional stable schema binding key descriptor (e.g. <c>INV/v2</c>).</summary>
    public string? SchemaBindingKey { get; }

    /// <summary>The document's discoverable lifecycle state (e.g. <c>Completed</c>).</summary>
    public string State { get; }

    /// <summary>Indexed standalone keyword values keyed by keyword code.</summary>
    public IReadOnlyDictionary<string, string?> StandaloneValues { get; }

    /// <summary>Indexed grouped keyword values as repeatable group instances.</summary>
    public IReadOnlyList<SearchDocumentGroupValueInstance> GroupValues { get; }

    public SearchDocument(
        Guid documentId,
        Guid documentTypeId,
        Guid documentTypeVersionId,
        string state,
        string? documentTypeCode = null,
        int? versionNumber = null,
        string? schemaBindingKey = null,
        IReadOnlyDictionary<string, string?>? standaloneValues = null,
        IReadOnlyList<SearchDocumentGroupValueInstance>? groupValues = null)
    {
        DocumentId = documentId;
        DocumentTypeId = documentTypeId;
        DocumentTypeVersionId = documentTypeVersionId;
        State = state;
        DocumentTypeCode = documentTypeCode;
        VersionNumber = versionNumber;
        SchemaBindingKey = schemaBindingKey;
        StandaloneValues = new ReadOnlyDictionary<string, string?>(
            standaloneValues is null
                ? new Dictionary<string, string?>()
                : new Dictionary<string, string?>(standaloneValues));
        GroupValues = new ReadOnlyCollection<SearchDocumentGroupValueInstance>(
            groupValues is null
                ? []
                : [.. groupValues]);
    }
}
