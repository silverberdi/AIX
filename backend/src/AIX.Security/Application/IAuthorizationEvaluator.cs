using AIX.Security.Domain;

namespace AIX.Security.Application;

/// <summary>
/// Application-layer authorization <em>seam</em>: the boundary a future runtime calls to obtain an
/// <see cref="AuthorizationDecision"/> for an <see cref="AuthorizationRequest"/>, expressed in the
/// existing security vocabulary. It evaluates a request into a decision — request in, decision out.
/// <para>
/// This is the boundary <em>contract</em>, deliberately separated from policy computation: it defines
/// <em>how a decision is requested and returned</em>, not <em>how</em> allow vs. deny is decided.
/// Future evaluators (RBAC, policy-backed, etc.) plug in behind this same port without touching the
/// domain. The port authenticates no one, resolves no principal/tenant/workspace, stores/loads/
/// transforms no roles/permissions/claims, and executes/matches/ranks/scores/pages/filters no search.
/// It knows nothing of HTTP, controllers, middleware, dependency injection, or any transport.
/// </para>
/// </summary>
public interface IAuthorizationEvaluator
{
    /// <summary>
    /// Evaluates <paramref name="request"/> and returns an explicit <see cref="AuthorizationDecision"/>
    /// tied to the request's access context, action, and resource. A genuinely null
    /// <paramref name="request"/> is a programming error.
    /// </summary>
    AuthorizationDecision Evaluate(AuthorizationRequest request);
}
