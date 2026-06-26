using AIX.Search.Domain;
using AIX.SharedKernel.Primitives;
using FluentAssertions;

namespace AIX.Search.Tests;

public class SavedSearchTests
{
    private static SearchCriteria SampleCriteria()
    {
        var criterion = StandaloneKeywordCriterion.Create("invoiceNumber", "INV-1");
        criterion.IsSuccess.Should().BeTrue();
        return SearchCriteria.Create(criterion.Value!);
    }

    // 3.1 Factory validation tests

    [Fact]
    public void create_with_valid_name_and_criteria_succeeds()
    {
        var criteria = SampleCriteria();

        var result = SavedSearch.Create("Open invoices", "Invoices awaiting review", criteria);

        result.IsSuccess.Should().BeTrue();
        result.Value!.Name.Should().Be("Open invoices");
        result.Value!.Description.Should().Be("Invoices awaiting review");
        result.Value!.Criteria.Should().BeSameAs(criteria);
        result.Value!.Id.Value.Should().NotBe(Guid.Empty);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData("\t\n")]
    public void create_with_missing_or_blank_name_fails_with_name_required(string? name)
    {
        var result = SavedSearch.Create(name!, null, SearchCriteria.Empty);

        result.IsSuccess.Should().BeFalse();
        result.Value.Should().BeNull();
        result.Error.Should().Be(SavedSearchErrors.NameRequired);
    }

    [Fact]
    public void create_with_over_long_name_fails_with_name_too_long()
    {
        var name = new string('a', SavedSearch.MaxNameLength + 1);

        var result = SavedSearch.Create(name, null, SearchCriteria.Empty);

        result.IsSuccess.Should().BeFalse();
        result.Error.Should().Be(SavedSearchErrors.NameTooLong);
    }

    [Fact]
    public void create_with_over_long_description_fails_with_description_too_long()
    {
        var description = new string('d', SavedSearch.MaxDescriptionLength + 1);

        var result = SavedSearch.Create("Valid name", description, SearchCriteria.Empty);

        result.IsSuccess.Should().BeFalse();
        result.Error.Should().Be(SavedSearchErrors.DescriptionTooLong);
    }

    [Fact]
    public void create_trims_name_and_description()
    {
        var result = SavedSearch.Create("  Open invoices  ", "  needs review  ", SearchCriteria.Empty);

        result.IsSuccess.Should().BeTrue();
        result.Value!.Name.Should().Be("Open invoices");
        result.Value!.Description.Should().Be("needs review");
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData("\t")]
    public void create_normalizes_blank_description_to_absent(string? description)
    {
        var result = SavedSearch.Create("Valid name", description, SearchCriteria.Empty);

        result.IsSuccess.Should().BeTrue();
        result.Value!.Description.Should().BeNull();
    }

    [Fact]
    public void create_with_null_criteria_throws_as_programming_error()
    {
        var act = () => SavedSearch.Create("Valid name", null, null!);

        act.Should().Throw<ArgumentNullException>();
    }

    // 3.2 Criteria-containment tests

    [Fact]
    public void create_exposes_the_supplied_criteria()
    {
        var criteria = SampleCriteria();

        var result = SavedSearch.Create("Open invoices", null, criteria);

        result.Value!.Criteria.Should().BeSameAs(criteria);
    }

    [Fact]
    public void create_accepts_empty_unconstrained_criteria()
    {
        var result = SavedSearch.Create("Everything", null, SearchCriteria.Empty);

        result.IsSuccess.Should().BeTrue();
        result.Value!.Criteria.Should().BeSameAs(SearchCriteria.Empty);
        result.Value!.Criteria.IsUnconstrained.Should().BeTrue();
    }

    // 3.3 Identity tests

    [Fact]
    public void saved_search_id_new_yields_distinct_ids()
    {
        var first = SavedSearchId.New();
        var second = SavedSearchId.New();

        first.Should().NotBe(second);
        first.Value.Should().NotBe(second.Value);
    }

    [Fact]
    public void saved_searches_with_equal_attributes_are_distinct_by_identity()
    {
        var first = SavedSearch.Create("Open invoices", "same", SearchCriteria.Empty).Value!;
        var second = SavedSearch.Create("Open invoices", "same", SearchCriteria.Empty).Value!;

        first.Id.Should().NotBe(second.Id);
        first.Should().NotBeSameAs(second);
    }

