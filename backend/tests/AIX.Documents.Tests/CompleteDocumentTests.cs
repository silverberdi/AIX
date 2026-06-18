using AIX.Documents.Contracts;
using AIX.Documents.Domain;
using AIX.Documents.Events;
using FluentAssertions;
using DocumentsTypeId = AIX.Documents.Domain.DocumentTypeId;
using DocumentsVersionId = AIX.Documents.Domain.DocumentTypeVersionId;

namespace AIX.Documents.Tests;

public class CompleteDocumentTests
{
    private static readonly Guid OtherFileId = Guid.Parse("99999999-9999-9999-9999-999999999999");

    [Fact]
    public void draft_can_transition_to_complete()
    {
        var context = CaptureValidationContext.WithRequiredVendorAndAmount();
        var document = context.CreateCaptureReadyDocument();
        var clock = new FakeClock();

        var result = document.Complete(context.Validator, clock);

        result.IsSuccess.Should().BeTrue();
        document.State.Should().Be(DocumentState.Complete);
    }

    [Fact]
    public void completing_already_complete_document_fails()
    {
        var context = CaptureValidationContext.WithRequiredVendorAndAmount();
        var document = CreateCompleteDocument(context);

        var result = document.Complete(context.Validator, new FakeClock());

        result.IsSuccess.Should().BeFalse();
        result.Error.Should().Be(DocumentErrors.AlreadyComplete);
    }

    [Fact]
    public void complete_emits_document_completed_event()
    {
        var context = CaptureValidationContext.WithRequiredVendorAndAmount();
        var document = context.CreateCaptureReadyDocument();
        var clock = new FakeClock();

        document.Complete(context.Validator, clock);

        document.DomainEvents.Should().Contain(e => e is DocumentCompleted);
    }

    [Fact]
    public void complete_preserves_prior_domain_events()
    {
        var context = CaptureValidationContext.WithRequiredVendorAndAmount();
        var document = context.CreateCaptureReadyDocument();
        var priorEvents = document.DomainEvents.ToList();

        document.Complete(context.Validator, new FakeClock());

        document.DomainEvents.Should().HaveCount(priorEvents.Count + 1);
        document.DomainEvents.Take(priorEvents.Count).Should().Equal(priorEvents);
        document.DomainEvents[0].Should().BeOfType<DocumentCreated>();
        document.DomainEvents[^1].Should().BeOfType<DocumentCompleted>();
    }

    [Fact]
    public void complete_document_remains_complete_after_failed_transition()
    {
        var context = CaptureValidationContext.WithRequiredVendorAndAmount();
        var document = CreateCompleteDocument(context);

        document.Complete(context.Validator, new FakeClock());

        document.State.Should().Be(DocumentState.Complete);
    }

    [Fact]
    public void complete_succeeds_when_capture_ready()
    {
        var context = CaptureValidationContext.WithRequiredVendorAndAmount();
        var document = context.CreateCaptureReadyDocument();
        document.State.Should().Be(DocumentState.Draft);

        var result = document.Complete(context.Validator, new FakeClock());

        result.IsSuccess.Should().BeTrue();
        document.State.Should().Be(DocumentState.Complete);
    }

    [Fact]
    public void complete_emits_completed_event_when_capture_ready()
    {
        var context = CaptureValidationContext.WithRequiredVendorAndAmount();
        var document = context.CreateCaptureReadyDocument();
        var priorEvents = document.DomainEvents.ToList();

        document.Complete(context.Validator, new FakeClock()).IsSuccess.Should().BeTrue();

        document.DomainEvents.Take(priorEvents.Count).Should().Equal(priorEvents);
        document.DomainEvents[^1].Should().BeOfType<DocumentCompleted>();
    }

    [Fact]
    public void complete_fails_when_metadata_missing()
    {
        var context = CaptureValidationContext.WithRequiredVendorAndAmount();
        var document = context.CreateDraftDocument();
        CaptureValidationContext.AttachPrimaryFile(document);

        var result = document.Complete(context.Validator, new FakeClock());

        result.IsSuccess.Should().BeFalse();
        result.Error.Should().Be(DocumentErrors.MetadataRequired);
        document.State.Should().Be(DocumentState.Draft);
    }

    [Fact]
    public void complete_fails_when_metadata_invalid()
    {
        var context = CaptureValidationContext.WithRequiredVendorAndAmount();
        var document = context.CreateCaptureReadyDocument();

        var result = document.Complete(new RejectingCaptureMetadataValidator(), new FakeClock());

        result.IsSuccess.Should().BeFalse();
        result.Error.Should().Be(DocumentErrors.MetadataInvalid);
        document.State.Should().Be(DocumentState.Draft);
    }

