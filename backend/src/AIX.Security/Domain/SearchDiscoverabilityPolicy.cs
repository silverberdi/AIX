using AIX.Search.Contracts;

namespace AIX.Security.Domain;

/// <summary>
/// Pure domain policy that decides whether a passive <see cref="SearchDocument"/> projection is
/// <em>discoverable/visible</em> for a given <see cref="AccessContext"/>, expressed as the slice-029
/// <see cref="AuthorizationDecision"/>: an allow when discoverable, an explicit deny (carrying a
/// <see cref="SecurityErrors.SearchDocumentNotDiscoverable"/> reason) when not — never a silent miss.
/// <para>
/// This is the <em>discoverability</em> decision only — it is not general authorization and not search
/// query matching. It is pure and deterministic: it reads only its two inputs and returns a decision.
/// It inspects no <c>SearchCriteria</c>; it does not rank, score, page, or execute search; it accesses
/// no repository, search index, database, cache, or external service; it stores/transforms no
/// roles/permissions/claims, authenticates nothing, resolves no tenant/workspace, and verifies no
/// existence; it carries no timestamps, takes no clock, and emits no domain events; it introduces no
/// application port or discoverability-filter interface; and it never mutates the projection. The
/// Security↔Search link is contract-only: it reads the passive <see cref="SearchDocument"/> shape from
/// <c>AIX.Search.Contracts</c> and references no <c>AIX.Search</c> domain type.
/// </para>
/// </summary>
public static class SearchDiscoverabilityPolicy
{
    private const string DiscoverActionCode = "search.discover";
    private const string DocumentResourceType = "search.document";

    /// <summary>
    /// Decides discoverability for <paramref name="document"/> under <paramref name="context"/>. Returns
    /// an allow decision when the projection presents a well-formed (non-empty) lifecycle state, and an
    /// explicit deny decision carrying <see cref="SecurityErrors.SearchDocumentNotDiscoverable"/>
    /// otherwise. A genuinely null <paramref name="context"/> or <paramref name="document"/> is a
    /// programming error and throws.
    /// </summary>
    public static AuthorizationDecision Evaluate(AccessContext context, SearchDocument document)
    {
        ArgumentNullException.ThrowIfNull(context);
        ArgumentNullException.ThrowIfNull(document);

        var action = AuthorizationAction.Create(DiscoverActionCode).Value!;
        var resource = AuthorizationResource
            .Create(DocumentResourceType, document.DocumentId.ToString("D"))
            .Value!;

        if (string.IsNullOrWhiteSpace(document.State))
        {
            return AuthorizationDecision.Deny(
                context,
                action,
                resource,
                SecurityErrors.SearchDocumentNotDiscoverable);
        }

        return AuthorizationDecision.Allow(context, action, resource);
    }
}
