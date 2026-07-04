using System.Reflection;
using System.Xml.Linq;
using AIX.Operational.Domain;
using FluentAssertions;

namespace AIX.Operational.Tests;

public class OperationalBoundaryTests
{
    [Fact]
    public void operational_domain_types_live_in_the_operational_domain_assembly()
    {
        var types = new[]
        {
            typeof(OperationalWorkspace),
            typeof(OperationalWorkspaceId),
            typeof(OperationalWorkspaceName),
            typeof(OperationalWorkspacePurpose),
            typeof(OperationalWorkspaceScope),
            typeof(OperationalWidgetDefinition),
            typeof(OperationalWidgetId),
            typeof(OperationalWidgetTitle),
            typeof(OperationalWidgetType),
            typeof(OperationalWidgetConfiguration),
            typeof(OperationalErrors)
        };

        foreach (var type in types)
        {
            type.Assembly.GetName().Name.Should().Be("AIX.Operational");
            type.Namespace.Should().Be("AIX.Operational.Domain");
        }
    }

    [Fact]
    public void operational_references_sharedkernel_only()
    {
        var assembly = typeof(OperationalWorkspace).Assembly;
        var referencedNames = assembly.GetReferencedAssemblies().Select(a => a.Name).ToList();

        assembly.GetName().Name.Should().Be("AIX.Operational");
        referencedNames.Should().Contain("AIX.SharedKernel");
        referencedNames.Should().NotContain("AIX.Documents");
        referencedNames.Should().NotContain("AIX.Documents.Contracts");
        referencedNames.Should().NotContain("AIX.Metadata");
        referencedNames.Should().NotContain("AIX.Metadata.Contracts");
        referencedNames.Should().NotContain("AIX.Search");
        referencedNames.Should().NotContain("AIX.Search.Contracts");
        referencedNames.Should().NotContain("AIX.Security");
        referencedNames.Should().NotContain("AIX.Security.Contracts");
        referencedNames.Should().NotContain("AIX.Governance");
        referencedNames.Should().NotContain("AIX.Workflow");
    }

    [Fact]
    public void operational_tests_references_operational_and_test_packages_only()
    {
        var projectPath = FindTestProjectPath();
        var document = XDocument.Load(projectPath);
        var projectReferences = document
            .Descendants("ProjectReference")
            .Select(element =>
            {
                var include = element.Attribute("Include")!.Value.Replace('\\', Path.DirectorySeparatorChar);
                return Path.GetFileNameWithoutExtension(include);
            })
            .ToList();

        projectReferences.Should().Contain("AIX.Operational");
        projectReferences.Should().NotContain("AIX.Documents");
        projectReferences.Should().NotContain("AIX.Documents.Contracts");
        projectReferences.Should().NotContain("AIX.Metadata");
        projectReferences.Should().NotContain("AIX.Metadata.Contracts");
        projectReferences.Should().NotContain("AIX.Search");
        projectReferences.Should().NotContain("AIX.Search.Contracts");
        projectReferences.Should().NotContain("AIX.Security");
        projectReferences.Should().NotContain("AIX.Security.Contracts");
        projectReferences.Should().NotContain("AIX.Governance");
        projectReferences.Should().NotContain("AIX.Workflow");
        projectReferences.Should().NotContain("AIX.Operational.Contracts");
    }

    [Fact]
    public void operational_contracts_project_does_not_exist_in_solution()
    {
        var solutionPath = FindSolutionPath();

        File.Exists(solutionPath).Should().BeTrue();
        File.ReadAllText(solutionPath).Should().NotContain("AIX.Operational.Contracts");
    }

    [Fact]
    public void operational_workspace_exposes_no_ui_persistence_or_execution_members()
    {
        var forbiddenNames = new[]
        {
            "Dashboard", "Component", "Screen", "Render",
            "Repository", "Persist", "Save", "Load",
            "Processor", "Executor", "Job", "Worker"
        };

        var workspaceTypes = new[]
        {
            typeof(OperationalWorkspace),
            typeof(OperationalWorkspaceName),
            typeof(OperationalWorkspacePurpose),
            typeof(OperationalWorkspaceScope)
        };

        foreach (var type in workspaceTypes)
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
    public void operational_widget_exposes_no_ui_persistence_or_execution_members()
    {
        var forbiddenNames = new[]
        {
            "Dashboard", "Component", "Screen", "Render", "Panel", "Table",
            "Repository", "Persist", "Save", "Load",
            "Processor", "Executor", "Job", "Worker"
        };

        var widgetTypes = new[]
        {
            typeof(OperationalWidgetDefinition),
            typeof(OperationalWidgetTitle),
            typeof(OperationalWidgetType),
            typeof(OperationalWidgetConfiguration)
        };

        foreach (var type in widgetTypes)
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
    public void operational_workspace_types_do_not_reference_forbidden_bounded_context_namespaces()
    {
        var forbiddenNamespacePrefixes = new[]
        {
            "AIX.Documents",
            "AIX.Metadata",
            "AIX.Search",
            "AIX.Security",
            "AIX.Governance",
            "AIX.Workflow"
        };

        var workspaceTypes = new[]
        {
            typeof(OperationalWorkspace),
            typeof(OperationalWorkspaceId),
            typeof(OperationalWorkspaceName),
            typeof(OperationalWorkspacePurpose),
            typeof(OperationalWorkspaceScope)
        };

        foreach (var type in workspaceTypes)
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
    public void operational_widget_types_do_not_reference_forbidden_bounded_context_namespaces()
    {
        var forbiddenNamespacePrefixes = new[]
        {
            "AIX.Documents",
            "AIX.Metadata",
            "AIX.Search",
            "AIX.Security",
            "AIX.Governance",
            "AIX.Workflow"
        };

        var widgetTypes = new[]
        {
            typeof(OperationalWidgetDefinition),
            typeof(OperationalWidgetId),
            typeof(OperationalWidgetTitle),
            typeof(OperationalWidgetType),
            typeof(OperationalWidgetConfiguration)
        };

        foreach (var type in widgetTypes)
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

    private static string FindSolutionPath()
    {
        var directory = new DirectoryInfo(AppContext.BaseDirectory);

        while (directory is not null)
        {
            var candidate = Path.Combine(directory.FullName, "AIX.sln");
            if (File.Exists(candidate))
            {
                return candidate;
            }

            directory = directory.Parent;
        }

        throw new InvalidOperationException("Could not locate AIX.sln.");
    }

    private static string FindTestProjectPath()
    {
        var directory = new DirectoryInfo(AppContext.BaseDirectory);

        while (directory is not null)
        {
            var candidate = Path.Combine(directory.FullName, "AIX.Operational.Tests.csproj");
            if (File.Exists(candidate))
            {
                return candidate;
            }

            directory = directory.Parent;
        }

        throw new InvalidOperationException("Could not locate AIX.Operational.Tests.csproj.");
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
