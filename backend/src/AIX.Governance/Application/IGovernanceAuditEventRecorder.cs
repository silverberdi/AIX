using AIX.Governance.Domain;

namespace AIX.Governance.Application;

/// <summary>
/// Application-layer seam for accepting governance audit evidence for future recording. Expresses
/// recording intent only — no persistence, publish, enqueue, dispatch, or bus semantics.
/// </summary>
public interface IGovernanceAuditEventRecorder
{
    /// <summary>
    /// Records <paramref name="auditEvent"/> as governance audit evidence. A genuinely null
    /// <paramref name="auditEvent"/> is a programming error.
    /// </summary>
    void Record(GovernanceAuditEvent auditEvent);
}
