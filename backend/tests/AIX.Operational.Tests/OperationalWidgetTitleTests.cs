using AIX.Operational.Domain;
using FluentAssertions;

namespace AIX.Operational.Tests;

public class OperationalWidgetTitleTests
{
    [Fact]
    public void create_with_non_whitespace_value_succeeds_with_trimmed_output()
    {
        var result = OperationalWidgetTitle.Create("  Open invoices  ");

        result.IsSuccess.Should().BeTrue();
        result.Value!.Value.Should().Be("Open invoices");
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void create_with_blank_value_fails_with_widget_title_required(string? value)
    {
        var result = OperationalWidgetTitle.Create(value!);

        result.IsSuccess.Should().BeFalse();
        result.Value.Should().BeNull();
        result.Error.Should().Be(OperationalErrors.WidgetTitleRequired);
    }

    [Fact]
    public void create_with_over_long_value_fails_with_widget_title_too_long()
    {
        var value = new string('t', OperationalWidgetTitle.MaxLength + 1);

        var result = OperationalWidgetTitle.Create(value);

        result.IsSuccess.Should().BeFalse();
        result.Value.Should().BeNull();
        result.Error.Should().Be(OperationalErrors.WidgetTitleTooLong);
    }

    [Fact]
    public void equal_normalized_values_are_equal()
    {
        var first = OperationalWidgetTitle.Create("Open invoices").Value!;
        var second = OperationalWidgetTitle.Create("  Open invoices  ").Value!;

        first.Should().Be(second);
    }
}
