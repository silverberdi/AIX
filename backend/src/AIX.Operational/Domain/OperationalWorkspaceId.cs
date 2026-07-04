using AIX.SharedKernel.Primitives;

namespace AIX.Operational.Domain;

public sealed record OperationalWorkspaceId(Guid Value) : StronglyTypedId<Guid>(Value)
{
    public static OperationalWorkspaceId New() => new(Guid.NewGuid());
}
