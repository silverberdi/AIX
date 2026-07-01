using AIX.SharedKernel.Primitives;

namespace AIX.Governance.Domain;

public sealed record GovernancePolicyId(Guid Value) : StronglyTypedId<Guid>(Value)
{
    public static GovernancePolicyId New() => new(Guid.NewGuid());
}
