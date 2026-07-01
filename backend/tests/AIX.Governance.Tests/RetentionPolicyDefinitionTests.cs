using AIX.Governance.Domain;
using FluentAssertions;

namespace AIX.Governance.Tests;

public class RetentionPolicyDefinitionTests
{
    private static RetentionDuration ValidDuration() =>
        RetentionDuration.Create(90).Value!;

    private static GovernancePolicy ValidRetentionPolicy() =>
        GovernancePolicy.Create(
            GovernancePolicyId.New(),
            "retention-default",
            "Default Retention",
            GovernancePolicyType.Retention,
            GovernancePolicyState.Active).Value!;

    private static GovernancePolicy NonRetentionPolicy() =>
        GovernancePolicy.Create(
            GovernancePolicyId.New(),
            "immutability-default",
            "Default Immutability",
            GovernancePolicyType.Immutability,
            GovernancePolicyState.Active).Value!;

    [Fact]
    public void create_from_valid_retention_policy_succeeds()
    {
        var policy = ValidRetentionPolicy();
        var duration = ValidDuration();

        var result = RetentionPolicyDefinition.Create(
            policy,
            duration,
            RetentionTrigger.Creation,
            StorageTierIntent.Hot,
            isImmutable: true,
            isLegalHoldCompatible: false);

        result.IsSuccess.Should().BeTrue();
        result.Value!.PolicyId.Should().Be(policy.Id);
        result.Value.Duration.Should().Be(duration);
        result.Value.Trigger.Should().Be(RetentionTrigger.Creation);
        result.Value.StorageTierIntent.Should().Be(StorageTierIntent.Hot);
        result.Value.IsImmutable.Should().BeTrue();
        result.Value.IsLegalHoldCompatible.Should().BeFalse();
    }

    [Theory]
    [InlineData(StorageTierIntent.Hot)]
    [InlineData(StorageTierIntent.Cool)]
    [InlineData(StorageTierIntent.Cold)]
    [InlineData(StorageTierIntent.Archive)]
    public void create_from_policy_id_and_retention_type_succeeds_for_each_tier_intent(
        StorageTierIntent storageTierIntent)
    {
        var policyId = GovernancePolicyId.New();
        var duration = ValidDuration();

        var result = RetentionPolicyDefinition.Create(
            policyId,
            GovernancePolicyType.Retention,
            duration,
            RetentionTrigger.Completion,
            storageTierIntent,
            isImmutable: false,
            isLegalHoldCompatible: true);

        result.IsSuccess.Should().BeTrue();
        result.Value!.PolicyId.Should().Be(policyId);
        result.Value.StorageTierIntent.Should().Be(storageTierIntent);
    }

    [Theory]
    [InlineData(true, true)]
    [InlineData(true, false)]
    [InlineData(false, true)]
    [InlineData(false, false)]
    public void create_stores_immutability_and_legal_hold_flags_as_supplied(
        bool isImmutable,
        bool isLegalHoldCompatible)
    {
        var policy = ValidRetentionPolicy();

        var result = RetentionPolicyDefinition.Create(
            policy,
            ValidDuration(),
            RetentionTrigger.LastModification,
            StorageTierIntent.Cold,
            isImmutable,
            isLegalHoldCompatible);

        result.IsSuccess.Should().BeTrue();
        result.Value!.IsImmutable.Should().Be(isImmutable);
        result.Value.IsLegalHoldCompatible.Should().Be(isLegalHoldCompatible);
    }

    [Fact]
    public void create_from_non_retention_policy_fails_with_retention_policy_type_mismatch()
    {
        var result = RetentionPolicyDefinition.Create(
            NonRetentionPolicy(),
            ValidDuration(),
            RetentionTrigger.Creation,
            StorageTierIntent.Hot,
            isImmutable: false,
            isLegalHoldCompatible: false);

        result.IsSuccess.Should().BeFalse();
        result.Value.Should().BeNull();
        result.Error.Should().Be(GovernanceErrors.RetentionPolicyTypeMismatch);
    }

    [Fact]
    public void create_from_non_retention_policy_type_fails_with_retention_policy_type_mismatch()
    {
        var result = RetentionPolicyDefinition.Create(
            GovernancePolicyId.New(),
            GovernancePolicyType.Immutability,
            ValidDuration(),
            RetentionTrigger.Creation,
            StorageTierIntent.Hot,
            isImmutable: false,
            isLegalHoldCompatible: false);

        result.IsSuccess.Should().BeFalse();
        result.Value.Should().BeNull();
        result.Error.Should().Be(GovernanceErrors.RetentionPolicyTypeMismatch);
    }

    [Fact]
    public void create_with_undefined_policy_type_fails_with_policy_type_unknown()
    {
        var undefinedPolicyType = (GovernancePolicyType)999;

        var result = RetentionPolicyDefinition.Create(
            GovernancePolicyId.New(),
            undefinedPolicyType,
            ValidDuration(),
            RetentionTrigger.Creation,
            StorageTierIntent.Hot,
            isImmutable: false,
            isLegalHoldCompatible: false);

        result.IsSuccess.Should().BeFalse();
        result.Value.Should().BeNull();
        result.Error.Should().Be(GovernanceErrors.PolicyTypeUnknown);
    }

    [Fact]
    public void create_with_empty_policy_id_fails_with_policy_id_required()
    {
        var result = RetentionPolicyDefinition.Create(
            new GovernancePolicyId(Guid.Empty),
            GovernancePolicyType.Retention,
            ValidDuration(),
            RetentionTrigger.Creation,
            StorageTierIntent.Hot,
            isImmutable: false,
            isLegalHoldCompatible: false);

        result.IsSuccess.Should().BeFalse();
        result.Value.Should().BeNull();
        result.Error.Should().Be(GovernanceErrors.PolicyIdRequired);
    }

    [Fact]
    public void create_with_undefined_trigger_fails_with_retention_trigger_unknown()
    {
        var undefinedTrigger = (RetentionTrigger)999;

        var result = RetentionPolicyDefinition.Create(
            ValidRetentionPolicy(),
            ValidDuration(),
            undefinedTrigger,
            StorageTierIntent.Hot,
            isImmutable: false,
            isLegalHoldCompatible: false);

        result.IsSuccess.Should().BeFalse();
        result.Value.Should().BeNull();
        result.Error.Should().Be(GovernanceErrors.RetentionTriggerUnknown);
    }

    [Fact]
    public void create_with_undefined_storage_tier_intent_fails_with_storage_tier_intent_unknown()
    {
        var undefinedTier = (StorageTierIntent)999;

        var result = RetentionPolicyDefinition.Create(
            ValidRetentionPolicy(),
            ValidDuration(),
            RetentionTrigger.Creation,
            undefinedTier,
            isImmutable: false,
            isLegalHoldCompatible: false);

        result.IsSuccess.Should().BeFalse();
        result.Value.Should().BeNull();
        result.Error.Should().Be(GovernanceErrors.StorageTierIntentUnknown);
    }

    [Fact]
    public void create_with_null_policy_reference_throws()
    {
        var act = () => RetentionPolicyDefinition.Create(
            null!,
            ValidDuration(),
            RetentionTrigger.Creation,
            StorageTierIntent.Hot,
            isImmutable: false,
            isLegalHoldCompatible: false);

        act.Should().Throw<ArgumentNullException>();
    }
}
