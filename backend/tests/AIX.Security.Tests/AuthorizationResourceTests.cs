using AIX.Security.Domain;
using FluentAssertions;

namespace AIX.Security.Tests;

public class AuthorizationResourceTests
{
    [Fact]
    public void create_with_non_empty_type_and_reference_succeeds_and_carries_each()
    {
        var result = AuthorizationResource.Create("document", "doc-123");

        result.IsSuccess.Should().BeTrue();
        result.Value!.ResourceType.Should().Be("document");
        result.Value!.ResourceId.Should().Be("doc-123");
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void create_with_null_empty_or_whitespace_type_fails_with_type_required(string? resourceType)
    {
        var result = AuthorizationResource.Create(resourceType!, "doc-123");

        result.IsSuccess.Should().BeFalse();
        result.Value.Should().BeNull();
        result.Error.Should().Be(SecurityErrors.AuthorizationResourceTypeRequired);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void create_with_null_empty_or_whitespace_reference_fails_with_id_required(string? resourceId)
    {
        var result = AuthorizationResource.Create("document", resourceId!);

        result.IsSuccess.Should().BeFalse();
        result.Value.Should().BeNull();
        result.Error.Should().Be(SecurityErrors.AuthorizationResourceIdRequired);
    }

    [Fact]
    public void create_trims_both_values()
    {
        var result = AuthorizationResource.Create("  document  ", "  doc-123  ");

        result.IsSuccess.Should().BeTrue();
        result.Value!.ResourceType.Should().Be("document");
        result.Value!.ResourceId.Should().Be("doc-123");
    }

    [Fact]
    public void resources_with_the_same_type_and_reference_are_equal_by_value()
    {
        var first = AuthorizationResource.Create("document", "doc-123").Value!;
        var second = AuthorizationResource.Create("document", "doc-123").Value!;

        first.Should().Be(second);
        first.GetHashCode().Should().Be(second.GetHashCode());
    }
}
