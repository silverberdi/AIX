namespace AIX.Search.Domain;

/// <summary>
/// Marker for a single, already-valid structured search criterion (one discoverable facet).
/// Criteria are pure, immutable domain value objects with value-based equality so that the
/// <see cref="SearchCriteria"/> root can compose and deduplicate them. They express query intent
/// only; they do not execute, match, score, rank, or persist anything.
/// </summary>
public interface ISearchCriterion;
