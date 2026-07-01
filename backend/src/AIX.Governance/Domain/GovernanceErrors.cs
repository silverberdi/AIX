using AIX.SharedKernel.Primitives;

namespace AIX.Governance.Domain;

/// <summary>
/// Domain error catalog for malformed governance policy input. Errors describe structural well-formedness
/// failures only; they never reflect existence checks, uniqueness, lifecycle transitions, or policy evaluation.
/// Owned by the <c>AIX.Governance</c> bounded context; it does not extend any other context's <c>*Errors</c> catalog.
/// </summary>
public static class GovernanceErrors
{
    public static readonly Error PolicyIdRequired =
        new("Governance.Policy.Id.Required", "Governance policy identity is required.");

    public static readonly Error PolicyCodeRequired =
        new("Governance.Policy.Code.Required", "Governance policy code is required.");

    public static readonly Error PolicyNameRequired =
        new("Governance.Policy.Name.Required", "Governance policy name is required.");

    public static readonly Error PolicyTypeUnknown =
        new("Governance.Policy.Type.Unknown", "Governance policy type is not a defined value.");

    public static readonly Error PolicyStateUnknown =
        new("Governance.Policy.State.Unknown", "Governance policy lifecycle state is not a defined value.");
}
