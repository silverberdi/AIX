using AIX.SharedKernel.Primitives;

namespace AIX.Search.Domain;

/// <summary>
/// Filters discoverable documents by a standalone keyword value: a keyword code and its expected value.
/// Shape-compatible with <c>SearchDocument.StandaloneValues[keywordCode]</c> using contract-level primitives.
/// </summary>
public sealed class StandaloneKeywordCriterion : ISearchCriterion, IEquatable<StandaloneKeywordCriterion>
{
    /// <summary>The non-empty keyword code being constrained.</summary>
    public string KeywordCode { get; }

    /// <summary>The expected value for the keyword (a null expected value is a legitimate filter target).</summary>
    public string? ExpectedValue { get; }

    private StandaloneKeywordCriterion(string keywordCode, string? expectedValue)
    {
        KeywordCode = keywordCode;
        ExpectedValue = expectedValue;
    }

    public static Result<StandaloneKeywordCriterion> Create(string keywordCode, string? expectedValue)
    {
        if (string.IsNullOrWhiteSpace(keywordCode))
        {
            return Result<StandaloneKeywordCriterion>.Failure(SearchCriteriaErrors.KeywordCodeRequired);
        }

        return Result<StandaloneKeywordCriterion>.Success(
            new StandaloneKeywordCriterion(keywordCode, expectedValue));
    }

    public bool Equals(StandaloneKeywordCriterion? other) =>
        other is not null
        && string.Equals(KeywordCode, other.KeywordCode, StringComparison.Ordinal)
        && string.Equals(ExpectedValue, other.ExpectedValue, StringComparison.Ordinal);

    public override bool Equals(object? obj) => Equals(obj as StandaloneKeywordCriterion);

    public override int GetHashCode() =>
        HashCode.Combine(
            StringComparer.Ordinal.GetHashCode(KeywordCode),
            ExpectedValue is null ? 0 : StringComparer.Ordinal.GetHashCode(ExpectedValue));
}
