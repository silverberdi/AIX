using AIX.SharedKernel.Primitives;

namespace AIX.Operational.Domain;

/// <summary>
/// Pure domain model representing a declarative operational work surface — a validated identity,
/// name, purpose, and opaque scope. It performs no UI rendering, persistence, tenant/workspace
/// resolution, authorization, search, or I/O.
/// </summary>
public sealed class OperationalWorkspace : Entity<OperationalWorkspaceId>
{
    /// <summary>The validated workspace name.</summary>
    public OperationalWorkspaceName Name { get; }

    /// <summary>The validated workspace purpose.</summary>
    public OperationalWorkspacePurpose Purpose { get; }

    /// <summary>The validated opaque workspace scope.</summary>
    public OperationalWorkspaceScope Scope { get; }

    private OperationalWorkspace(
        OperationalWorkspaceId id,
        OperationalWorkspaceName name,
        OperationalWorkspacePurpose purpose,
        OperationalWorkspaceScope scope)
    {
        Id = id;
        Name = name;
        Purpose = purpose;
        Scope = scope;
    }

    /// <summary>
    /// Creates an operational workspace, validating structural invariants only: a non-empty identity
    /// and already-valid name, purpose, and scope value objects. Malformed input is reported as a
    /// failed <see cref="Result{T}"/>; genuinely null references are programming errors and throw.
    /// </summary>
    public static Result<OperationalWorkspace> Create(
        OperationalWorkspaceId id,
        OperationalWorkspaceName name,
        OperationalWorkspacePurpose purpose,
        OperationalWorkspaceScope scope)
    {
        ArgumentNullException.ThrowIfNull(id);
        ArgumentNullException.ThrowIfNull(name);
        ArgumentNullException.ThrowIfNull(purpose);
        ArgumentNullException.ThrowIfNull(scope);

        if (id.Value == Guid.Empty)
        {
            return Result<OperationalWorkspace>.Failure(OperationalErrors.WorkspaceIdRequired);
        }

        return Result<OperationalWorkspace>.Success(
            new OperationalWorkspace(id, name, purpose, scope));
    }
}
