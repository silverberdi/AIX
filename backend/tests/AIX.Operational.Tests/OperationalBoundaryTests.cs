using System.Reflection;
using System.Xml.Linq;
using AIX.Operational.Application;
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
            typeof(OperationalQueue),
            typeof(OperationalQueueId),
            typeof(OperationalQueueName),
            typeof(OperationalQueueKind),
            typeof(OperationalQueueScope),
            typeof(OperationalQueuePriorityIntent),
            typeof(BulkOperationIntent),
            typeof(BulkOperationIntentId),
            typeof(BulkOperationKind),
            typeof(BulkOperationTargetScope),
            typeof(BulkOperationTargetGroupingIntent),
            typeof(BulkOperationSafetyIntent),
            typeof(BulkOperationReason),
            typeof(OperationalErrors)
        };

        foreach (var type in types)
        {
            type.Assembly.GetName().Name.Should().Be("AIX.Operational");
            type.Namespace.Should().Be("AIX.Operational.Domain");
        }
    }

    [Fact]
    public void operational_application_port_types_live_in_the_operational_application_layer()
    {
        var types = new[]
        {
            typeof(OperationalWorkspaceDefinition),
            typeof(IOperationalWorkspaceDefinitionReader),
            typeof(EmptyOperationalWorkspaceDefinitionReader)
        };

        foreach (var type in types)
        {
            type.Assembly.GetName().Name.Should().Be("AIX.Operational");
            type.Namespace.Should().Be("AIX.Operational.Application");
        }
    }

    [Fact]
    public void slice_041_did_not_introduce_new_domain_types()
    {
        typeof(OperationalWorkspaceDefinition).Namespace.Should().NotBe("AIX.Operational.Domain");

        var domainPublicTypes = typeof(OperationalWorkspace).Assembly
            .GetTypes()
            .Where(t => t is { Namespace: "AIX.Operational.Domain", IsPublic: true })
            .Select(t => t.Name)
            .OrderBy(name => name)
            .ToArray();

        domainPublicTypes.Should().NotContain(nameof(OperationalWorkspaceDefinition));
        domainPublicTypes.Should().HaveCount(24);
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

    [Fact]
    public void operational_queue_exposes_no_ui_persistence_or_execution_members()
    {
        var forbiddenNames = new[]
        {
            "Dashboard", "Component", "Screen", "Render", "Panel", "Table",
            "Repository", "Persist", "Save", "Load", "DbContext", "Store",
            "Processor", "Executor", "Job", "Worker", "Dispatcher", "Handler", "Scheduler"
        };

        var queueTypes = new[]
        {
            typeof(OperationalQueue),
            typeof(OperationalQueueName),
            typeof(OperationalQueueKind),
            typeof(OperationalQueueScope),
            typeof(OperationalQueuePriorityIntent)
        };

        foreach (var type in queueTypes)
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
    public void operational_queue_types_do_not_reference_forbidden_bounded_context_namespaces()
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

        var queueTypes = new[]
        {
            typeof(OperationalQueue),
            typeof(OperationalQueueId),
            typeof(OperationalQueueName),
            typeof(OperationalQueueKind),
            typeof(OperationalQueueScope),
            typeof(OperationalQueuePriorityIntent)
        };

        foreach (var type in queueTypes)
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
    public void operational_queue_does_not_couple_to_widget_types()
    {
        var queueReferencedTypes = EnumerateReferencedTypes(typeof(OperationalQueue)).ToList();

        queueReferencedTypes.Should().NotContain(typeof(OperationalWidgetDefinition));
        queueReferencedTypes.Should().NotContain(typeof(OperationalWidgetId));
        queueReferencedTypes.Should().NotContain(typeof(OperationalWidgetTitle));
        queueReferencedTypes.Should().NotContain(typeof(OperationalWidgetType));
        queueReferencedTypes.Should().NotContain(typeof(OperationalWidgetConfiguration));
    }

    [Fact]
    public void operational_queue_does_not_expose_search_criteria_or_membership_collection_surface()
    {
        var queueTypes = new[]
        {
            typeof(OperationalQueue),
            typeof(OperationalQueueName),
            typeof(OperationalQueueKind),
            typeof(OperationalQueueScope),
            typeof(OperationalQueuePriorityIntent)
        };

        foreach (var type in queueTypes)
        {
            foreach (var property in type.GetProperties(BindingFlags.Public | BindingFlags.Instance))
            {
                property.Name.Should().NotContain("SearchCriteria");
                property.Name.Should().NotContain("Member");
                property.Name.Should().NotContain("Document");

                if (property.PropertyType.IsGenericType)
                {
                    var genericDefinition = property.PropertyType.GetGenericTypeDefinition();
                    genericDefinition.Should().NotBe(typeof(IReadOnlyCollection<>));
                    genericDefinition.Should().NotBe(typeof(IEnumerable<>));
                    genericDefinition.Should().NotBe(typeof(ICollection<>));
                    genericDefinition.Should().NotBe(typeof(IList<>));
                }
            }
        }
    }

    [Fact]
    public void bulk_operation_intent_exposes_no_ui_persistence_or_execution_members()
    {
        var forbiddenNames = new[]
        {
            "Dashboard", "Component", "Screen", "Render", "Panel", "Table",
            "Repository", "Persist", "Save", "Load", "DbContext", "Store",
            "Processor", "Executor", "Job", "Worker", "Dispatcher", "Handler", "Scheduler",
            "Command", "Execute", "Execution", "Pending", "Running", "Completed", "Failed",
            "Status", "State", "SubmittedAt", "CompletedAt", "Lifecycle"
        };

        var bulkIntentTypes = new[]
        {
            typeof(BulkOperationIntent),
            typeof(BulkOperationKind),
            typeof(BulkOperationTargetScope),
            typeof(BulkOperationTargetGroupingIntent),
            typeof(BulkOperationSafetyIntent),
            typeof(BulkOperationReason)
        };

        foreach (var type in bulkIntentTypes)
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
    public void bulk_operation_intent_types_do_not_reference_forbidden_bounded_context_namespaces()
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

        var bulkIntentTypes = new[]
        {
            typeof(BulkOperationIntent),
            typeof(BulkOperationIntentId),
            typeof(BulkOperationKind),
            typeof(BulkOperationTargetScope),
            typeof(BulkOperationTargetGroupingIntent),
            typeof(BulkOperationSafetyIntent),
            typeof(BulkOperationReason)
        };

        foreach (var type in bulkIntentTypes)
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
    public void bulk_operation_intent_does_not_couple_to_widget_or_queue_types()
    {
        var bulkIntentReferencedTypes = EnumerateReferencedTypes(typeof(BulkOperationIntent)).ToList();

        bulkIntentReferencedTypes.Should().NotContain(typeof(OperationalWidgetDefinition));
        bulkIntentReferencedTypes.Should().NotContain(typeof(OperationalWidgetId));
        bulkIntentReferencedTypes.Should().NotContain(typeof(OperationalWidgetTitle));
        bulkIntentReferencedTypes.Should().NotContain(typeof(OperationalWidgetType));
        bulkIntentReferencedTypes.Should().NotContain(typeof(OperationalWidgetConfiguration));
        bulkIntentReferencedTypes.Should().NotContain(typeof(OperationalQueue));
        bulkIntentReferencedTypes.Should().NotContain(typeof(OperationalQueueId));
        bulkIntentReferencedTypes.Should().NotContain(typeof(OperationalQueueName));
        bulkIntentReferencedTypes.Should().NotContain(typeof(OperationalQueueKind));
        bulkIntentReferencedTypes.Should().NotContain(typeof(OperationalQueueScope));
        bulkIntentReferencedTypes.Should().NotContain(typeof(OperationalQueuePriorityIntent));
    }

    [Fact]
    public void bulk_operation_intent_does_not_expose_search_criteria_or_target_collection_surface()
    {
        var bulkIntentTypes = new[]
        {
            typeof(BulkOperationIntent),
            typeof(BulkOperationKind),
            typeof(BulkOperationTargetScope),
            typeof(BulkOperationTargetGroupingIntent),
            typeof(BulkOperationSafetyIntent),
            typeof(BulkOperationReason)
        };

        foreach (var type in bulkIntentTypes)
        {
            foreach (var property in type.GetProperties(BindingFlags.Public | BindingFlags.Instance))
            {
                property.Name.Should().NotContain("SearchCriteria");
                property.Name.Should().NotContain("SearchDocument");
                property.Name.Should().NotContain("DocumentId");
                property.Name.Should().NotContain("Member");
                property.Name.Should().NotContain("Targets");

                if (property.PropertyType.IsGenericType)
                {
                    var genericDefinition = property.PropertyType.GetGenericTypeDefinition();
                    genericDefinition.Should().NotBe(typeof(IReadOnlyCollection<>));
                    genericDefinition.Should().NotBe(typeof(IEnumerable<>));
                    genericDefinition.Should().NotBe(typeof(ICollection<>));
                    genericDefinition.Should().NotBe(typeof(IList<>));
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
