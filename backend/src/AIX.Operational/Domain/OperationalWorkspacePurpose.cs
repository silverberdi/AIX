using AIX.SharedKernel.Primitives;

namespace AIX.Operational.Domain;

/// <summary>
/// Validated operational workspace purpose — a trimmed non-empty string describing declarative
/// operational intent, bounded to <see cref="MaxLength"/> characters.
/// </summary>
public sealed class OperationalWorkspacePurpose : ValueObject
{
    public const int MaxLength = 500;

    /// <summary>The trimmed workspace purpose.</summary>
    public string Value { get; }

    private OperationalWorkspacePurpose(string value) => Value = value;

    /// <summary>
    /// Creates a workspace purpose, rejecting null, empty, or whitespace-only input and values
    /// exceeding <see cref="MaxLength"/>. Malformed input is reported as a failed
    /// <see cref="Result{T}"/>.
    /// </summary>
    public static Result<OperationalWorkspacePurpose> Create(string value)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            return Result<OperationalWorkspacePurpose>.Failure(OperationalErrors.WorkspacePurposeRequired);
        }

        var trimmed = value.Trim();
        if (trimmed.Length > MaxLength)
        {
            return Result<OperationalWorkspacePurpose>.Failure(OperationalErrors.WorkspacePurposeTooLong);
        }

        return Result<OperationalWorkspacePurpose>.Success(new OperationalWorkspacePurpose(trimmed));
    }

    protected override IEnumerable<object?> GetEqualityComponents()
    {
        yield return Value;
    }
}
