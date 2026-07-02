using AIX.SharedKernel.Primitives;

namespace AIX.Governance.Domain;

/// <summary>
/// Optional governance-owned correlation identifier for audit evidence chaining.
/// </summary>
public sealed class GovernanceAuditCorrelationId : ValueObject
{
    /// <summary>The trimmed correlation identifier.</summary>
    public string Value { get; }

    private GovernanceAuditCorrelationId(string value) => Value = value;

    /// <summary>
    /// Creates a correlation identifier, rejecting null, empty, or whitespace-only input. Malformed input is
    /// reported as a failed <see cref="Result{T}"/> via <see cref="GovernanceErrors"/>.
    /// </summary>
    public static Result<GovernanceAuditCorrelationId> Create(string value)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            return Result<GovernanceAuditCorrelationId>.Failure(GovernanceErrors.AuditCorrelationIdRequired);
        }

        return Result<GovernanceAuditCorrelationId>.Success(new GovernanceAuditCorrelationId(value.Trim()));
    }

    protected override IEnumerable<object?> GetEqualityComponents()
    {
        yield return Value;
    }
}
