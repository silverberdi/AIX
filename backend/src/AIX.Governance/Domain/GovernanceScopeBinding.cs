using AIX.SharedKernel.Primitives;

namespace AIX.Governance.Domain;

/// <summary>
/// Pure domain model representing a declarative association between a governance policy and an opaque
/// document-type scope reference. Carries binding identity, policy identity, and scope reference only;
/// it performs no execution, resolution, persistence, audit emission, or I/O.
/// </summary>
public sealed class GovernanceScopeBinding : Entity<GovernanceScopeBindingId>
{
    /// <summary>The governance policy identity this binding associates.</summary>
    public GovernancePolicyId PolicyId { get; }

    /// <summary>The opaque document-type scope reference.</summary>
    public GovernanceScopeReference ScopeReference { get; }

    private GovernanceScopeBinding(
        GovernanceScopeBindingId id,
        GovernancePolicyId policyId,
        GovernanceScopeReference scopeReference)
    {
        Id = id;
        PolicyId = policyId;
        ScopeReference = scopeReference;
    }

    /// <summary>
    /// Creates a governance scope binding, validating structural invariants only: non-empty binding and
    /// policy identities and a well-formed scope reference. Malformed input is reported as a failed
    /// <see cref="Result{T}"/>; genuinely null identity references are programming errors and throw.
    /// </summary>
    public static Result<GovernanceScopeBinding> Create(
        GovernanceScopeBindingId bindingId,
        GovernancePolicyId policyId,
        string scopeReference)
    {
        ArgumentNullException.ThrowIfNull(bindingId);
        ArgumentNullException.ThrowIfNull(policyId);

        if (bindingId.Value == Guid.Empty)
        {
            return Result<GovernanceScopeBinding>.Failure(GovernanceErrors.ScopeBindingIdRequired);
        }

        if (policyId.Value == Guid.Empty)
        {
            return Result<GovernanceScopeBinding>.Failure(GovernanceErrors.PolicyIdRequired);
        }

        var scopeResult = GovernanceScopeReference.Create(scopeReference);
        if (!scopeResult.IsSuccess)
        {
            return Result<GovernanceScopeBinding>.Failure(scopeResult.Error!.Value);
        }

        return Result<GovernanceScopeBinding>.Success(
            new GovernanceScopeBinding(bindingId, policyId, scopeResult.Value!));
    }
}
