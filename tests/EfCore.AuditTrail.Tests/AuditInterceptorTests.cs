using Xunit;
using Microsoft.EntityFrameworkCore;
using EfCore.AuditTrail.Models;

namespace EfCore.AuditTrail.Tests;

/// <summary>
/// Integration tests for the audit interceptor.
/// </summary>
public class AuditInterceptorTests : AuditTrailTestBase
{
    [Fact]
    public async Task Insert_ShouldCreateAuditLog_WithNewValues()
    {
        // Arrange
        var product = new Product
        {
            Id = Guid.NewGuid(),
            Name = "Test Widget",
            Price = 9.99m
        };

        // Act
        DbContext.Set<Product>().Add(product);
        await DbContext.SaveChangesAsync();

        // Assert
        var auditLog = await DbContext.Set<AuditEntry>().SingleAsync();
        Assert.Equal(AuditOperation.Insert, auditLog.Operation);
        Assert.NotNull(auditLog.NewValues);
        Assert.Contains("Test Widget", auditLog.NewValues);
        Assert.Null(auditLog.OldValues);
        Assert.Equal("test-user-123", auditLog.UserId);
    }

    [Fact]
    public async Task Update_ShouldCreateAuditLog_WithOldAndNewValues()
    {
        // Arrange
        var product = new Product
        {
            Id = Guid.NewGuid(),
            Name = "Original Widget",
            Price = 9.99m
        };
        DbContext.Set<Product>().Add(product);
        await DbContext.SaveChangesAsync();

        // Act
        product.Name = "Updated Widget";
        product.Price = 14.99m;
        await DbContext.SaveChangesAsync();

        // Assert
        var logs = await DbContext.Set<AuditEntry>().OrderBy(a => a.Timestamp).ToListAsync();
        Assert.Equal(2, logs.Count);
        
        var updateLog = logs[1];
        Assert.Equal(AuditOperation.Update, updateLog.Operation);
        Assert.Contains("Original Widget", updateLog.OldValues!);
        Assert.Contains("Updated Widget", updateLog.NewValues!);
        Assert.Contains("Name", updateLog.ChangedColumns!);
        Assert.Contains("Price", updateLog.ChangedColumns);
    }

    [Fact]
    public async Task Delete_ShouldCreateAuditLog_WithOldValues()
    {
        // Arrange
        var product = new Product
        {
            Id = Guid.NewGuid(),
            Name = "Widget to Delete",
            Price = 9.99m
        };
        DbContext.Set<Product>().Add(product);
        await DbContext.SaveChangesAsync();

        // Act
        DbContext.Set<Product>().Remove(product);
        await DbContext.SaveChangesAsync();

        // Assert
        var logs = await DbContext.Set<AuditEntry>().OrderBy(a => a.Timestamp).ToListAsync();
        Assert.Equal(2, logs.Count);
        
        var deleteLog = logs[1];
        Assert.Equal(AuditOperation.Delete, deleteLog.Operation);
        Assert.NotNull(deleteLog.OldValues);
        Assert.Contains("Widget to Delete", deleteLog.OldValues);
        Assert.Null(deleteLog.NewValues);
    }

    [Fact]
    public async Task CreatedAt_ShouldBeSet_OnInsert()
    {
        // Arrange
        var beforeInsert = DateTime.UtcNow;
        var product = new Product
        {
            Id = Guid.NewGuid(),
            Name = "Widget",
            Price = 9.99m
        };

        // Act
        DbContext.Set<Product>().Add(product);
        await DbContext.SaveChangesAsync();
        var afterInsert = DateTime.UtcNow;

        // Assert
        Assert.NotEqual(default, product.CreatedAt);
        Assert.True(product.CreatedAt >= beforeInsert && product.CreatedAt <= afterInsert);
        Assert.Equal("test-user-123", product.CreatedBy);
    }

    [Fact]
    public async Task UpdatedAt_ShouldBeSet_OnInsertAndUpdate()
    {
        // Arrange
        var product = new Product
        {
            Id = Guid.NewGuid(),
            Name = "Widget",
            Price = 9.99m
        };
        DbContext.Set<Product>().Add(product);
        await DbContext.SaveChangesAsync();
        var createdAt = product.CreatedAt;

        // Act
        product.Name = "Updated Widget";
        await Task.Delay(100); // Ensure time passes
        await DbContext.SaveChangesAsync();

        // Assert
        Assert.NotEqual(default, product.UpdatedAt);
        Assert.True(product.UpdatedAt >= createdAt);
        Assert.Equal("test-user-123", product.UpdatedBy);
    }
}
