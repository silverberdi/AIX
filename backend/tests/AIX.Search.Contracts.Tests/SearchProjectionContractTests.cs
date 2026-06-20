using AIX.Search.Contracts;
using FluentAssertions;

namespace AIX.Search.Contracts.Tests;

public class SearchProjectionContractTests
{
    [Fact]
    public void constructs_search_document_with_identity_type_version_and_state()
    {
        var documentId = Guid.NewGuid();
        var documentTypeId = Guid.NewGuid();
        var documentTypeVersionId = Guid.NewGuid();

        var projection = new SearchDocument(
            documentId,
            documentTypeId,
            documentTypeVersionId,
            state: "Completed",
            documentTypeCode: "INV",
            versionNumber: 2,
            schemaBindingKey: "INV/v2");

        projection.DocumentId.Should().Be(documentId);
        projection.DocumentTypeId.Should().Be(documentTypeId);
        projection.DocumentTypeVersionId.Should().Be(documentTypeVersionId);
        projection.State.Should().Be("Completed");
        projection.DocumentTypeCode.Should().Be("INV");
        projection.VersionNumber.Should().Be(2);
        projection.SchemaBindingKey.Should().Be("INV/v2");
        projection.StandaloneValues.Should().BeEmpty();
        projection.GroupValues.Should().BeEmpty();
    }

    [Fact]
    public void constructs_search_document_with_indexed_standalone_values()
    {
        var projection = new SearchDocument(
            Guid.NewGuid(),
            Guid.NewGuid(),
            Guid.NewGuid(),
            state: "Completed",
            standaloneValues: new Dictionary<string, string?>
            {
                ["vendor_name"] = "Acme Corp",
                ["amount"] = "100.50"
            });

        projection.StandaloneValues.Should().ContainKey("vendor_name").WhoseValue.Should().Be("Acme Corp");
        projection.StandaloneValues.Should().ContainKey("amount").WhoseValue.Should().Be("100.50");
    }

    [Fact]
    public void constructs_search_document_with_indexed_grouped_values()
    {
        var groupInstance = new SearchDocumentGroupValueInstance(
            "line_items",
            "1",
            new Dictionary<string, string?>
            {
                ["description"] = "Widget",
                ["quantity"] = "2"
            });

        var projection = new SearchDocument(
            Guid.NewGuid(),
            Guid.NewGuid(),
            Guid.NewGuid(),
            state: "Completed",
            groupValues: [groupInstance]);

        projection.GroupValues.Should().ContainSingle();
        projection.GroupValues[0].GroupCode.Should().Be("line_items");
        projection.GroupValues[0].InstanceKey.Should().Be("1");
        projection.GroupValues[0].Values.Should().ContainKey("description").WhoseValue.Should().Be("Widget");
        projection.GroupValues[0].Values.Should().ContainKey("quantity").WhoseValue.Should().Be("2");
    }

    [Fact]
    public void search_document_is_immutable_after_construction()
    {
        var standaloneValues = new Dictionary<string, string?> { ["vendor_name"] = "Acme Corp" };
        var groupValues = new Dictionary<string, string?> { ["description"] = "Widget" };
        var groupInstances = new List<SearchDocumentGroupValueInstance>
        {
            new("line_items", "1", groupValues)
        };

        var projection = new SearchDocument(
            Guid.NewGuid(),
            Guid.NewGuid(),
            Guid.NewGuid(),
            state: "Completed",
            standaloneValues: standaloneValues,
            groupValues: groupInstances);

        standaloneValues["vendor_name"] = "Changed Corp";
        standaloneValues["new_key"] = "unexpected";
        groupValues["description"] = "Changed Widget";
        groupInstances.Add(new SearchDocumentGroupValueInstance("other", null, new Dictionary<string, string?>()));

        projection.StandaloneValues.Should().ContainKey("vendor_name").WhoseValue.Should().Be("Acme Corp");
        projection.StandaloneValues.Should().NotContainKey("new_key");
        projection.GroupValues.Should().ContainSingle();
        projection.GroupValues[0].Values.Should().ContainKey("description").WhoseValue.Should().Be("Widget");
    }

