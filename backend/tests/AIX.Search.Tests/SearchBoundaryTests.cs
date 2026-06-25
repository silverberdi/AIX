using AIX.Search.Application;
using AIX.Search.Contracts;
using AIX.Search.Domain;
using FluentAssertions;

namespace AIX.Search.Tests;

public class SearchBoundaryTests
{
    [Fact]
    public void search_references_sharedkernel_and_search_contracts_only()
    {
        var assembly = typeof(SearchCriteria).Assembly;
        var referencedNames = assembly.GetReferencedAssemblies().Select(a => a.Name).ToList();

        assembly.GetName().Name.Should().Be("AIX.Search");
        referencedNames.Should().Contain("AIX.SharedKernel");
        referencedNames.Should().Contain("AIX.Search.Contracts");
        referencedNames.Should().NotContain("AIX.Documents");
        referencedNames.Should().NotContain("AIX.Documents.Contracts");
        referencedNames.Should().NotContain("AIX.Metadata");
        referencedNames.Should().NotContain("AIX.Metadata.Contracts");
    }

    [Fact]
    public void criteria_model_types_live_in_the_search_domain_assembly()
    {
        var criterionTypes = new[]
        {
            typeof(SearchCriteria),
            typeof(ISearchCriterion),
            typeof(DocumentIdentityCriterion),
            typeof(DocumentTypeCriterion),
            typeof(DocumentTypeVersionCriterion),
            typeof(LifecycleStateCriterion),
            typeof(StandaloneKeywordCriterion),
            typeof(GroupedKeywordCriterion),
            typeof(SearchProjectionSource),
            typeof(SearchProjectionGroupValueInstance),
            typeof(SearchProjectionErrors),
        };

        foreach (var type in criterionTypes)
        {
            type.Assembly.GetName().Name.Should().Be("AIX.Search");
            type.Namespace.Should().Be("AIX.Search.Domain");
        }
    }

    [Fact]
    public void projection_builder_lives_in_the_search_application_namespace()
    {
        var builderType = typeof(SearchProjectionBuilder);

        builderType.Assembly.GetName().Name.Should().Be("AIX.Search");
        builderType.Namespace.Should().Be("AIX.Search.Application");
    }

    [Fact]
    public void search_contracts_stay_passive_and_search_document_is_unchanged()
    {
        var contractsAssembly = typeof(SearchDocument).Assembly;

        contractsAssembly.GetName().Name.Should().Be("AIX.Search.Contracts");

        contractsAssembly.GetExportedTypes()
            .Where(t => t.IsInterface && t.IsPublic)
            .Should()
            .BeEmpty("a passive contracts assembly exposes data-only DTOs, not behavioral ports");

        contractsAssembly.GetExportedTypes()
            .Select(t => t.Name)
            .Should()
            .NotContain(name =>
                name.Contains("Validator", StringComparison.Ordinal) ||
                name.Contains("Query", StringComparison.Ordinal) ||
                name.Contains("Criterion", StringComparison.Ordinal) ||
                name.Contains("Criteria", StringComparison.Ordinal) ||
                name.Contains("Matcher", StringComparison.Ordinal) ||
                name.Contains("Service", StringComparison.Ordinal));

        var referencedNames = contractsAssembly.GetReferencedAssemblies().Select(a => a.Name).ToList();
        referencedNames.Should().NotContain("AIX.Search");
        referencedNames.Should().NotContain("AIX.Documents");
        referencedNames.Should().NotContain("AIX.Documents.Contracts");
        referencedNames.Should().NotContain("AIX.Metadata");
    }

    [Fact]
    public void documents_contracts_gain_no_reference_to_search()
    {
        var assembly = typeof(AIX.Documents.Contracts.CapturedMetadataPayload).Assembly;
        var referencedNames = assembly.GetReferencedAssemblies().Select(a => a.Name).ToList();

        assembly.GetName().Name.Should().Be("AIX.Documents.Contracts");
        referencedNames.Should().NotContain("AIX.Search");
        referencedNames.Should().NotContain("AIX.Search.Contracts");
    }
}
