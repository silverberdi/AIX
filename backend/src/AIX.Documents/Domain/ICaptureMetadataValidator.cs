using AIX.Documents.Contracts;

namespace AIX.Documents.Domain;

public interface ICaptureMetadataValidator
{
    CaptureValidationResult Validate(
        DocumentTypeId documentTypeId,
        DocumentTypeVersionId versionId,
        CapturedMetadataPayload payload);
}
