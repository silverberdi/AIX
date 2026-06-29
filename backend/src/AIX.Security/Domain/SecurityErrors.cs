using AIX.SharedKernel.Primitives;

namespace AIX.Security.Domain;

/// <summary>
/// Domain error catalog for malformed security-principal input. Errors describe structural
/// well-formedness failures only (identity, principal type); they never reflect authentication,
/// existence checks, or authorization results. Owned by slice-027; it does not extend any other
/// context's <c>*Errors</c> catalog.
/// </summary>
public static class SecurityErrors
{
    public static readonly Error PrincipalIdRequired =
        new("Security.Principal.Id.Required", "Security principal identity is required.");

    public static readonly Error PrincipalTypeUnknown =
        new("Security.Principal.Type.Unknown", "Security principal type is not a defined value.");
}
