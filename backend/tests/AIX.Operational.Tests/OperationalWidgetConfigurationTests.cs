using AIX.Operational.Domain;
using FluentAssertions;

namespace AIX.Operational.Tests;

public class OperationalWidgetConfigurationTests
{
    [Fact]
    public void create_with_non_whitespace_value_succeeds_with_trimmed_output()
    {
        var result = OperationalWidgetConfiguration.Create("  {\"filter\":\"open\"}  ");

        result.IsSuccess.Should().BeTrue();
        result.Value!.Value.Should().Be("{\"filter\":\"open\"}");
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void create_with_blank_value_fails_with_widget_configuration_required(string? value)
    {
        var result = OperationalWidgetConfiguration.Create(value!);

        result.IsSuccess.Should().BeFalse();
        result.Value.Should().BeNull();
        result.Error.Should().Be(OperationalErrors.WidgetConfigurationRequired);
    }

    [Fact]
    public void create_with_over_long_value_fails_with_widget_configuration_too_long()
    {
        var value = new string('c', OperationalWidgetConfiguration.MaxLength + 1);

        var result = OperationalWidgetConfiguration.Create(value);

        result.IsSuccess.Should().BeFalse();
        result.Value.Should().BeNull();
        result.Error.Should().Be(OperationalErrors.WidgetConfigurationTooLong);
    }

    [Fact]
    public void equal_normalized_values_are_equal()
    {
        var first = OperationalWidgetConfiguration.Create("payload").Value!;
        var second = OperationalWidgetConfiguration.Create("  payload  ").Value!;

        first.Should().Be(second);
    }
}
