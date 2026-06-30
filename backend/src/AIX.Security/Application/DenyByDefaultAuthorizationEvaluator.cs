using AIX.Security.Domain;

namespace AIX.Security.Application;

/// <summary>
/// The pure, deterministic safe baseline for the authorization seam: it denies <em>every</em> request.
/// It exists so the boundary composes end-to-end (request → port → real
/// <see cref="AuthorizationDecision"/>) and establishes <em>deny-by-default</em> as the safe baseline
/// that future concrete evaluators override — a security seam must fail closed, never open.
/// <para>
/// It is stateless with no constructor dependencies and is fully deterministic: equal requests yield
/// equal deny decisions. It performs no I/O; accesses no repository, database, cache, search index, or
/// external service; stores/loads/transforms no roles/permissions/claims; authenticates nothing;
/// resolves no tenant/workspace and verifies no existence; inspects/evaluates no search criteria and
/// executes/ranks/scores/pages/filters no search; takes no clock, carries no timestamps, and emits no
/// domain events. It does not call, wrap, or bridge <see cref="SearchDiscoverabilityPolicy"/>.
/// </para>
/// </summary>
public sealed class DenyByDefaultAuthorizationEvaluator : IAuthorizationEvaluator
{
    /// <summary>
    /// Returns an explicit deny <see cref="AuthorizationDecision"/> carrying the existing
    /// <see cref="SecurityErrors.AuthorizationDenied"/> reason and the request's exact access context,
    /// action, and resource — for every request. A genuinely null <paramref name="request"/> is a
    /// programming error and throws.
    /// </summary>
    public AuthorizationDecision Evaluate(AuthorizationRequest request)
    {
        ArgumentNullException.ThrowIfNull(request);

        return AuthorizationDecision.Deny(
            request.Context,
            request.Action,
            request.Resource,
            SecurityErrors.AuthorizationDenied);
    }
}