    [Fact]
    public void search_document_exposed_collections_cannot_be_mutated_via_cast()
    {
        var projection = new SearchDocument(
            Guid.NewGuid(),
            Guid.NewGuid(),
            Guid.NewGuid(),
            state: "Completed",
            standaloneValues: new Dictionary<string, string?> { ["vendor_name"] = "Acme Corp" },
            groupValues: [new SearchDocumentGroupValueInstance("line_items", "1", new Dictionary<string, string?> { ["description"] = "Widget" })]);

        var castStandalone = projection.StandaloneValues as IDictionary<string, string?>;
        castStandalone.Should().NotBeNull();
        var mutateStandalone = () => castStandalone!["vendor_name"] = "Changed Corp";
        mutateStandalone.Should().Throw<NotSupportedException>();

        var castGroupValues = projection.GroupValues as IList<SearchDocumentGroupValueInstance>;
        castGroupValues.Should().NotBeNull();
        var mutateGroupValues = () => castGroupValues!.Add(
            new SearchDocumentGroupValueInstance("other", null, new Dictionary<string, string?>()));
        mutateGroupValues.Should().Throw<NotSupportedException>();

        projection.StandaloneValues.Should().ContainKey("vendor_name").WhoseValue.Should().Be("Acme Corp");
        projection.GroupValues.Should().ContainSingle();
    }

    [Fact]
    public void group_value_instance_exposed_values_cannot_be_mutated_via_cast()
    {
        var instance = new SearchDocumentGroupValueInstance(
            "line_items",
            "1",
            new Dictionary<string, string?> { ["description"] = "Widget" });

        var castValues = instance.Values as IDictionary<string, string?>;
        castValues.Should().NotBeNull();
        var mutate = () => castValues!["description"] = "Changed Widget";
        mutate.Should().Throw<NotSupportedException>();

        instance.Values.Should().ContainKey("description").WhoseValue.Should().Be("Widget");
    }

    [Fact]
    public void search_contracts_project_has_no_forbidden_references()
    {
        var assembly = typeof(SearchDocument).Assembly;
        var referencedNames = assembly.GetReferencedAssemblies().Select(a => a.Name).ToList();

        referencedNames.Should().NotContain("AIX.Documents");
        referencedNames.Should().NotContain("AIX.Documents.Contracts");
        referencedNames.Should().NotContain("AIX.Metadata");
        referencedNames.Should().NotContain("AIX.Metadata.Contracts");
        referencedNames.Should().NotContain("AIX.Search");
        referencedNames.Should().NotContain("AIX.SharedKernel");
    }

    [Fact]
    public void search_contracts_define_no_behavioral_ports()
    {
        var assembly = typeof(SearchDocument).Assembly;
        var exportedTypes = assembly.GetExportedTypes();

        exportedTypes
            .Where(t => t.IsInterface && t.IsPublic)
            .Should()
            .BeEmpty("a passive contracts assembly exposes data-only DTOs, not behavioral ports");

        exportedTypes
            .Select(t => t.Name)
            .Should()
            .NotContain(name =>
                name.Contains("Validator", StringComparison.Ordinal) ||
                name.Contains("Query", StringComparison.Ordinal) ||
                name.Contains("Matcher", StringComparison.Ordinal) ||
                name.Contains("Service", StringComparison.Ordinal));
    }

    [Fact]
    public void documents_contracts_surface_is_unchanged_and_not_reverse_coupled_to_search()
    {
        var assembly = typeof(AIX.Documents.Contracts.CapturedMetadataPayload).Assembly;
        var referencedNames = assembly.GetReferencedAssemblies().Select(a => a.Name).ToList();

        referencedNames.Should().NotContain("AIX.Search");
        referencedNames.Should().NotContain("AIX.Search.Contracts");
        referencedNames.Should().NotContain("AIX.Documents");
        referencedNames.Should().NotContain("AIX.Metadata");
        referencedNames.Should().NotContain("AIX.Metadata.Contracts");
        referencedNames.Should().NotContain("AIX.SharedKernel");
    }
}
