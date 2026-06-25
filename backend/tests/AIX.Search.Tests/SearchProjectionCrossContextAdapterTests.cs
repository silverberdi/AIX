using AIX.Documents.Contracts;
using AIX.Metadata.Contracts;
using AIX.Search.Application;
using AIX.Search.Contracts;
using AIX.Search.Domain;
using FluentAssertions;

namespace AIX.Search.Tests;

/// <summary>
/// Proves the Search projection builder is compatible with real <c>AIX.Documents.Contracts</c> and
/// <c>AIX.Metadata.Contracts</c> shapes via a <b>test-only</b> adapter (slice-018 discipline), without
/// any production cross-bounded-context reference. The adapter lives here in the test project; only the
/// passive contracts are referenced for tests, never the Documents/Metadata domain projects.
/// </summary>
public class SearchProjectionCrossContextAdapterTests
{
    private static SearchProjectionSource ToProjectionSource(
        Guid documentId,
        string state,
        DocumentSchemaContract schema,
        CapturedMetadataPayload payload)
    {
        var groups = payload.GroupInstances
            .Select(g => new SearchProjectionGroupValueInstance(g.GroupCode, g.InstanceKey, g.Values))
            .ToList();

        var result = SearchProjectionSource.Create(
            documentId,
            schema.DocumentTypeId,
            schema.DocumentTypeVersionId,
            state,
            schema.DocumentTypeCode,
            schema.VersionNumber,
            schema.SchemaBindingKey,
            payload.StandaloneValues,
            groups);

        result.IsSuccess.Should().BeTrue();
        return result.Value!;
    }

    private static DocumentSchemaContract SampleSchema(Guid documentTypeId, Guid documentTypeVersionId) =>
        new(
            documentTypeId,
            "INV",
            "Invoice",
            documentTypeVersionId,
            2,
            "INV/v2",
            Fields: [],
            Groups: [],
            Layout: new LayoutSchemaContract([]));

    [Fact]
    public void builder_produces_expected_projection_from_contract_shaped_data()
    {
        var documentId = Guid.NewGuid();
        var documentTypeId = Guid.NewGuid();
        var documentTypeVersionId = Guid.NewGuid();

        var schema = SampleSchema(documentTypeId, documentTypeVersionId);
        var payload = new CapturedMetadataPayload(
            standaloneValues: new Dictionary<string, string?>
            {
                ["invoiceNumber"] = "INV-001",
                ["notes"] = null,
            },
            groupInstances:
            [
                new CapturedMetadataGroupInstance("lineItems", "1", new Dictionary<string, string?> { ["sku"] = "A" }),
                new CapturedMetadataGroupInstance("lineItems", "2", new Dictionary<string, string?> { ["sku"] = "B" }),
            ]);

        var source = ToProjectionSource(documentId, "Completed", schema, payload);
        var projection = SearchProjectionBuilder.Build(source);

        projection.DocumentId.Should().Be(documentId);
        projection.DocumentTypeId.Should().Be(documentTypeId);
        projection.DocumentTypeVersionId.Should().Be(documentTypeVersionId);
        projection.State.Should().Be("Completed");
        projection.DocumentTypeCode.Should().Be("INV");
        projection.VersionNumber.Should().Be(2);
        projection.SchemaBindingKey.Should().Be("INV/v2");

        projection.StandaloneValues["invoiceNumber"].Should().Be("INV-001");
        projection.StandaloneValues["notes"].Should().BeNull();

        projection.GroupValues.Should().HaveCount(2);
        projection.GroupValues[0].GroupCode.Should().Be("lineItems");
        projection.GroupValues[0].InstanceKey.Should().Be("1");
        projection.GroupValues[0].Values["sku"].Should().Be("A");
        projection.GroupValues[1].InstanceKey.Should().Be("2");
        projection.GroupValues[1].Values["sku"].Should().Be("B");
    }

    [Fact]
    public void builder_maps_empty_capture_payload()
    {
        var documentTypeId = Guid.NewGuid();
        var documentTypeVersionId = Guid.NewGuid();
        var schema = SampleSchema(documentTypeId, documentTypeVersionId);
        var payload = new CapturedMetadataPayload();

        var source = ToProjectionSource(Guid.NewGuid(), "Completed", schema, payload);
        var projection = SearchProjectionBuilder.Build(source);

        projection.StandaloneValues.Should().BeEmpty();
        projection.GroupValues.Should().BeEmpty();
    }
}
