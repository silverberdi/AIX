using AIX.SharedKernel.Primitives;

namespace AIX.Operational.Domain;

/// <summary>
/// Pure domain model representing a declarative operational work-intent grouping — a validated
/// identity, same-bounded-context workspace reference, name, kind, opaque scope, and declarative
/// priority intent. It performs no queue processing, membership enumeration, persistence,
/// workspace existence checks, authorization, search, or I/O.
/// </summary>
public sealed class OperationalQueue : Entity<OperationalQueueId>
{
    /// <summary>The operational workspace this queue is bound to.</summary>
    public OperationalWorkspaceId WorkspaceId { get; }

    /// <summary>The validated queue name.</summary>
    public OperationalQueueName Name { get; }

    /// <summary>The validated operational queue kind.</summary>
    public OperationalQueueKind Kind { get; }

    /// <summary>The validated opaque queue scope.</summary>
    public OperationalQueueScope Scope { get; }

    /// <summary>The validated declarative priority intent.</summary>
    public OperationalQueuePriorityIntent PriorityIntent { get; }

    private OperationalQueue(
        OperationalQueueId id,
        OperationalWorkspaceId workspaceId,
        OperationalQueueName name,
        OperationalQueueKind kind,
        OperationalQueueScope scope,
        OperationalQueuePriorityIntent priorityIntent)
    {
        Id = id;
        WorkspaceId = workspaceId;
        Name = name;
        Kind = kind;
        Scope = scope;
        PriorityIntent = priorityIntent;
    }

    /// <summary>
    /// Creates an operational queue, validating structural invariants only: non-empty queue and
    /// workspace identities and already-valid name, kind, scope, and priority intent value objects.
    /// Malformed input is reported as a failed <see cref="Result{T}"/>; genuinely null references are
    /// programming errors and throw. Workspace existence is not verified.
    /// </summary>
    public static Result<OperationalQueue> Create(
        OperationalQueueId id,
        OperationalWorkspaceId workspaceId,
        OperationalQueueName name,
        OperationalQueueKind kind,
        OperationalQueueScope scope,
        OperationalQueuePriorityIntent priorityIntent)
    {
        ArgumentNullException.ThrowIfNull(id);
        ArgumentNullException.ThrowIfNull(workspaceId);
        ArgumentNullException.ThrowIfNull(name);
        ArgumentNullException.ThrowIfNull(kind);
        ArgumentNullException.ThrowIfNull(scope);
        ArgumentNullException.ThrowIfNull(priorityIntent);

        if (id.Value == Guid.Empty)
        {
            return Result<OperationalQueue>.Failure(OperationalErrors.QueueIdRequired);
        }

        if (workspaceId.Value == Guid.Empty)
        {
            return Result<OperationalQueue>.Failure(OperationalErrors.QueueWorkspaceIdRequired);
        }

        return Result<OperationalQueue>.Success(
            new OperationalQueue(id, workspaceId, name, kind, scope, priorityIntent));
    }
}
