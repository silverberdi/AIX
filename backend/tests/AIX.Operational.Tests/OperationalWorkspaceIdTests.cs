using AIX.Operational.Domain;
using FluentAssertions;

namespace AIX.Operational.Tests;

public class OperationalWorkspaceIdTests
{
    [Fact]
    public void new_yields_non_empty_id()
    {
        var id = OperationalWorkspaceId.New();

        id.Value.Should().NotBe(Guid.Empty);
    }

    [Fact]
    public void new_yields_distinct_ids()
    {
        var first = OperationalWorkspaceId.New();
        var second = OperationalWorkspaceId.New();

        first.Should().NotBe(second);
        first.Value.Should().NotBe(second.Value);
    }

    [Fact]
    public void ids_with_the_same_value_are_equal()
    {
        var value = Guid.NewGuid();

        var first = new OperationalWorkspaceId(value);
        var second = new OperationalWorkspaceId(value);

        first.Should().Be(second);
        (first == second).Should().BeTrue();
    }

    [Fact]
    public void operational_workspace_id_is_a_strongly_typed_guid_identity_in_the_operational_domain()
    {
        var idType = typeof(OperationalWorkspaceId);

        idType.Name.Should().Be(nameof(OperationalWorkspaceId));
        idType.Namespace.Should().Be("AIX.Operational.Domain");
        idType.IsSealed.Should().BeTrue();
        idType.Assembly.GetName().Name.Should().Be("AIX.Operational");
        idType.BaseType!.Name.Should().StartWith("StronglyTypedId");
        idType.BaseType!.GetGenericArguments().Single().Should().Be(typeof(Guid));
    }
}
