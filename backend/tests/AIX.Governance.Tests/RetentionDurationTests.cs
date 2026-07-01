using AIX.Governance.Domain;
using FluentAssertions;

namespace AIX.Governance.Tests;

public class RetentionDurationTests
{
    [Fact]
    public void create_with_positive_day_count_succeeds()
    {
        var result = RetentionDuration.Create(365);

        result.IsSuccess.Should().BeTrue();
        result.Value!.TotalDays.Should().Be(365);
    }

    [Fact]
    public void create_with_zero_days_fails_with_retention_duration_invalid()
    {
        var result = RetentionDuration.Create(0);

        result.IsSuccess.Should().BeFalse();
        result.Value.Should().BeNull();
        result.Error.Should().Be(GovernanceErrors.RetentionDurationInvalid);
    }

    [Fact]
    public void create_with_negative_days_fails_with_retention_duration_invalid()
    {
        var result = RetentionDuration.Create(-1);

        result.IsSuccess.Should().BeFalse();
        result.Value.Should().BeNull();
        result.Error.Should().Be(GovernanceErrors.RetentionDurationInvalid);
    }
}
