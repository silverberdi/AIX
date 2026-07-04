using AIX.Operational.Domain;
using FluentAssertions;

namespace AIX.Operational.Tests;

public class OperationalWorkspacePurposeTests
{
    [Fact]
    public void create_with_non_whitespace_value_succeeds_with_trimmed_output()
    {
        var result = OperationalWorkspacePurpose.Create("  Review open invoices  ");

        result.IsSuccess.Should().BeTrue();
        result.Value!.Value.Should().Be("Review open invoices");
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void create_with_blank_value_fails_with_workspace_purpose_required(string? value)
    {
        var result = OperationalWorkspacePurpose.Create(value!);

        result.IsSuccess.Should().BeFalse();
        result.Value.Should().BeNull();
        result.Error.Should().Be(OperationalErrors.WorkspacePurposeRequired);
    }

    [Fact]
    public void create_with_over_long_value_fails_with_workspace_purpose_too_long()
    {
        var value = new string('p', OperationalWorkspacePurpose.MaxLength + 1);

        var result = OperationalWorkspacePurpose.Create(value);

        result.IsSuccess.Should().BeFalse();
        result.Value.Should().BeNull();
        result.Error.Should().Be(OperationalErrors.WorkspacePurposeTooLong);
    }

    [Fact]
    public void equal_normalized_values_are_equal()
    {
        var first = OperationalWorkspacePurpose.Create("Review open invoices").Value!;
        var second = OperationalWorkspacePurpose.Create("  Review open invoices  ").Value!;

        first.Should().Be(second);
    }
}
