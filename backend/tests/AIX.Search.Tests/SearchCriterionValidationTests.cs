using AIX.Search.Domain;
using AIX.SharedKernel.Primitives;
using FluentAssertions;

namespace AIX.Search.Tests;

public class SearchCriterionValidationTests
{
    [Fact]
    public void document_identity_criterion_with_ids_succeeds()
    {
        var id = Guid.NewGuid();

        var result = DocumentIdentityCriterion.Create([id]);

        result.IsSuccess.Should().BeTrue();
        result.Value!.DocumentIds.Should().ContainSingle().Which.Should().Be(id);
    }

    [Fact]
    public void document_identity_criterion_with_empty_set_fails()
    {
        var result = DocumentIdentityCriterion.Create([]);

        result.IsSuccess.Should().BeFalse();
        result.Error.Should().Be(SearchCriteriaErrors.DocumentIdentitiesRequired);
    }

    [Fact]
    public void document_identity_criterion_with_empty_guid_fails()
    {
        var result = DocumentIdentityCriterion.Create([Guid.NewGuid(), Guid.Empty]);

        result.IsSuccess.Should().BeFalse();
        result.Error.Should().Be(SearchCriteriaErrors.DocumentIdentityEmpty);
    }

    [Fact]
    public void document_type_criterion_with_empty_set_fails()
    {
        var result = DocumentTypeCriterion.Create([]);

        result.IsSuccess.Should().BeFalse();
        result.Error.Should().Be(SearchCriteriaErrors.DocumentTypeIdentitiesRequired);
    }

    [Fact]
    public void document_type_criterion_with_empty_guid_fails()
    {
        var result = DocumentTypeCriterion.Create([Guid.Empty]);

        result.IsSuccess.Should().BeFalse();
        result.Error.Should().Be(SearchCriteriaErrors.DocumentTypeIdentityEmpty);
    }

    [Fact]
    public void document_type_version_criterion_with_empty_set_fails()
    {
        var result = DocumentTypeVersionCriterion.Create([]);

        result.IsSuccess.Should().BeFalse();
        result.Error.Should().Be(SearchCriteriaErrors.DocumentTypeVersionIdentitiesRequired);
    }

    [Fact]
    public void document_type_version_criterion_with_empty_guid_fails()
    {
        var result = DocumentTypeVersionCriterion.Create([Guid.Empty]);

        result.IsSuccess.Should().BeFalse();
        result.Error.Should().Be(SearchCriteriaErrors.DocumentTypeVersionIdentityEmpty);
    }

    [Fact]
    public void lifecycle_state_criterion_with_state_succeeds()
    {
        var result = LifecycleStateCriterion.Create(["Completed"]);

        result.IsSuccess.Should().BeTrue();
        result.Value!.States.Should().ContainSingle().Which.Should().Be("Completed");
    }

    [Fact]
    public void lifecycle_state_criterion_with_empty_set_fails()
    {
        var result = LifecycleStateCriterion.Create([]);

        result.IsSuccess.Should().BeFalse();
        result.Error.Should().Be(SearchCriteriaErrors.LifecycleStatesRequired);
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public void lifecycle_state_criterion_with_blank_state_fails(string state)
    {
        var result = LifecycleStateCriterion.Create([state]);

        result.IsSuccess.Should().BeFalse();
        result.Error.Should().Be(SearchCriteriaErrors.LifecycleStateEmpty);
    }

    [Fact]
    public void standalone_keyword_criterion_succeeds_with_value()
    {
        var result = StandaloneKeywordCriterion.Create("vendor_name", "Acme Corp");

        result.IsSuccess.Should().BeTrue();
        result.Value!.KeywordCode.Should().Be("vendor_name");
        result.Value!.ExpectedValue.Should().Be("Acme Corp");
    }

    [Fact]
    public void standalone_keyword_criterion_allows_null_expected_value()
    {
        var result = StandaloneKeywordCriterion.Create("vendor_name", null);

        result.IsSuccess.Should().BeTrue();
        result.Value!.ExpectedValue.Should().BeNull();
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public void standalone_keyword_criterion_with_blank_code_fails(string keywordCode)
    {
        var result = StandaloneKeywordCriterion.Create(keywordCode, "Acme Corp");

        result.IsSuccess.Should().BeFalse();
        result.Error.Should().Be(SearchCriteriaErrors.KeywordCodeRequired);
    }

    [Fact]
    public void grouped_keyword_criterion_succeeds()
    {
        var result = GroupedKeywordCriterion.Create("line_items", "description", "Widget");

        result.IsSuccess.Should().BeTrue();
        result.Value!.GroupCode.Should().Be("line_items");
        result.Value!.KeywordCode.Should().Be("description");
        result.Value!.ExpectedValue.Should().Be("Widget");
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public void grouped_keyword_criterion_with_blank_group_code_fails(string groupCode)
    {
        var result = GroupedKeywordCriterion.Create(groupCode, "description", "Widget");

        result.IsSuccess.Should().BeFalse();
        result.Error.Should().Be(SearchCriteriaErrors.GroupCodeRequired);
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public void grouped_keyword_criterion_with_blank_keyword_code_fails(string keywordCode)
    {
        var result = GroupedKeywordCriterion.Create("line_items", keywordCode, "Widget");

        result.IsSuccess.Should().BeFalse();
        result.Error.Should().Be(SearchCriteriaErrors.KeywordCodeRequired);
    }

    [Fact]
    public void malformed_criterion_returns_failed_result_without_throwing()
    {
        var act = () => DocumentIdentityCriterion.Create([]);

        act.Should().NotThrow();
        act().IsSuccess.Should().BeFalse();
    }
}
