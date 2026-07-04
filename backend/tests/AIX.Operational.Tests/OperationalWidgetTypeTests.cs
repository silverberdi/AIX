using AIX.Operational.Domain;
using FluentAssertions;

namespace AIX.Operational.Tests;

public class OperationalWidgetTypeTests
{
    [Theory]
    [InlineData("summary", "summary")]
    [InlineData("  SUMMARY  ", "summary")]
    [InlineData("list", "list")]
    [InlineData("  List  ", "list")]
    [InlineData("action-set", "action-set")]
    [InlineData("  ACTION-SET  ", "action-set")]
    public void create_with_known_code_succeeds_with_normalized_output(string input, string expectedCode)
    {
        var result = OperationalWidgetType.Create(input);

        result.IsSuccess.Should().BeTrue();
        result.Value!.Code.Should().Be(expectedCode);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void create_with_blank_value_fails_with_widget_type_required(string? value)
    {
        var result = OperationalWidgetType.Create(value!);

        result.IsSuccess.Should().BeFalse();
        result.Value.Should().BeNull();
        result.Error.Should().Be(OperationalErrors.WidgetTypeRequired);
    }

    [Theory]
    [InlineData("unsupported-type")]
    [InlineData("dashboard")]
    [InlineData("component")]
    [InlineData("unknown")]
    public void create_with_unknown_code_fails_with_widget_type_unsupported(string code)
    {
        var result = OperationalWidgetType.Create(code);

        result.IsSuccess.Should().BeFalse();
        result.Value.Should().BeNull();
        result.Error.Should().Be(OperationalErrors.WidgetTypeUnsupported);
    }

    [Fact]
    public void well_known_instances_match_their_codes()
    {
        OperationalWidgetType.Summary.Code.Should().Be(OperationalWidgetType.SummaryCode);
        OperationalWidgetType.List.Code.Should().Be(OperationalWidgetType.ListCode);
        OperationalWidgetType.ActionSet.Code.Should().Be(OperationalWidgetType.ActionSetCode);
    }

    [Fact]
    public void create_with_known_code_returns_well_known_instance()
    {
        OperationalWidgetType.Create("summary").Value.Should().BeSameAs(OperationalWidgetType.Summary);
        OperationalWidgetType.Create("list").Value.Should().BeSameAs(OperationalWidgetType.List);
        OperationalWidgetType.Create("action-set").Value.Should().BeSameAs(OperationalWidgetType.ActionSet);
    }

    [Fact]
    public void equal_normalized_codes_are_equal()
    {
        var first = OperationalWidgetType.Create("summary").Value!;
        var second = OperationalWidgetType.Create("  SUMMARY  ").Value!;

        first.Should().Be(second);
    }
}
