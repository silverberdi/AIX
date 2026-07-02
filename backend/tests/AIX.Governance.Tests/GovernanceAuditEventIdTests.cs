using AIX.Governance.Domain;
using FluentAssertions;

namespace AIX.Governance.Tests;

public class GovernanceAuditEventIdTests
{
    [Fact]
    public void new_yields_non_empty_id()
    {
        var id = GovernanceAuditEventId.New();

        id.Value.Should().NotBe(Guid.Empty);
    }

    [Fact]
    public void new_yields_distinct_ids()
    {
        var first = GovernanceAuditEventId.New();
        var second = GovernanceAuditEventId.New();

        first.Should().NotBe(second);
        first.Value.Should().NotBe(second.Value);
    }

    [Fact]
    public void ids_with_the_same_value_are_equal()
    {
        var value = Guid.NewGuid();

        var first = new GovernanceAuditEventId(value);
        var second = new GovernanceAuditEventId(value);

        first.Should().Be(second);
        (first == second).Should().BeTrue();
    }
}
