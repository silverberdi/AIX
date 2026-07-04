using AIX.SharedKernel.Primitives;

namespace AIX.Operational.Domain;

/// <summary>
/// Opaque bulk-operation target scope — a validated trimmed non-empty string describing what work
/// is targeted declaratively, without coupling to search criteria, document identities, or target
/// identity collections.
/// </summary>
public sealed class BulkOperationTargetScope : ValueObject
{
    public const int MaxLength = 4000;

    /// <summary>The trimmed opaque target scope value.</summary>
    public string Value { get; }

    private BulkOperationTargetScope(string value) => Value = value;

    /// <summary>
    /// Creates a target scope, rejecting null, empty, or whitespace-only input and values exceeding
    /// <see cref="MaxLength"/>. Malformed input is reported as a failed <see cref="Result{T}"/>.
    /// </summary>
    public static Result<BulkOperationTargetScope> Create(string value)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            return Result<BulkOperationTargetScope>.Failure(OperationalErrors.BulkIntentTargetScopeRequired);
        }

        var trimmed = value.Trim();
        if (trimmed.Length > MaxLength)
        {
            return Result<BulkOperationTargetScope>.Failure(OperationalErrors.BulkIntentTargetScopeTooLong);
        }

        return Result<BulkOperationTargetScope>.Success(new BulkOperationTargetScope(trimmed));
    }

    protected override IEnumerable<object?> GetEqualityComponents()
    {
        yield return Value;
    }
}
