using AIX.Governance.Domain;
using FluentAssertions;

namespace AIX.Governance.Tests;

public class GovernanceAuditActorReferenceTests
{
    [Fact]
    public void create_with_non_whitespace_value_succeeds_with_trimmed_output()
    {
        var result = GovernanceAuditActorReference.Create("  principal-42  ");

        result.IsSuccess.Should().BeTrue();
        result.Value!.Value.Should().Be("principal-42");
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void create_with_blank_value_fails_with_audit_actor_reference_required(string? value)
    {
        var result = GovernanceAuditActorReference.Create(value!);

        result.IsSuccess.Should().BeFalse();
        result.Value.Should().BeNull();
        result.Error.Should().Be(GovernanceErrors.AuditActorReferenceRequired);
    }
}
