using AIX.SharedKernel.Primitives;

namespace AIX.Operational.Domain;

/// <summary>
/// Pure domain model representing a declarative operational intent surface — a validated identity,
/// same-bounded-context workspace reference, title, intent type, and opaque configuration. It
/// performs no UI rendering, persistence, workspace existence checks, authorization, search, or I/O.
/// </summary>
public sealed class OperationalWidgetDefinition : Entity<OperationalWidgetId>
{
    /// <summary>The operational workspace this widget definition is bound to.</summary>
    public OperationalWorkspaceId WorkspaceId { get; }

    /// <summary>The validated widget title.</summary>
    public OperationalWidgetTitle Title { get; }

    /// <summary>The validated operational intent type.</summary>
    public OperationalWidgetType Type { get; }

    /// <summary>The validated opaque widget configuration.</summary>
    public OperationalWidgetConfiguration Configuration { get; }

    private OperationalWidgetDefinition(
        OperationalWidgetId id,
        OperationalWorkspaceId workspaceId,
        OperationalWidgetTitle title,
        OperationalWidgetType type,
        OperationalWidgetConfiguration configuration)
    {
        Id = id;
        WorkspaceId = workspaceId;
        Title = title;
        Type = type;
        Configuration = configuration;
    }

    /// <summary>
    /// Creates an operational widget definition, validating structural invariants only: non-empty
    /// widget and workspace identities and already-valid title, type, and configuration value objects.
    /// Malformed input is reported as a failed <see cref="Result{T}"/>; genuinely null references are
    /// programming errors and throw. Workspace existence is not verified.
    /// </summary>
    public static Result<OperationalWidgetDefinition> Create(
        OperationalWidgetId id,
        OperationalWorkspaceId workspaceId,
        OperationalWidgetTitle title,
        OperationalWidgetType type,
        OperationalWidgetConfiguration configuration)
    {
        ArgumentNullException.ThrowIfNull(id);
        ArgumentNullException.ThrowIfNull(workspaceId);
        ArgumentNullException.ThrowIfNull(title);
        ArgumentNullException.ThrowIfNull(type);
        ArgumentNullException.ThrowIfNull(configuration);

        if (id.Value == Guid.Empty)
        {
            return Result<OperationalWidgetDefinition>.Failure(OperationalErrors.WidgetIdRequired);
        }

        if (workspaceId.Value == Guid.Empty)
        {
            return Result<OperationalWidgetDefinition>.Failure(OperationalErrors.WidgetWorkspaceIdRequired);
        }

        return Result<OperationalWidgetDefinition>.Success(
            new OperationalWidgetDefinition(id, workspaceId, title, type, configuration));
    }
}
