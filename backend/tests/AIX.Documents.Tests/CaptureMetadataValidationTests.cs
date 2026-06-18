using AIX.Documents.Contracts;
using AIX.Documents.Domain;
using AIX.Metadata.Domain;
using FluentAssertions;
using DocumentsTypeId = AIX.Documents.Domain.DocumentTypeId;
using DocumentsVersionId = AIX.Documents.Domain.DocumentTypeVersionId;

namespace AIX.Documents.Tests;

public class CaptureMetadataValidationTests
{
    private const string UnknownKeyCode = "Metadata.SchemaValidation.Payload.UnknownKey";
    private const string HiddenFieldCode = "Metadata.SchemaValidation.Payload.HiddenField";
    private const string MissingRequiredGroupCode = "Metadata.SchemaValidation.Payload.MissingRequiredGroup";
    private const string ValueRequiredCode = "Metadata.KeywordValidation.Value.Required";
    private const string InvalidNumberCode = "Metadata.KeywordValidation.Value.InvalidNumber";

    [Fact]
    public void valid_metadata_passes_validation_and_is_stored()
    {
        var context = CaptureValidationContext.WithRequiredVendorAndAmount();
        var document = context.CreateDraftDocument();
        var payload = Payload(new Dictionary<string, string?>
        {
            ["vendor_name"] = "Acme Corp",
            ["amount"] = "100.50"
        });

        var result = document.SetCapturedMetadata(payload, context.Validator, new FakeClock());

        result.IsSuccess.Should().BeTrue();
        document.CapturedMetadata.Should().NotBeNull();
        document.CapturedMetadata!.StandaloneValues.Should().ContainKey("vendor_name")
            .WhoseValue.Should().Be("Acme Corp");
    }

    [Fact]
    public void invalid_metadata_rejected_and_not_stored()
    {
        var context = CaptureValidationContext.WithRequiredVendorAndAmount();
        var document = context.CreateDraftDocument();
        var payload = Payload(new Dictionary<string, string?> { ["amount"] = "100.50" });

        var result = document.SetCapturedMetadata(payload, context.Validator, new FakeClock());

        result.IsSuccess.Should().BeFalse();
        result.IsValidationFailure.Should().BeTrue();
        result.ValidationResult!.IsValid.Should().BeFalse();
        document.CapturedMetadata.Should().BeNull();
        document.DomainEvents.OfType<Events.DocumentMetadataCaptured>().Should().BeEmpty();
    }

    [Fact]
    public void fails_unknown_metadata_key()
    {
        var context = CaptureValidationContext.WithOptionalVendor();
        var document = context.CreateDraftDocument();
        var payload = Payload(new Dictionary<string, string?> { ["unknown_field"] = "x" });

        var result = document.SetCapturedMetadata(payload, context.Validator, new FakeClock());

        result.IsSuccess.Should().BeFalse();
        result.ValidationResult!.Errors.Should().Contain(error => error.Code == UnknownKeyCode);
    }

    [Fact]
    public void rejects_hidden_field_on_capture()
    {
        var context = CaptureValidationContext.WithHiddenVendor();
        var document = context.CreateDraftDocument();
        var payload = Payload(new Dictionary<string, string?> { ["vendor_name"] = "Acme" });

        var result = document.SetCapturedMetadata(payload, context.Validator, new FakeClock());

        result.IsSuccess.Should().BeFalse();
        result.ValidationResult!.Errors.Should().Contain(error => error.Code == HiddenFieldCode);
        document.CapturedMetadata.Should().BeNull();
    }

    [Fact]
    public void fails_missing_required_field()
    {
        var context = CaptureValidationContext.WithRequiredVendorAndAmount();
        var document = context.CreateDraftDocument();
        var payload = Payload(new Dictionary<string, string?> { ["vendor_name"] = "Acme" });

        var result = document.SetCapturedMetadata(payload, context.Validator, new FakeClock());

        result.IsSuccess.Should().BeFalse();
        result.ValidationResult!.Errors.Should().Contain(error => error.Code == ValueRequiredCode);
    }

    [Fact]
    public void fails_missing_required_group_instance()
    {
        var context = CaptureValidationContext.WithRequiredHeaderGroup();
        var document = context.CreateDraftDocument();
        var payload = Payload(new Dictionary<string, string?>());

        var result = document.SetCapturedMetadata(payload, context.Validator, new FakeClock());

        result.IsSuccess.Should().BeFalse();
        result.ValidationResult!.Errors.Should().Contain(error => error.Code == MissingRequiredGroupCode);
    }

    [Fact]
    public void fails_invalid_keyword_value()
    {
        var context = CaptureValidationContext.WithRequiredAmount();
        var document = context.CreateDraftDocument();
        var payload = Payload(new Dictionary<string, string?> { ["amount"] = "not-a-number" });

        var result = document.SetCapturedMetadata(payload, context.Validator, new FakeClock());

        result.IsSuccess.Should().BeFalse();
        result.ValidationResult!.Errors.Should().Contain(error => error.Code == InvalidNumberCode);
    }

    [Fact]
    public void returns_multiple_validation_errors_when_applicable()
    {
        var context = CaptureValidationContext.WithRequiredVendorAndAmount();
        var document = context.CreateDraftDocument();
        var payload = Payload(new Dictionary<string, string?>
        {
            ["vendor_name"] = "   ",
            ["amount"] = "bad"
        });

        var result = document.SetCapturedMetadata(payload, context.Validator, new FakeClock());

        result.IsSuccess.Should().BeFalse();
        result.ValidationResult!.Errors.Should().Contain(error => error.Code == ValueRequiredCode);
        result.ValidationResult.Errors.Should().Contain(error => error.Code == InvalidNumberCode);
        result.ValidationResult.Errors.Should().HaveCountGreaterThanOrEqualTo(2);
    }

    [Fact]
    public void complete_document_still_rejects_metadata_regardless_of_validation()
    {
        var context = CaptureValidationContext.WithRequiredVendorAndAmount();
        var document = context.CreateDraftDocument();
        var validPayload = Payload(new Dictionary<string, string?>
        {
            ["vendor_name"] = "Acme Corp",
            ["amount"] = "100.50"
        });
        document.SetCapturedMetadata(validPayload, context.Validator, new FakeClock()).IsSuccess.Should().BeTrue();
        CaptureValidationContext.AttachPrimaryFile(document);
        document.Complete(context.Validator, new FakeClock()).IsSuccess.Should().BeTrue();

        var rejectingValidator = new RejectingCaptureMetadataValidator();
        var update = Payload(new Dictionary<string, string?>
        {
            ["vendor_name"] = "Changed Corp",
            ["amount"] = "200.00"
        });

        var result = document.SetCapturedMetadata(update, rejectingValidator, new FakeClock());

        result.IsSuccess.Should().BeFalse();
        result.IsValidationFailure.Should().BeFalse();
        result.Error.Should().Be(DocumentErrors.CannotModifyWhenComplete);
        rejectingValidator.WasInvoked.Should().BeFalse();
        document.CapturedMetadata!.StandaloneValues["vendor_name"].Should().Be("Acme Corp");
    }

    private static CapturedMetadataPayload Payload(IReadOnlyDictionary<string, string?> standaloneValues) =>
        new(standaloneValues);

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
