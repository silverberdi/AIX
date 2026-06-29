using AIX.SharedKernel.Primitives;

namespace AIX.Security.Domain;

/// <summary>
/// Pure domain model representing <em>where</em> a principal acts — it binds an acting
/// <see cref="SecurityPrincipal"/> to a tenant/workspace isolation boundary (<see cref="TenantId"/> +
/// <see cref="WorkspaceId"/>). It composes the slice-027 <see cref="SecurityPrincipal"/> without
/// modifying it.
/// <para>
/// The model represents where a principal acts, not how that boundary was determined: it does not
/// resolve or infer tenant/workspace from HTTP headers, hostnames, subdomains, claims, tokens, or
/// configuration; it makes no authorization decision and carries no roles/permissions/policy data;
/// it provisions/registers/configures nothing and carries no billing/quota/settings; it carries no
/// timestamps, takes no clock, emits no domain events; and it performs no persistence, I/O, existence
/// check, or search/discoverability evaluation.
/// </para>
/// </summary>
public sealed class AccessContext : ValueObject
{
    /// <summary>The acting principal — <em>who</em> is acting.</summary>
    public SecurityPrincipal Principal { get; }

    /// <summary>The tenant boundary — the outer isolation boundary the principal acts within.</summary>
    public TenantId TenantId { get; }

    /// <summary>The workspace boundary — the inner isolation boundary the principal acts within.</summary>
    public WorkspaceId WorkspaceId { get; }

    private AccessContext(SecurityPrincipal principal, TenantId tenantId, WorkspaceId workspaceId)
    {
        Principal = principal;
        TenantId = tenantId;
        WorkspaceId = workspaceId;
    }

    /// <summary>
    /// Creates an access context, validating structural invariants only: a non-empty tenant identity
    /// and a non-empty workspace identity. Malformed input is reported as a failed
    /// <see cref="Result{T}"/>; a genuinely null reference (principal, tenant, or workspace) is a
    /// programming error and throws. Validation asserts structural well-formedness only — it performs
    /// no existence check and no tenant/workspace resolution.
    /// </summary>
    public static Result<AccessContext> Create(
        SecurityPrincipal principal,
        TenantId tenantId,
        WorkspaceId workspaceId)
    {
        ArgumentNullException.ThrowIfNull(principal);
        ArgumentNullException.ThrowIfNull(tenantId);
        ArgumentNullException.ThrowIfNull(workspaceId);

        if (tenantId.Value == Guid.Empty)
        {
            return Result<AccessContext>.Failure(SecurityErrors.TenantIdRequired);
        }

        if (workspaceId.Value == Guid.Empty)
        {
            return Result<AccessContext>.Failure(SecurityErrors.WorkspaceIdRequired);
        }

        return Result<AccessContext>.Success(new AccessContext(principal, tenantId, workspaceId));
    }

    protected override IEnumerable<object?> GetEqualityComponents()
    {
        yield return Principal;
        yield return TenantId;
        yield return WorkspaceId;
    }
}
