using AIX.SharedKernel.Primitives;

namespace AIX.Governance.Domain;

/// <summary>
/// Pure domain model representing a declarative governance policy definition — a typed, named,
/// lifecycle-state-bearing registry entry. It carries validated identity, code, name, type, and state only;
/// it performs no execution, evaluation, assignment, persistence, resolution, or I/O.
/// </summary>
public sealed class GovernancePolicy : Entity<GovernancePolicyId>
{
    /// <summary>The stable, trimmed policy code.</summary>
    public string Code { get; private set; }

    /// <summary>The trimmed human-readable policy name.</summary>
    public string Name { get; private set; }

    /// <summary>The canon-aligned policy type.</summary>
    public GovernancePolicyType Type { get; private set; }

    /// <summary>The lifecycle state supplied explicitly at construction.</summary>
    public GovernancePolicyState State { get; private set; }

    private GovernancePolicy(
        GovernancePolicyId id,
        string code,
        string name,
        GovernancePolicyType type,
        GovernancePolicyState state)
    {
        Id = id;
        Code = code;
        Name = name;
        Type = type;
        State = state;
    }

    /// <summary>
    /// Creates a governance policy, validating structural invariants only: a non-empty identity, meaningful
    /// code and name, and defined type/state. Malformed input is reported as a failed <see cref="Result{T}"/>;
    /// a genuinely null identity reference is a programming error and throws.
    /// </summary>
    public static Result<GovernancePolicy> Create(
        GovernancePolicyId id,
        string code,
        string name,
        GovernancePolicyType type,
        GovernancePolicyState state)
    {
        ArgumentNullException.ThrowIfNull(id);

        if (id.Value == Guid.Empty)
        {
            return Result<GovernancePolicy>.Failure(GovernanceErrors.PolicyIdRequired);
        }

        if (string.IsNullOrWhiteSpace(code))
        {
            return Result<GovernancePolicy>.Failure(GovernanceErrors.PolicyCodeRequired);
        }

        if (string.IsNullOrWhiteSpace(name))
        {
            return Result<GovernancePolicy>.Failure(GovernanceErrors.PolicyNameRequired);
        }

        if (!Enum.IsDefined(type))
        {
            return Result<GovernancePolicy>.Failure(GovernanceErrors.PolicyTypeUnknown);
        }

        if (!Enum.IsDefined(state))
        {
            return Result<GovernancePolicy>.Failure(GovernanceErrors.PolicyStateUnknown);
        }

        return Result<GovernancePolicy>.Success(
            new GovernancePolicy(id, code.Trim(), name.Trim(), type, state));
    }
}
