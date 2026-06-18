using AIX.Documents.Contracts;
using AIX.Documents.Domain;

namespace AIX.Documents.Tests;

internal sealed class AlwaysValidCaptureMetadataValidator : ICaptureMetadataValidator
{
    public CaptureValidationResult Validate(
        DocumentTypeId documentTypeId,
        DocumentTypeVersionId versionId,
        CapturedMetadataPayload payload) =>
        CaptureValidationResult.Success();
}
