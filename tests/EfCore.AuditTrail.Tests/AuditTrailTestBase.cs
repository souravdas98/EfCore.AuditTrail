using Microsoft.EntityFrameworkCore;
using EfCore.AuditTrail.Models;
using EfCore.AuditTrail.Interceptors;
using EfCore.AuditTrail.Abstractions;

namespace EfCore.AuditTrail.Tests;

/// <summary>
/// Base class for audit trail tests providing test database setup.
/// </summary>
public abstract class AuditTrailTestBase : IAsyncLifetime
{
    protected DbContext DbContext { get; private set; } = null!;

    public virtual async Task InitializeAsync()
    {
        var options = new DbContextOptionsBuilder<TestDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .AddInterceptors(new AuditSaveChangesInterceptor(new TestUserProvider()))
            .Options;

        DbContext = new TestDbContext(options);
        await DbContext.Database.EnsureCreatedAsync();
    }

    public virtual async Task DisposeAsync()
    {
        await DbContext.DisposeAsync();
    }
}

/// <summary>
/// Test user provider that returns a fixed test user.
/// </summary>
internal sealed class TestUserProvider : ICurrentUserProvider
{
    public AuditUser? GetCurrentUser() =>
        new AuditUser("test-user-123", "Test User");
}

/// <summary>
/// Test entity model.
/// </summary>
public class Product
{
    public Guid Id { get; set; }
    public string Name { get; set; } = default!;
    public decimal Price { get; set; }
    public DateTime CreatedAt { get; set; }
    public string? CreatedBy { get; set; }
    public DateTime UpdatedAt { get; set; }
    public string? UpdatedBy { get; set; }
}

/// <summary>
/// Test DbContext.
/// </summary>
public class TestDbContext : DbContext
{
    public DbSet<Product> Products { get; set; } = null!;
    public DbSet<AuditEntry> AuditLogs { get; set; } = null!;

    public TestDbContext(DbContextOptions<TestDbContext> options)
        : base(options)
    {
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        
        modelBuilder.Entity<Product>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Name).IsRequired().HasMaxLength(256);
            entity.Property(e => e.Price).HasPrecision(18, 2);
        });

        modelBuilder.Entity<AuditEntry>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.TableName).IsRequired().HasMaxLength(128);
            entity.Property(e => e.Operation).HasConversion<string>();
            entity.HasIndex(e => new { e.TableName, e.Timestamp })
                .IsDescending(false, true);
        });
    }
}
