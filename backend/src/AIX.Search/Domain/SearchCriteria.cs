namespace AIX.Search.Domain;

/// <summary>
/// Immutable criteria root: a simple composition of already-valid per-facet criteria interpreted as an
/// implicit conjunction (logical AND) of the supplied filters. Equivalent criteria are deduplicated.
/// An empty composition is the well-defined unconstrained ("match all discoverable documents") intent.
/// The root performs no execution, matching, scoring, ranking, or persistence and does not re-aggregate
/// child-criterion validation; each child is validated at its own factory before composition.
/// </summary>
public sealed class SearchCriteria : IEquatable<SearchCriteria>
{
    /// <summary>The deduplicated, order-preserving set of composed criteria (AND semantics).</summary>
    public IReadOnlyList<ISearchCriterion> Criteria { get; }

    /// <summary>True when no filters are present (the unconstrained criteria set).</summary>
    public bool IsUnconstrained => Criteria.Count == 0;

    /// <summary>The well-defined empty / unconstrained criteria set.</summary>
    public static SearchCriteria Empty { get; } = new(new List<ISearchCriterion>().AsReadOnly());

    private SearchCriteria(IReadOnlyList<ISearchCriterion> criteria) => Criteria = criteria;

    public static SearchCriteria Create(IEnumerable<ISearchCriterion> criteria)
    {
        ArgumentNullException.ThrowIfNull(criteria);

        var deduplicated = new List<ISearchCriterion>();
        foreach (var criterion in criteria)
        {
            ArgumentNullException.ThrowIfNull(criterion);

            if (!deduplicated.Contains(criterion))
            {
                deduplicated.Add(criterion);
            }
        }

        return new SearchCriteria(deduplicated.AsReadOnly());
    }

    public static SearchCriteria Create(params ISearchCriterion[] criteria) =>
        Create((IEnumerable<ISearchCriterion>)criteria);

    public bool Equals(SearchCriteria? other) =>
        other is not null && new HashSet<ISearchCriterion>(Criteria).SetEquals(other.Criteria);

    public override bool Equals(object? obj) => Equals(obj as SearchCriteria);

    public override int GetHashCode()
    {
        var hash = 0;
        foreach (var criterion in Criteria)
        {
            hash ^= criterion.GetHashCode();
        }

        return hash;
    }
}
