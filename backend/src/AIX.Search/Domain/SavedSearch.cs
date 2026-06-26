using AIX.SharedKernel.Primitives;

namespace AIX.Search.Domain;

/// <summary>
/// Aggregate root capturing a reusable, named search definition built on the slice-023
/// <see cref="SearchCriteria"/> model. It holds validated intent only — it performs no persistence, I/O,
/// query execution, matching, scoring, ranking, indexing, or authorization, carries no
/// timestamps/clock/domain events, and models no ownership/tenant/permission data. The contained
/// criteria are reused by composition and are never re-modeled or extended here.
/// </summary>
public sealed class SavedSearch : Entity<SavedSearchId>
{
    /// <summary>Maximum allowed length of the saved-search name.</summary>
    public const int MaxNameLength = 200;

    /// <summary>Maximum allowed length of the optional saved-search description.</summary>
    public const int MaxDescriptionLength = 1000;

    /// <summary>The required, trimmed, bounded human-readable name.</summary>
    public string Name { get; private set; }

    /// <summary>The optional, trimmed, bounded description (whitespace-only is normalized to null).</summary>
    public string? Description { get; private set; }

    /// <summary>The contained slice-023 criteria definition (composition; may be unconstrained).</summary>
    public SearchCriteria Criteria { get; private set; }

    private SavedSearch(SavedSearchId id, string name, string? description, SearchCriteria criteria)
    {
        Id = id;
        Name = name;
        Description = description;
        Criteria = criteria;
    }

    public static Result<SavedSearch> Create(string name, string? description, SearchCriteria criteria)
    {
        ArgumentNullException.ThrowIfNull(criteria);

        var nameResult = NormalizeName(name);
        if (!nameResult.IsSuccess)
        {
            return Result<SavedSearch>.Failure(nameResult.Error!.Value);
        }

        var descriptionResult = NormalizeDescription(description);
        if (!descriptionResult.IsSuccess)
        {
            return Result<SavedSearch>.Failure(descriptionResult.Error!.Value);
        }

        var savedSearch = new SavedSearch(
            SavedSearchId.New(),
            nameResult.Value!,
            descriptionResult.Value,
            criteria);

        return Result<SavedSearch>.Success(savedSearch);
    }

    public Result Rename(string newName)
    {
        var nameResult = NormalizeName(newName);
        if (!nameResult.IsSuccess)
        {
            return Result.Failure(nameResult.Error!.Value);
        }

        Name = nameResult.Value!;
        return Result.Success();
    }

    public Result Revise(SearchCriteria newCriteria)
    {
        ArgumentNullException.ThrowIfNull(newCriteria);

        Criteria = newCriteria;
        return Result.Success();
    }

    public Result Describe(string? newDescription)
    {
        var descriptionResult = NormalizeDescription(newDescription);
        if (!descriptionResult.IsSuccess)
        {
            return Result.Failure(descriptionResult.Error!.Value);
        }

        Description = descriptionResult.Value;
        return Result.Success();
    }

    private static Result<string> NormalizeName(string name)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            return Result<string>.Failure(SavedSearchErrors.NameRequired);
        }

        var trimmed = name.Trim();
        if (trimmed.Length > MaxNameLength)
        {
            return Result<string>.Failure(SavedSearchErrors.NameTooLong);
        }

        return Result<string>.Success(trimmed);
    }

    private static Result<string?> NormalizeDescription(string? description)
    {
        if (string.IsNullOrWhiteSpace(description))
        {
            return Result<string?>.Success(null);
        }

        var trimmed = description.Trim();
        if (trimmed.Length > MaxDescriptionLength)
        {
            return Result<string?>.Failure(SavedSearchErrors.DescriptionTooLong);
        }

        return Result<string?>.Success(trimmed);
    }
}
