using AIX.Operational.Domain;
using FluentAssertions;

namespace AIX.Operational.Tests;

public class BulkOperationSafetyIntentTests
{
    [Theory]
    [InlineData(1, false, false)]
    [InlineData(1, true, false)]
    [InlineData(1, false, true)]
    [InlineData(1, true, true)]
    [InlineData(100, true, true)]
    public void create_with_positive_max_target_count_succeeds(
        int maxTargetCount,
        bool requiresConfirmation,
        bool requiresPreview)
    {
        var result = BulkOperationSafetyIntent.Create(maxTargetCount, requiresConfirmation, requiresPreview);

        result.IsSuccess.Should().BeTrue();
        result.Value!.MaxTargetCount.Should().Be(maxTargetCount);
        result.Value.RequiresConfirmation.Should().Be(requiresConfirmation);
        result.Value.RequiresPreview.Should().Be(requiresPreview);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    [InlineData(int.MinValue)]
    public void create_with_non_positive_max_target_count_fails_with_bulk_intent_safety_max_target_count_invalid(
        int maxTargetCount)
    {
        var result = BulkOperationSafetyIntent.Create(maxTargetCount, false, false);

        result.IsSuccess.Should().BeFalse();
        result.Value.Should().BeNull();
        result.Error.Should().Be(OperationalErrors.BulkIntentSafetyMaxTargetCountInvalid);
    }

    [Fact]
    public void equal_components_are_equal()
    {
        var first = BulkOperationSafetyIntent.Create(10, true, false).Value!;
        var second = BulkOperationSafetyIntent.Create(10, true, false).Value!;

        first.Should().Be(second);
    }

    [Fact]
    public void different_components_are_not_equal()
    {
        var first = BulkOperationSafetyIntent.Create(10, true, false).Value!;
        var second = BulkOperationSafetyIntent.Create(10, false, false).Value!;

        first.Should().NotBe(second);
    }
}
