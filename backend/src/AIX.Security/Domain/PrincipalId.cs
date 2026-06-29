using AIX.SharedKernel.Primitives;

namespace AIX.Security.Domain;

public sealed record PrincipalId(Guid Value) : StronglyTypedId<Guid>(Value)
{
    public static PrincipalId New() => new(Guid.NewGuid());
}
