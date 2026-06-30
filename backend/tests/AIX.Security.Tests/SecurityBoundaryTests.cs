using AIX.Security.Application;
using AIX.Security.Domain;
using FluentAssertions;

namespace AIX.Security.Tests;

public class SecurityBoundaryTests
{
    [Fact]
    public void principal_types_live_in_the_security_domain_assembly()
    {
        var types = new[]
        {
            typeof(SecurityPrincipal),
            typeof(PrincipalId),
            typeof(PrincipalType),
            typeof(SecurityErrors),
            typeof(TenantId),
            typeof(WorkspaceId),
            typeof(AccessContext),
            typeof(AuthorizationAction),
            typeof(AuthorizationResource),
            typeof(AuthorizationDecision),
            typeof(AuthorizationRequest),
            typeof(SearchDiscoverabilityPolicy)
        };

        foreach (var type in types)
        {
            type.Assembly.GetName().Name.Should().Be("AIX.Security");
            type.Namespace.Should().Be("AIX.Security.Domain");
        }
    }

    [Fact]
    public void the_authorization_seam_lives_in_the_security_application_layer()
    {
        var types = new[]
        {
            typeof(IAuthorizationEvaluator),
            typeof(DenyByDefaultAuthorizationEvaluator)
        };

        foreach (var type in types)
        {
            type.Assembly.GetName().Name.Should().Be("AIX.Security");
            type.Namespace.Should().Be("AIX.Security.Application");
        }
    }

    [Fact]
    public void security_references_sharedkernel_and_search_contracts_only()
    {
        var assembly = typeof(SecurityPrincipal).Assembly;
        var referencedNames = assembly.GetReferencedAssemblies().Select(a => a.Name).ToList();

        assembly.GetName().Name.Should().Be("AIX.Security");
        referencedNames.Should().Contain("AIX.SharedKernel");
        referencedNames.Should().Contain("AIX.Search.Contracts");
        referencedNames.Should().NotContain("AIX.Search");
        referencedNames.Should().NotContain("AIX.Documents");
        referencedNames.Should().NotContain("AIX.Documents.Contracts");
        referencedNames.Should().NotContain("AIX.Metadata");
        referencedNames.Should().NotContain("AIX.Metadata.Contracts");
    }
}
