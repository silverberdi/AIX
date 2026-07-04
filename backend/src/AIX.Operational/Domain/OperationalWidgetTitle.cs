using AIX.SharedKernel.Primitives;

namespace AIX.Operational.Domain;

/// <summary>
/// Validated operational widget title — a trimmed non-empty string bounded to
/// <see cref="MaxLength"/> characters. Structural well-formedness only; no uniqueness enforcement.
/// </summary>
public sealed class OperationalWidgetTitle : ValueObject
{
    public const int MaxLength = 200;

    /// <summary>The trimmed widget title.</summary>
    public string Value { get; }

    private OperationalWidgetTitle(string value) => Value = value;

    /// <summary>
    /// Creates a widget title, rejecting null, empty, or whitespace-only input and values exceeding
    /// <see cref="MaxLength"/>. Malformed input is reported as a failed <see cref="Result{T}"/>.
    /// </summary>
    public static Result<OperationalWidgetTitle> Create(string value)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            return Result<OperationalWidgetTitle>.Failure(OperationalErrors.WidgetTitleRequired);
        }

        var trimmed = value.Trim();
        if (trimmed.Length > MaxLength)
        {
            return Result<OperationalWidgetTitle>.Failure(OperationalErrors.WidgetTitleTooLong);
        }

        return Result<OperationalWidgetTitle>.Success(new OperationalWidgetTitle(trimmed));
    }

    protected override IEnumerable<object?> GetEqualityComponents()
    {
        yield return Value;
    }
}
