using AIX.Operational.Domain;
using FluentAssertions;

namespace AIX.Operational.Tests;

public class BulkOperationReasonTests
{
    [Fact]
    public void create_with_valid_value_succeeds_with_trimmed_output()
    {
        var result = BulkOperationReason.Create("  Quarterly cleanup  ");

        result.IsSuccess.Should().BeTrue();
        result.Value!.Value.Should().Be("Quarterly cleanup");
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void create_with_blank_value_fails_with_bulk_intent_reason_required(string? value)
    {
        var result = BulkOperationReason.Create(value!);

        result.IsSuccess.Should().BeFalse();
        result.Value.Should().BeNull();
        result.Error.Should().Be(OperationalErrors.BulkIntentReasonRequired);
    }

    [Fact]
    public void create_with_value_exceeding_max_length_fails_with_bulk_intent_reason_too_long()
    {
        var result = BulkOperationReason.Create(new string('a', BulkOperationReason.MaxLength + 1));

        result.IsSuccess.Should().BeFalse();
        result.Value.Should().BeNull();
        result.Error.Should().Be(OperationalErrors.BulkIntentReasonTooLong);
    }

    [Fact]
    public void create_with_value_at_max_length_succeeds()
    {
        var value = new string('a', BulkOperationReason.MaxLength);

        var result = BulkOperationReason.Create(value);

        result.IsSuccess.Should().BeTrue();
        result.Value!.Value.Should().HaveLength(BulkOperationReason.MaxLength);
    }

    [Fact]
    public void equal_values_are_equal()
    {
        var first = BulkOperationReason.Create("End of quarter").Value!;
        var second = BulkOperationReason.Create("  End of quarter  ").Value!;

        first.Should().Be(second);
    }
}
