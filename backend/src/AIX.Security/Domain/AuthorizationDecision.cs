using AIX.SharedKernel.Primitives;

namespace AIX.Security.Domain;

/// <summary>
/// Pure domain model of an <em>explicit</em> authorization decision surface — an allow or deny outcome
/// bound to an <see cref="AccessContext"/> (who/where), an <see cref="AuthorizationAction"/> (what
/// action), and an <see cref="AuthorizationResource"/> (what resource). It composes the slice-028
/// <see cref="AccessContext"/> without modifying it.
/// <para>
/// This is the decision <em>surface</em>, not an evaluator: it contains no logic that decides allow vs.
/// deny, no rule/policy engine, no role/permission storage or claims transformation, no application
/// port, no authentication, no tenant/workspace resolution, and no existence checks. It carries no
/// timestamps, takes no clock, emits no domain events, and performs no persistence, I/O, or search. The
/// allow/deny invariant is unrepresentable in the invalid states: an allowed decision carries no denial
/// reason, and a denied decision always carries one.
/// </para>
/// </summary>
public sealed class AuthorizationDecision : ValueObject
{
    /// <summary>The access context the decision applies to — who is acting and where.</summary>
    public AccessContext Context { get; }

    /// <summary>The action the decision concerns.</summary>
    public AuthorizationAction Action { get; }

    /// <summary>The resource the decision concerns.</summary>
    public AuthorizationResource Resource { get; }

    /// <summary>Whether the outcome is allow (<c>true</c>) or deny (<c>false</c>).</summary>
    public bool IsAllowed { get; }

    /// <summary>The denial reason for a denied decision; <c>null</c> for an allowed decision.</summary>
    public Error? DenialReason { get; }

    private AuthorizationDecision(
        AccessContext context,
        AuthorizationAction action,
        AuthorizationResource resource,
        bool isAllowed,
        Error? denialReason)
    {
        Context = context;
        Action = action;
        Resource = resource;
        IsAllowed = isAllowed;
        DenialReason = denialReason;
    }

    /// <summary>
    /// Creates an allow decision over already-valid parts. A genuinely null reference for
    /// <paramref name="context"/>, <paramref name="action"/>, or <paramref name="resource"/> is a
    /// programming error and throws.
    /// </summary>
    public static AuthorizationDecision Allow(
        AccessContext context,
        AuthorizationAction action,
        AuthorizationResource resource)
    {
        ArgumentNullException.ThrowIfNull(context);
        ArgumentNullException.ThrowIfNull(action);
        ArgumentNullException.ThrowIfNull(resource);

        return new AuthorizationDecision(context, action, resource, isAllowed: true, denialReason: null);
    }

    /// <summary>
    /// Creates a deny decision over already-valid parts, carrying the supplied denial
    /// <paramref name="reason"/>. A genuinely null reference for <paramref name="context"/>,
    /// <paramref name="action"/>, or <paramref name="resource"/> is a programming error and throws; a
    /// default/empty <see cref="Error"/> reason (empty <see cref="Error.Code"/>) is also a programming
    /// error and throws. Callers without a more specific reason may use
    /// <see cref="SecurityErrors.AuthorizationDenied"/>.
    /// </summary>
    public static AuthorizationDecision Deny(
        AccessContext context,
        AuthorizationAction action,
        AuthorizationResource resource,
        Error reason)
    {
        ArgumentNullException.ThrowIfNull(context);
        ArgumentNullException.ThrowIfNull(action);
        ArgumentNullException.ThrowIfNull(resource);

        if (string.IsNullOrWhiteSpace(reason.Code))
        {
            throw new ArgumentException("A deny decision requires a meaningful denial reason.", nameof(reason));
        }

        return new AuthorizationDecision(context, action, resource, isAllowed: false, denialReason: reason);
    }

    protected override IEnumerable<object?> GetEqualityComponents()
    {
        yield return Context;
        yield return Action;
        yield return Resource;
        yield return IsAllowed;
        yield return DenialReason;
    }
}
