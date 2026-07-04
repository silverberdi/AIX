using AIX.Operational.Domain;
using FluentAssertions;

namespace AIX.Operational.Tests;

public class OperationalWorkspaceScopeTests
{
    [Fact]
    public void create_with_non_whitespace_value_succeeds_with_trimmed_output()
    {
        var result = OperationalWorkspaceScope.Create("  tenant-a/workspace-b  ");

        result.IsSuccess.Should().BeTrue();
        result.Value!.Value.Should().Be("tenant-a/workspace-b");
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void create_with_blank_value_fails_with_workspace_scope_required(string? value)
    {
        var result = OperationalWorkspaceScope.Create(value!);

        result.IsSuccess.Should().BeFalse();
        result.Value.Should().BeNull();
        result.Error.Should().Be(OperationalErrors.WorkspaceScopeRequired);
    }

    [Fact]
    public void create_with_over_long_value_fails_with_workspace_scope_too_long()
    {
        var value = new string('s', OperationalWorkspaceScope.MaxLength + 1);

        var result = OperationalWorkspaceScope.Create(value);

        result.IsSuccess.Should().BeFalse();
        result.Value.Should().BeNull();
        result.Error.Should().Be(OperationalErrors.WorkspaceScopeTooLong);
    }

    [Fact]
    public void equal_normalized_values_are_equal()
    {
        var first = OperationalWorkspaceScope.Create("tenant-a/workspace-b").Value!;
        var second = OperationalWorkspaceScope.Create("  tenant-a/workspace-b  ").Value!;

        first.Should().Be(second);
    }
}
