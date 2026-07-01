using AIX.SharedKernel.Primitives;

namespace AIX.Governance.Domain;

/// <summary>
/// Pure domain model representing declarative retention policy definition details linked to a
/// retention-typed governance policy. Carries duration, trigger, storage tier intent, and capability
/// flags only — no execution, expiry computation, disposition, tier movement, or I/O.
/// </summary>
public sealed class RetentionPolicyDefinition : ValueObject
{
    /// <summary>The governance policy identity this definition extends.</summary>
    public GovernancePolicyId PolicyId { get; }

    /// <summary>The validated retention duration.</summary>
    public RetentionDuration Duration { get; }

    /// <summary>The lifecycle anchor for the retention period.</summary>
    public RetentionTrigger Trigger { get; }

    /// <summary>The declarative target storage tier.</summary>
    public StorageTierIntent StorageTierIntent { get; }

    /// <summary>Whether the policy intent requires immutability (declarative flag only).</summary>
    public bool IsImmutable { get; }

    /// <summary>Whether the policy intent is compatible with legal hold (declarative flag only).</summary>
    public bool IsLegalHoldCompatible { get; }

    private RetentionPolicyDefinition(
        GovernancePolicyId policyId,
        RetentionDuration duration,
        RetentionTrigger trigger,
        StorageTierIntent storageTierIntent,
        bool isImmutable,
        bool isLegalHoldCompatible)
    {
        PolicyId = policyId;
        Duration = duration;
        Trigger = trigger;
        StorageTierIntent = storageTierIntent;
        IsImmutable = isImmutable;
        IsLegalHoldCompatible = isLegalHoldCompatible;
    }

    /// <summary>
    /// Creates a retention policy definition from a governance policy, validating that the policy type is
    /// <see cref="GovernancePolicyType.Retention"/> and that trigger and storage tier intent are defined.
    /// </summary>
    public static Result<RetentionPolicyDefinition> Create(
        GovernancePolicy policy,
        RetentionDuration duration,
        RetentionTrigger trigger,
        StorageTierIntent storageTierIntent,
        bool isImmutable,
        bool isLegalHoldCompatible)
    {
        ArgumentNullException.ThrowIfNull(policy);
        ArgumentNullException.ThrowIfNull(duration);

        if (policy.Type != GovernancePolicyType.Retention)
        {
            return Result<RetentionPolicyDefinition>.Failure(GovernanceErrors.RetentionPolicyTypeMismatch);
        }

        var fieldValidation = ValidateRetentionFields(trigger, storageTierIntent);
        if (fieldValidation is not null)
        {
            return fieldValidation;
        }

        return Result<RetentionPolicyDefinition>.Success(
            new RetentionPolicyDefinition(
                policy.Id,
                duration,
                trigger,
                storageTierIntent,
                isImmutable,
                isLegalHoldCompatible));
    }

    /// <summary>
    /// Creates a retention policy definition from policy identity and type, validating structural
    /// invariants only — no registry existence check.
    /// </summary>
    public static Result<RetentionPolicyDefinition> Create(
        GovernancePolicyId policyId,
        GovernancePolicyType policyType,
        RetentionDuration duration,
        RetentionTrigger trigger,
        StorageTierIntent storageTierIntent,
        bool isImmutable,
        bool isLegalHoldCompatible)
    {
        ArgumentNullException.ThrowIfNull(policyId);
        ArgumentNullException.ThrowIfNull(duration);

        if (policyId.Value == Guid.Empty)
        {
            return Result<RetentionPolicyDefinition>.Failure(GovernanceErrors.PolicyIdRequired);
        }

        if (!Enum.IsDefined(policyType))
        {
            return Result<RetentionPolicyDefinition>.Failure(GovernanceErrors.PolicyTypeUnknown);
        }

        if (policyType != GovernancePolicyType.Retention)
        {
            return Result<RetentionPolicyDefinition>.Failure(GovernanceErrors.RetentionPolicyTypeMismatch);
        }

        var fieldValidation = ValidateRetentionFields(trigger, storageTierIntent);
        if (fieldValidation is not null)
        {
            return fieldValidation;
        }

        return Result<RetentionPolicyDefinition>.Success(
            new RetentionPolicyDefinition(
                policyId,
                duration,
                trigger,
                storageTierIntent,
                isImmutable,
                isLegalHoldCompatible));
    }

    private static Result<RetentionPolicyDefinition>? ValidateRetentionFields(
        RetentionTrigger trigger,
        StorageTierIntent storageTierIntent)
    {
        if (!Enum.IsDefined(trigger))
        {
            return Result<RetentionPolicyDefinition>.Failure(GovernanceErrors.RetentionTriggerUnknown);
        }

        if (!Enum.IsDefined(storageTierIntent))
        {
            return Result<RetentionPolicyDefinition>.Failure(GovernanceErrors.StorageTierIntentUnknown);
        }

        return null;
    }

    protected override IEnumerable<object?> GetEqualityComponents()
    {
        yield return PolicyId;
        yield return Duration;
        yield return Trigger;
        yield return StorageTierIntent;
        yield return IsImmutable;
        yield return IsLegalHoldCompatible;
    }
}
