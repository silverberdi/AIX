using AIX.Governance.Domain;

namespace AIX.Governance.Application;

/// <summary>
/// Pure, stateless default for the audit-recorder seam: accepts audit evidence and completes without I/O.
/// Does not persist, publish, enqueue, dispatch, mutate, or retain events.
/// </summary>
public sealed class NoOpGovernanceAuditEventRecorder : IGovernanceAuditEventRecorder
{
    /// <inheritdoc />
    public void Record(GovernanceAuditEvent auditEvent)
    {
        ArgumentNullException.ThrowIfNull(auditEvent);
    }
}
