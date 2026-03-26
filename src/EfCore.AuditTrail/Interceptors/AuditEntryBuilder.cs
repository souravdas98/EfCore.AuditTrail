using System.Reflection;
using System.Text.Json;
using EfCore.AuditTrail.Abstractions;
using EfCore.AuditTrail.Attributes;
using EfCore.AuditTrail.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using Microsoft.EntityFrameworkCore.Metadata;

namespace EfCore.AuditTrail.Interceptors;

/// <summary>
/// Internal builder that captures old/new values for an entity change.
/// Handles snapshots before save, then resolves temporary PKs after save.
/// </summary>
internal sealed class AuditEntryBuilder
{
    private readonly EntityEntry _entry;
    private readonly Dictionary<string, object?> _oldValues = new();
    private readonly Dictionary<string, object?> _newValues = new();
    private readonly List<string> _changed = new();
    private readonly ICurrentUserProvider _user;
    private readonly List<PropertyEntry> _tempPkProps = new();

    public AuditEntryBuilder(EntityEntry entry, ICurrentUserProvider user)
    {
        _entry = entry ?? throw new ArgumentNullException(nameof(entry));
        _user = user ?? throw new ArgumentNullException(nameof(user));

        // Snapshot property values based on entity state
        foreach (var prop in entry.Properties)
        {
            // Skip properties marked with [AuditIgnore]
            var clrProp = entry.Entity.GetType().GetProperty(prop.Metadata.Name);
            if (clrProp?.GetCustomAttribute<AuditIgnoreAttribute>() != null)
                continue;

            // Store temporary PKs for later resolution (after insert)
            if (prop.IsTemporary)
            {
                _tempPkProps.Add(prop);
                continue;
            }

            var propName = prop.Metadata.Name;

            switch (entry.State)
            {
                case EntityState.Deleted:
                    _oldValues[propName] = prop.OriginalValue;
                    break;

                case EntityState.Added:
                    _newValues[propName] = prop.CurrentValue;
                    break;

                case EntityState.Modified:
                    _oldValues[propName] = prop.OriginalValue;
                    _newValues[propName] = prop.CurrentValue;
                    if (prop.IsModified)
                        _changed.Add(propName);
                    break;
            }
        }
    }

    /// <summary>
    /// Builds the final AuditEntry after save (resolves temporary PK values).
    /// </summary>
    public AuditEntry Build()
    {
        // Resolve server-generated PKs
        foreach (var prop in _tempPkProps)
        {
            _newValues[prop.Metadata.Name] = prop.CurrentValue;
        }

        var user = _user.GetCurrentUser();
        var tableName = _entry.Metadata.GetTableName() ?? _entry.Metadata.Name;

        return new AuditEntry
        {
            TableName = tableName,
            PrimaryKey = GetPrimaryKeyJson(),
            Operation = _entry.State switch
            {
                EntityState.Added => AuditOperation.Insert,
                EntityState.Deleted => AuditOperation.Delete,
                _ => AuditOperation.Update,
            },
            OldValues = _oldValues.Any() ? SerializeJson(_oldValues) : null,
            NewValues = _newValues.Any() ? SerializeJson(_newValues) : null,
            ChangedColumns = _changed.Any() ? SerializeJson(_changed) : null,
            UserId = user?.Id,
            UserName = user?.Name,
        };
    }

    /// <summary>
    /// Gets the primary key as a JSON string.
    /// </summary>
    private string GetPrimaryKeyJson()
    {
        var pkMetadata = _entry.Metadata.FindPrimaryKey();
        if (pkMetadata is null)
            return "{}";

        var pkValues = pkMetadata.Properties.ToDictionary(
            p => p.Name,
            p => _entry.Property(p.Name).CurrentValue
        );

        return SerializeJson(pkValues);
    }

    /// <summary>
    /// Serializes an object to JSON using System.Text.Json.
    /// </summary>
    private static string SerializeJson(object obj)
    {
        try
        {
            return JsonSerializer.Serialize(obj);
        }
        catch
        {
            return "{}";
        }
    }
}
