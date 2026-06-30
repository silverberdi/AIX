using AIX.SharedKernel.Primitives;

namespace AIX.Security.Domain;

/// <summary>
/// Domain error catalog for malformed security input. Errors describe structural well-formedness
/// failures only (principal identity/type, tenant/workspace boundary, authorization action/resource
/// descriptors) plus a default authorization denial reason; they never reflect authentication,
/// existence checks, tenant resolution, or computed authorization results. Owned by the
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

    public static readonly Error AuthorizationActionRequired =
        new("Security.Authorization.Action.Required", "Authorization action code is required.");

    public static readonly Error AuthorizationResourceTypeRequired =
        new("Security.Authorization.Resource.Type.Required", "Authorization resource type is required.");

    public static readonly Error AuthorizationResourceIdRequired =
        new("Security.Authorization.Resource.Id.Required", "Authorization resource reference is required.");

    public static readonly Error AuthorizationDenied =
        new("Security.Authorization.Denied", "Authorization denied.");

    public static readonly Error SearchDocumentNotDiscoverable =
        new("Security.Search.Document.NotDiscoverable", "Search document is not discoverable for the access context.");
}
