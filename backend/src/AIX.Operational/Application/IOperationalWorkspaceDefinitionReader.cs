using AIX.Operational.Domain;

namespace AIX.Operational.Application;

/// <summary>
/// Application-layer seam for reading a composed operational workspace definition.
/// Returns a declarative snapshot or <see langword="null"/> when no definition is available.
/// Performs no persistence lookup, queue processing, bulk execution, or search matching.
/// </summary>
public interface IOperationalWorkspaceDefinitionReader
{
    /// <summary>
    /// Reads the composed workspace definition for <paramref name="workspaceId"/>.
    /// A genuinely null <paramref name="workspaceId"/> reference is a programming error.
    /// </summary>
    OperationalWorkspaceDefinition? Read(OperationalWorkspaceId workspaceId);
}
