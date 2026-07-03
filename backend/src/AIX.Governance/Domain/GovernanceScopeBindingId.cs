using AIX.SharedKernel.Primitives;

namespace AIX.Governance.Domain;

public sealed record GovernanceScopeBindingId(Guid Value) : StronglyTypedId<Guid>(Value)
{
    public static GovernanceScopeBindingId New() => new(Guid.NewGuid());
}
