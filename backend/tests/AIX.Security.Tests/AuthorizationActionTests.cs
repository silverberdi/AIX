using AIX.Security.Domain;
using FluentAssertions;

namespace AIX.Security.Tests;

public class AuthorizationActionTests
{
    [Fact]
    public void create_with_non_empty_code_succeeds_and_carries_it()
    {
        var result = AuthorizationAction.Create("read");

        result.IsSuccess.Should().BeTrue();
        result.Value!.Code.Should().Be("read");
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void create_with_null_empty_or_whitespace_code_fails_with_action_required(string? code)
    {
        var result = AuthorizationAction.Create(code!);

        result.IsSuccess.Should().BeFalse();
        result.Value.Should().BeNull();
        result.Error.Should().Be(SecurityErrors.AuthorizationActionRequired);
    }

    [Fact]
    public void create_trims_the_code()
    {
        var result = AuthorizationAction.Create("  write  ");

        result.IsSuccess.Should().BeTrue();
        result.Value!.Code.Should().Be("write");
    }

    [Fact]
    public void actions_with_the_same_code_are_equal_by_value()
    {
        var first = AuthorizationAction.Create("read").Value!;
        var second = AuthorizationAction.Create("read").Value!;

        first.Should().Be(second);
        first.GetHashCode().Should().Be(second.GetHashCode());
    }
}
