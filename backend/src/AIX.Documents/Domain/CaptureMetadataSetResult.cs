using AIX.Documents.Contracts;
using AIX.SharedKernel.Primitives;

namespace AIX.Documents.Domain;

public sealed class CaptureMetadataSetResult
{
    public bool IsSuccess { get; }
    public Error? Error { get; }
    public CaptureValidationResult? ValidationResult { get; }

    private CaptureMetadataSetResult(
        bool isSuccess,
        Error? error,
        CaptureValidationResult? validationResult)
    {
        IsSuccess = isSuccess;
        Error = error;
        ValidationResult = validationResult;
    }

    public bool IsValidationFailure => ValidationResult is not null;

    public static CaptureMetadataSetResult Success() =>
        new(true, null, null);

    public static CaptureMetadataSetResult ValidationFailure(CaptureValidationResult validationResult) =>
        new(false, null, validationResult);

    public static CaptureMetadataSetResult DomainFailure(Error error) =>
        new(false, error, null);
}
