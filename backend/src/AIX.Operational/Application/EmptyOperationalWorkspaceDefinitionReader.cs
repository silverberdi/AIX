using AIX.Operational.Domain;

namespace AIX.Operational.Application;

/// <summary>
/// Pure, stateless default for the workspace-definition reader seam: returns
/// <see langword="null"/> for every workspace identity. Performs no I/O, store lookup,
/// or composition from persistence.
/// </summary>
public sealed class EmptyOperationalWorkspaceDefinitionReader : IOperationalWorkspaceDefinitionReader
{
    /// <inheritdoc />
    public OperationalWorkspaceDefinition? Read(OperationalWorkspaceId workspaceId)
    {
        ArgumentNullException.ThrowIfNull(workspaceId);

        return null;
    }
}
