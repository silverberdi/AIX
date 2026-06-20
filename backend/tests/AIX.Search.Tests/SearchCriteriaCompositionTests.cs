using AIX.Search.Domain;
using FluentAssertions;

namespace AIX.Search.Tests;

public class SearchCriteriaCompositionTests
{
    private static DocumentIdentityCriterion DocumentIdentity(params Guid[] ids) =>
        DocumentIdentityCriterion.Create(ids).Value!;

    [Fact]
    public void composes_valid_criteria_as_a_conjunction()
    {
        var identity = DocumentIdentity(Guid.NewGuid());
        var state = LifecycleStateCriterion.Create(["Completed"]).Value!;
        var keyword = StandaloneKeywordCriterion.Create("vendor_name", "Acme Corp").Value!;

        var criteria = SearchCriteria.Create(identity, state, keyword);

        criteria.Criteria.Should().HaveCount(3);
        criteria.Criteria.Should().ContainInOrder(identity, state, keyword);
        criteria.IsUnconstrained.Should().BeFalse();
    }

    [Fact]
    public void deduplicates_equivalent_criteria()
    {
        var sharedId = Guid.NewGuid();
        var first = DocumentIdentity(sharedId);
        var equivalent = DocumentIdentity(sharedId);
        var keyword = StandaloneKeywordCriterion.Create("vendor_name", "Acme Corp").Value!;

        var criteria = SearchCriteria.Create(first, equivalent, keyword);

        criteria.Criteria.Should().HaveCount(2);
        criteria.Criteria.Should().ContainInOrder(first, keyword);
    }

    [Fact]
    public void deduplication_is_order_independent_for_identity_sets()
    {
        var a = Guid.NewGuid();
        var b = Guid.NewGuid();
        var forward = DocumentIdentity(a, b);
        var reversed = DocumentIdentity(b, a);

        var criteria = SearchCriteria.Create(forward, reversed);

        criteria.Criteria.Should().ContainSingle();
    }

    [Fact]
    public void empty_factory_constructs_unconstrained_criteria()
    {
        var criteria = SearchCriteria.Create();

        criteria.IsUnconstrained.Should().BeTrue();
        criteria.Criteria.Should().BeEmpty();
    }

    [Fact]
    public void static_empty_is_unconstrained()
    {
        SearchCriteria.Empty.IsUnconstrained.Should().BeTrue();
        SearchCriteria.Empty.Criteria.Should().BeEmpty();
    }

    [Fact]
    public void create_with_null_enumerable_throws()
    {
        var act = () => SearchCriteria.Create((IEnumerable<ISearchCriterion>)null!);

        act.Should().Throw<ArgumentNullException>();
    }

    [Fact]
    public void create_with_null_criterion_reference_throws()
    {
        var identity = DocumentIdentity(Guid.NewGuid());

        var act = () => SearchCriteria.Create(identity, null!);

        act.Should().Throw<ArgumentNullException>();
    }

    [Fact]
    public void roots_with_same_criteria_are_equal_regardless_of_order()
    {
        var identity = DocumentIdentity(Guid.NewGuid());
        var state = LifecycleStateCriterion.Create(["Completed"]).Value!;

        var first = SearchCriteria.Create(identity, state);
        var second = SearchCriteria.Create(state, identity);

        first.Should().Be(second);
        first.GetHashCode().Should().Be(second.GetHashCode());
    }
}
