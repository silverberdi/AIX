using AIX.Documents.Contracts;
using AIX.SharedKernel.Primitives;

namespace AIX.Documents.Domain;

public static class DocumentCaptureReadiness
{
    public static CaptureReadinessResult Evaluate(
        Document document,
        ICaptureMetadataValidator validator)
    {
        ArgumentNullException.ThrowIfNull(document);
        ArgumentNullException.ThrowIfNull(validator);

        var reasons = new List<Error>();

        if (document.CapturedMetadata is null)
        {
            reasons.Add(DocumentErrors.MetadataRequired);
        }
        else
        {
            var payload = ToPayload(document.CapturedMetadata);
            var validation = validator.Validate(
                document.DocumentTypeId,
                document.DocumentTypeVersionId,
                payload);

            if (!validation.IsValid)
            {
                reasons.Add(DocumentErrors.MetadataInvalid);
            }
        }

        if (!document.Files.Any(file => file.Role == DocumentFileRole.Primary))
        {
            reasons.Add(DocumentErrors.PrimaryFileRequired);
        }

        return reasons.Count == 0
            ? CaptureReadinessResult.Ready()
            : CaptureReadinessResult.NotReady([.. reasons]);
    }

    private static CapturedMetadataPayload ToPayload(DocumentCapturedMetadata metadata) =>
        new(
            standaloneValues: new Dictionary<string, string?>(metadata.StandaloneValues),
            groupInstances: metadata.GroupInstances
                .Select(group => new CapturedMetadataGroupInstance(
                    group.GroupCode,
                    group.InstanceKey,
                    new Dictionary<string, string?>(group.Values)))
                .ToList());
}
