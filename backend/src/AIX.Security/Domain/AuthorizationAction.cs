using AIX.SharedKernel.Primitives;

namespace AIX.Security.Domain;

/// <summary>
/// Pure domain descriptor of <em>what action</em> an authorization decision concerns — a single,
/// well-formed action code. The action vocabulary is intentionally open: this is the descriptor shape,
/// not an enum of permissions. It carries no roles, permissions, claims, or persistence concern and
/// makes no authorization decision.
/// </summary>
public sealed class AuthorizationAction : ValueObject
{
    /// <summary>The action code — what is being attempted (e.g. a verb such as <c>read</c>).</summary>
    public string Code { get; }

    private AuthorizationAction(string code) => Code = code;

    /// <summary>
    /// Creates an authorization action descriptor, validating structural well-formedness only: the code
    /// is trimmed and a null/empty/whitespace code is rejected as malformed input. Malformed input is
    /// reported as a failed <see cref="Result{T}"/> via <see cref="SecurityErrors"/>.
    /// </summary>
    public static Result<AuthorizationAction> Create(string code)
    {
        if (string.IsNullOrWhiteSpace(code))
        {
            return Result<AuthorizationAction>.Failure(SecurityErrors.AuthorizationActionRequired);
        }

        return Result<AuthorizationAction>.Success(new AuthorizationAction(code.Trim()));
    }

    protected override IEnumerable<object?> GetEqualityComponents()
    {
        yield return Code;
    }
}
