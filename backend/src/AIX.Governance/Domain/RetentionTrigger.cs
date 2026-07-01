namespace AIX.Governance.Domain;

/// <summary>
/// Document-agnostic lifecycle anchor describing when a retention period starts.
/// </summary>
public enum RetentionTrigger
{
    Creation,
    Completion,
    LastModification
}
