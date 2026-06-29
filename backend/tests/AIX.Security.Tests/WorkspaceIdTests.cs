using AIX.Security.Domain;
using FluentAssertions;

namespace AIX.Security.Tests;

public class WorkspaceIdTests
{
    [Fact]
    public void new_yields_non_empty_id()
    {
        var id = WorkspaceId.New();

        id.Value.Should().NotBe(Guid.Empty);
    }

    [Fact]
    public void new_yields_distinct_ids()
    {
        var first = WorkspaceId.New();
        var second = WorkspaceId.New();

        first.Should().NotBe(second);
        first.Value.Should().NotBe(second.Value);
    }

    [Fact]
    public void ids_with_the_same_value_are_equal()
    {
        var value = Guid.NewGuid();

        var first = new WorkspaceId(value);
        var second = new WorkspaceId(value);

        first.Should().Be(second);
        (first == second).Should().BeTrue();
    }
}
