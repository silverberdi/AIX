using AIX.Governance.Domain;
using FluentAssertions;

namespace AIX.Governance.Tests;

public class GovernanceAuditTargetReferenceTests
{
    [Fact]
    public void create_with_non_whitespace_value_succeeds_with_trimmed_output()
    {
        var result = GovernanceAuditTargetReference.Create("  policy:retention-default  ");

        result.IsSuccess.Should().BeTrue();
        result.Value!.Value.Should().Be("policy:retention-default");
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void create_with_blank_value_fails_with_audit_target_reference_required(string? value)
    {
        var result = GovernanceAuditTargetReference.Create(value!);

        result.IsSuccess.Should().BeFalse();
        result.Value.Should().BeNull();
        result.Error.Should().Be(GovernanceErrors.AuditTargetReferenceRequired);
    }
}
