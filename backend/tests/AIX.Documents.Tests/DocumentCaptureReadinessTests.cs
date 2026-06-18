using AIX.Documents.Contracts;
using AIX.Documents.Domain;
using FluentAssertions;
using DocumentsTypeId = AIX.Documents.Domain.DocumentTypeId;
using DocumentsVersionId = AIX.Documents.Domain.DocumentTypeVersionId;

namespace AIX.Documents.Tests;

public class DocumentCaptureReadinessTests
{
    private static readonly Guid PrimaryFileId = Guid.Parse("55555555-5555-5555-5555-555555555555");
    private static readonly Guid SupportingFileId = Guid.Parse("66666666-6666-6666-6666-666666666666");

    [Fact]
    public void ready_when_valid_metadata_and_primary_file()
    {
        var context = CaptureValidationContext.WithRequiredVendorAndAmount();
        var document = context.CreateDraftDocument();
        SetValidMetadata(document, context.Validator);
        AttachPrimaryFile(document);

        var result = DocumentCaptureReadiness.Evaluate(document, context.Validator);

        result.IsReady.Should().BeTrue();
        result.Reasons.Should().BeEmpty();
    }

    [Fact]
    public void not_ready_when_metadata_missing()
    {
        var context = CaptureValidationContext.WithRequiredVendorAndAmount();
        var document = context.CreateDraftDocument();
        AttachPrimaryFile(document);

        var result = DocumentCaptureReadiness.Evaluate(document, context.Validator);

        result.IsReady.Should().BeFalse();
        result.Reasons.Should().ContainSingle()
            .Which.Should().Be(DocumentErrors.MetadataRequired);
    }

    [Fact]
    public void not_ready_when_metadata_invalid()
    {
        var context = CaptureValidationContext.WithRequiredVendorAndAmount();
        var document = context.CreateDraftDocument();
        SetValidMetadata(document, context.Validator);
        AttachPrimaryFile(document);

        var result = DocumentCaptureReadiness.Evaluate(document, new RejectingCaptureMetadataValidator());

        result.IsReady.Should().BeFalse();
        result.Reasons.Should().ContainSingle()
            .Which.Should().Be(DocumentErrors.MetadataInvalid);
    }

    [Fact]
    public void not_ready_when_primary_file_missing()
    {
        var context = CaptureValidationContext.WithRequiredVendorAndAmount();
        var document = context.CreateDraftDocument();
        SetValidMetadata(document, context.Validator);

        var result = DocumentCaptureReadiness.Evaluate(document, context.Validator);

        result.IsReady.Should().BeFalse();
        result.Reasons.Should().ContainSingle()
            .Which.Should().Be(DocumentErrors.PrimaryFileRequired);
    }

    [Fact]
    public void not_ready_when_only_supporting_files()
    {
        var context = CaptureValidationContext.WithRequiredVendorAndAmount();
        var document = context.CreateDraftDocument();
        SetValidMetadata(document, context.Validator);
        AttachSupportingFile(document);

        var result = DocumentCaptureReadiness.Evaluate(document, context.Validator);

        result.IsReady.Should().BeFalse();
        result.Reasons.Should().ContainSingle()
            .Which.Should().Be(DocumentErrors.PrimaryFileRequired);
    }

    [Fact]
    public void not_ready_when_no_files()
    {
        var context = CaptureValidationContext.WithRequiredVendorAndAmount();
        var document = context.CreateDraftDocument();
        SetValidMetadata(document, context.Validator);

        var result = DocumentCaptureReadiness.Evaluate(document, context.Validator);

        result.IsReady.Should().BeFalse();
        result.Reasons.Should().Contain(DocumentErrors.PrimaryFileRequired);
        document.Files.Should().BeEmpty();
    }

    [Fact]
    public void not_ready_surfaces_metadata_reason_before_primary_file_reason()
    {
        var context = CaptureValidationContext.WithRequiredVendorAndAmount();
        var document = context.CreateDraftDocument();

        var result = DocumentCaptureReadiness.Evaluate(document, context.Validator);

        result.IsReady.Should().BeFalse();
        result.Reasons.Should().Equal(
            DocumentErrors.MetadataRequired,
            DocumentErrors.PrimaryFileRequired);
    }

    [Fact]
    public void readiness_does_not_mutate_document_state()
    {
        var context = CaptureValidationContext.WithRequiredVendorAndAmount();
        var document = context.CreateDraftDocument();
        SetValidMetadata(document, context.Validator);
        AttachPrimaryFile(document);

        var stateBefore = document.State;
        var metadataBefore = document.CapturedMetadata;
        var filesBefore = document.Files.ToList();
        var eventsBefore = document.DomainEvents.ToList();

        DocumentCaptureReadiness.Evaluate(document, context.Validator);

        document.State.Should().Be(stateBefore);
        document.CapturedMetadata.Should().BeSameAs(metadataBefore);
        document.Files.Should().Equal(filesBefore);
        document.DomainEvents.Should().Equal(eventsBefore);
    }

    private static void SetValidMetadata(Document document, ICaptureMetadataValidator validator)
    {
        var payload = new CapturedMetadataPayload(new Dictionary<string, string?>
        {
            ["vendor_name"] = "Acme Corp",
            ["amount"] = "100.50"
        });

        document.SetCapturedMetadata(payload, validator, new FakeClock()).IsSuccess.Should().BeTrue();
    }

    private static void AttachPrimaryFile(Document document) =>
        document.AttachFile(
            new DocumentFileId(PrimaryFileId),
            DocumentFileRole.Primary,
            "invoice.pdf",
            "application/pdf",
            1024,
            new FakeClock()).IsSuccess.Should().BeTrue();

    private static void AttachSupportingFile(Document document) =>
        document.AttachFile(
            new DocumentFileId(SupportingFileId),
            DocumentFileRole.Supporting,
            "receipt.pdf",
            "application/pdf",
            512,
            new FakeClock()).IsSuccess.Should().BeTrue();

    private sealed class RejectingCaptureMetadataValidator : ICaptureMetadataValidator
    {
        public CaptureValidationResult Validate(
            DocumentsTypeId documentTypeId,
            DocumentsVersionId versionId,
            CapturedMetadataPayload payload) =>
            CaptureValidationResult.Failure(
                [new CaptureValidationError("test.always.invalid", "Always invalid for test.")]);
    }
}
