using AIX.SharedKernel.Primitives;

namespace AIX.Operational.Domain;

/// <summary>
/// Opaque operational workspace scope — a validated trimmed non-empty string without coupling to
/// Security tenant/workspace identity types. Adapters map Security context to opaque scope strings
/// outside this bounded context.
/// </summary>
public sealed class OperationalWorkspaceScope : ValueObject
{
    public const int MaxLength = 500;

    /// <summary>The trimmed opaque scope value.</summary>
    public string Value { get; }

    private OperationalWorkspaceScope(string value) => Value = value;

    /// <summary>
    /// Creates a workspace scope, rejecting null, empty, or whitespace-only input and values
    /// exceeding <see cref="MaxLength"/>. Malformed input is reported as a failed
    /// <see cref="Result{T}"/>.
    /// </summary>
    public static Result<OperationalWorkspaceScope> Create(string value)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            return Result<OperationalWorkspaceScope>.Failure(OperationalErrors.WorkspaceScopeRequired);
        }

        var trimmed = value.Trim();
        if (trimmed.Length > MaxLength)
        {
            return Result<OperationalWorkspaceScope>.Failure(OperationalErrors.WorkspaceScopeTooLong);
        }

        return Result<OperationalWorkspaceScope>.Success(new OperationalWorkspaceScope(trimmed));
    }

    protected override IEnumerable<object?> GetEqualityComponents()
    {
        yield return Value;
    }
}
