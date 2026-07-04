using AIX.Operational.Domain;
using FluentAssertions;

namespace AIX.Operational.Tests;

public class OperationalQueueNameTests
{
    [Fact]
    public void create_with_non_whitespace_value_succeeds_with_trimmed_output()
    {
        var result = OperationalQueueName.Create("  Invoice queue  ");

        result.IsSuccess.Should().BeTrue();
        result.Value!.Value.Should().Be("Invoice queue");
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void create_with_blank_value_fails_with_queue_name_required(string? value)
    {
        var result = OperationalQueueName.Create(value!);

        result.IsSuccess.Should().BeFalse();
        result.Value.Should().BeNull();
        result.Error.Should().Be(OperationalErrors.QueueNameRequired);
    }

    [Fact]
    public void create_with_over_long_value_fails_with_queue_name_too_long()
    {
        var value = new string('n', OperationalQueueName.MaxLength + 1);

        var result = OperationalQueueName.Create(value);

        result.IsSuccess.Should().BeFalse();
        result.Value.Should().BeNull();
        result.Error.Should().Be(OperationalErrors.QueueNameTooLong);
    }

    [Fact]
    public void equal_normalized_values_are_equal()
    {
        var first = OperationalQueueName.Create("Invoice queue").Value!;
        var second = OperationalQueueName.Create("  Invoice queue  ").Value!;

        first.Should().Be(second);
    }
}
