using AIX.Operational.Domain;
using FluentAssertions;

namespace AIX.Operational.Tests;

public class OperationalQueueKindTests
{
    [Theory]
    [InlineData("inbox", "inbox")]
    [InlineData("  INBOX  ", "inbox")]
    [InlineData("review", "review")]
    [InlineData("  Review  ", "review")]
    [InlineData("triage", "triage")]
    [InlineData("  TRIAGE  ", "triage")]
    public void create_with_known_code_succeeds_with_normalized_output(string input, string expectedCode)
    {
        var result = OperationalQueueKind.Create(input);

        result.IsSuccess.Should().BeTrue();
        result.Value!.Code.Should().Be(expectedCode);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void create_with_blank_value_fails_with_queue_kind_required(string? value)
    {
        var result = OperationalQueueKind.Create(value!);

        result.IsSuccess.Should().BeFalse();
        result.Value.Should().BeNull();
        result.Error.Should().Be(OperationalErrors.QueueKindRequired);
    }

    [Theory]
    [InlineData("unsupported-kind")]
    [InlineData("processor")]
    [InlineData("dispatcher")]
    [InlineData("unknown")]
    public void create_with_unknown_code_fails_with_queue_kind_unsupported(string code)
    {
        var result = OperationalQueueKind.Create(code);

        result.IsSuccess.Should().BeFalse();
        result.Value.Should().BeNull();
        result.Error.Should().Be(OperationalErrors.QueueKindUnsupported);
    }

    [Fact]
    public void well_known_instances_match_their_codes()
    {
        OperationalQueueKind.Inbox.Code.Should().Be(OperationalQueueKind.InboxCode);
        OperationalQueueKind.Review.Code.Should().Be(OperationalQueueKind.ReviewCode);
        OperationalQueueKind.Triage.Code.Should().Be(OperationalQueueKind.TriageCode);
    }

    [Fact]
    public void create_with_known_code_returns_well_known_instance()
    {
        OperationalQueueKind.Create("inbox").Value.Should().BeSameAs(OperationalQueueKind.Inbox);
        OperationalQueueKind.Create("review").Value.Should().BeSameAs(OperationalQueueKind.Review);
        OperationalQueueKind.Create("triage").Value.Should().BeSameAs(OperationalQueueKind.Triage);
    }

    [Fact]
    public void equal_normalized_codes_are_equal()
    {
        var first = OperationalQueueKind.Create("inbox").Value!;
        var second = OperationalQueueKind.Create("  INBOX  ").Value!;

        first.Should().Be(second);
    }
}
