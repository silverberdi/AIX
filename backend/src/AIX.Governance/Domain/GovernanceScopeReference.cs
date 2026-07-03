using AIX.SharedKernel.Primitives;

namespace AIX.Governance.Domain;

/// <summary>
/// Opaque governance-owned scope reference for document-type policy binding. Wraps a validated non-empty
/// trimmed string without coupling to Metadata document-type or other bounded-context identity types.
/// </summary>
public sealed class GovernanceScopeReference : ValueObject
{
    /// <summary>The trimmed opaque scope reference.</summary>
    public string Value { get; }

    private GovernanceScopeReference(string value) => Value = value;

    /// <summary>
    /// Creates a scope reference, rejecting null, empty, or whitespace-only input. Malformed input is
    /// reported as a failed <see cref="Result{T}"/> via <see cref="GovernanceErrors"/>.
    /// </summary>
    public static Result<GovernanceScopeReference> Create(string value)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            return Result<GovernanceScopeReference>.Failure(GovernanceErrors.ScopeReferenceRequired);
        }

        return Result<GovernanceScopeReference>.Success(new GovernanceScopeReference(value.Trim()));
    }

    protected override IEnumerable<object?> GetEqualityComponents()
    {
        yield return Value;
    }
}