    [Fact]
    public void complete_fails_when_primary_file_missing()
    {
        var context = CaptureValidationContext.WithRequiredVendorAndAmount();
        var document = context.CreateDraftDocument();
        context.SetValidMetadata(document);

        var result = document.Complete(context.Validator, new FakeClock());

        result.IsSuccess.Should().BeFalse();
        result.Error.Should().Be(DocumentErrors.PrimaryFileRequired);
        document.State.Should().Be(DocumentState.Draft);
    }

    [Fact]
    public void complete_fails_when_only_supporting_files()
    {
        var context = CaptureValidationContext.WithRequiredVendorAndAmount();
        var document = context.CreateDraftDocument();
        context.SetValidMetadata(document);
        CaptureValidationContext.AttachSupportingFile(document);

        var result = document.Complete(context.Validator, new FakeClock());

        result.IsSuccess.Should().BeFalse();
        result.Error.Should().Be(DocumentErrors.PrimaryFileRequired);
        document.State.Should().Be(DocumentState.Draft);
    }

    [Fact]
    public void failed_complete_emits_no_completed_event()
    {
        var context = CaptureValidationContext.WithRequiredVendorAndAmount();
        var document = context.CreateDraftDocument();

        var result = document.Complete(context.Validator, new FakeClock());

        result.IsSuccess.Should().BeFalse();
        document.DomainEvents.Should().NotContain(e => e is DocumentCompleted);
    }

    [Fact]
    public void failed_complete_preserves_draft_state()
    {
        var context = CaptureValidationContext.WithRequiredVendorAndAmount();
        var document = context.CreateDraftDocument();

        document.Complete(context.Validator, new FakeClock());

        document.State.Should().Be(DocumentState.Draft);
    }

    [Fact]
    public void complete_fails_when_already_complete()
    {
        var context = CaptureValidationContext.WithRequiredVendorAndAmount();
        var document = context.CreateCaptureReadyDocument();
        document.Complete(context.Validator, new FakeClock()).IsSuccess.Should().BeTrue();

        var rejecting = new RejectingCaptureMetadataValidator();
        var result = document.Complete(rejecting, new FakeClock());

        result.IsSuccess.Should().BeFalse();
        result.Error.Should().Be(DocumentErrors.AlreadyComplete);
        rejecting.WasInvoked.Should().BeFalse();
    }

    [Fact]
    public void complete_document_rejects_metadata_and_file_changes()
    {
        var context = CaptureValidationContext.WithRequiredVendorAndAmount();
        var document = context.CreateCaptureReadyDocument();
        document.Complete(context.Validator, new FakeClock()).IsSuccess.Should().BeTrue();

        var metadataResult = document.SetCapturedMetadata(
            new CapturedMetadataPayload(new Dictionary<string, string?>
            {
                ["vendor_name"] = "Changed Corp",
                ["amount"] = "200.00"
            }),
            context.Validator,
            new FakeClock());

        metadataResult.IsSuccess.Should().BeFalse();
        metadataResult.Error.Should().Be(DocumentErrors.CannotModifyWhenComplete);

        var fileResult = document.AttachFile(
            new DocumentFileId(OtherFileId),
            DocumentFileRole.Supporting,
            "extra.pdf",
            "application/pdf",
            256,
            new FakeClock());

        fileResult.IsSuccess.Should().BeFalse();
        fileResult.Error.Should().Be(DocumentErrors.CannotModifyWhenComplete);
        document.CapturedMetadata!.StandaloneValues["vendor_name"].Should().Be("Acme Corp");
    }

    private static Document CreateCompleteDocument(CaptureValidationContext context)
    {
        var document = context.CreateCaptureReadyDocument();
        document.Complete(context.Validator, new FakeClock()).IsSuccess.Should().BeTrue();
        return document;
    }

    private sealed class RejectingCaptureMetadataValidator : ICaptureMetadataValidator
    {
        public bool WasInvoked { get; private set; }

        public CaptureValidationResult Validate(
            DocumentsTypeId documentTypeId,
            DocumentsVersionId versionId,
            CapturedMetadataPayload payload)
        {
            WasInvoked = true;
            return CaptureValidationResult.Failure(
                [new CaptureValidationError("test.always.invalid", "Always invalid for test.")]);
        }
    }
}
