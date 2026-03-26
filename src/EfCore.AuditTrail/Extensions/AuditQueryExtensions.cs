using EfCore.AuditTrail.Models;
using Microsoft.EntityFrameworkCore;

namespace EfCore.AuditTrail.Extensions;

/// <summary>
/// Extension methods for querying audit logs.
/// </summary>
public static class AuditQueryExtensions
{
    /// <summary>
    /// Returns a queryable collection of audit log entries.
    /// </summary>
    /// <param name="context">The DbContext instance.</param>
    /// <returns>IQueryable&lt;AuditEntry&gt; for filtering and pagination.</returns>
    public static IQueryable<AuditEntry> AuditLogs(this DbContext context)
    {
        ArgumentNullException.ThrowIfNull(context);
        return context.Set<AuditEntry>();
    }

    /// <summary>
    /// Filters audit logs to a specific table.
    /// </summary>
    /// <param name="query">The audit log query.</param>
    /// <param name="tableName">The table name to filter by.</param>
    /// <returns>Filtered queryable collection.</returns>
    public static IQueryable<AuditEntry> ForTable(
        this IQueryable<AuditEntry> query,
        string tableName
    )
    {
        ArgumentNullException.ThrowIfNull(query);
        ArgumentNullException.ThrowIfNull(tableName);
        return query.Where(a => a.TableName == tableName);
    }

    /// <summary>
    /// Filters audit logs to a specific entity type using its table name convention.
    /// </summary>
    /// <typeparam name="T">The entity type.</typeparam>
    /// <param name="query">The audit log query.</param>
    /// <returns>Filtered queryable collection.</returns>
    public static IQueryable<AuditEntry> ForTable<T>(this IQueryable<AuditEntry> query)
        where T : class
    {
        ArgumentNullException.ThrowIfNull(query);

        // Get the table name from the entity type
        // This assumes the DbContext has a Set<T>() method, but we don't have direct access
        // So we use convention: plural of the class name or the actual table name
        var tableName = typeof(T).Name;

        return query.Where(a => a.TableName == tableName);
    }

    /// <summary>
    /// Filters audit logs to a specific operation type.
    /// </summary>
    /// <param name="query">The audit log query.</param>
    /// <param name="operation">The operation type to filter by.</param>
    /// <returns>Filtered queryable collection.</returns>
    public static IQueryable<AuditEntry> WithOperation(
        this IQueryable<AuditEntry> query,
        AuditOperation operation
    )
    {
        ArgumentNullException.ThrowIfNull(query);
        return query.Where(a => a.Operation == operation);
    }

    /// <summary>
    /// Filters audit logs to a specific user.
    /// </summary>
    /// <param name="query">The audit log query.</param>
    /// <param name="userId">The user ID to filter by.</param>
    /// <returns>Filtered queryable collection.</returns>
    public static IQueryable<AuditEntry> ByUser(this IQueryable<AuditEntry> query, string userId)
    {
        ArgumentNullException.ThrowIfNull(query);
        ArgumentNullException.ThrowIfNull(userId);
        return query.Where(a => a.UserId == userId);
    }

    /// <summary>
    /// Filters audit logs to a specific date range.
    /// </summary>
    /// <param name="query">The audit log query.</param>
    /// <param name="from">Start date (inclusive).</param>
    /// <param name="to">End date (inclusive).</param>
    /// <returns>Filtered queryable collection.</returns>
    public static IQueryable<AuditEntry> InRange(
        this IQueryable<AuditEntry> query,
        DateTime from,
        DateTime to
    )
    {
        ArgumentNullException.ThrowIfNull(query);
        return query.Where(a => a.Timestamp >= from && a.Timestamp <= to);
    }

    /// <summary>
    /// Orders audit logs by timestamp in descending order (newest first).
    /// </summary>
    /// <param name="query">The audit log query.</param>
    /// <returns>Ordered queryable collection.</returns>
    public static IQueryable<AuditEntry> OrderByNewest(this IQueryable<AuditEntry> query)
    {
        ArgumentNullException.ThrowIfNull(query);
        return query.OrderByDescending(a => a.Timestamp);
    }

    /// <summary>
    /// Orders audit logs by timestamp in ascending order (oldest first).
    /// </summary>
    /// <param name="query">The audit log query.</param>
    /// <returns>Ordered queryable collection.</returns>
    public static IQueryable<AuditEntry> OrderByOldest(this IQueryable<AuditEntry> query)
    {
        ArgumentNullException.ThrowIfNull(query);
        return query.OrderBy(a => a.Timestamp);
    }
}
