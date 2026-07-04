using System.Reflection;
using AIX.Operational.Application;
using AIX.Operational.Domain;
using FluentAssertions;

namespace AIX.Operational.Tests;

public class OperationalApplicationPortSurfaceTests
{
    private static readonly string[] ForbiddenNamespacePrefixes =
    [
        "AIX.Documents",
        "AIX.Metadata",
        "AIX.Search",
        "AIX.Security",
        "AIX.Governance",
        "AIX.Workflow"
    ];

    private static readonly string[] ReaderForbiddenMembers =
    [
        "Define", "Register", "Save", "Load", "Persist", "Execute", "Plan", "Process",
        "Publish", "Enqueue", "Dispatch", "Outbox", "Bus", "Query", "Search", "Match",
        "Rank", "Score", "Render", "Repository", "Store"
    ];

    [Fact]
    public void operational_workspace_definition_reader_exposes_only_read_workspace_id_to_definition()
    {
        var methods = typeof(IOperationalWorkspaceDefinitionReader)
            .GetMethods(BindingFlags.Public | BindingFlags.Instance)
            .ToArray();

        methods.Should().ContainSingle();

        var read = methods.Single();
        read.Name.Should().Be("Read");
        read.ReturnType.Should().Be(typeof(OperationalWorkspaceDefinition));

        var parameterTypes = read.GetParameters().Select(p => p.ParameterType).ToArray();
        parameterTypes.Should().Equal(typeof(OperationalWorkspaceId));
    }

    [Fact]
    public void operational_workspace_definition_reader_exposes_no_forbidden_member()
    {
        var memberNames = typeof(IOperationalWorkspaceDefinitionReader)
            .GetMembers(BindingFlags.Public | BindingFlags.Instance | BindingFlags.Static)
            .Select(m => m.Name);

        foreach (var name in memberNames)
        {
            name.Should().NotContainAny(ReaderForbiddenMembers);
        }
    }

    [Fact]
    public void operational_workspace_definition_reader_referenced_types_do_not_use_forbidden_namespaces()
    {
        AssertNoForbiddenNamespaceReferences(typeof(IOperationalWorkspaceDefinitionReader));
    }

    [Fact]
    public void no_write_or_define_port_exists_in_operational_application_layer()
    {
        var writeDefinePorts = typeof(OperationalWorkspace).Assembly
            .GetTypes()
            .Where(t => t.IsInterface)
            .Where(t => t.Namespace == "AIX.Operational.Application")
            .Where(t => t.Name.Contains("Registrar", StringComparison.Ordinal)
                || t.Name.Contains("Writer", StringComparison.Ordinal)
                || t.Name.Contains("Definer", StringComparison.Ordinal))
            .Select(t => t.Name);

        writeDefinePorts.Should().BeEmpty();
    }

    [Fact]
    public void no_repository_or_store_port_exists_in_operational_assembly()
    {
        var repositoryPorts = typeof(OperationalWorkspace).Assembly
            .GetTypes()
            .Where(t => t.IsInterface)
            .Where(t => t.Name.Contains("Repository", StringComparison.Ordinal)
                || t.Name.Contains("Store", StringComparison.Ordinal))
            .Select(t => t.Name);

        repositoryPorts.Should().BeEmpty();
    }

    [Fact]
    public void no_separate_widget_queue_or_bulk_reader_port_exists()
    {
        var separateReaderPorts = typeof(OperationalWorkspace).Assembly
            .GetTypes()
            .Where(t => t.IsInterface)
            .Where(t => t.Name.Contains("Reader", StringComparison.Ordinal)
                && t != typeof(IOperationalWorkspaceDefinitionReader))
            .Select(t => t.Name);

        separateReaderPorts.Should().BeEmpty();
    }

    [Fact]
    public void no_provider_or_planner_port_exists_in_operational_assembly()
    {
        var runtimePorts = typeof(OperationalWorkspace).Assembly
            .GetTypes()
            .Where(t => t.IsInterface)
            .Where(t => t.Name.Contains("Provider", StringComparison.Ordinal)
                || t.Name.Contains("Planner", StringComparison.Ordinal)
                || t.Name.Contains("Processor", StringComparison.Ordinal)
                || t.Name.Contains("Worker", StringComparison.Ordinal))
            .Select(t => t.Name);

        runtimePorts.Should().BeEmpty();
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
