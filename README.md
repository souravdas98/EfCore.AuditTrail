# EfCore.AuditTrail

[![NuGet](https://img.shields.io/nuget/v/EfCore.AuditTrail.svg)](https://www.nuget.org/packages/EfCore.AuditTrail)
[![License](https://img.shields.io/badge/license-MIT-blue.svg)](LICENSE)
[![Build](https://github.com/you/EfCore.AuditTrail/workflows/CI%20%2F%20Publish/badge.svg)](https://github.com/you/EfCore.AuditTrail/actions)

Zero-config audit trails for EF Core. Automatically stamps every entity write with **who did it**, **when**, and **what changed**.

## The Problem

You've written this code in every project:
- Manual `CreatedAt`, `UpdatedAt` timestamp logic
- Current user resolution from HttpContext
- SaveChanges overrides for audit logging
- Serialization of old/new values to a log table

## The Solution

One line. Never write it again.

```csharp
builder.Services.AddAuditTrail();
```

## Install

```bash
dotnet add package EfCore.AuditTrail
```

## Quick Start

### 1. Register the service

```csharp
var builder = WebApplicationBuilder.CreateBuilder(args);

builder.Services.AddAuditTrail();
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(conn).AddAuditTrail()
);

var app = builder.Build();
```

### 2. Add audit fields to your entities

No base class required. Just declare the properties by convention:

```csharp
public class Product
{
    public Guid Id { get; set; }
    public string Name { get; set; }
    public decimal Price { get; set; }

    // These are automatically stamped by the interceptor
    public DateTime CreatedAt { get; set; }
    public string? CreatedBy { get; set; }
    public DateTime UpdatedAt { get; set; }
    public string? UpdatedBy { get; set; }
}
```

### 3. Done

Every insert, update, or delete is now:
- Automatically timestamped
- User-attributed (resolved from HttpContext claims)
- Logged with full before/after snapshots in `AuditLogs` table

```csharp
var product = new Product { Name = "Widget", Price = 9.99m };
await db.Products.AddAsync(product);
await db.SaveChangesAsync();

// Audit log automatically created:
// {
//   "Id": "abc-123",
//   "TableName": "Products",
//   "Operation": "Insert", 
//   "NewValues": {"Name":"Widget","Price":9.99},
//   "OldValues": null,
//   "UserId": "user-456",
//   "UserName": "John Doe",
//   "Timestamp": "2026-03-26T10:30:00Z"
// }
```

## Querying Audit Logs

```csharp
// All changes to Products
var logs = await db.AuditLogs()
    .ForTable<Product>()
    .OrderByNewest()
    .ToListAsync();

// Changes by a specific user
var userChanges = await db.AuditLogs()
    .ByUser("user-456")
    .InRange(start, end)
    .ToListAsync();

// Only update operations
var updates = await db.AuditLogs()
    .WithOperation(AuditOperation.Update)
    .ToListAsync();
```

## Features

✅ **Zero Configuration** — No base classes, no interfaces, no overrides  
✅ **Convention-based** — Just declare `CreatedAt`, `UpdatedAt`, `CreatedBy`, `UpdatedBy`  
✅ **Full Change History** — Old values, new values, changed columns, timestamps  
✅ **User Attribution** — Automatically resolves current user from HttpContext  
✅ **Multi-tenant Support** — Include `TenantId` property for automatic isolation  
✅ **Soft Delete Support** — Use `[SoftDelete]` attribute for logical deletes  
✅ **Queryable Audit Logs** — LINQ-friendly helpers for filtering and sorting  
✅ **Multi-framework** — Targets .NET 6, 7, 8, 9  

## Options

```csharp
builder.Services.AddAuditTrail(options =>
{
    options.SystemUserName = "system";        // Default user when none authenticated
    options.EnableSoftDelete = true;           // Support [SoftDelete] attribute
    options.StoreIpAddress = false;            // Store client IP in audit logs
    options.AuditTableName = "AuditLogs";      // Custom table name
});
```

## Custom User Provider

For non-web contexts (background jobs, CLI), implement `ICurrentUserProvider`:

```csharp
public class CustomUserProvider : ICurrentUserProvider
{
    public AuditUser? GetCurrentUser()
    {
        // Resolve from your own source
        return new AuditUser("job-service", "Background Job");
    }
}

builder.Services.AddScoped<ICurrentUserProvider, CustomUserProvider>();
```

## Skip Properties

Exclude sensitive or high-cardinality properties:

```csharp
public class User
{
    public Guid Id { get; set; }
    public string Email { get; set; }
    
    [AuditIgnore]
    public string PasswordHash { get; set; }  // Not logged
}
```

## Soft Delete

Mark entities for logical (soft) deletes:

```csharp
[SoftDelete]
public class Document
{
    public Guid Id { get; set; }
    public string Title { get; set; }
    public DateTime DeletedAt { get; set; }
    public string? DeletedBy { get; set; }
}

// Deletes are logged, entity not physically removed
var doc = await db.Documents.FindAsync(id);
db.Documents.Remove(doc);
await db.SaveChangesAsync();  // Soft-deleted, tracked in audit log
```

## Supported Databases

- ✅ SQL Server (2016+)
- ✅ PostgreSQL (10+)
- ✅ MySQL (5.7+)
- ✅ SQLite (3.0+)

## How It Works

EfCore.AuditTrail uses EF Core's `SaveChangesInterceptor`:

1. **Before SaveChanges** — Snapshots all pending changes (old/new values)
2. **Stamp Audit Fields** — Sets CreatedAt/UpdatedAt/By by convention
3. **After SaveChanges** — Writes `AuditEntry` rows to `AuditLogs` table (now with PKs for inserts)

No reflection on every query, no runtime proxies—just interception at the save boundary.

## Testing

```bash
dotnet test
```

The test suite includes:
- Insert/Update/Delete audit logging
- Timestamp convention stamping
- User provider integration
- Property snapshotting
- Query extension helpers

## Contributing

We welcome contributions! 

1. Fork the repo
2. Create a feature branch (`git checkout -b feature/my-feature`)
3. Commit your changes (`git commit -am 'Add my feature'`)
4. Push to the branch (`git push origin feature/my-feature`)
5. Open a Pull Request

## License

EfCore.AuditTrail is licensed under the MIT License. See [LICENSE](LICENSE) for details.

## Support

- 📖 [Documentation](https://github.com/you/EfCore.AuditTrail/wiki)
- 🐛 [Report Issues](https://github.com/you/EfCore.AuditTrail/issues)
- 💬 [Discussions](https://github.com/you/EfCore.AuditTrail/discussions)

---

**Built with ❤️ by [Sourav Pal](https://github.com/you)**
