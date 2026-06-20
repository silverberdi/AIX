using AIX.SharedKernel.Primitives;

namespace AIX.Search.Domain;

/// <summary>
/// Filters discoverable documents by a grouped keyword value: a group code, a keyword code, and its expected value.
/// Shape-compatible with <c>SearchDocument.GroupValues[*].Values[keywordCode]</c> using contract-level primitives.
/// </summary>
public sealed class GroupedKeywordCriterion : ISearchCriterion, IEquatable<GroupedKeywordCriterion>
{
    /// <summary>The non-empty group code being constrained.</summary>
    public string GroupCode { get; }

    /// <summary>The non-empty keyword code being constrained within the group.</summary>
    public string KeywordCode { get; }

    /// <summary>The expected value for the grouped keyword (a null expected value is a legitimate filter target).</summary>
    public string? ExpectedValue { get; }

    private GroupedKeywordCriterion(string groupCode, string keywordCode, string? expectedValue)
    {
        GroupCode = groupCode;
        KeywordCode = keywordCode;
        ExpectedValue = expectedValue;
    }

    public static Result<GroupedKeywordCriterion> Create(string groupCode, string keywordCode, string? expectedValue)
    {
        if (string.IsNullOrWhiteSpace(groupCode))
        {
            return Result<GroupedKeywordCriterion>.Failure(SearchCriteriaErrors.GroupCodeRequired);
        }

        if (string.IsNullOrWhiteSpace(keywordCode))
        {
            return Result<GroupedKeywordCriterion>.Failure(SearchCriteriaErrors.KeywordCodeRequired);
        }

        return Result<GroupedKeywordCriterion>.Success(
            new GroupedKeywordCriterion(groupCode, keywordCode, expectedValue));
    }

    public bool Equals(GroupedKeywordCriterion? other) =>
        other is not null
        && string.Equals(GroupCode, other.GroupCode, StringComparison.Ordinal)
        && string.Equals(KeywordCode, other.KeywordCode, StringComparison.Ordinal)
        && string.Equals(ExpectedValue, other.ExpectedValue, StringComparison.Ordinal);

    public override bool Equals(object? obj) => Equals(obj as GroupedKeywordCriterion);

    public override int GetHashCode() =>
        HashCode.Combine(
            StringComparer.Ordinal.GetHashCode(GroupCode),
            StringComparer.Ordinal.GetHashCode(KeywordCode),
            ExpectedValue is null ? 0 : StringComparer.Ordinal.GetHashCode(ExpectedValue));
}
