using AIX.SharedKernel.Primitives;

namespace AIX.Security.Domain;

/// <summary>
/// Pure domain model representing <em>who is acting</em> in the system — a valid <see cref="PrincipalId"/>
/// identity plus a <see cref="PrincipalType"/>. It represents the acting identity independently of how
/// that identity authenticated: it carries no tokens, claims, passwords, credentials, JWT/OAuth/OIDC, or
/// identity-provider/session data, models no roles/permissions/authorization, no tenant/workspace/access
/// context, carries no timestamps/clock, emits no domain events, and performs no persistence, I/O, or
/// search/discoverability.
/// </summary>
public sealed class SecurityPrincipal : Entity<PrincipalId>
{
    /// <summary>The kind of actor this principal represents (user vs. service).</summary>
    public PrincipalType Type { get; private set; }

    private SecurityPrincipal(PrincipalId id, PrincipalType type)
    {
        Id = id;
        Type = type;
    }

    /// <summary>
    /// Creates a security principal, validating structural invariants only: a non-empty identity and a
    /// defined principal type. Malformed input is reported as a failed <see cref="Result{T}"/>; a
    /// genuinely null identity reference is a programming error and throws.
    /// </summary>
    public static Result<SecurityPrincipal> Create(PrincipalId id, PrincipalType type)
    {
        ArgumentNullException.ThrowIfNull(id);

        if (id.Value == Guid.Empty)
        {
            return Result<SecurityPrincipal>.Failure(SecurityErrors.PrincipalIdRequired);
        }

        if (!Enum.IsDefined(type))
        {
            return Result<SecurityPrincipal>.Failure(SecurityErrors.PrincipalTypeUnknown);
        }

        return Result<SecurityPrincipal>.Success(new SecurityPrincipal(id, type));
    }
}
