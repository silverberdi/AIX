using System.Reflection;
using AIX.Governance.Application;
using AIX.Governance.Domain;
using FluentAssertions;

namespace AIX.Governance.Tests;

public class GovernanceBoundaryTests
{
    [Fact]
    public void governance_domain_types_live_in_the_governance_domain_assembly()
    {
        var types = new[]
        {
            typeof(GovernancePolicy),
            typeof(GovernancePolicyId),
            typeof(GovernancePolicyType),
            typeof(GovernancePolicyState),
            typeof(GovernanceErrors),
            typeof(RetentionPolicyDefinition),
            typeof(RetentionDuration),
            typeof(RetentionTrigger),
            typeof(StorageTierIntent),
            typeof(GovernanceAuditEvent),
            typeof(GovernanceAuditEventId),
            typeof(GovernanceAuditEventType),
            typeof(GovernanceAuditActorReference),
            typeof(GovernanceAuditTargetReference),
            typeof(GovernanceAuditCorrelationId),
            typeof(GovernanceAuditCausationId),
            typeof(GovernanceAuditDetails),
            typeof(GovernanceScopeBinding),
            typeof(GovernanceScopeBindingId),
            typeof(GovernanceScopeReference)
        };

        foreach (var type in types)
        {
            type.Assembly.GetName().Name.Should().Be("AIX.Governance");
            type.Namespace.Should().Be("AIX.Governance.Domain");
        }
    }

