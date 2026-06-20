using AIX.SharedKernel.Primitives;

namespace AIX.Search.Domain;

/// <summary>
/// Filters discoverable documents by membership in a set of lifecycle state values (e.g. <c>Completed</c>).
/// Shape-compatible with <c>SearchDocument.State</c> using contract-level primitives.
/// </summary>
public sealed class LifecycleStateCriterion : ISearchCriterion, IEquatable<LifecycleStateCriterion>
{
    /// <summary>The distinct, non-empty lifecycle state values this criterion constrains to.</summary>
    public IReadOnlyList<string> States { get; }

    private LifecycleStateCriterion(IReadOnlyList<string> states) => States = states;

    public static Result<LifecycleStateCriterion> Create(IEnumerable<string> states)
    {
        if (states is null)
        {
            return Result<LifecycleStateCriterion>.Failure(SearchCriteriaErrors.LifecycleStatesRequired);
        }

        var materialized = states.ToList();

        if (materialized.Count == 0)
        {
            return Result<LifecycleStateCriterion>.Failure(SearchCriteriaErrors.LifecycleStatesRequired);
        }

        if (materialized.Any(string.IsNullOrWhiteSpace))
        {
            return Result<LifecycleStateCriterion>.Failure(SearchCriteriaErrors.LifecycleStateEmpty);
        }

        var distinct = materialized.Distinct(StringComparer.Ordinal).ToList();

        return Result<LifecycleStateCriterion>.Success(new LifecycleStateCriterion(distinct.AsReadOnly()));
    }

    public bool Equals(LifecycleStateCriterion? other) =>
        other is not null && new HashSet<string>(States, StringComparer.Ordinal).SetEquals(other.States);

    public override bool Equals(object? obj) => Equals(obj as LifecycleStateCriterion);

    public override int GetHashCode()
    {
        var hash = 0;
        foreach (var state in States)
        {
            hash ^= StringComparer.Ordinal.GetHashCode(state);
        }

        return hash;
    }
}
