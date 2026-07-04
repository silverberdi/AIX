using AIX.SharedKernel.Primitives;

namespace AIX.Operational.Domain;

/// <summary>
/// Pure domain model representing declarative bulk-operation intent — a validated identity,
/// same-bounded-context workspace reference, kind, opaque target scope, target grouping intent,
/// safety intent, and optional reason. It performs no bulk operation execution, target enumeration,
/// persistence, workspace existence checks, authorization, search, or I/O.
/// </summary>
public sealed class BulkOperationIntent : Entity<BulkOperationIntentId>
{
    /// <summary>The operational workspace this bulk intent is bound to.</summary>
    public OperationalWorkspaceId WorkspaceId { get; }

    /// <summary>The validated bulk-operation kind.</summary>
    public BulkOperationKind Kind { get; }

    /// <summary>The validated opaque target scope.</summary>
    public BulkOperationTargetScope TargetScope { get; }

    /// <summary>The validated declarative target grouping intent.</summary>
    public BulkOperationTargetGroupingIntent TargetGroupingIntent { get; }

    /// <summary>The validated declarative safety intent.</summary>
    public BulkOperationSafetyIntent SafetyIntent { get; }

    /// <summary>The optional human-readable reason, or null when not supplied.</summary>
    public BulkOperationReason? Reason { get; }

    private BulkOperationIntent(
        BulkOperationIntentId id,
        OperationalWorkspaceId workspaceId,
        BulkOperationKind kind,
        BulkOperationTargetScope targetScope,
        BulkOperationTargetGroupingIntent targetGroupingIntent,
        BulkOperationSafetyIntent safetyIntent,
        BulkOperationReason? reason)
    {
        Id = id;
        WorkspaceId = workspaceId;
        Kind = kind;
        TargetScope = targetScope;
        TargetGroupingIntent = targetGroupingIntent;
        SafetyIntent = safetyIntent;
        Reason = reason;
    }

    /// <summary>
    /// Creates a bulk operation intent, validating structural invariants only: non-empty intent and
    /// workspace identities and already-valid kind, target scope, target grouping intent, and safety
    /// intent value objects. Malformed input is reported as a failed <see cref="Result{T}"/>; genuinely
    /// null required references are programming errors and throw. Workspace existence is not verified.
    /// </summary>
    public static Result<BulkOperationIntent> Create(
        BulkOperationIntentId id,
        OperationalWorkspaceId workspaceId,
        BulkOperationKind kind,
        BulkOperationTargetScope targetScope,
        BulkOperationTargetGroupingIntent targetGroupingIntent,
        BulkOperationSafetyIntent safetyIntent,
        BulkOperationReason? reason = null)
    {
        ArgumentNullException.ThrowIfNull(id);
        ArgumentNullException.ThrowIfNull(workspaceId);
        ArgumentNullException.ThrowIfNull(kind);
        ArgumentNullException.ThrowIfNull(targetScope);
        ArgumentNullException.ThrowIfNull(targetGroupingIntent);
        ArgumentNullException.ThrowIfNull(safetyIntent);

        if (id.Value == Guid.Empty)
        {
            return Result<BulkOperationIntent>.Failure(OperationalErrors.BulkIntentIdRequired);
        }

        if (workspaceId.Value == Guid.Empty)
        {
            return Result<BulkOperationIntent>.Failure(OperationalErrors.BulkIntentWorkspaceIdRequired);
        }

        return Result<BulkOperationIntent>.Success(
            new BulkOperationIntent(id, workspaceId, kind, targetScope, targetGroupingIntent, safetyIntent, reason));
    }
}
