using System.Reflection;
using AIX.Governance.Application;
using AIX.Governance.Domain;
using FluentAssertions;

namespace AIX.Governance.Tests;

public class GovernanceApplicationPortSurfaceTests
{
    private static readonly string[] ForbiddenNamespacePrefixes =
    [
        "AIX.Documents",
        "AIX.Metadata",
        "AIX.Search",
        "AIX.Security"
    ];

    private static readonly string[] PolicyResolverForbiddenMembers =
    [
        "Execute", "Evaluate", "Apply", "Save", "Load", "Persist", "Repository", "Store",
        "Publish", "Enqueue", "Dispatch", "Outbox", "Bus", "Query", "GetBindings"
    ];

    private static readonly string[] AuditRecorderForbiddenMembers =
    [
        "Save", "Persist", "Publish", "Enqueue", "Dispatch", "Outbox", "Bus", "Append"
    ];

    [Fact]
    public void governance_policy_resolver_exposes_only_resolve_scope_to_policy_identities()
    {
        var methods = typeof(IGovernancePolicyResolver)
            .GetMethods(BindingFlags.Public | BindingFlags.Instance)
            .ToArray();

        methods.Should().ContainSingle();

        var resolve = methods.Single();
        resolve.Name.Should().Be("Resolve");
        resolve.ReturnType.Should().Be(typeof(IReadOnlyCollection<GovernancePolicyId>));

        var parameterTypes = resolve.GetParameters().Select(p => p.ParameterType).ToArray();
        parameterTypes.Should().Equal(typeof(GovernanceScopeReference));
    }

    [Fact]
    public void governance_policy_resolver_exposes_no_forbidden_member()
    {
        var memberNames = typeof(IGovernancePolicyResolver)
            .GetMembers(BindingFlags.Public | BindingFlags.Instance | BindingFlags.Static)
            .Select(m => m.Name);

        foreach (var name in memberNames)
        {
            name.Should().NotContainAny(PolicyResolverForbiddenMembers);
        }
    }

    [Fact]
    public void governance_policy_resolver_referenced_types_do_not_use_forbidden_namespaces()
    {
        AssertNoForbiddenNamespaceReferences(typeof(IGovernancePolicyResolver));
    }

    [Fact]
    public void governance_audit_event_recorder_exposes_only_record_audit_event()
    {
        var methods = typeof(IGovernanceAuditEventRecorder)
            .GetMethods(BindingFlags.Public | BindingFlags.Instance)
            .ToArray();

        methods.Should().ContainSingle();

        var record = methods.Single();
        record.Name.Should().Be("Record");
        record.ReturnType.Should().Be(typeof(void));

        var parameterTypes = record.GetParameters().Select(p => p.ParameterType).ToArray();
        parameterTypes.Should().Equal(typeof(GovernanceAuditEvent));
    }

    [Fact]
    public void governance_audit_event_recorder_exposes_no_forbidden_member()
    {
        var memberNames = typeof(IGovernanceAuditEventRecorder)
            .GetMembers(BindingFlags.Public | BindingFlags.Instance | BindingFlags.Static)
            .Select(m => m.Name);

        foreach (var name in memberNames)
        {
            name.Should().NotContainAny(AuditRecorderForbiddenMembers);
        }
    }

    [Fact]
    public void governance_audit_event_recorder_referenced_types_do_not_use_forbidden_namespaces()
    {
        AssertNoForbiddenNamespaceReferences(typeof(IGovernanceAuditEventRecorder));
    }

    [Fact]
    public void no_governance_scope_binding_reader_port_exists()
    {
        var bindingReaderInterfaces = typeof(GovernancePolicy).Assembly
            .GetTypes()
            .Where(t => t.IsInterface)
            .Where(t => t.Name.Contains("Binding", StringComparison.Ordinal)
                && t.Name.Contains("Reader", StringComparison.Ordinal))
            .Select(t => t.Name);

        bindingReaderInterfaces.Should().BeEmpty();
    }

    private static void AssertNoForbiddenNamespaceReferences(Type root)
    {
        foreach (var referencedType in EnumerateReferencedTypes(root))
        {
            if (referencedType.Namespace is null)
            {
                continue;
            }

            foreach (var prefix in ForbiddenNamespacePrefixes)
            {
                referencedType.Namespace.Should().NotStartWith(prefix);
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

            foreach (var method in current.GetMethods(BindingFlags.Public | BindingFlags.Instance))
            {
                Enqueue(method.ReturnType);

                foreach (var parameter in method.GetParameters())
                {
                    Enqueue(parameter.ParameterType);
                }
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
