using System.Collections.ObjectModel;

namespace AIX.Search.Contracts;

/// <summary>
/// Passive, immutable supporting DTO carrying a repeatable group instance of indexed keyword values
/// for a <see cref="SearchDocument"/>. Mirrors the captured group-instance shape (group code,
/// optional instance key, keyword-code-keyed values) without referencing other bounded contexts.
/// </summary>
public sealed record SearchDocumentGroupValueInstance
{
    public string GroupCode { get; }
    public string? InstanceKey { get; }
    public IReadOnlyDictionary<string, string?> Values { get; }

    public SearchDocumentGroupValueInstance(
        string groupCode,
        string? instanceKey,
        IReadOnlyDictionary<string, string?> values)
    {
        GroupCode = groupCode;
        InstanceKey = instanceKey;
        Values = new ReadOnlyDictionary<string, string?>(new Dictionary<string, string?>(values));
    }
}
