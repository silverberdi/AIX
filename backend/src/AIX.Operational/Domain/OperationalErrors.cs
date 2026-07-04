using AIX.SharedKernel.Primitives;

namespace AIX.Operational.Domain;

/// <summary>
/// Domain error catalog for malformed operational workspace input. Errors describe structural
/// well-formedness failures only; they never reflect existence checks, uniqueness, or runtime behavior.
/// Owned by the <c>AIX.Operational</c> bounded context; it does not extend any other context's
/// <c>*Errors</c> catalog.
/// </summary>
public static class OperationalErrors
{
    public static readonly Error WorkspaceIdRequired =
        new("Operational.Workspace.Id.Required", "Operational workspace identity is required.");

    public static readonly Error WorkspaceNameRequired =
        new("Operational.Workspace.Name.Required", "Operational workspace name is required.");

    public static readonly Error WorkspaceNameTooLong =
        new("Operational.Workspace.Name.TooLong", "Operational workspace name exceeds the maximum allowed length.");

    public static readonly Error WorkspacePurposeRequired =
        new("Operational.Workspace.Purpose.Required", "Operational workspace purpose is required.");

    public static readonly Error WorkspacePurposeTooLong =
        new("Operational.Workspace.Purpose.TooLong", "Operational workspace purpose exceeds the maximum allowed length.");

    public static readonly Error WorkspaceScopeRequired =
        new("Operational.Workspace.Scope.Required", "Operational workspace scope is required.");

    public static readonly Error WorkspaceScopeTooLong =
        new("Operational.Workspace.Scope.TooLong", "Operational workspace scope exceeds the maximum allowed length.");

    public static readonly Error WidgetIdRequired =
        new("Operational.Widget.Id.Required", "Operational widget identity is required.");

    public static readonly Error WidgetWorkspaceIdRequired =
        new("Operational.Widget.WorkspaceId.Required", "Operational widget workspace identity is required.");

    public static readonly Error WidgetTitleRequired =
        new("Operational.Widget.Title.Required", "Operational widget title is required.");

    public static readonly Error WidgetTitleTooLong =
        new("Operational.Widget.Title.TooLong", "Operational widget title exceeds the maximum allowed length.");

    public static readonly Error WidgetTypeRequired =
        new("Operational.Widget.Type.Required", "Operational widget type is required.");

    public static readonly Error WidgetTypeUnsupported =
        new("Operational.Widget.Type.Unsupported", "Operational widget type is not supported.");

    public static readonly Error WidgetConfigurationRequired =
        new("Operational.Widget.Configuration.Required", "Operational widget configuration is required.");

    public static readonly Error WidgetConfigurationTooLong =
        new("Operational.Widget.Configuration.TooLong", "Operational widget configuration exceeds the maximum allowed length.");

    public static readonly Error QueueIdRequired =
        new("Operational.Queue.Id.Required", "Operational queue identity is required.");

    public static readonly Error QueueWorkspaceIdRequired =
        new("Operational.Queue.WorkspaceId.Required", "Operational queue workspace identity is required.");

    public static readonly Error QueueNameRequired =
        new("Operational.Queue.Name.Required", "Operational queue name is required.");

    public static readonly Error QueueNameTooLong =
        new("Operational.Queue.Name.TooLong", "Operational queue name exceeds the maximum allowed length.");

    public static readonly Error QueueKindRequired =
        new("Operational.Queue.Kind.Required", "Operational queue kind is required.");

    public static readonly Error QueueKindUnsupported =
        new("Operational.Queue.Kind.Unsupported", "Operational queue kind is not supported.");

    public static readonly Error QueueScopeRequired =
        new("Operational.Queue.Scope.Required", "Operational queue scope is required.");

    public static readonly Error QueueScopeTooLong =
        new("Operational.Queue.Scope.TooLong", "Operational queue scope exceeds the maximum allowed length.");

    public static readonly Error QueuePriorityIntentInvalid =
        new("Operational.Queue.PriorityIntent.Invalid", "Operational queue priority intent rank must be at least 1.");

    public static readonly Error BulkIntentIdRequired =
        new("Operational.BulkIntent.Id.Required", "Bulk operation intent identity is required.");

    public static readonly Error BulkIntentWorkspaceIdRequired =
        new("Operational.BulkIntent.WorkspaceId.Required", "Bulk operation intent workspace identity is required.");

    public static readonly Error BulkIntentKindRequired =
        new("Operational.BulkIntent.Kind.Required", "Bulk operation kind is required.");

    public static readonly Error BulkIntentKindUnsupported =
        new("Operational.BulkIntent.Kind.Unsupported", "Bulk operation kind is not supported.");

    public static readonly Error BulkIntentTargetScopeRequired =
        new("Operational.BulkIntent.TargetScope.Required", "Bulk operation target scope is required.");

    public static readonly Error BulkIntentTargetScopeTooLong =
        new("Operational.BulkIntent.TargetScope.TooLong", "Bulk operation target scope exceeds the maximum allowed length.");

    public static readonly Error BulkIntentTargetGroupingRequired =
        new("Operational.BulkIntent.TargetGrouping.Required", "Bulk operation target grouping intent is required.");

    public static readonly Error BulkIntentTargetGroupingUnsupported =
        new("Operational.BulkIntent.TargetGrouping.Unsupported", "Bulk operation target grouping intent is not supported.");

    public static readonly Error BulkIntentSafetyMaxTargetCountInvalid =
        new("Operational.BulkIntent.Safety.MaxTargetCount.Invalid", "Bulk operation safety maximum target count must be at least 1.");

    public static readonly Error BulkIntentReasonRequired =
        new("Operational.BulkIntent.Reason.Required", "Bulk operation reason is required.");

    public static readonly Error BulkIntentReasonTooLong =
        new("Operational.BulkIntent.Reason.TooLong", "Bulk operation reason exceeds the maximum allowed length.");
}
