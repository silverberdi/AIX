using System.Reflection;
using AIX.Security.Application;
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
    public void the_authorization_evaluator_is_the_only_authorization_port()
    {
        var authorizationInterfaces = typeof(AuthorizationDecision).Assembly
            .GetTypes()
            .Where(t => t.IsInterface)
            .Where(t =>
                t.Name.Contains("Authorization", StringComparison.Ordinal)
                || t.Name.Contains("Policy", StringComparison.Ordinal))
            .Select(t => t.Name);

        authorizationInterfaces.Should().BeEquivalentTo(nameof(IAuthorizationEvaluator));
    }

    [Fact]
    public void authorization_evaluator_port_exposes_only_evaluate_request_to_decision()
    {
        var methods = typeof(IAuthorizationEvaluator)
            .GetMethods(BindingFlags.Public | BindingFlags.Instance)
            .ToArray();

        methods.Should().ContainSingle();

        var evaluate = methods.Single();
        evaluate.Name.Should().Be("Evaluate");
        evaluate.ReturnType.Should().Be(typeof(AuthorizationDecision));

        var parameterTypes = evaluate.GetParameters().Select(p => p.ParameterType).ToArray();
        parameterTypes.Should().Equal(typeof(AuthorizationRequest));
        parameterTypes.Should().NotContain(t =>
            t.Name.Contains("Criteria", StringComparison.Ordinal)
            || t.Name.Contains("SearchDocument", StringComparison.Ordinal));
    }

    [Fact]
    public void authorization_evaluator_port_exposes_no_forbidden_member()
    {
        var memberNames = typeof(IAuthorizationEvaluator)
            .GetMembers(BindingFlags.Public | BindingFlags.Instance | BindingFlags.Static)
            .Select(m => m.Name);

        foreach (var name in memberNames)
        {
            name.Should().NotContainAny(
                "Authenticate", "Resolve", "Role", "Permission", "Claim", "Save", "Load", "Persist",
                "Repository", "Store", "Search", "Criteria", "Rank", "Score", "Page", "Filter");
        }
    }
}
