namespace AIX.Governance.Domain;

/// <summary>
/// Declarative target storage tier for retention policy definitions. Represents intent only — no tier movement.
/// </summary>
public enum StorageTierIntent
{
    Hot,
    Cool,
    Cold,
    Archive
}
