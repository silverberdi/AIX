using AIX.SharedKernel.Primitives;

namespace AIX.Operational.Domain;

/// <summary>
/// Validated bulk-operation kind — a closed vocabulary of declarative bulk-action intent categories
/// without UI or execution coupling. Known codes: <c>assign</c>, <c>classify</c>, <c>tag</c>,
/// <c>annotate</c>. The <c>classify</c> kind expresses declarative classification/labeling intent
/// only — it does not imply automated decision-making.
/// </summary>
public sealed class BulkOperationKind : ValueObject
{
    public const string AssignCode = "assign";
    public const string ClassifyCode = "classify";
    public const string TagCode = "tag";
    public const string AnnotateCode = "annotate";

    public static readonly BulkOperationKind Assign = new(AssignCode);
    public static readonly BulkOperationKind Classify = new(ClassifyCode);
    public static readonly BulkOperationKind Tag = new(TagCode);
    public static readonly BulkOperationKind Annotate = new(AnnotateCode);

    private static readonly HashSet<string> KnownCodes = new(StringComparer.Ordinal)
    {
        AssignCode,
        ClassifyCode,
        TagCode,
        AnnotateCode
    };

    /// <summary>The normalized lowercase bulk-operation kind code.</summary>
    public string Code { get; }

    private BulkOperationKind(string code) => Code = code;

    /// <summary>
    /// Creates a bulk-operation kind, normalizing input (trim + lowercase) and validating against
    /// the closed vocabulary. Malformed input is reported as a failed <see cref="Result{T}"/>.
    /// </summary>
    public static Result<BulkOperationKind> Create(string code)
    {
        if (string.IsNullOrWhiteSpace(code))
        {
            return Result<BulkOperationKind>.Failure(OperationalErrors.BulkIntentKindRequired);
        }

        var normalized = code.Trim().ToLowerInvariant();
        if (!KnownCodes.Contains(normalized))
        {
            return Result<BulkOperationKind>.Failure(OperationalErrors.BulkIntentKindUnsupported);
        }

        return normalized switch
        {
            AssignCode => Result<BulkOperationKind>.Success(Assign),
            ClassifyCode => Result<BulkOperationKind>.Success(Classify),
            TagCode => Result<BulkOperationKind>.Success(Tag),
            AnnotateCode => Result<BulkOperationKind>.Success(Annotate),
            _ => Result<BulkOperationKind>.Failure(OperationalErrors.BulkIntentKindUnsupported)
        };
    }

    protected override IEnumerable<object?> GetEqualityComponents()
    {
        yield return Code;
    }
}
