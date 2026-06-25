using AIX.Search.Domain;
using FluentAssertions;

namespace AIX.Search.Tests;

public class SearchProjectionSourceValidationTests
{
    [Fact]
    public void valid_input_succeeds()
    {
        var result = SearchProjectionSource.Create(
            Guid.NewGuid(),
            Guid.NewGuid(),
            Guid.NewGuid(),
            "Completed");

        result.IsSuccess.Should().BeTrue();
        result.Value.Should().NotBeNull();
    }

    [Fact]
    public void empty_document_id_fails()
    {
        var result = SearchProjectionSource.Create(
            Guid.Empty,
            Guid.NewGuid(),
            Guid.NewGuid(),
            "Completed");

        result.IsSuccess.Should().BeFalse();
        result.Error.Should().Be(SearchProjectionErrors.DocumentIdRequired);
    }

    [Fact]
    public void empty_document_type_id_fails()
    {
        var result = SearchProjectionSource.Create(
            Guid.NewGuid(),
            Guid.Empty,
            Guid.NewGuid(),
            "Completed");

        result.IsSuccess.Should().BeFalse();
        result.Error.Should().Be(SearchProjectionErrors.DocumentTypeIdRequired);
    }

    [Fact]
    public void empty_document_type_version_id_fails()
    {
        var result = SearchProjectionSource.Create(
            Guid.NewGuid(),
            Guid.NewGuid(),
            Guid.Empty,
            "Completed");

        result.IsSuccess.Should().BeFalse();
        result.Error.Should().Be(SearchProjectionErrors.DocumentTypeVersionIdRequired);
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData("\t")]
    public void empty_or_whitespace_state_fails(string state)
    {
        var result = SearchProjectionSource.Create(
            Guid.NewGuid(),
            Guid.NewGuid(),
            Guid.NewGuid(),
            state);

        result.IsSuccess.Should().BeFalse();
        result.Error.Should().Be(SearchProjectionErrors.LifecycleStateRequired);
    }

    [Fact]
    public void missing_optional_descriptors_are_not_errors()
    {
        var result = SearchProjectionSource.Create(
            Guid.NewGuid(),
            Guid.NewGuid(),
            Guid.NewGuid(),
            "Completed",
            documentTypeCode: null,
            versionNumber: null,
            schemaBindingKey: null);

        result.IsSuccess.Should().BeTrue();
        result.Value!.DocumentTypeCode.Should().BeNull();
        result.Value!.VersionNumber.Should().BeNull();
        result.Value!.SchemaBindingKey.Should().BeNull();
    }

    [Fact]
    public void projection_errors_are_distinct_from_criteria_errors()
    {
        var projectionCodes = new[]
        {
            SearchProjectionErrors.DocumentIdRequired.Code,
            SearchProjectionErrors.DocumentTypeIdRequired.Code,
            SearchProjectionErrors.DocumentTypeVersionIdRequired.Code,
            SearchProjectionErrors.LifecycleStateRequired.Code,
        };

        projectionCodes.Should().OnlyContain(code => code.StartsWith("Search.Projection.", StringComparison.Ordinal));
    }
}
