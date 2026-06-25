using AIX.Search.Application;
using AIX.Search.Domain;
using FluentAssertions;

namespace AIX.Search.Tests;

public class SearchProjectionBuilderMappingTests
{
    private static SearchProjectionSource ValidSource(
        Guid documentId,
        Guid documentTypeId,
        Guid documentTypeVersionId,
        string state,
        string? documentTypeCode = null,
        int? versionNumber = null,
        string? schemaBindingKey = null,
        IReadOnlyDictionary<string, string?>? standaloneValues = null,
        IReadOnlyList<SearchProjectionGroupValueInstance>? groupValues = null)
    {
        var result = SearchProjectionSource.Create(
            documentId,
            documentTypeId,
            documentTypeVersionId,
            state,
            documentTypeCode,
            versionNumber,
            schemaBindingKey,
            standaloneValues,
            groupValues);

        result.IsSuccess.Should().BeTrue();
        return result.Value!;
    }

    [Fact]
    public void identities_and_state_map_straight_through()
    {
        var documentId = Guid.NewGuid();
        var documentTypeId = Guid.NewGuid();
        var documentTypeVersionId = Guid.NewGuid();

        var source = ValidSource(documentId, documentTypeId, documentTypeVersionId, "Completed");

        var projection = SearchProjectionBuilder.Build(source);

        projection.DocumentId.Should().Be(documentId);
        projection.DocumentTypeId.Should().Be(documentTypeId);
        projection.DocumentTypeVersionId.Should().Be(documentTypeVersionId);
        projection.State.Should().Be("Completed");
    }

    [Fact]
    public void optional_descriptors_map_when_present()
    {
        var source = ValidSource(
            Guid.NewGuid(),
            Guid.NewGuid(),
            Guid.NewGuid(),
            "Completed",
            documentTypeCode: "INV",
            versionNumber: 2,
            schemaBindingKey: "INV/v2");

        var projection = SearchProjectionBuilder.Build(source);

        projection.DocumentTypeCode.Should().Be("INV");
        projection.VersionNumber.Should().Be(2);
        projection.SchemaBindingKey.Should().Be("INV/v2");
    }

    [Fact]
    public void optional_descriptors_absent_when_missing()
    {
        var source = ValidSource(Guid.NewGuid(), Guid.NewGuid(), Guid.NewGuid(), "Completed");

        var projection = SearchProjectionBuilder.Build(source);

        projection.DocumentTypeCode.Should().BeNull();
        projection.VersionNumber.Should().BeNull();
        projection.SchemaBindingKey.Should().BeNull();
    }

    [Fact]
    public void standalone_values_map_by_keyword_code_preserving_null_values()
    {
        var standalone = new Dictionary<string, string?>
        {
            ["invoiceNumber"] = "INV-001",
            ["notes"] = null,
        };

        var source = ValidSource(
            Guid.NewGuid(),
            Guid.NewGuid(),
            Guid.NewGuid(),
            "Completed",
            standaloneValues: standalone);

        var projection = SearchProjectionBuilder.Build(source);

        projection.StandaloneValues.Should().HaveCount(2);
        projection.StandaloneValues["invoiceNumber"].Should().Be("INV-001");
        projection.StandaloneValues["notes"].Should().BeNull();
    }

    [Fact]
    public void grouped_values_preserve_order_and_are_not_merged_or_deduplicated()
    {
        var groups = new List<SearchProjectionGroupValueInstance>
        {
            new("lineItems", "1", new Dictionary<string, string?> { ["sku"] = "A" }),
            new("lineItems", "2", new Dictionary<string, string?> { ["sku"] = "B" }),
            new("lineItems", "1", new Dictionary<string, string?> { ["sku"] = "A" }),
        };

        var source = ValidSource(
            Guid.NewGuid(),
            Guid.NewGuid(),
            Guid.NewGuid(),
            "Completed",
            groupValues: groups);

        var projection = SearchProjectionBuilder.Build(source);

        projection.GroupValues.Should().HaveCount(3);
        projection.GroupValues[0].InstanceKey.Should().Be("1");
        projection.GroupValues[0].Values["sku"].Should().Be("A");
        projection.GroupValues[1].InstanceKey.Should().Be("2");
        projection.GroupValues[1].Values["sku"].Should().Be("B");
        projection.GroupValues[2].InstanceKey.Should().Be("1");
        projection.GroupValues[2].Values["sku"].Should().Be("A");
    }

    [Fact]
    public void grouped_values_map_group_code_optional_instance_key_and_null_values()
    {
        var groups = new List<SearchProjectionGroupValueInstance>
        {
            new("contacts", null, new Dictionary<string, string?> { ["email"] = null }),
        };

        var source = ValidSource(
            Guid.NewGuid(),
            Guid.NewGuid(),
            Guid.NewGuid(),
            "Completed",
            groupValues: groups);

        var projection = SearchProjectionBuilder.Build(source);

        projection.GroupValues.Should().ContainSingle();
        projection.GroupValues[0].GroupCode.Should().Be("contacts");
        projection.GroupValues[0].InstanceKey.Should().BeNull();
        projection.GroupValues[0].Values["email"].Should().BeNull();
    }

    [Fact]
    public void empty_collections_produce_empty_projection_collections()
    {
        var source = ValidSource(Guid.NewGuid(), Guid.NewGuid(), Guid.NewGuid(), "Completed");

        var projection = SearchProjectionBuilder.Build(source);

        projection.StandaloneValues.Should().BeEmpty();
        projection.GroupValues.Should().BeEmpty();
    }
}
