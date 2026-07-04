using System.Reflection;
using AIX.Operational.Application;
using AIX.Operational.Domain;
using AIX.SharedKernel.Primitives;
using FluentAssertions;

namespace AIX.Operational.Tests;

public class OperationalWorkspaceDefinitionTests
{
    private static OperationalWorkspace ValidWorkspace() =>
        OperationalWorkspace.Create(
            OperationalWorkspaceId.New(),
            OperationalWorkspaceName.Create("Invoice queue").Value!,
            OperationalWorkspacePurpose.Create("Review open invoices").Value!,
            OperationalWorkspaceScope.Create("tenant-a/workspace-b").Value!).Value!;

    private static OperationalWidgetDefinition ValidWidget() =>
        OperationalWidgetDefinition.Create(
            OperationalWidgetId.New(),
            OperationalWorkspaceId.New(),
            OperationalWidgetTitle.Create("Open invoices").Value!,
            OperationalWidgetType.Summary,
            OperationalWidgetConfiguration.Create("{\"intent\":\"count\"}").Value!).Value!;

    private static OperationalQueue ValidQueue() =>
        OperationalQueue.Create(
            OperationalQueueId.New(),
            OperationalWorkspaceId.New(),
            OperationalQueueName.Create("Invoice review").Value!,
            OperationalQueueKind.Inbox,
            OperationalQueueScope.Create("status:open").Value!,
            OperationalQueuePriorityIntent.Create(1).Value!).Value!;

    private static BulkOperationIntent ValidBulkIntent() =>
        BulkOperationIntent.Create(
            BulkOperationIntentId.New(),
            OperationalWorkspaceId.New(),
            BulkOperationKind.Assign,
            BulkOperationTargetScope.Create("status:open").Value!,
            BulkOperationTargetGroupingIntent.ExplicitSelection,
            BulkOperationSafetyIntent.Create(100, true, true).Value!).Value!;

    [Fact]
    public void type_lives_in_operational_application_namespace()
    {
        typeof(OperationalWorkspaceDefinition).Assembly.GetName().Name.Should().Be("AIX.Operational");
        typeof(OperationalWorkspaceDefinition).Namespace.Should().Be("AIX.Operational.Application");
    }

    [Fact]
    public void type_is_not_a_domain_entity_or_value_object()
    {
        typeof(OperationalWorkspaceDefinition).IsSealed.Should().BeTrue();
        typeof(Entity<>).IsAssignableFrom(typeof(OperationalWorkspaceDefinition)).Should().BeFalse();
        typeof(ValueObject).IsAssignableFrom(typeof(OperationalWorkspaceDefinition)).Should().BeFalse();
    }

    [Fact]
    public void create_carries_workspace_and_collections()
    {
        var workspace = ValidWorkspace();
        var widgets = new[] { ValidWidget(), ValidWidget() };
        var queues = new[] { ValidQueue() };
        var bulkIntents = new[] { ValidBulkIntent() };

        var definition = OperationalWorkspaceDefinition.Create(workspace, widgets, queues, bulkIntents);

        definition.Workspace.Should().BeSameAs(workspace);
        definition.Widgets.Should().BeEquivalentTo(widgets);
        definition.Queues.Should().BeEquivalentTo(queues);
        definition.BulkOperationIntents.Should().BeEquivalentTo(bulkIntents);
    }

    [Fact]
    public void create_defensive_copies_collections_isolating_caller_mutations()
    {
        var widgets = new List<OperationalWidgetDefinition> { ValidWidget() };
        var queues = new List<OperationalQueue> { ValidQueue() };
        var bulkIntents = new List<BulkOperationIntent> { ValidBulkIntent() };

        var definition = OperationalWorkspaceDefinition.Create(
            ValidWorkspace(),
            widgets,
            queues,
            bulkIntents);

        widgets.Add(ValidWidget());
        queues.Add(ValidQueue());
        bulkIntents.Add(ValidBulkIntent());

        definition.Widgets.Should().HaveCount(1);
        definition.Queues.Should().HaveCount(1);
        definition.BulkOperationIntents.Should().HaveCount(1);
    }

    [Fact]
    public void create_with_null_workspace_throws()
    {
        var act = () => OperationalWorkspaceDefinition.Create(
            null!,
            Array.Empty<OperationalWidgetDefinition>(),
            Array.Empty<OperationalQueue>(),
            Array.Empty<BulkOperationIntent>());

        act.Should().Throw<ArgumentNullException>();
    }

    [Fact]
    public void create_with_null_widgets_throws()
    {
        var act = () => OperationalWorkspaceDefinition.Create(
            ValidWorkspace(),
            null!,
            Array.Empty<OperationalQueue>(),
            Array.Empty<BulkOperationIntent>());

        act.Should().Throw<ArgumentNullException>();
    }

    [Fact]
    public void create_with_null_queues_throws()
    {
        var act = () => OperationalWorkspaceDefinition.Create(
            ValidWorkspace(),
            Array.Empty<OperationalWidgetDefinition>(),
            null!,
            Array.Empty<BulkOperationIntent>());

        act.Should().Throw<ArgumentNullException>();
    }

    [Fact]
    public void create_with_null_bulk_intents_throws()
    {
        var act = () => OperationalWorkspaceDefinition.Create(
            ValidWorkspace(),
            Array.Empty<OperationalWidgetDefinition>(),
            Array.Empty<OperationalQueue>(),
            null!);

        act.Should().Throw<ArgumentNullException>();
    }

    [Fact]
    public void surface_exposes_no_forbidden_behavior_members()
    {
        var forbiddenNames = new[]
        {
            "Save", "Load", "Persist", "Repository", "Store",
            "Process", "Execute", "Plan", "Publish", "Enqueue", "Dispatch",
            "Outbox", "Bus", "Query", "Search", "Match", "Rank", "Score", "Render"
        };

        var declaredMembers = typeof(OperationalWorkspaceDefinition)
            .GetMembers(BindingFlags.Public | BindingFlags.Instance | BindingFlags.Static | BindingFlags.DeclaredOnly)
            .Select(m => m.Name);

        foreach (var name in declaredMembers)
        {
            name.Should().NotContainAny(forbiddenNames);
        }
    }
}
