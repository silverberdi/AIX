using AIX.Governance.Domain;
using FluentAssertions;

namespace AIX.Governance.Tests;

public class GovernancePolicyTests
{
    [Fact]
    public void create_with_valid_input_succeeds_with_trimmed_code_and_name()
    {
        var id = GovernancePolicyId.New();

        var result = GovernancePolicy.Create(
            id,
            "  retention-default  ",
            "  Default Retention  ",
            GovernancePolicyType.Retention,
            GovernancePolicyState.Draft);

        result.IsSuccess.Should().BeTrue();
        result.Value!.Id.Should().Be(id);
        result.Value.Code.Should().Be("retention-default");
        result.Value.Name.Should().Be("Default Retention");
        result.Value.Type.Should().Be(GovernancePolicyType.Retention);
        result.Value.State.Should().Be(GovernancePolicyState.Draft);
    }

    [Fact]
    public void create_with_empty_identity_fails_with_policy_id_required()
    {
        var id = new GovernancePolicyId(Guid.Empty);

        var result = GovernancePolicy.Create(
            id,
            "code",
            "name",
            GovernancePolicyType.Retention,
            GovernancePolicyState.Draft);

        result.IsSuccess.Should().BeFalse();
        result.Value.Should().BeNull();
        result.Error.Should().Be(GovernanceErrors.PolicyIdRequired);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void create_with_blank_code_fails_with_policy_code_required(string? code)
    {
        var result = GovernancePolicy.Create(
            GovernancePolicyId.New(),
            code!,
            "name",
            GovernancePolicyType.Retention,
            GovernancePolicyState.Draft);

        result.IsSuccess.Should().BeFalse();
        result.Value.Should().BeNull();
        result.Error.Should().Be(GovernanceErrors.PolicyCodeRequired);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void create_with_blank_name_fails_with_policy_name_required(string? name)
    {
        var result = GovernancePolicy.Create(
            GovernancePolicyId.New(),
            "code",
            name!,
            GovernancePolicyType.Retention,
            GovernancePolicyState.Draft);

        result.IsSuccess.Should().BeFalse();
        result.Value.Should().BeNull();
        result.Error.Should().Be(GovernanceErrors.PolicyNameRequired);
    }

    [Fact]
    public void create_with_undefined_policy_type_fails_with_policy_type_unknown()
    {
        var undefinedType = (GovernancePolicyType)999;

        var result = GovernancePolicy.Create(
            GovernancePolicyId.New(),
            "code",
            "name",
            undefinedType,
            GovernancePolicyState.Draft);

        result.IsSuccess.Should().BeFalse();
        result.Value.Should().BeNull();
        result.Error.Should().Be(GovernanceErrors.PolicyTypeUnknown);
    }

    [Fact]
    public void create_with_undefined_policy_state_fails_with_policy_state_unknown()
    {
        var undefinedState = (GovernancePolicyState)999;

        var result = GovernancePolicy.Create(
            GovernancePolicyId.New(),
            "code",
            "name",
            GovernancePolicyType.Retention,
            undefinedState);

        result.IsSuccess.Should().BeFalse();
        result.Value.Should().BeNull();
        result.Error.Should().Be(GovernanceErrors.PolicyStateUnknown);
    }

    [Fact]
    public void create_with_null_identity_reference_throws()
    {
        var act = () => GovernancePolicy.Create(
            null!,
            "code",
            "name",
            GovernancePolicyType.Retention,
            GovernancePolicyState.Draft);

        act.Should().Throw<ArgumentNullException>();
    }

    [Fact]
    public void create_supports_retention_policy_type()
    {
        var result = GovernancePolicy.Create(
            GovernancePolicyId.New(),
            "retention",
            "Retention Policy",
            GovernancePolicyType.Retention,
            GovernancePolicyState.Active);

        result.IsSuccess.Should().BeTrue();
        result.Value!.Type.Should().Be(GovernancePolicyType.Retention);
    }

    [Theory]
    [InlineData(GovernancePolicyState.Draft)]
    [InlineData(GovernancePolicyState.Active)]
    [InlineData(GovernancePolicyState.Disabled)]
    [InlineData(GovernancePolicyState.Archived)]
    public void create_supports_each_lifecycle_state(GovernancePolicyState state)
    {
        var result = GovernancePolicy.Create(
            GovernancePolicyId.New(),
            "code",
            "name",
            GovernancePolicyType.Retention,
            state);

        result.IsSuccess.Should().BeTrue();
        result.Value!.State.Should().Be(state);
    }

    [Fact]
    public void create_does_not_enforce_code_uniqueness()
    {
        var first = GovernancePolicy.Create(
            GovernancePolicyId.New(),
            "shared-code",
            "First Policy",
            GovernancePolicyType.Retention,
            GovernancePolicyState.Draft);

        var second = GovernancePolicy.Create(
            GovernancePolicyId.New(),
            "shared-code",
            "Second Policy",
            GovernancePolicyType.Retention,
            GovernancePolicyState.Active);

        first.IsSuccess.Should().BeTrue();
        second.IsSuccess.Should().BeTrue();
        first.Value!.Id.Should().NotBe(second.Value!.Id);
        first.Value.Code.Should().Be(second.Value.Code);
    }
}
