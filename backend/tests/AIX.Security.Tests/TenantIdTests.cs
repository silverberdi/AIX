using AIX.Security.Domain;
using FluentAssertions;

namespace AIX.Security.Tests;

public class TenantIdTests
{
    [Fact]
    public void new_yields_non_empty_id()
    {
        var id = TenantId.New();

        id.Value.Should().NotBe(Guid.Empty);
    }

    [Fact]
    public void new_yields_distinct_ids()
    {
        var first = TenantId.New();
        var second = TenantId.New();

        first.Should().NotBe(second);
        first.Value.Should().NotBe(second.Value);
    }

    [Fact]
    public void ids_with_the_same_value_are_equal()
    {
        var value = Guid.NewGuid();

        var first = new TenantId(value);
        var second = new TenantId(value);

        first.Should().Be(second);
        (first == second).Should().BeTrue();
    }

    [Fact]
    public void tenant_id_and_workspace_id_are_distinct_types()
    {
        typeof(TenantId).Should().NotBe(typeof(WorkspaceId));
        typeof(TenantId).IsAssignableFrom(typeof(WorkspaceId)).Should().BeFalse();
        typeof(WorkspaceId).IsAssignableFrom(typeof(TenantId)).Should().BeFalse();
    }
}
