using AIX.SharedKernel.Primitives;

namespace AIX.Security.Domain;

/// <summary>
/// Strongly-typed identity for a tenant — the outer isolation boundary in which a principal acts.
/// It expresses identity only and carries no tenant settings, configuration, provisioning state, or
/// any persistence concern. Distinct from <see cref="WorkspaceId"/> so the two are not interchangeable.
/// </summary>
public sealed record TenantId(Guid Value) : StronglyTypedId<Guid>(Value)
{
    public static TenantId New() => new(Guid.NewGuid());
}
