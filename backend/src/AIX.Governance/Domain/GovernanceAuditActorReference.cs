using AIX.SharedKernel.Primitives;

namespace AIX.Governance.Domain;

/// <summary>
/// Opaque governance-owned actor reference for audit evidence. Wraps a validated non-empty trimmed string
/// without coupling to security principal or other bounded-context identity types.
/// </summary>
public sealed class GovernanceAuditActorReference : ValueObject
{
    /// <summary>The trimmed opaque actor reference.</summary>
    public string Value { get; }

    private GovernanceAuditActorReference(string value) => Value = value;

    /// <summary>
    /// Creates an actor reference, rejecting null, empty, or whitespace-only input. Malformed input is
    /// reported as a failed <see cref="Result{T}"/> via <see cref="GovernanceErrors"/>.
    /// </summary>
    public static Result<GovernanceAuditActorReference> Create(string value)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            return Result<GovernanceAuditActorReference>.Failure(GovernanceErrors.AuditActorReferenceRequired);
        }

        return Result<GovernanceAuditActorReference>.Success(new GovernanceAuditActorReference(value.Trim()));
    }

    protected override IEnumerable<object?> GetEqualityComponents()
    {
        yield return Value;
    }
}
