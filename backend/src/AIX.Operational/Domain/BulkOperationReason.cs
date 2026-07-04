using AIX.SharedKernel.Primitives;

namespace AIX.Operational.Domain;

/// <summary>
/// Validated human-readable bulk-operation reason — a trimmed non-empty string bounded to
/// <see cref="MaxLength"/> characters. Optional at aggregate level; blank input at this factory
/// is rejected rather than treated as omitted.
/// </summary>
public sealed class BulkOperationReason : ValueObject
{
    public const int MaxLength = 500;

    /// <summary>The trimmed reason text.</summary>
    public string Value { get; }

    private BulkOperationReason(string value) => Value = value;

    /// <summary>
    /// Creates a reason, rejecting null, empty, or whitespace-only input and values exceeding
    /// <see cref="MaxLength"/>. Malformed input is reported as a failed <see cref="Result{T}"/>.
    /// </summary>
    public static Result<BulkOperationReason> Create(string value)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            return Result<BulkOperationReason>.Failure(OperationalErrors.BulkIntentReasonRequired);
        }

        var trimmed = value.Trim();
        if (trimmed.Length > MaxLength)
        {
            return Result<BulkOperationReason>.Failure(OperationalErrors.BulkIntentReasonTooLong);
        }

        return Result<BulkOperationReason>.Success(new BulkOperationReason(trimmed));
    }

    protected override IEnumerable<object?> GetEqualityComponents()
    {
        yield return Value;
    }
}
