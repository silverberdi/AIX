using AIX.SharedKernel.Primitives;

namespace AIX.Operational.Domain;

/// <summary>
/// Validated operational queue kind — a closed vocabulary of declarative work-intent categories
/// without UI or execution coupling. Known codes: <c>inbox</c>, <c>review</c>, <c>triage</c>.
/// The <c>triage</c> kind expresses assessment grouping intent only — not automatic triage,
/// classification, routing, or ranking behavior.
/// </summary>
public sealed class OperationalQueueKind : ValueObject
{
    public const string InboxCode = "inbox";
    public const string ReviewCode = "review";
    public const string TriageCode = "triage";

    public static readonly OperationalQueueKind Inbox = new(InboxCode);
    public static readonly OperationalQueueKind Review = new(ReviewCode);
    public static readonly OperationalQueueKind Triage = new(TriageCode);

    private static readonly HashSet<string> KnownCodes = new(StringComparer.Ordinal)
    {
        InboxCode,
        ReviewCode,
        TriageCode
    };

    /// <summary>The normalized lowercase queue kind code.</summary>
    public string Code { get; }

    private OperationalQueueKind(string code) => Code = code;

    /// <summary>
    /// Creates a queue kind, normalizing input (trim + lowercase) and validating against the closed
    /// vocabulary. Malformed input is reported as a failed <see cref="Result{T}"/>.
    /// </summary>
    public static Result<OperationalQueueKind> Create(string code)
    {
        if (string.IsNullOrWhiteSpace(code))
        {
            return Result<OperationalQueueKind>.Failure(OperationalErrors.QueueKindRequired);
        }

        var normalized = code.Trim().ToLowerInvariant();
        if (!KnownCodes.Contains(normalized))
        {
            return Result<OperationalQueueKind>.Failure(OperationalErrors.QueueKindUnsupported);
        }

        return normalized switch
        {
            InboxCode => Result<OperationalQueueKind>.Success(Inbox),
            ReviewCode => Result<OperationalQueueKind>.Success(Review),
            TriageCode => Result<OperationalQueueKind>.Success(Triage),
            _ => Result<OperationalQueueKind>.Failure(OperationalErrors.QueueKindUnsupported)
        };
    }

    protected override IEnumerable<object?> GetEqualityComponents()
    {
        yield return Code;
    }
}
