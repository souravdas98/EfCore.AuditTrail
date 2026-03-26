namespace EfCore.AuditTrail.Abstractions;

/// <summary>
/// Represents the current user making the database change.
/// </summary>
public record AuditUser(string Id, string Name);

/// <summary>
/// Abstraction for resolving the current user in any context (web, background job, CLI, etc.).
/// Implement this interface to provide custom user resolution logic.
/// </summary>
public interface ICurrentUserProvider
{
    /// <summary>
    /// Returns the current user, or null if no user is available.
    /// </summary>
    AuditUser? GetCurrentUser();
}
