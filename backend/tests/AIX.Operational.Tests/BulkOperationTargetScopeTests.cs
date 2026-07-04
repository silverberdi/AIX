using AIX.Operational.Domain;
using FluentAssertions;

namespace AIX.Operational.Tests;

public class BulkOperationTargetScopeTests
{
    [Fact]
    public void create_with_valid_value_succeeds_with_trimmed_output()
    {
        var result = BulkOperationTargetScope.Create("  status:open  ");

        result.IsSuccess.Should().BeTrue();
        result.Value!.Value.Should().Be("status:open");
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void create_with_blank_value_fails_with_bulk_intent_target_scope_required(string? value)
    {
        var result = BulkOperationTargetScope.Create(value!);

        result.IsSuccess.Should().BeFalse();
        result.Value.Should().BeNull();
        result.Error.Should().Be(OperationalErrors.BulkIntentTargetScopeRequired);
    }

    [Fact]
    public void create_with_value_exceeding_max_length_fails_with_bulk_intent_target_scope_too_long()
    {
        var result = BulkOperationTargetScope.Create(new string('a', BulkOperationTargetScope.MaxLength + 1));

        result.IsSuccess.Should().BeFalse();
        result.Value.Should().BeNull();
        result.Error.Should().Be(OperationalErrors.BulkIntentTargetScopeTooLong);
    }

    [Fact]
    public void create_with_value_at_max_length_succeeds()
    {
        var value = new string('a', BulkOperationTargetScope.MaxLength);

        var result = BulkOperationTargetScope.Create(value);

        result.IsSuccess.Should().BeTrue();
        result.Value!.Value.Should().HaveLength(BulkOperationTargetScope.MaxLength);
    }

    [Fact]
    public void equal_values_are_equal()
    {
        var first = BulkOperationTargetScope.Create("scope-a").Value!;
        var second = BulkOperationTargetScope.Create("  scope-a  ").Value!;

        first.Should().Be(second);
    }
}
