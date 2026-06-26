using AIX.SharedKernel.Primitives;

namespace AIX.Search.Domain;

/// <summary>
/// Domain error catalog for malformed saved-search input. Errors describe structural well-formedness
/// failures only (name/description); they never reflect matching results, existence checks, or criteria
/// evaluation. Owned by slice-025; it does not extend <see cref="SearchCriteriaErrors"/> or
/// <see cref="SearchProjectionErrors"/>.
/// </summary>
public static class SavedSearchErrors
{
    public static readonly Error NameRequired =
        new("Search.SavedSearch.Name.Required", "Saved search name is required.");

    public static readonly Error NameTooLong =
        new("Search.SavedSearch.Name.TooLong", "Saved search name exceeds the maximum allowed length.");

    public static readonly Error DescriptionTooLong =
        new("Search.SavedSearch.Description.TooLong", "Saved search description exceeds the maximum allowed length.");
}
