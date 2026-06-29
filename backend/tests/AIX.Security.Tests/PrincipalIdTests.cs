using AIX.Security.Domain;
using FluentAssertions;

namespace AIX.Security.Tests;

public class PrincipalIdTests
{
    // 4.2 Identity tests

    [Fact]
    public void new_yields_non_empty_id()
    {
        var id = PrincipalId.New();

        id.Value.Should().NotBe(Guid.Empty);
    }

    [Fact]
    public void new_yields_distinct_ids()
    {
        var first = PrincipalId.New();
        var second = PrincipalId.New();

        first.Should().NotBe(second);
        first.Value.Should().NotBe(second.Value);
    }

    [Fact]
    public void ids_with_the_same_value_are_equal()
    {
        var value = Guid.NewGuid();

        var first = new PrincipalId(value);
        var second = new PrincipalId(value);

        first.Should().Be(second);
        (first == second).Should().BeTrue();
    }
}
