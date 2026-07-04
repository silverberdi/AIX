using AIX.Operational.Domain;
using FluentAssertions;

namespace AIX.Operational.Tests;

public class OperationalWorkspaceNameTests
{
    [Fact]
    public void create_with_non_whitespace_value_succeeds_with_trimmed_output()
    {
        var result = OperationalWorkspaceName.Create("  Invoice queue  ");

        result.IsSuccess.Should().BeTrue();
        result.Value!.Value.Should().Be("Invoice queue");
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void create_with_blank_value_fails_with_workspace_name_required(string? value)
    {
        var result = OperationalWorkspaceName.Create(value!);

        result.IsSuccess.Should().BeFalse();
        result.Value.Should().BeNull();
        result.Error.Should().Be(OperationalErrors.WorkspaceNameRequired);
    }

    [Fact]
    public void create_with_over_long_value_fails_with_workspace_name_too_long()
    {
        var value = new string('n', OperationalWorkspaceName.MaxLength + 1);

        var result = OperationalWorkspaceName.Create(value);

        result.IsSuccess.Should().BeFalse();
        result.Value.Should().BeNull();
        result.Error.Should().Be(OperationalErrors.WorkspaceNameTooLong);
    }

    [Fact]
    public void equal_normalized_values_are_equal()
    {
        var first = OperationalWorkspaceName.Create("Invoice queue").Value!;
        var second = OperationalWorkspaceName.Create("  Invoice queue  ").Value!;

        first.Should().Be(second);
    }
}