    [Fact]
    public void identity_is_stable_across_rename_revise_and_describe()
    {
        var savedSearch = SavedSearch.Create("Open invoices", "desc", SearchCriteria.Empty).Value!;
        var originalId = savedSearch.Id;

        savedSearch.Rename("Closed invoices").IsSuccess.Should().BeTrue();
        savedSearch.Revise(SampleCriteria()).IsSuccess.Should().BeTrue();
        savedSearch.Describe("new desc").IsSuccess.Should().BeTrue();

        savedSearch.Id.Should().Be(originalId);
    }

    // 3.4 Mutating-behavior tests

    [Fact]
    public void rename_with_valid_name_updates_state()
    {
        var savedSearch = SavedSearch.Create("Open invoices", null, SearchCriteria.Empty).Value!;

        var result = savedSearch.Rename("  Closed invoices  ");

        result.IsSuccess.Should().BeTrue();
        savedSearch.Name.Should().Be("Closed invoices");
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void invalid_rename_fails_and_leaves_name_unchanged(string? newName)
    {
        var savedSearch = SavedSearch.Create("Open invoices", null, SearchCriteria.Empty).Value!;

        var result = savedSearch.Rename(newName!);

        result.IsSuccess.Should().BeFalse();
        result.Error.Should().Be(SavedSearchErrors.NameRequired);
        savedSearch.Name.Should().Be("Open invoices");
    }

    [Fact]
    public void over_long_rename_fails_and_leaves_name_unchanged()
    {
        var savedSearch = SavedSearch.Create("Open invoices", null, SearchCriteria.Empty).Value!;

        var result = savedSearch.Rename(new string('x', SavedSearch.MaxNameLength + 1));

        result.IsSuccess.Should().BeFalse();
        result.Error.Should().Be(SavedSearchErrors.NameTooLong);
        savedSearch.Name.Should().Be("Open invoices");
    }

    [Fact]
    public void revise_with_valid_criteria_updates_state()
    {
        var savedSearch = SavedSearch.Create("Open invoices", null, SearchCriteria.Empty).Value!;
        var newCriteria = SampleCriteria();

        var result = savedSearch.Revise(newCriteria);

        result.IsSuccess.Should().BeTrue();
        savedSearch.Criteria.Should().BeSameAs(newCriteria);
    }

    [Fact]
    public void revise_accepts_empty_criteria()
    {
        var savedSearch = SavedSearch.Create("Open invoices", null, SampleCriteria()).Value!;

        var result = savedSearch.Revise(SearchCriteria.Empty);

        result.IsSuccess.Should().BeTrue();
        savedSearch.Criteria.Should().BeSameAs(SearchCriteria.Empty);
    }

    [Fact]
    public void revise_with_null_criteria_throws_and_leaves_criteria_unchanged()
    {
        var criteria = SampleCriteria();
        var savedSearch = SavedSearch.Create("Open invoices", null, criteria).Value!;

        var act = () => savedSearch.Revise(null!);

        act.Should().Throw<ArgumentNullException>();
        savedSearch.Criteria.Should().BeSameAs(criteria);
    }

    [Fact]
    public void describe_with_valid_description_updates_state()
    {
        var savedSearch = SavedSearch.Create("Open invoices", null, SearchCriteria.Empty).Value!;

        var result = savedSearch.Describe("  reviewed monthly  ");

        result.IsSuccess.Should().BeTrue();
        savedSearch.Description.Should().Be("reviewed monthly");
    }

    [Fact]
    public void describe_with_blank_clears_description()
    {
        var savedSearch = SavedSearch.Create("Open invoices", "existing", SearchCriteria.Empty).Value!;

        var result = savedSearch.Describe("   ");

        result.IsSuccess.Should().BeTrue();
        savedSearch.Description.Should().BeNull();
    }

    [Fact]
    public void invalid_describe_fails_and_leaves_description_unchanged()
    {
        var savedSearch = SavedSearch.Create("Open invoices", "existing", SearchCriteria.Empty).Value!;

        var result = savedSearch.Describe(new string('d', SavedSearch.MaxDescriptionLength + 1));

        result.IsSuccess.Should().BeFalse();
        result.Error.Should().Be(SavedSearchErrors.DescriptionTooLong);
        savedSearch.Description.Should().Be("existing");
    }
}
