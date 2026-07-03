using AIX.Governance.Domain;

namespace AIX.Governance.Application;

/// <summary>
/// Pure, stateless default for the policy-resolver seam: returns an empty collection for every scope.
/// Performs no I/O, binding lookup, policy execution, or retention evaluation.
/// </summary>
public sealed class EmptyGovernancePolicyResolver : IGovernancePolicyResolver
{
    /// <inheritdoc />
    public IReadOnlyCollection<GovernancePolicyId> Resolve(GovernanceScopeReference scopeReference)
    {
        ArgumentNullException.ThrowIfNull(scopeReference);

        return Array.Empty<GovernancePolicyId>();
    }
}
