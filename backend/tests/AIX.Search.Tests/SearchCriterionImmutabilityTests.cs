using AIX.Search.Domain;
using FluentAssertions;

namespace AIX.Search.Tests;

public class SearchCriterionImmutabilityTests
{
    [Fact]
    public void document_identity_criterion_is_isolated_from_caller_collection()
    {
        var ids = new List<Guid> { Guid.NewGuid() };

        var criterion = DocumentIdentityCriterion.Create(ids).Value!;
        ids.Add(Guid.NewGuid());

        criterion.DocumentIds.Should().ContainSingle();
    }

    [Fact]
    public void lifecycle_state_criterion_is_isolated_from_caller_collection()
    {
        var states = new List<string> { "Completed" };

        var criterion = LifecycleStateCriterion.Create(states).Value!;
        states.Add("Archived");

        criterion.States.Should().ContainSingle().Which.Should().Be("Completed");
    }

    [Fact]
    public void search_criteria_root_is_isolated_from_caller_collection()
    {
        var identity = DocumentIdentityCriterion.Create([Guid.NewGuid()]).Value!;
        var criteria = new List<ISearchCriterion> { identity };

        var root = SearchCriteria.Create(criteria);
        criteria.Add(LifecycleStateCriterion.Create(["Completed"]).Value!);

        root.Criteria.Should().ContainSingle();
    }

    [Fact]
    public void document_identity_exposed_collection_cannot_be_mutated_via_cast()
    {
        var criterion = DocumentIdentityCriterion.Create([Guid.NewGuid()]).Value!;

        var castIds = criterion.DocumentIds as IList<Guid>;
        castIds.Should().NotBeNull();
        var mutate = () => castIds!.Add(Guid.NewGuid());

        mutate.Should().Throw<NotSupportedException>();
        criterion.DocumentIds.Should().ContainSingle();
    }

    [Fact]
    public void search_criteria_exposed_collection_cannot_be_mutated_via_cast()
    {
        var identity = DocumentIdentityCriterion.Create([Guid.NewGuid()]).Value!;
        var root = SearchCriteria.Create(identity);

        var castCriteria = root.Criteria as IList<ISearchCriterion>;
        castCriteria.Should().NotBeNull();
        var mutate = () => castCriteria!.Add(identity);

        mutate.Should().Throw<NotSupportedException>();
        root.Criteria.Should().ContainSingle();
    }
}
