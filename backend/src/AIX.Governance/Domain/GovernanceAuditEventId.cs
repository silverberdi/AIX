using AIX.SharedKernel.Primitives;

namespace AIX.Governance.Domain;

public sealed record GovernanceAuditEventId(Guid Value) : StronglyTypedId<Guid>(Value)
{
    public static GovernanceAuditEventId New() => new(Guid.NewGuid());
}
