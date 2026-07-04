using AIX.Operational.Domain;
using FluentAssertions;

namespace AIX.Operational.Tests;

public class BulkOperationKindTests
{
    [Theory]
    [InlineData("assign", "assign")]
    [InlineData("  ASSIGN  ", "assign")]
    [InlineData("classify", "classify")]
    [InlineData("  Classify  ", "classify")]
    [InlineData("tag", "tag")]
    [InlineData("  TAG  ", "tag")]
    [InlineData("annotate", "annotate")]
    [InlineData("  Annotate  ", "annotate")]
    public void create_with_known_code_succeeds_with_normalized_output(string input, string expectedCode)
    {
        var result = BulkOperationKind.Create(input);

        result.IsSuccess.Should().BeTrue();
        result.Value!.Code.Should().Be(expectedCode);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void create_with_blank_value_fails_with_bulk_intent_kind_required(string? value)
    {
        var result = BulkOperationKind.Create(value!);

        result.IsSuccess.Should().BeFalse();
        result.Value.Should().BeNull();
        result.Error.Should().Be(OperationalErrors.BulkIntentKindRequired);
    }

    [Theory]
    [InlineData("unsupported-kind")]
    [InlineData("processor")]
    [InlineData("execute")]
    [InlineData("route")]
    [InlineData("unknown")]
    public void create_with_unknown_code_fails_with_bulk_intent_kind_unsupported(string code)
    {
        var result = BulkOperationKind.Create(code);

        result.IsSuccess.Should().BeFalse();
        result.Value.Should().BeNull();
        result.Error.Should().Be(OperationalErrors.BulkIntentKindUnsupported);
    }

    [Fact]
    public void well_known_instances_match_their_codes()
    {
        BulkOperationKind.Assign.Code.Should().Be(BulkOperationKind.AssignCode);
        BulkOperationKind.Classify.Code.Should().Be(BulkOperationKind.ClassifyCode);
        BulkOperationKind.Tag.Code.Should().Be(BulkOperationKind.TagCode);
        BulkOperationKind.Annotate.Code.Should().Be(BulkOperationKind.AnnotateCode);
    }

    [Fact]
    public void create_with_known_code_returns_well_known_instance()
    {
        BulkOperationKind.Create("assign").Value.Should().BeSameAs(BulkOperationKind.Assign);
        BulkOperationKind.Create("classify").Value.Should().BeSameAs(BulkOperationKind.Classify);
        BulkOperationKind.Create("tag").Value.Should().BeSameAs(BulkOperationKind.Tag);
        BulkOperationKind.Create("annotate").Value.Should().BeSameAs(BulkOperationKind.Annotate);
    }

    [Fact]
    public void equal_normalized_codes_are_equal()
    {
        var first = BulkOperationKind.Create("assign").Value!;
        var second = BulkOperationKind.Create("  ASSIGN  ").Value!;

        first.Should().Be(second);
    }
}
