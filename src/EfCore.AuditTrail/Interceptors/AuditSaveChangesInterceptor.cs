using EfCore.AuditTrail.Abstractions;
using EfCore.AuditTrail.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using Microsoft.EntityFrameworkCore.Diagnostics;

namespace EfCore.AuditTrail.Interceptors;

/// <summary>
/// Interceptor that automatically audits all entity changes in EF Core.
/// Stamps CreatedAt/UpdatedAt/CreatedBy/UpdatedBy by convention,
/// and logs detailed changes to an AuditLogs table.
/// </summary>
public sealed class AuditSaveChangesInterceptor : SaveChangesInterceptor
{
    private readonly ICurrentUserProvider _userProvider;
    private List<AuditEntryBuilder> _pendingAuditEntries = null!;

    /// <summary>
    /// Initializes a new instance of the <see cref="AuditSaveChangesInterceptor"/> class.
    /// </summary>
    /// <param name="userProvider">The provider for resolving the current user.</param>
    public AuditSaveChangesInterceptor(ICurrentUserProvider userProvider)
    {
        _userProvider = userProvider ?? throw new ArgumentNullException(nameof(userProvider));
    }

    /// <summary>
    /// Called before SaveChangesAsync - captures snapshots of pending changes
    /// and stamps audit fields (CreatedAt, UpdatedAt, etc.) by convention.
    /// </summary>
    public override ValueTask<InterceptionResult<int>> SavingChangesAsync(
        DbContextEventData eventData,
        InterceptionResult<int> result,
        CancellationToken cancellationToken = default
    )
    {
        if (eventData.Context is null)
            return base.SavingChangesAsync(eventData, result, cancellationToken);

        // Detect all pending changes
        eventData.Context.ChangeTracker.DetectChanges();

        _pendingAuditEntries = eventData
            .Context.ChangeTracker.Entries()
            .Where(e => e.State is EntityState.Added or EntityState.Modified or EntityState.Deleted)
            .Select(e => new AuditEntryBuilder(e, _userProvider))
            .ToList();

        // Stamp audit fields by convention
        StampAuditFields(eventData.Context.ChangeTracker.Entries());

        return base.SavingChangesAsync(eventData, result, cancellationToken);
    }

    /// <summary>
    /// Called after SaveChangesAsync - writes audit entries to the AuditLogs table
    /// (now with server-generated PKs for inserts).
    /// </summary>
    public override async ValueTask<int> SavedChangesAsync(
        SaveChangesCompletedEventData eventData,
        int result,
        CancellationToken cancellationToken = default
    )
    {
        if (eventData.Context is null || !_pendingAuditEntries.Any())
            return await base.SavedChangesAsync(eventData, result, cancellationToken);

        try
        {
            var auditEntries = _pendingAuditEntries.Select(builder => builder.Build()).ToList();

            if (auditEntries.Any())
            {
                eventData.Context.Set<AuditEntry>().AddRange(auditEntries);
                await eventData.Context.SaveChangesAsync(cancellationToken);
            }
        }
        finally
        {
            _pendingAuditEntries.Clear();
        }

        return await base.SavedChangesAsync(eventData, result, cancellationToken);
    }

    /// <summary>
    /// Sets audit timestamp and user fields by convention (CreatedAt, UpdatedAt, CreatedBy, UpdatedBy).
    /// </summary>
    private void StampAuditFields(IEnumerable<EntityEntry> entries)
    {
        var utcNow = DateTime.UtcNow;
        var currentUser = _userProvider.GetCurrentUser();

        foreach (var entry in entries)
        {
            // Always update UpdatedAt and UpdatedBy for Added and Modified
            if (entry.State is EntityState.Added or EntityState.Modified)
            {
                SetPropertyIfExists(entry, "UpdatedAt", utcNow);
                SetPropertyIfExists(entry, "UpdatedBy", currentUser?.Id);
            }

            // Only set CreatedAt and CreatedBy for new entities
            if (entry.State == EntityState.Added)
            {
                SetPropertyIfExists(entry, "CreatedAt", utcNow);
                SetPropertyIfExists(entry, "CreatedBy", currentUser?.Id);
            }
        }
    }

    /// <summary>
    /// Sets a property value if it exists on the entity.
    /// </summary>
    private static void SetPropertyIfExists(EntityEntry entry, string propertyName, object? value)
    {
        var property = entry.Properties.FirstOrDefault(p => p.Metadata.Name == propertyName);
        if (property is not null && value is not null)
        {
            property.CurrentValue = value;
        }
    }
}
