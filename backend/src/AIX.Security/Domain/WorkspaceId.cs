using AIX.SharedKernel.Primitives;

namespace AIX.Security.Domain;

/// <summary>
/// Strongly-typed identity for a workspace — the inner isolation boundary in which a principal acts.
/// It expresses identity only and carries no workspace settings, configuration, provisioning state, or
/// any persistence concern. Distinct from <see cref="TenantId"/> so the two are not interchangeable.
/// </summary>
public sealed record WorkspaceId(Guid Value) : StronglyTypedId<Guid>(Value)
{
    public static WorkspaceId New() => new(Guid.NewGuid());
}
