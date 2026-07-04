using AIX.SharedKernel.Primitives;

namespace AIX.Operational.Domain;

public sealed record OperationalWidgetId(Guid Value) : StronglyTypedId<Guid>(Value)
{
    public static OperationalWidgetId New() => new(Guid.NewGuid());
}
