using AIX.SharedKernel.Primitives;

namespace AIX.Operational.Domain;

/// <summary>
/// Opaque operational widget configuration — a validated trimmed non-empty string without parsing,
/// layout metadata coupling, or renderer binding. Adapters map renderer concerns outside this bounded
/// context.
/// </summary>
public sealed class OperationalWidgetConfiguration : ValueObject
{
    public const int MaxLength = 4000;

    /// <summary>The trimmed opaque configuration value.</summary>
    public string Value { get; }

    private OperationalWidgetConfiguration(string value) => Value = value;

    /// <summary>
    /// Creates a widget configuration, rejecting null, empty, or whitespace-only input and values
    /// exceeding <see cref="MaxLength"/>. Malformed input is reported as a failed
    /// <see cref="Result{T}"/>.
    /// </summary>
    public static Result<OperationalWidgetConfiguration> Create(string value)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            return Result<OperationalWidgetConfiguration>.Failure(OperationalErrors.WidgetConfigurationRequired);
        }

        var trimmed = value.Trim();
        if (trimmed.Length > MaxLength)
        {
            return Result<OperationalWidgetConfiguration>.Failure(OperationalErrors.WidgetConfigurationTooLong);
        }

        return Result<OperationalWidgetConfiguration>.Success(new OperationalWidgetConfiguration(trimmed));
    }

    protected override IEnumerable<object?> GetEqualityComponents()
    {
        yield return Value;
    }
}
