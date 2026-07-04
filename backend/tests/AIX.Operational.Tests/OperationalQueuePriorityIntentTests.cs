using AIX.Operational.Domain;
using FluentAssertions;

namespace AIX.Operational.Tests;

public class OperationalQueuePriorityIntentTests
{
    [Theory]
    [InlineData(1)]
    [InlineData(2)]
    [InlineData(100)]
    public void create_with_positive_rank_succeeds(int rank)
    {
        var result = OperationalQueuePriorityIntent.Create(rank);

        result.IsSuccess.Should().BeTrue();
        result.Value!.Rank.Should().Be(rank);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    [InlineData(int.MinValue)]
    public void create_with_non_positive_rank_fails_with_queue_priority_intent_invalid(int rank)
    {
        var result = OperationalQueuePriorityIntent.Create(rank);

        result.IsSuccess.Should().BeFalse();
        result.Value.Should().BeNull();
        result.Error.Should().Be(OperationalErrors.QueuePriorityIntentInvalid);
    }

    [Fact]
    public void equal_ranks_are_equal()
    {
        var first = OperationalQueuePriorityIntent.Create(1).Value!;
        var second = OperationalQueuePriorityIntent.Create(1).Value!;

        first.Should().Be(second);
    }

    [Fact]
    public void lower_rank_expresses_higher_operational_intent_priority()
    {
        var highest = OperationalQueuePriorityIntent.Create(1).Value!;
        var lower = OperationalQueuePriorityIntent.Create(2).Value!;

        highest.Rank.Should().BeLessThan(lower.Rank);
    }
}
