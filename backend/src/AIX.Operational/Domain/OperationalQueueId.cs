using AIX.SharedKernel.Primitives;

namespace AIX.Operational.Domain;

public sealed record OperationalQueueId(Guid Value) : StronglyTypedId<Guid>(Value)
{
    public static OperationalQueueId New() => new(Guid.NewGuid());
}
