namespace EfCore.AuditTrail.Attributes;

/// <summary>
/// Marks an entity for soft-delete support.
/// When applied, the interceptor will set a deletion timestamp instead of physically deleting the entity.
/// </summary>
[AttributeUsage(AttributeTargets.Class)]
public sealed class SoftDeleteAttribute : Attribute
{
    /// <summary>
    /// Name of the property that stores the deletion timestamp.
    /// Defaults to "DeletedAt".
    /// </summary>
    public string DeletedAtProperty { get; set; } = "DeletedAt";

    /// <summary>
    /// Name of the property that stores who deleted the entity.
    /// Defaults to "DeletedBy".
    /// </summary>
    public string DeletedByProperty { get; set; } = "DeletedBy";
}
