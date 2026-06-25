using AIX.Search.Application;
using AIX.Search.Contracts;
using AIX.Search.Domain;
using FluentAssertions;

namespace AIX.Search.Tests;

public class SearchProjectionBuilderPurityTests
{
    private static SearchProjectionSource ValidSource(
        Guid documentId,
        Guid documentTypeId,
        Guid documentTypeVersionId,
        string state,
        IReadOnlyDictionary<string, string?>? standaloneValues = null,
        IReadOnlyList<SearchProjectionGroupValueInstance>? groupValues = null)
    {
        var result = SearchProjectionSource.Create(
            documentId,
            documentTypeId,
            documentTypeVersionId,
            state,
            standaloneValues: standaloneValues,
            groupValues: groupValues);

        result.IsSuccess.Should().BeTrue();
        return result.Value!;
    }

    [Fact]
    public void identical_input_yields_equal_projection_content()
    {
        var documentId = Guid.NewGuid();
        var documentTypeId = Guid.NewGuid();
        var documentTypeVersionId = Guid.NewGuid();
        var standalone = new Dictionary<string, string?> { ["k"] = "v" };
        var groups = new List<SearchProjectionGroupValueInstance>
        {
            new("g", "1", new Dictionary<string, string?> { ["a"] = "b" }),
        };

        var source = ValidSource(documentId, documentTypeId, documentTypeVersionId, "Completed", standalone, groups);

        var first = SearchProjectionBuilder.Build(source);
        var second = SearchProjectionBuilder.Build(source);

        first.DocumentId.Should().Be(second.DocumentId);
        first.DocumentTypeId.Should().Be(second.DocumentTypeId);
        first.DocumentTypeVersionId.Should().Be(second.DocumentTypeVersionId);
        first.State.Should().Be(second.State);
        first.StandaloneValues.Should().Equal(second.StandaloneValues);
        first.GroupValues.Should().BeEquivalentTo(second.GroupValues);
    }

    [Fact]
    public void mutating_caller_collections_after_create_does_not_change_source()
    {
        var standalone = new Dictionary<string, string?> { ["k"] = "v" };
        var groups = new List<SearchProjectionGroupValueInstance>
        {
            new("g", "1", new Dictionary<string, string?> { ["a"] = "b" }),
        };

        var source = ValidSource(Guid.NewGuid(), Guid.NewGuid(), Guid.NewGuid(), "Completed", standalone, groups);

        standalone["injected"] = "x";
        groups.Add(new SearchProjectionGroupValueInstance("g2", "2", new Dictionary<string, string?>()));

        source.StandaloneValues.Should().HaveCount(1);
        source.StandaloneValues.Should().NotContainKey("injected");
        source.GroupValues.Should().ContainSingle();
    }

    [Fact]
    public void mutating_caller_collections_after_build_does_not_change_projection()
    {
        var standalone = new Dictionary<string, string?> { ["k"] = "v" };
        var groupValues = new Dictionary<string, string?> { ["a"] = "b" };
        var groups = new List<SearchProjectionGroupValueInstance>
        {
            new("g", "1", groupValues),
        };

        var source = ValidSource(Guid.NewGuid(), Guid.NewGuid(), Guid.NewGuid(), "Completed", standalone, groups);

        var projection = SearchProjectionBuilder.Build(source);

        standalone["injected"] = "x";
        groupValues["injected"] = "x";
        groups.Add(new SearchProjectionGroupValueInstance("g2", "2", new Dictionary<string, string?>()));

        projection.StandaloneValues.Should().HaveCount(1);
        projection.StandaloneValues.Should().NotContainKey("injected");
        projection.GroupValues.Should().ContainSingle();
        projection.GroupValues[0].Values.Should().NotContainKey("injected");
    }

    [Fact]
    public void produced_projection_collections_are_read_only()
    {
        var source = ValidSource(Guid.NewGuid(), Guid.NewGuid(), Guid.NewGuid(), "Completed");

        var projection = SearchProjectionBuilder.Build(source);

        projection.StandaloneValues.Should().BeAssignableTo<IReadOnlyDictionary<string, string?>>();
        projection.GroupValues.Should().BeAssignableTo<IReadOnlyList<SearchDocumentGroupValueInstance>>();
    }
}
