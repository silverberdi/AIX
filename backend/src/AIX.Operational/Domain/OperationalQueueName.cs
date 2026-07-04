using AIX.SharedKernel.Primitives;

namespace AIX.Operational.Domain;

/// <summary>
/// Validated operational queue name — a trimmed non-empty string bounded to
/// <see cref="MaxLength"/> characters. Structural well-formedness only; no uniqueness enforcement.
/// </summary>
public sealed class OperationalQueueName : ValueObject
{
    public const int MaxLength = 200;

    /// <summary>The trimmed queue name.</summary>
    public string Value { get; }

    private OperationalQueueName(string value) => Value = value;

    /// <summary>
    /// Creates a queue name, rejecting null, empty, or whitespace-only input and values exceeding
    /// <see cref="MaxLength"/>. Malformed input is reported as a failed <see cref="Result{T}"/>.
    /// </summary>
    public static Result<OperationalQueueName> Create(string value)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            return Result<OperationalQueueName>.Failure(OperationalErrors.QueueNameRequired);
        }

        var trimmed = value.Trim();
        if (trimmed.Length > MaxLength)
        {
            return Result<OperationalQueueName>.Failure(OperationalErrors.QueueNameTooLong);
        }

        return Result<OperationalQueueName>.Success(new OperationalQueueName(trimmed));
    }

    protected override IEnumerable<object?> GetEqualityComponents()
    {
        yield return Value;
    }
}
