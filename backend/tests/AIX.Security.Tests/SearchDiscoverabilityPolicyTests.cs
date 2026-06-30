using System.Reflection;
using AIX.Search.Contracts;
using AIX.Security.Domain;
using FluentAssertions;

namespace AIX.Security.Tests;

public class SearchDiscoverabilityPolicyTests
{
    private static AccessContext ValidContext() =>
        AccessContext.Create(
            SecurityPrincipal.Create(PrincipalId.New(), PrincipalType.User).Value!,
            TenantId.New(),
            WorkspaceId.New()).Value!;

    private static SearchDocument DiscoverableDocument(Guid? documentId = null, string state = "Completed") =>
        new(
            documentId: documentId ?? Guid.NewGuid(),
            documentTypeId: Guid.NewGuid(),
            documentTypeVersionId: Guid.NewGuid(),
            state: state);

    [Fact]
    public void evaluate_with_discoverable_projection_allows_and_carries_context_action_resource()
    {
        var context = ValidContext();
        var documentId = Guid.NewGuid();
        var document = DiscoverableDocument(documentId);

        var decision = SearchDiscoverabilityPolicy.Evaluate(context, document);

        decision.IsAllowed.Should().BeTrue();
        decision.DenialReason.Should().BeNull();
        decision.Context.Should().BeSameAs(context);
        decision.Action.Code.Should().Be("search.discover");
        decision.Resource.ResourceType.Should().Be("search.document");
        decision.Resource.ResourceId.Should().Be(documentId.ToString("D"));
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void evaluate_with_non_discoverable_state_denies_with_reason(string? state)
    {
        var context = ValidContext();
        var documentId = Guid.NewGuid();
        var document = DiscoverableDocument(documentId, state!);

        var decision = SearchDiscoverabilityPolicy.Evaluate(context, document);

        decision.IsAllowed.Should().BeFalse();
        decision.DenialReason.Should().Be(SecurityErrors.SearchDocumentNotDiscoverable);
        decision.Context.Should().BeSameAs(context);
        decision.Action.Code.Should().Be("search.discover");
        decision.Resource.ResourceType.Should().Be("search.document");
        decision.Resource.ResourceId.Should().Be(documentId.ToString("D"));
    }

    [Fact]
    public void evaluate_with_non_discoverable_projection_is_explicit_deny_not_null()
    {
        var decision = SearchDiscoverabilityPolicy.Evaluate(ValidContext(), DiscoverableDocument(state: "  "));

        decision.Should().NotBeNull();
        decision.IsAllowed.Should().BeFalse();
    }

    [Fact]
    public void evaluate_with_null_context_throws()
    {
        var act = () => SearchDiscoverabilityPolicy.Evaluate(null!, DiscoverableDocument());

        act.Should().Throw<ArgumentNullException>();
    }

    [Fact]
    public void evaluate_with_null_document_throws()
    {
        var act = () => SearchDiscoverabilityPolicy.Evaluate(ValidContext(), null!);

        act.Should().Throw<ArgumentNullException>();
    }

    [Fact]
    public void equal_inputs_produce_equal_decisions()
    {
        var principal = SecurityPrincipal.Create(PrincipalId.New(), PrincipalType.User).Value!;
        var tenantId = TenantId.New();
        var workspaceId = WorkspaceId.New();
        var documentId = Guid.NewGuid();
        var documentTypeId = Guid.NewGuid();
        var documentTypeVersionId = Guid.NewGuid();

        AuthorizationDecision Build()
        {
            var context = AccessContext.Create(principal, tenantId, workspaceId).Value!;
            var document = new SearchDocument(documentId, documentTypeId, documentTypeVersionId, "Completed");
            return SearchDiscoverabilityPolicy.Evaluate(context, document);
        }

        var first = Build();
        var second = Build();

        first.Should().Be(second);
        first.GetHashCode().Should().Be(second.GetHashCode());
    }

    [Fact]
    public void evaluate_does_not_mutate_the_projection()
    {
        var documentId = Guid.NewGuid();
        var documentTypeId = Guid.NewGuid();
        var documentTypeVersionId = Guid.NewGuid();
        var document = new SearchDocument(documentId, documentTypeId, documentTypeVersionId, "Completed");

        SearchDiscoverabilityPolicy.Evaluate(ValidContext(), document);

        document.DocumentId.Should().Be(documentId);
        document.DocumentTypeId.Should().Be(documentTypeId);
        document.DocumentTypeVersionId.Should().Be(documentTypeVersionId);
        document.State.Should().Be("Completed");
    }

    [Fact]
    public void policy_exposes_only_the_discoverability_evaluate_entry_point()
    {
        var publicMethods = typeof(SearchDiscoverabilityPolicy)
            .GetMethods(BindingFlags.Public | BindingFlags.Static | BindingFlags.DeclaredOnly)
            .Select(m => m.Name);

        publicMethods.Should().BeEquivalentTo("Evaluate");
    }

    [Fact]
    public void evaluate_takes_only_access_context_and_search_document()
    {
        var method = typeof(SearchDiscoverabilityPolicy).GetMethod(
            nameof(SearchDiscoverabilityPolicy.Evaluate),
            BindingFlags.Public | BindingFlags.Static)!;

        var parameterTypes = method.GetParameters().Select(p => p.ParameterType).ToArray();

        parameterTypes.Should().Equal(typeof(AccessContext), typeof(SearchDocument));
        parameterTypes.Should().NotContain(t => t.Name.Contains("Criteria", StringComparison.Ordinal));
    }

    [Fact]
    public void policy_exposes_no_match_score_rank_page_criteria_or_storage_members()
    {
        var memberNames = typeof(SearchDiscoverabilityPolicy)
            .GetMembers(BindingFlags.Public | BindingFlags.Instance | BindingFlags.Static | BindingFlags.DeclaredOnly)
            .Select(m => m.Name);

        foreach (var name in memberNames.Where(n => n != "Evaluate"))
        {
            name.Should().NotContainAny(
                "Match", "Score", "Rank", "Page", "Criteria", "Repository", "Index", "Store", "Persist",
                "Save", "Load", "Query", "Execute");
        }
    }

    [Fact]
    public void policy_introduces_no_application_port_or_discoverability_filter_interface()
    {
        var interfaces = typeof(SearchDiscoverabilityPolicy).Assembly
            .GetTypes()
            .Where(t => t.IsInterface)
            .Select(t => t.Name);

        interfaces.Should().NotContain(name =>
            name.Contains("Discoverability", StringComparison.Ordinal)
            || name.Contains("Filter", StringComparison.Ordinal)
            || name.Contains("Policy", StringComparison.Ordinal)
            || name.Contains("Authorization", StringComparison.Ordinal));
    }

    [Fact]
    public void security_assembly_references_no_search_domain_type()
    {
        var referencedNames = typeof(SearchDiscoverabilityPolicy).Assembly
            .GetReferencedAssemblies()
            .Select(a => a.Name);

        referencedNames.Should().Contain("AIX.Search.Contracts");
        referencedNames.Should().NotContain("AIX.Search");
    }
}
