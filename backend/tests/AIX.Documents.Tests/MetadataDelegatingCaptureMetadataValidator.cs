using AIX.Documents.Contracts;
using AIX.Documents.Domain;
using AIX.Metadata.Domain;
using MetadataVersionId = AIX.Metadata.Domain.DocumentTypeVersionId;
using DocumentsTypeId = AIX.Documents.Domain.DocumentTypeId;
using DocumentsVersionId = AIX.Documents.Domain.DocumentTypeVersionId;

namespace AIX.Documents.Tests;

internal sealed class MetadataDelegatingCaptureMetadataValidator : ICaptureMetadataValidator
{
    private readonly DocumentType _documentType;
    private readonly KeywordRegistry _registry;

    public MetadataDelegatingCaptureMetadataValidator(DocumentType documentType, KeywordRegistry registry)
    {
        _documentType = documentType;
        _registry = registry;
    }

    public CaptureValidationResult Validate(
        DocumentsTypeId documentTypeId,
        DocumentsVersionId versionId,
        CapturedMetadataPayload payload)
    {
        var metadataPayload = MapPayload(payload);

        var result = _documentType.ValidateMetadataAgainstVersion(
            new MetadataVersionId(versionId.Value),
            _registry,
            metadataPayload);

        if (result.IsValid)
        {
            return CaptureValidationResult.Success();
        }

        var errors = result.Errors
            .Select(error => new CaptureValidationError(error.Code, error.Message))
            .ToList();

        return CaptureValidationResult.Failure(errors);
    }

    private static VersionMetadataPayload MapPayload(CapturedMetadataPayload payload) =>
        new(
            standaloneValues: new Dictionary<string, string?>(payload.StandaloneValues),
            groupInstances: payload.GroupInstances
                .Select(group => new MetadataGroupInstancePayload(
                    group.GroupCode,
                    group.InstanceKey,
                    new Dictionary<string, string?>(group.Values)))
                .ToList());
}
