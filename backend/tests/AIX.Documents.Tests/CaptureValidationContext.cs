using AIX.Documents.Contracts;
using AIX.Documents.Domain;
using AIX.Metadata.Domain;
using FluentAssertions;
using DocumentsTypeId = AIX.Documents.Domain.DocumentTypeId;
using DocumentsVersionId = AIX.Documents.Domain.DocumentTypeVersionId;

namespace AIX.Documents.Tests;

internal sealed class CaptureValidationContext
{
    private static readonly Guid DocumentTypeGuid = Guid.Parse("11111111-1111-1111-1111-111111111111");
    private static readonly Guid TaxonomyNodeGuid = Guid.Parse("33333333-3333-3333-3333-333333333333");
    private static readonly Guid UserGuid = Guid.Parse("44444444-4444-4444-4444-444444444444");
    private static readonly Guid PrimaryFileGuid = Guid.Parse("77777777-7777-7777-7777-777777777777");
    private static readonly Guid SupportingFileGuid = Guid.Parse("88888888-8888-8888-8888-888888888888");

    private readonly Guid _versionGuid;

    private CaptureValidationContext(ICaptureMetadataValidator validator, Guid versionGuid)
    {
        Validator = validator;
        _versionGuid = versionGuid;
    }

    public ICaptureMetadataValidator Validator { get; }

    public Document CreateDraftDocument()
    {
        var result = Document.Create(
            new DocumentsTypeId(DocumentTypeGuid),
            new DocumentsVersionId(_versionGuid),
            new TaxonomyNodeId(TaxonomyNodeGuid),
            new UserId(UserGuid),
            new FakeClock());

        result.IsSuccess.Should().BeTrue();
        return result.Value!;
    }

    public Document CreateCaptureReadyDocument()
    {
        var document = CreateDraftDocument();
        SetValidMetadata(document);
        AttachPrimaryFile(document);
        return document;
    }

    public void SetValidMetadata(Document document)
    {
        var payload = new CapturedMetadataPayload(new Dictionary<string, string?>
        {
            ["vendor_name"] = "Acme Corp",
            ["amount"] = "100.50"
        });

        document.SetCapturedMetadata(payload, Validator, new FakeClock()).IsSuccess.Should().BeTrue();
    }

    public static void AttachPrimaryFile(Document document) =>
        document.AttachFile(
            new DocumentFileId(PrimaryFileGuid),
            DocumentFileRole.Primary,
            "invoice.pdf",
            "application/pdf",
            1024,
            new FakeClock()).IsSuccess.Should().BeTrue();

    public static void AttachSupportingFile(Document document) =>
        document.AttachFile(
            new DocumentFileId(SupportingFileGuid),
            DocumentFileRole.Supporting,
            "receipt.pdf",
            "application/pdf",
            512,
            new FakeClock()).IsSuccess.Should().BeTrue();

    public static CaptureValidationContext WithRequiredVendorAndAmount() =>
        FromFields(
            new FieldSpec("vendor_name", FieldCatalogType.Text, IsRequired: true),
            new FieldSpec("amount", FieldCatalogType.Number, IsRequired: true));

    public static CaptureValidationContext WithRequiredAmount() =>
        FromFields(new FieldSpec("amount", FieldCatalogType.Number, IsRequired: true));

    public static CaptureValidationContext WithOptionalVendor() =>
        FromFields(new FieldSpec("vendor_name", FieldCatalogType.Text));

    public static CaptureValidationContext WithHiddenVendor() =>
        FromFields(new FieldSpec("vendor_name", FieldCatalogType.Text, IsHidden: true));

    public static CaptureValidationContext WithRequiredHeaderGroup()
    {
        var registry = CreateRegistry();
        var documentType = CreateDocumentType();

        var group = KeywordGroup.Create(
            "header",
            "Header",
            isRepeatable: false,
            isRequired: true,
            [KeywordIdFor(registry, "vendor_name")],
            registry,
            new FakeClock()).Value!;

        var version = documentType.CreateVersion(
            new FakeClock(),
            registry,
            [group],
            fieldDefinitions: [],
            groupDefinitions: [new VersionSchemaGroupAssignmentDefinition(group.Id, Order: 1)]).Value!;

        return Build(documentType, registry, version.Id.Value);
    }

    private static CaptureValidationContext FromFields(params FieldSpec[] specs)
    {
        var registry = CreateRegistry();
        var documentType = CreateDocumentType();

        var fieldDefinitions = specs
            .Select(spec => new VersionSchemaFieldDefinition(
                KeywordIdFor(registry, spec.Code),
                spec.CatalogType,
                IsRequired: spec.IsRequired,
                IsHidden: spec.IsHidden))
            .ToList();

        var version = documentType.CreateVersion(new FakeClock(), registry, fieldDefinitions).Value!;

        return Build(documentType, registry, version.Id.Value);
    }

    private static CaptureValidationContext Build(DocumentType documentType, KeywordRegistry registry, Guid versionGuid) =>
        new(new MetadataDelegatingCaptureMetadataValidator(documentType, registry), versionGuid);

    private static KeywordId KeywordIdFor(KeywordRegistry registry, string code) =>
        registry.Keywords.Single(keyword => keyword.Code == code).Id;

    private static DocumentType CreateDocumentType() =>
        DocumentType.Create("Invoice", "INV", new FakeClock()).Value!;

    private static KeywordRegistry CreateRegistry()
    {
        var clock = new FakeClock();
        var registry = KeywordRegistry.Create(clock).Value!;
        registry.Register("vendor_name", "Vendor Name", KeywordDataType.Text, 100, clock).IsSuccess.Should().BeTrue();
        registry.Register("amount", "Amount", KeywordDataType.Number, null, clock).IsSuccess.Should().BeTrue();
        return registry;
    }

    private sealed record FieldSpec(
        string Code,
        FieldCatalogType CatalogType,
        bool IsRequired = false,
        bool IsHidden = false);
}
