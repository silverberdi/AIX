using AIX.SharedKernel.Primitives;

namespace AIX.Operational.Domain;

/// <summary>
/// Opaque operational queue scope — a validated trimmed non-empty string describing what work
/// belongs in the queue declaratively, without coupling to search criteria, document identities,
/// or member collections.
/// </summary>
public sealed class OperationalQueueScope : ValueObject
{
    public const int MaxLength = 4000;

    /// <summary>The trimmed opaque scope value.</summary>
    public string Value { get; }

    private OperationalQueueScope(string value) => Value = value;

    /// <summary>
    /// Creates a queue scope, rejecting null, empty, or whitespace-only input and values exceeding
    /// <see cref="MaxLength"/>. Malformed input is reported as a failed <see cref="Result{T}"/>.
    /// </summary>
    public static Result<OperationalQueueScope> Create(string value)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            return Result<OperationalQueueScope>.Failure(OperationalErrors.QueueScopeRequired);
        }

        var trimmed = value.Trim();
        if (trimmed.Length > MaxLength)
        {
            return Result<OperationalQueueScope>.Failure(OperationalErrors.QueueScopeTooLong);
        }

        return Result<OperationalQueueScope>.Success(new OperationalQueueScope(trimmed));
    }

    protected override IEnumerable<object?> GetEqualityComponents()
    {
        yield return Value;
    }
}
