using AIX.SharedKernel.Primitives;

namespace AIX.Governance.Domain;

/// <summary>
/// Optional governance-owned free-text details for audit evidence. Carries plain text without schema
/// validation when the wrapper is supplied; an empty trimmed string is permitted.
/// </summary>
public sealed class GovernanceAuditDetails : ValueObject
{
    /// <summary>The trimmed details text (may be empty when the wrapper is supplied).</summary>
    public string Value { get; }

    private GovernanceAuditDetails(string value) => Value = value;

    /// <summary>
    /// Creates audit details from the supplied text, trimming whitespace. No schema validation is applied;
    /// an empty result after trimming is permitted.
    /// </summary>
    public static Result<GovernanceAuditDetails> Create(string value)
    {
        return Result<GovernanceAuditDetails>.Success(new GovernanceAuditDetails(value.Trim()));
    }

    protected override IEnumerable<object?> GetEqualityComponents()
    {
        yield return Value;
    }
}
