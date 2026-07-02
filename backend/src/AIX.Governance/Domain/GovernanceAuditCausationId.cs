using AIX.SharedKernel.Primitives;

namespace AIX.Governance.Domain;

/// <summary>
/// Optional governance-owned causation identifier for audit evidence chaining.
/// </summary>
public sealed class GovernanceAuditCausationId : ValueObject
{
    /// <summary>The trimmed causation identifier.</summary>
    public string Value { get; }

    private GovernanceAuditCausationId(string value) => Value = value;

    /// <summary>
    /// Creates a causation identifier, rejecting null, empty, or whitespace-only input. Malformed input is
    /// reported as a failed <see cref="Result{T}"/> via <see cref="GovernanceErrors"/>.
    /// </summary>
    public static Result<GovernanceAuditCausationId> Create(string value)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            return Result<GovernanceAuditCausationId>.Failure(GovernanceErrors.AuditCausationIdRequired);
        }

        return Result<GovernanceAuditCausationId>.Success(new GovernanceAuditCausationId(value.Trim()));
    }

    protected override IEnumerable<object?> GetEqualityComponents()
    {
        yield return Value;
    }
}
