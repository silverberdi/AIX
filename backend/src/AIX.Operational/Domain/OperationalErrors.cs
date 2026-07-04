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
}
