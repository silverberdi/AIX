using AIX.Governance.Domain;

namespace AIX.Governance.Application;

/// <summary>
/// Application-layer seam for resolving applicable governance policy identities for a scope reference.
/// Returns policy identities only — not full <see cref="GovernancePolicy"/> aggregates — and performs no
/// policy execution, retention evaluation, binding lookup, or persistence.
/// </summary>
public interface IGovernancePolicyResolver
{
    /// <summary>
    /// Resolves applicable policy identities for <paramref name="scopeReference"/>. A genuinely null
    /// <paramref name="scopeReference"/> is a programming error.
    /// </summary>
    IReadOnlyCollection<GovernancePolicyId> Resolve(GovernanceScopeReference scopeReference);
}