    [Fact]
    public void governance_application_port_types_live_in_the_governance_application_layer()
    {
        var types = new[]
        {
            typeof(IGovernancePolicyResolver),
            typeof(EmptyGovernancePolicyResolver),
            typeof(IGovernanceAuditEventRecorder),
            typeof(NoOpGovernanceAuditEventRecorder)
        };

        foreach (var type in types)
        {
            type.Assembly.GetName().Name.Should().Be("AIX.Governance");
            type.Namespace.Should().Be("AIX.Governance.Application");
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

    [Fact]
    public void retention_policy_definition_exposes_no_execution_scheduling_or_disposition_members()
    {
        var forbiddenNames = new[]
        {
            "Evaluate", "Execute", "Apply", "Compute", "Schedule", "Disposition",
            "DisposeContent", "Destroy", "Delete", "DeleteContent", "Enforce",
            "Move", "MoveTier", "Transition", "TransitionTier", "Expire"
        };

        var declaredMembers = typeof(RetentionPolicyDefinition)
            .GetMembers(BindingFlags.Public | BindingFlags.Instance | BindingFlags.Static | BindingFlags.DeclaredOnly)
            .Select(m => m.Name);

        foreach (var name in declaredMembers)
        {
            name.Should().NotContainAny(forbiddenNames);
        }
    }

    [Fact]
    public void retention_types_do_not_reference_forbidden_bounded_context_namespaces()
    {
        var forbiddenNamespacePrefixes = new[]
        {
            "AIX.Documents",
            "AIX.Metadata",
            "AIX.Search",
            "AIX.Security"
        };

        var retentionTypes = new[]
        {
            typeof(RetentionPolicyDefinition),
            typeof(RetentionDuration),
            typeof(RetentionTrigger),
            typeof(StorageTierIntent)
        };

        foreach (var type in retentionTypes)
        {
            foreach (var referencedType in EnumerateReferencedTypes(type))
            {
                if (referencedType.Namespace is null)
                {
                    continue;
                }

                foreach (var prefix in forbiddenNamespacePrefixes)
                {
                    referencedType.Namespace.Should().NotStartWith(prefix);
                }
            }
        }
    }

    [Fact]
    public void audit_types_do_not_reference_forbidden_bounded_context_namespaces()
    {
        var forbiddenNamespacePrefixes = new[]
        {
            "AIX.Documents",
            "AIX.Metadata",
            "AIX.Search",
            "AIX.Security"
        };

        var auditTypes = new[]
        {
            typeof(GovernanceAuditEvent),
            typeof(GovernanceAuditEventId),
            typeof(GovernanceAuditEventType),
            typeof(GovernanceAuditActorReference),
            typeof(GovernanceAuditTargetReference),
            typeof(GovernanceAuditCorrelationId),
            typeof(GovernanceAuditCausationId),
            typeof(GovernanceAuditDetails)
        };

        foreach (var type in auditTypes)
        {
            foreach (var referencedType in EnumerateReferencedTypes(type))
            {
                if (referencedType.Namespace is null)
                {
                    continue;
                }

                foreach (var prefix in forbiddenNamespacePrefixes)
                {
                    referencedType.Namespace.Should().NotStartWith(prefix);
                }
            }
        }
    }

    [Fact]
    public void scope_binding_types_do_not_reference_forbidden_bounded_context_namespaces()
    {
        var forbiddenNamespacePrefixes = new[]
        {
            "AIX.Documents",
            "AIX.Metadata",
            "AIX.Search",
            "AIX.Security"
        };

        var scopeBindingTypes = new[]
        {
            typeof(GovernanceScopeBinding),
            typeof(GovernanceScopeBindingId),
            typeof(GovernanceScopeReference)
        };

        foreach (var type in scopeBindingTypes)
        {
            foreach (var referencedType in EnumerateReferencedTypes(type))
            {
                if (referencedType.Namespace is null)
                {
                    continue;
                }

                foreach (var prefix in forbiddenNamespacePrefixes)
                {
                    referencedType.Namespace.Should().NotStartWith(prefix);
                }
            }
        }
    }

    [Fact]
    public void scope_binding_types_expose_no_persistence_resolution_messaging_or_runtime_members()
    {
        var forbiddenNames = new[]
        {
            "Save", "Publish", "Emit", "Resolve", "Execute", "Enqueue", "Dispatch", "Persist", "Append", "Outbox", "Bus"
        };

        var scopeBindingTypes = new[]
        {
            typeof(GovernanceScopeBinding),
            typeof(GovernanceScopeBindingId),
            typeof(GovernanceScopeReference)
        };

        foreach (var type in scopeBindingTypes)
        {
            var declaredMembers = type
                .GetMembers(BindingFlags.Public | BindingFlags.Instance | BindingFlags.Static | BindingFlags.DeclaredOnly)
                .Select(m => m.Name);

            foreach (var name in declaredMembers)
            {
                name.Should().NotContainAny(forbiddenNames);
            }
        }
    }

    [Fact]
    public void audit_types_expose_no_persistence_outbox_or_messaging_members()
    {
        var forbiddenNames = new[]
        {
            "Save", "Publish", "Emit", "Enqueue", "Dispatch", "Persist", "Append", "Outbox", "Bus"
        };

        var auditTypes = new[]
        {
            typeof(GovernanceAuditEvent),
            typeof(GovernanceAuditActorReference),
            typeof(GovernanceAuditTargetReference),
            typeof(GovernanceAuditCorrelationId),
            typeof(GovernanceAuditCausationId),
            typeof(GovernanceAuditDetails)
        };

        foreach (var type in auditTypes)
        {
            var declaredMembers = type
                .GetMembers(BindingFlags.Public | BindingFlags.Instance | BindingFlags.Static | BindingFlags.DeclaredOnly)
                .Select(m => m.Name);

            foreach (var name in declaredMembers)
            {
                name.Should().NotContainAny(forbiddenNames);
            }
        }
    }

    private static IEnumerable<Type> EnumerateReferencedTypes(Type root)
    {
        var visited = new HashSet<Type>();
        var queue = new Queue<Type>();

        void Enqueue(Type type)
        {
            if (!visited.Add(type))
            {
                return;
            }

            queue.Enqueue(type);
        }

        Enqueue(root);

        while (queue.Count > 0)
        {
            var current = queue.Dequeue();
            yield return current;

            foreach (var property in current.GetProperties(BindingFlags.Public | BindingFlags.Instance))
            {
                Enqueue(property.PropertyType);
            }

            foreach (var field in current.GetFields(BindingFlags.Public | BindingFlags.Instance))
            {
                Enqueue(field.FieldType);
            }

            if (current.IsGenericType)
            {
                foreach (var argument in current.GetGenericArguments())
                {
                    Enqueue(argument);
                }
            }
        }
    }
}
