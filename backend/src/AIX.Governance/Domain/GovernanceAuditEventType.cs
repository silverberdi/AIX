namespace AIX.Governance.Domain;

/// <summary>
/// Closed governance-scoped vocabulary for audit event evidence types.
/// </summary>
public enum GovernanceAuditEventType
{
    PolicyCreated = 0,
    PolicyStateChanged = 1,
    RetentionDefinitionCreated = 2,
    GovernanceScopeBindingCreated = 3
}
