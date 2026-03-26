namespace EfCore.AuditTrail.Models;

/// <summary>
/// Represents a single audit log entry recording a database change.
/// </summary>
public class AuditEntry
{
    /// <summary>
    /// Unique identifier for this audit log entry.
    /// </summary>
    public Guid Id { get; set; } = Guid.NewGuid();

    /// <summary>
    /// Name of the table where the change occurred.
    /// </summary>
    public string TableName { get; set; } = default!;

    /// <summary>
    /// JSON-serialized primary key of the affected entity.
    /// Example: {"Id":"abc-123"}
    /// </summary>
    public string? PrimaryKey { get; set; }

    /// <summary>
    /// Type of operation: Insert, Update, or Delete.
    /// </summary>
    public AuditOperation Operation { get; set; }

    /// <summary>
    /// JSON snapshot of entity property values before the change.
    /// Null for inserts.
    /// </summary>
    public string? OldValues { get; set; }

    /// <summary>
    /// JSON snapshot of entity property values after the change.
    /// Null for deletes.
    /// </summary>
    public string? NewValues { get; set; }

    /// <summary>
    /// JSON array of property names that were changed.
    /// Null for inserts and deletes.
    /// </summary>
    public string? ChangedColumns { get; set; }

    /// <summary>
    /// User ID of the person who made the change.
    /// </summary>
    public string? UserId { get; set; }

    /// <summary>
    /// User name of the person who made the change.
    /// </summary>
    public string? UserName { get; set; }

    /// <summary>
    /// Tenant ID for multi-tenant applications.
    /// </summary>
    public string? TenantId { get; set; }

    /// <summary>
    /// Client IP address from which the change was made.
    /// </summary>
    public string? IpAddress { get; set; }

    /// <summary>
    /// UTC timestamp when the change occurred.
    /// </summary>
    public DateTime Timestamp { get; set; } = DateTime.UtcNow;
}
