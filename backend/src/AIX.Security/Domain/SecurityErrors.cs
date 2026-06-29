using AIX.SharedKernel.Primitives;

namespace AIX.Security.Domain;

/// <summary>
/// Domain error catalog for malformed security input. Errors describe structural well-formedness
/// failures only (principal identity/type, tenant/workspace boundary); they never reflect
/// authentication, existence checks, tenant resolution, or authorization results. Owned by the
/// <c>AIX.Security</c> bounded context; it does not extend any other context's <c>*Errors</c> catalog.
/// </summary>
public static class SecurityErrors
{
    public static readonly Error PrincipalIdRequired =
        new("Security.Principal.Id.Required", "Security principal identity is required.");

    public static readonly Error PrincipalTypeUnknown =
        new("Security.Principal.Type.Unknown", "Security principal type is not a defined value.");

    public static readonly Error TenantIdRequired =
        new("Security.Tenant.Id.Required", "Tenant identity is required.");

    public static readonly Error WorkspaceIdRequired =
        new("Security.Workspace.Id.Required", "Workspace identity is required.");
}
