namespace EfCore.AuditTrail.Models;

/// <summary>
/// Represents the type of database operation that was audited.
/// </summary>
public enum AuditOperation
{
    /// <summary>
    /// A new entity was inserted.
    /// </summary>
    Insert = 0,

    /// <summary>
    /// An existing entity was modified.
    /// </summary>
    Update = 1,

    /// <summary>
    /// An entity was deleted.
    /// </summary>
    Delete = 2,
}
