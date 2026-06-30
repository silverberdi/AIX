using AIX.SharedKernel.Primitives;

namespace AIX.Security.Domain;

/// <summary>
/// Pure domain model of an authorization <em>request</em> — the question "is this action on this
/// resource, in this access context, allowed?" It composes the slice-028 <see cref="AccessContext"/>
/// (who/where), the slice-029 <see cref="AuthorizationAction"/> (what action), and the slice-029
/// <see cref="AuthorizationResource"/> (what resource) into a single request shape. It mirrors
/// <see cref="AuthorizationDecision"/>'s parts (same three components, no outcome) so a request flows
/// in and a decision flows out, both expressed in the existing security vocabulary.
/// <para>
/// This is the request <em>shape</em> only: it carries already-valid parts and adds no structural
/// validation, no rule/policy logic, no role/permission storage or claims transformation, no
/// authentication, no tenant/workspace resolution, and no existence checks. It carries no timestamps,
/// takes no clock, emits no domain events, and performs no persistence, I/O, or search. It composes
/// the existing parts without modifying them.
/// </para>
/// </summary>
public sealed class AuthorizationRequest : ValueObject
{
    /// <summary>The access context the request applies to — who is acting and where.</summary>
    public AccessContext Context { get; }

    /// <summary>The action the request concerns.</summary>
    public AuthorizationAction Action { get; }

    /// <summary>The resource the request concerns.</summary>
    public AuthorizationResource Resource { get; }

    private AuthorizationRequest(
        AccessContext context,
        AuthorizationAction action,
        AuthorizationResource resource)
    {
        Context = context;
        Action = action;
        Resource = resource;
    }

    /// <summary>
    /// Creates an authorization request over already-valid parts. A genuinely null reference for
    /// <paramref name="context"/>, <paramref name="action"/>, or <paramref name="resource"/> is a
    /// programming error and throws. The parts are already validated by their own factories, so there
    /// is no additional structural validation and no <see cref="Result{T}"/> is returned.
    /// </summary>
    public static AuthorizationRequest Create(
        AccessContext context,
        AuthorizationAction action,
        AuthorizationResource resource)
    {
        ArgumentNullException.ThrowIfNull(context);
        ArgumentNullException.ThrowIfNull(action);
        ArgumentNullException.ThrowIfNull(resource);

        return new AuthorizationRequest(context, action, resource);
    }

    protected override IEnumerable<object?> GetEqualityComponents()
    {
        yield return Context;
        yield return Action;
        yield return Resource;
    }
}
