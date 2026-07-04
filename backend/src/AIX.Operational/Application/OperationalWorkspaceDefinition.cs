using AIX.Operational.Domain;

namespace AIX.Operational.Application;

/// <summary>
/// Passive application read model composing an operational workspace with its related
/// widget definitions, queues, and bulk operation intents. Declarative snapshot only —
/// no I/O, persistence, cross-entity consistency validation, or runtime behavior.
/// </summary>
public sealed class OperationalWorkspaceDefinition
{
    /// <summary>The composed operational workspace.</summary>
    public OperationalWorkspace Workspace { get; }

    /// <summary>Read-only widget definitions associated with the workspace.</summary>
    public IReadOnlyCollection<OperationalWidgetDefinition> Widgets { get; }

    /// <summary>Read-only operational queues associated with the workspace.</summary>
    public IReadOnlyCollection<OperationalQueue> Queues { get; }

    /// <summary>Read-only bulk operation intents associated with the workspace.</summary>
    public IReadOnlyCollection<BulkOperationIntent> BulkOperationIntents { get; }

    private OperationalWorkspaceDefinition(
        OperationalWorkspace workspace,
        IReadOnlyCollection<OperationalWidgetDefinition> widgets,
        IReadOnlyCollection<OperationalQueue> queues,
        IReadOnlyCollection<BulkOperationIntent> bulkOperationIntents)
    {
        Workspace = workspace;
        Widgets = widgets;
        Queues = queues;
        BulkOperationIntents = bulkOperationIntents;
    }

    /// <summary>
    /// Creates a composed workspace definition from already-valid domain instances.
    /// Genuinely null workspace or collection references are programming errors.
    /// </summary>
    public static OperationalWorkspaceDefinition Create(
        OperationalWorkspace workspace,
        IEnumerable<OperationalWidgetDefinition> widgets,
        IEnumerable<OperationalQueue> queues,
        IEnumerable<BulkOperationIntent> bulkOperationIntents)
    {
        ArgumentNullException.ThrowIfNull(workspace);
        ArgumentNullException.ThrowIfNull(widgets);
        ArgumentNullException.ThrowIfNull(queues);
        ArgumentNullException.ThrowIfNull(bulkOperationIntents);

        return new OperationalWorkspaceDefinition(
            workspace,
            widgets.ToList().AsReadOnly(),
            queues.ToList().AsReadOnly(),
            bulkOperationIntents.ToList().AsReadOnly());
    }
}
