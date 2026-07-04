using AIX.Operational.Domain;
using FluentAssertions;

namespace AIX.Operational.Tests;

public class BulkOperationIntentIdTests
{
    [Fact]
    public void new_yields_non_empty_id()
    {
        var id = BulkOperationIntentId.New();

        id.Value.Should().NotBe(Guid.Empty);
    }

    [Fact]
    public void new_yields_distinct_ids()
    {
        var first = BulkOperationIntentId.New();
        var second = BulkOperationIntentId.New();

        first.Should().NotBe(second);
        first.Value.Should().NotBe(second.Value);
    }

    [Fact]
    public void ids_with_the_same_value_are_equal()
    {
        var value = Guid.NewGuid();

        var first = new BulkOperationIntentId(value);
        var second = new BulkOperationIntentId(value);

        first.Should().Be(second);
        (first == second).Should().BeTrue();
    }

    [Fact]
    public void bulk_operation_intent_id_is_a_strongly_typed_guid_identity_in_the_operational_domain()
    {
        var idType = typeof(BulkOperationIntentId);

        idType.Name.Should().Be(nameof(BulkOperationIntentId));
        idType.Namespace.Should().Be("AIX.Operational.Domain");
        idType.IsSealed.Should().BeTrue();
        idType.Assembly.GetName().Name.Should().Be("AIX.Operational");
        idType.BaseType!.Name.Should().StartWith("StronglyTypedId");
        idType.BaseType!.GetGenericArguments().Single().Should().Be(typeof(Guid));
    }
}
