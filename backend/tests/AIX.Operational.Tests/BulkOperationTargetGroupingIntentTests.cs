using AIX.Operational.Domain;
using FluentAssertions;

namespace AIX.Operational.Tests;

public class BulkOperationTargetGroupingIntentTests
{
    [Theory]
    [InlineData("explicit-selection", "explicit-selection")]
    [InlineData("  EXPLICIT-SELECTION  ", "explicit-selection")]
    [InlineData("scope-match", "scope-match")]
    [InlineData("  Scope-Match  ", "scope-match")]
    [InlineData("queue-context", "queue-context")]
    [InlineData("  Queue-Context  ", "queue-context")]
    public void create_with_known_code_succeeds_with_normalized_output(string input, string expectedCode)
    {
        var result = BulkOperationTargetGroupingIntent.Create(input);

        result.IsSuccess.Should().BeTrue();
        result.Value!.Code.Should().Be(expectedCode);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void create_with_blank_value_fails_with_bulk_intent_target_grouping_required(string? value)
    {
        var result = BulkOperationTargetGroupingIntent.Create(value!);

        result.IsSuccess.Should().BeFalse();
        result.Value.Should().BeNull();
        result.Error.Should().Be(OperationalErrors.BulkIntentTargetGroupingRequired);
    }

    [Theory]
    [InlineData("unsupported-grouping")]
    [InlineData("queue-id")]
    [InlineData("unknown")]
    public void create_with_unknown_code_fails_with_bulk_intent_target_grouping_unsupported(string code)
    {
        var result = BulkOperationTargetGroupingIntent.Create(code);

        result.IsSuccess.Should().BeFalse();
        result.Value.Should().BeNull();
        result.Error.Should().Be(OperationalErrors.BulkIntentTargetGroupingUnsupported);
    }

    [Fact]
    public void well_known_instances_match_their_codes()
    {
        BulkOperationTargetGroupingIntent.ExplicitSelection.Code
            .Should().Be(BulkOperationTargetGroupingIntent.ExplicitSelectionCode);
        BulkOperationTargetGroupingIntent.ScopeMatch.Code
            .Should().Be(BulkOperationTargetGroupingIntent.ScopeMatchCode);
        BulkOperationTargetGroupingIntent.QueueContext.Code
            .Should().Be(BulkOperationTargetGroupingIntent.QueueContextCode);
    }

    [Fact]
    public void create_with_known_code_returns_well_known_instance()
    {
        BulkOperationTargetGroupingIntent.Create("explicit-selection").Value
            .Should().BeSameAs(BulkOperationTargetGroupingIntent.ExplicitSelection);
        BulkOperationTargetGroupingIntent.Create("scope-match").Value
            .Should().BeSameAs(BulkOperationTargetGroupingIntent.ScopeMatch);
        BulkOperationTargetGroupingIntent.Create("queue-context").Value
            .Should().BeSameAs(BulkOperationTargetGroupingIntent.QueueContext);
    }

    [Fact]
    public void equal_normalized_codes_are_equal()
    {
        var first = BulkOperationTargetGroupingIntent.Create("queue-context").Value!;
        var second = BulkOperationTargetGroupingIntent.Create("  QUEUE-CONTEXT  ").Value!;

        first.Should().Be(second);
    }
}
