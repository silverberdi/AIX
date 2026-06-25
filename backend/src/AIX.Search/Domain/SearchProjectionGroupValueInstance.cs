using System.Collections.ObjectModel;

namespace AIX.Search.Domain;

/// <summary>
/// Immutable, Search-owned input element describing a single repeatable grouped-keyword instance
/// consumed by the projection builder. Mirrors the captured group-instance shape (group code,
/// optional instance key, keyword-code-keyed values) using contract-level primitives only, so a
/// (test-only or future) adapter can populate it without coupling Search to other bounded contexts.
/// Takes a defensive copy of the supplied values.
/// </summary>
public sealed record SearchProjectionGroupValueInstance
{
    /// <summary>The group code this instance belongs to.</summary>
    public string GroupCode { get; }

    /// <summary>Optional instance key distinguishing repeatable instances of the same group.</summary>
    public string? InstanceKey { get; }

    /// <summary>Keyword-code-keyed captured values for this instance (null values preserved).</summary>
    public IReadOnlyDictionary<string, string?> Values { get; }

    public SearchProjectionGroupValueInstance(
        string groupCode,
        string? instanceKey,
        IReadOnlyDictionary<string, string?>? values = null)
    {
        GroupCode = groupCode;
        InstanceKey = instanceKey;
        Values = new ReadOnlyDictionary<string, string?>(
            values is null
                ? new Dictionary<string, string?>()
                : new Dictionary<string, string?>(values));
    }
}
