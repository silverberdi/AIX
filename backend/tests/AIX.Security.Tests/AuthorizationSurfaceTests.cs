using System.Reflection;
using AIX.Security.Domain;
using FluentAssertions;

namespace AIX.Security.Tests;

public class AuthorizationSurfaceTests
{
    [Fact]
    public void authorization_action_exposes_only_its_code()
    {
        var publicProperties = typeof(AuthorizationAction)
            .GetProperties(BindingFlags.Public | BindingFlags.Instance)
            .Select(p => p.Name);

        publicProperties.Should().BeEquivalentTo("Code");
    }

    [Fact]
    public void authorization_resource_exposes_only_its_type_and_reference()
    {
        var publicProperties = typeof(AuthorizationResource)
            .GetProperties(BindingFlags.Public | BindingFlags.Instance)
            .Select(p => p.Name);

        publicProperties.Should().BeEquivalentTo("ResourceType", "ResourceId");
    }

    [Fact]
    public void authorization_decision_exposes_only_context_action_resource_outcome_and_reason()
    {
        var publicProperties = typeof(AuthorizationDecision)
            .GetProperties(BindingFlags.Public | BindingFlags.Instance)
            .Select(p => p.Name);

        publicProperties.Should().BeEquivalentTo("Context", "Action", "Resource", "IsAllowed", "DenialReason");
    }

    [Fact]
    public void authorization_surface_provides_no_evaluator_port_storage_or_search_members()
    {
        var types = new[]
        {
            typeof(AuthorizationAction),
            typeof(AuthorizationResource),
            typeof(AuthorizationDecision)
        };

        foreach (var type in types)
        {
            var memberNames = type
                .GetMembers(BindingFlags.Public | BindingFlags.Instance | BindingFlags.Static)
                .Select(m => m.Name);

            foreach (var name in memberNames)
            {
                name.Should().NotContainAny(
                    "Evaluate", "Policy", "Rule", "Engine", "Authorize", "CanAccess", "HasPermission",
                    "Permission", "Role", "Claim", "Authenticate", "Resolve", "Exists", "Save", "Load",
                    "Persist", "Repository", "Store", "Search", "Discover");
            }
        }
    }

    [Fact]
    public void no_authorization_application_port_or_policy_interface_exists()
    {
        var interfaces = typeof(AuthorizationDecision).Assembly
            .GetTypes()
            .Where(t => t.IsInterface)
            .Select(t => t.Name);

        interfaces.Should().NotContain(name =>
            name.Contains("Authorization", StringComparison.Ordinal)
            || name.Contains("Policy", StringComparison.Ordinal));
    }
}
