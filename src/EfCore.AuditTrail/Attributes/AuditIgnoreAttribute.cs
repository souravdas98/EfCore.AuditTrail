namespace EfCore.AuditTrail.Attributes;

/// <summary>
/// Marks a property to be excluded from audit logging.
/// Use this for sensitive data or high-cardinality properties you don't want to track.
/// </summary>
[AttributeUsage(AttributeTargets.Property)]
public sealed class AuditIgnoreAttribute : Attribute { }
