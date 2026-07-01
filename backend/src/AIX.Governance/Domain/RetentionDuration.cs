using AIX.SharedKernel.Primitives;

namespace AIX.Governance.Domain;

/// <summary>
/// Validated retention period expressed as a positive whole number of days. Structural modeling only —
/// no expiry computation, document timestamps, or clock dependency.
/// </summary>
public sealed class RetentionDuration : ValueObject
{
    /// <summary>The positive retention period in whole days.</summary>
    public int TotalDays { get; }

    private RetentionDuration(int totalDays) => TotalDays = totalDays;

    /// <summary>
    /// Creates a retention duration, rejecting zero and negative day counts. Malformed input is reported
    /// as a failed <see cref="Result{T}"/> via <see cref="GovernanceErrors"/>.
    /// </summary>
    public static Result<RetentionDuration> Create(int totalDays)
    {
        if (totalDays <= 0)
        {
            return Result<RetentionDuration>.Failure(GovernanceErrors.RetentionDurationInvalid);
        }

        return Result<RetentionDuration>.Success(new RetentionDuration(totalDays));
    }

    protected override IEnumerable<object?> GetEqualityComponents()
    {
        yield return TotalDays;
    }
}
