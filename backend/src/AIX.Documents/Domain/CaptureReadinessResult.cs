using AIX.SharedKernel.Primitives;

namespace AIX.Documents.Domain;

public sealed class CaptureReadinessResult
{
    public bool IsReady { get; }
    public IReadOnlyList<Error> Reasons { get; }

    private CaptureReadinessResult(bool isReady, IReadOnlyList<Error> reasons)
    {
        IsReady = isReady;
        Reasons = reasons;
    }

    public static CaptureReadinessResult Ready() =>
        new(true, []);

    public static CaptureReadinessResult NotReady(params Error[] reasons) =>
        new(false, [.. reasons]);
}
