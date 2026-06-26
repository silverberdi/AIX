using AIX.SharedKernel.Primitives;

namespace AIX.Search.Domain;

public sealed record SavedSearchId(Guid Value) : StronglyTypedId<Guid>(Value)
{
    public static SavedSearchId New() => new(Guid.NewGuid());
}
