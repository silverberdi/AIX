using AIX.Operational.Domain;
using FluentAssertions;

namespace AIX.Operational.Tests;

public class OperationalQueueScopeTests
{
    [Fact]
    public void create_with_non_whitespace_value_succeeds_with_trimmed_output()
    {
        var result = OperationalQueueScope.Create("  status:open AND assignee:me  ");

        result.IsSuccess.Should().BeTrue();
        result.Value!.Value.Should().Be("status:open AND assignee:me");
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void create_with_blank_value_fails_with_queue_scope_required(string? value)
    {
        var result = OperationalQueueScope.Create(value!);

        result.IsSuccess.Should().BeFalse();
        result.Value.Should().BeNull();
        result.Error.Should().Be(OperationalErrors.QueueScopeRequired);
    }

    [Fact]
    public void create_with_over_long_value_fails_with_queue_scope_too_long()
    {
        var value = new string('s', OperationalQueueScope.MaxLength + 1);

        var result = OperationalQueueScope.Create(value);

        result.IsSuccess.Should().BeFalse();
        result.Value.Should().BeNull();
        result.Error.Should().Be(OperationalErrors.QueueScopeTooLong);
    }

    [Fact]
    public void equal_normalized_values_are_equal()
    {
        var first = OperationalQueueScope.Create("status:open").Value!;
        var second = OperationalQueueScope.Create("  status:open  ").Value!;

        first.Should().Be(second);
    }
}
