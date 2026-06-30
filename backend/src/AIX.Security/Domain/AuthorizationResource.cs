using AIX.SharedKernel.Primitives;

namespace AIX.Security.Domain;

/// <summary>
/// Pure domain descriptor of <em>what is being acted upon</em> in an authorization decision — a
/// well-formed resource type plus a resource reference, each an opaque string. The reference is treated
/// as opaque: it is not parsed, interpreted, or coupled to any other bounded context's identity type
/// (no <c>DocumentId</c>/<c>SavedSearchId</c>/etc.). It carries no persistence concern and makes no
/// authorization decision.
/// </summary>
public sealed class AuthorizationResource : ValueObject
{
    /// <summary>The kind of thing being acted upon (e.g. <c>document</c>).</summary>
    public string ResourceType { get; }

    /// <summary>The opaque reference to the specific resource (a Guid text, code, slug — not interpreted).</summary>
    public string ResourceId { get; }

    private AuthorizationResource(string resourceType, string resourceId)
    {
        ResourceType = resourceType;
        ResourceId = resourceId;
    }

    /// <summary>
    /// Creates an authorization resource descriptor, validating structural well-formedness only: both
    /// values are trimmed; a null/empty/whitespace type or a null/empty/whitespace reference is rejected
    /// as malformed input. Malformed input is reported as a failed <see cref="Result{T}"/> via
    /// <see cref="SecurityErrors"/>. The reference is opaque and is not interpreted.
    /// </summary>
    public static Result<AuthorizationResource> Create(string resourceType, string resourceId)
    {
        if (string.IsNullOrWhiteSpace(resourceType))
        {
            return Result<AuthorizationResource>.Failure(SecurityErrors.AuthorizationResourceTypeRequired);
        }

        if (string.IsNullOrWhiteSpace(resourceId))
        {
            return Result<AuthorizationResource>.Failure(SecurityErrors.AuthorizationResourceIdRequired);
        }

        return Result<AuthorizationResource>.Success(
            new AuthorizationResource(resourceType.Trim(), resourceId.Trim()));
    }

    protected override IEnumerable<object?> GetEqualityComponents()
    {
        yield return ResourceType;
        yield return ResourceId;
    }
}
