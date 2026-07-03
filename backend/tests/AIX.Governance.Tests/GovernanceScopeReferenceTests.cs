using AIX.Governance.Domain;
using FluentAssertions;

namespace AIX.Governance.Tests;

public class GovernanceScopeReferenceTests
{
    [Fact]
    public void create_with_non_whitespace_value_succeeds_with_trimmed_output()
    {
        var result = GovernanceScopeReference.Create("  document-type-invoice  ");

        result.IsSuccess.Should().BeTrue();
        result.Value!.Value.Should().Be("document-type-invoice");
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void create_with_blank_value_fails_with_scope_reference_required(string? value)
    {
        var result = GovernanceScopeReference.Create(value!);

        result.IsSuccess.Should().BeFalse();
        result.Value.Should().BeNull();
        result.Error.Should().Be(GovernanceErrors.ScopeReferenceRequired);
    }
}
