using AIX.SharedKernel.Primitives;

namespace AIX.Operational.Domain;

/// <summary>
/// Validated operational workspace name — a trimmed non-empty string bounded to
/// <see cref="MaxLength"/> characters. Structural well-formedness only; no uniqueness enforcement.
/// </summary>
public sealed class OperationalWorkspaceName : ValueObject
{
    public const int MaxLength = 200;

    /// <summary>The trimmed workspace name.</summary>
    public string Value { get; }

    private OperationalWorkspaceName(string value) => Value = value;

    /// <summary>
    /// Creates a workspace name, rejecting null, empty, or whitespace-only input and values exceeding
    /// <see cref="MaxLength"/>. Malformed input is reported as a failed <see cref="Result{T}"/>.
    /// </summary>
    public static Result<OperationalWorkspaceName> Create(string value)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            return Result<OperationalWorkspaceName>.Failure(OperationalErrors.WorkspaceNameRequired);
        }

        var trimmed = value.Trim();
        if (trimmed.Length > MaxLength)
        {
            return Result<OperationalWorkspaceName>.Failure(OperationalErrors.WorkspaceNameTooLong);
        }

        return Result<OperationalWorkspaceName>.Success(new OperationalWorkspaceName(trimmed));
    }

    protected override IEnumerable<object?> GetEqualityComponents()
    {
        yield return Value;
    }
}
