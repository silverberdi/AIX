using AIX.SharedKernel.Primitives;

namespace AIX.Governance.Domain;

/// <summary>
/// Opaque governance-owned target reference for audit evidence. Wraps a validated non-empty trimmed string
/// without coupling to document, metadata, or other bounded-context identity types.
/// </summary>
public sealed class GovernanceAuditTargetReference : ValueObject
{
    /// <summary>The trimmed opaque target reference.</summary>
    public string Value { get; }

    private GovernanceAuditTargetReference(string value) => Value = value;

    /// <summary>
    /// Creates a target reference, rejecting null, empty, or whitespace-only input. Malformed input is
    /// reported as a failed <see cref="Result{T}"/> via <see cref="GovernanceErrors"/>.
    /// </summary>
    public static Result<GovernanceAuditTargetReference> Create(string value)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            return Result<GovernanceAuditTargetReference>.Failure(GovernanceErrors.AuditTargetReferenceRequired);
        }

        return Result<GovernanceAuditTargetReference>.Success(new GovernanceAuditTargetReference(value.Trim()));
    }

    protected override IEnumerable<object?> GetEqualityComponents()
    {
        yield return Value;
    }
}
