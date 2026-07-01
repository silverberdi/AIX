using System.Reflection;
using AIX.Governance.Domain;
using FluentAssertions;

namespace AIX.Governance.Tests;

public class GovernanceBoundaryTests
{
    [Fact]
    public void policy_registry_types_live_in_the_governance_domain_assembly()
    {
        var types = new[]
        {
            typeof(GovernancePolicy),
            typeof(GovernancePolicyId),
            typeof(GovernancePolicyType),
            typeof(GovernancePolicyState),
            typeof(GovernanceErrors)
        };

        foreach (var type in types)
        {
            type.Assembly.GetName().Name.Should().Be("AIX.Governance");
            type.Namespace.Should().Be("AIX.Governance.Domain");
        }
    }

    [Fact]
    public void governance_references_sharedkernel_only()
    {
        var assembly = typeof(GovernancePolicy).Assembly;
        var referencedNames = assembly.GetReferencedAssemblies().Select(a => a.Name).ToList();

        assembly.GetName().Name.Should().Be("AIX.Governance");
        referencedNames.Should().Contain("AIX.SharedKernel");
        referencedNames.Should().NotContain("AIX.Documents");
        referencedNames.Should().NotContain("AIX.Documents.Contracts");
        referencedNames.Should().NotContain("AIX.Metadata");
        referencedNames.Should().NotContain("AIX.Metadata.Contracts");
        referencedNames.Should().NotContain("AIX.Search");
        referencedNames.Should().NotContain("AIX.Search.Contracts");
        referencedNames.Should().NotContain("AIX.Security");
        referencedNames.Should().NotContain("AIX.Security.Contracts");
    }

    [Fact]
    public void governance_policy_exposes_no_execution_or_lifecycle_transition_members()
    {
        var forbiddenNames = new[]
        {
            "Evaluate", "Execute", "Apply", "Assign", "Resolve", "Compute",
            "Activate", "Disable", "Archive"
        };

        var declaredMembers = typeof(GovernancePolicy)
            .GetMembers(BindingFlags.Public | BindingFlags.Instance | BindingFlags.Static | BindingFlags.DeclaredOnly)
            .Select(m => m.Name);

        foreach (var name in declaredMembers)
        {
            name.Should().NotContainAny(forbiddenNames);
        }
    }
}
