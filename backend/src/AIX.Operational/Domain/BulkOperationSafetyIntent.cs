using AIX.SharedKernel.Primitives;

namespace AIX.Operational.Domain;

/// <summary>
/// Declarative safety boundaries for a bulk operation — maximum intended target count, confirmation
/// requirement, and review/preview intent. Safety intent is declarative only: it does not enforce
/// confirmation, generate previews, estimate impact, query live targets, or perform runtime behavior.
/// </summary>
public sealed class BulkOperationSafetyIntent : ValueObject
{
    /// <summary>The positive maximum intended target count boundary (<c>&gt;= 1</c>).</summary>
    public int MaxTargetCount { get; }

    /// <summary>Declarative confirmation requirement.</summary>
    public bool RequiresConfirmation { get; }

    /// <summary>
    /// Declarative review/preview intent only — does not generate previews, query live targets, or
    /// perform runtime behavior.
    /// </summary>
    public bool RequiresPreview { get; }

    private BulkOperationSafetyIntent(int maxTargetCount, bool requiresConfirmation, bool requiresPreview)
    {
        MaxTargetCount = maxTargetCount;
        RequiresConfirmation = requiresConfirmation;
        RequiresPreview = requiresPreview;
    }

    /// <summary>
    /// Creates a safety intent, rejecting maximum target counts less than 1. Malformed input is
    /// reported as a failed <see cref="Result{T}"/>.
    /// </summary>
    public static Result<BulkOperationSafetyIntent> Create(
        int maxTargetCount,
        bool requiresConfirmation,
        bool requiresPreview)
    {
        if (maxTargetCount < 1)
        {
            return Result<BulkOperationSafetyIntent>.Failure(OperationalErrors.BulkIntentSafetyMaxTargetCountInvalid);
        }

        return Result<BulkOperationSafetyIntent>.Success(
            new BulkOperationSafetyIntent(maxTargetCount, requiresConfirmation, requiresPreview));
    }

    protected override IEnumerable<object?> GetEqualityComponents()
    {
        yield return MaxTargetCount;
        yield return RequiresConfirmation;
        yield return RequiresPreview;
    }
}
