using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using EfCore.AuditTrail.Extensions;
using SampleApi.Models;

namespace SampleApi.Controllers;

/// <summary>
/// API endpoints for managing products and viewing audit logs.
/// </summary>
[ApiController]
[Route("api/[controller]")]
public class ProductsController : ControllerBase
{
    private readonly ApplicationDbContext _context;
    private readonly ILogger<ProductsController> _logger;

    public ProductsController(ApplicationDbContext context, ILogger<ProductsController> logger)
    {
        _context = context;
        _logger = logger;
    }

    /// <summary>
    /// Get all products.
    /// </summary>
    [HttpGet]
    public async Task<ActionResult<IEnumerable<Product>>> GetProducts()
    {
        return await _context.Products.ToListAsync();
    }

    /// <summary>
    /// Get a specific product by ID.
    /// </summary>
    [HttpGet("{id}")]
    public async Task<ActionResult<Product>> GetProduct(Guid id)
    {
        var product = await _context.Products.FindAsync(id);
        if (product is null)
            return NotFound();
        return product;
    }

    /// <summary>
    /// Create a new product.
    /// </summary>
    [HttpPost]
    public async Task<ActionResult<Product>> CreateProduct(CreateProductRequest request)
    {
        var product = new Product
        {
            Name = request.Name,
            Description = request.Description,
            Price = request.Price,
            Stock = request.Stock
        };

        _context.Products.Add(product);
        await _context.SaveChangesAsync();

        return CreatedAtAction(nameof(GetProduct), new { id = product.Id }, product);
    }

    /// <summary>
    /// Update an existing product.
    /// </summary>
    [HttpPut("{id}")]
    public async Task<IActionResult> UpdateProduct(Guid id, UpdateProductRequest request)
    {
        var product = await _context.Products.FindAsync(id);
        if (product is null)
            return NotFound();

        product.Name = request.Name;
        product.Description = request.Description;
        product.Price = request.Price;
        product.Stock = request.Stock;

        _context.Products.Update(product);
        await _context.SaveChangesAsync();

        return NoContent();
    }

    /// <summary>
    /// Delete a product.
    /// </summary>
    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteProduct(Guid id)
    {
        var product = await _context.Products.FindAsync(id);
        if (product is null)
            return NotFound();

        _context.Products.Remove(product);
        await _context.SaveChangesAsync();

        return NoContent();
    }

    /// <summary>
    /// Get audit logs for a specific product.
    /// </summary>
    [HttpGet("{id}/audit")]
    public async Task<ActionResult<IEnumerable<object>>> GetProductAuditLog(Guid id)
    {
        var logs = await _context.AuditLogs()
            .ForTable(nameof(Product))
            .OrderByNewest()
            .ToListAsync();

        return logs;
    }

    /// <summary>
    /// Get all audit logs for products table.
    /// </summary>
    [HttpGet("audit/all")]
    public async Task<ActionResult<IEnumerable<object>>> GetAllAuditLogs(int skip = 0, int take = 50)
    {
        var logs = await _context.AuditLogs()
            .ForTable(nameof(Product))
            .OrderByNewest()
            .Skip(skip)
            .Take(take)
            .ToListAsync();

        return logs;
    }
}

public record CreateProductRequest(string Name, string? Description, decimal Price, int Stock);
public record UpdateProductRequest(string Name, string? Description, decimal Price, int Stock);
