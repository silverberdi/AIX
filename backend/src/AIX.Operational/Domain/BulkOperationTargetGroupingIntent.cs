using AIX.SharedKernel.Primitives;

namespace AIX.Operational.Domain;

/// <summary>
/// Validated bulk-operation target grouping intent — a closed vocabulary expressing how targets
/// are grouped declaratively without membership enumeration or typed queue references.
/// Known codes: <c>explicit-selection</c>, <c>scope-match</c>, <c>queue-context</c>.
/// </summary>
public sealed class BulkOperationTargetGroupingIntent : ValueObject
{
    public const string ExplicitSelectionCode = "explicit-selection";
    public const string ScopeMatchCode = "scope-match";
    public const string QueueContextCode = "queue-context";

    public static readonly BulkOperationTargetGroupingIntent ExplicitSelection = new(ExplicitSelectionCode);
    public static readonly BulkOperationTargetGroupingIntent ScopeMatch = new(ScopeMatchCode);
    public static readonly BulkOperationTargetGroupingIntent QueueContext = new(QueueContextCode);

    private static readonly HashSet<string> KnownCodes = new(StringComparer.Ordinal)
    {
        ExplicitSelectionCode,
        ScopeMatchCode,
        QueueContextCode
    };

    /// <summary>The normalized lowercase target grouping intent code.</summary>
    public string Code { get; }

    private BulkOperationTargetGroupingIntent(string code) => Code = code;

    /// <summary>
    /// Creates a target grouping intent, normalizing input (trim + lowercase) and validating against
    /// the closed vocabulary. Malformed input is reported as a failed <see cref="Result{T}"/>.
    /// </summary>
    public static Result<BulkOperationTargetGroupingIntent> Create(string code)
    {
        if (string.IsNullOrWhiteSpace(code))
        {
            return Result<BulkOperationTargetGroupingIntent>.Failure(OperationalErrors.BulkIntentTargetGroupingRequired);
        }

        var normalized = code.Trim().ToLowerInvariant();
        if (!KnownCodes.Contains(normalized))
        {
            return Result<BulkOperationTargetGroupingIntent>.Failure(OperationalErrors.BulkIntentTargetGroupingUnsupported);
        }

        return normalized switch
        {
            ExplicitSelectionCode => Result<BulkOperationTargetGroupingIntent>.Success(ExplicitSelection),
            ScopeMatchCode => Result<BulkOperationTargetGroupingIntent>.Success(ScopeMatch),
            QueueContextCode => Result<BulkOperationTargetGroupingIntent>.Success(QueueContext),
            _ => Result<BulkOperationTargetGroupingIntent>.Failure(OperationalErrors.BulkIntentTargetGroupingUnsupported)
        };
    }

    protected override IEnumerable<object?> GetEqualityComponents()
    {
        yield return Code;
    }
}
