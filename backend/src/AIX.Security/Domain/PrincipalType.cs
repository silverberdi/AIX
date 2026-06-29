namespace AIX.Security.Domain;

/// <summary>
/// The kind of actor a <see cref="SecurityPrincipal"/> represents — a human <see cref="User"/> or a
/// non-human <see cref="Service"/> identity. It expresses actor kind only and carries no
/// authentication-mechanism or identity-provider semantics.
/// </summary>
public enum PrincipalType
{
    User,
    Service
}
