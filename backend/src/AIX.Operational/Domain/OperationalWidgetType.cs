using AIX.SharedKernel.Primitives;

namespace AIX.Operational.Domain;

/// <summary>
/// Validated operational intent type — a closed vocabulary of declarative intent categories without
/// UI framework coupling. Known codes: <c>summary</c>, <c>list</c>, <c>action-set</c>.
/// </summary>
public sealed class OperationalWidgetType : ValueObject
{
    public const string SummaryCode = "summary";
    public const string ListCode = "list";
    public const string ActionSetCode = "action-set";

    public static readonly OperationalWidgetType Summary = new(SummaryCode);
    public static readonly OperationalWidgetType List = new(ListCode);
    public static readonly OperationalWidgetType ActionSet = new(ActionSetCode);

    private static readonly HashSet<string> KnownCodes = new(StringComparer.Ordinal)
    {
        SummaryCode,
        ListCode,
        ActionSetCode
    };

    /// <summary>The normalized lowercase intent type code.</summary>
    public string Code { get; }

    private OperationalWidgetType(string code) => Code = code;

    /// <summary>
    /// Creates a widget type, normalizing input (trim + lowercase) and validating against the closed
    /// vocabulary. Malformed input is reported as a failed <see cref="Result{T}"/>.
    /// </summary>
    public static Result<OperationalWidgetType> Create(string code)
    {
        if (string.IsNullOrWhiteSpace(code))
        {
            return Result<OperationalWidgetType>.Failure(OperationalErrors.WidgetTypeRequired);
        }

        var normalized = code.Trim().ToLowerInvariant();
        if (!KnownCodes.Contains(normalized))
        {
            return Result<OperationalWidgetType>.Failure(OperationalErrors.WidgetTypeUnsupported);
        }

        return normalized switch
        {
            SummaryCode => Result<OperationalWidgetType>.Success(Summary),
            ListCode => Result<OperationalWidgetType>.Success(List),
            ActionSetCode => Result<OperationalWidgetType>.Success(ActionSet),
            _ => Result<OperationalWidgetType>.Failure(OperationalErrors.WidgetTypeUnsupported)
        };
    }

    protected override IEnumerable<object?> GetEqualityComponents()
    {
        yield return Code;
    }
}
