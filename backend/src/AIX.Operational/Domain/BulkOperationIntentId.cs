using AIX.SharedKernel.Primitives;

namespace AIX.Operational.Domain;

public sealed record BulkOperationIntentId(Guid Value) : StronglyTypedId<Guid>(Value)
{
    public static BulkOperationIntentId New() => new(Guid.NewGuid());
}
