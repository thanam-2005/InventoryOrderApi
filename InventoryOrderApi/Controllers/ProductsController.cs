using InventoryOrderApi.Data;
using InventoryOrderApi.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace InventoryOrderApi.Controllers;

public record ProductRequest(string Name, string Sku, decimal Price, int StockQuantity, int LowStockThreshold = 10);

[ApiController]
[Route("api/products")]
[Authorize]
public class ProductsController : ControllerBase
{
    private readonly AppDbContext _db;
    public ProductsController(AppDbContext db) => _db = db;

    // GET /api/products?search=mouse&page=1&pageSize=10
    [HttpGet]
    public async Task<IActionResult> GetAll(string? search, int page = 1, int pageSize = 10)
    {
        page = Math.Max(page, 1);
        pageSize = Math.Clamp(pageSize, 1, 100);

        var q = _db.Products.AsNoTracking().AsQueryable();
        if (!string.IsNullOrWhiteSpace(search))
        {
            var s = search.Trim().ToLower();
            q = q.Where(p => p.Name.ToLower().Contains(s) || p.Sku.ToLower().Contains(s));
        }

        var total = await q.CountAsync();
        var items = await q.OrderBy(p => p.Name)
                           .Skip((page - 1) * pageSize)
                           .Take(pageSize)
                           .ToListAsync();

        return Ok(new { items, page, pageSize, totalCount = total });
    }

    // Low-stock alert
    [HttpGet("low-stock")]
    public async Task<IActionResult> LowStock()
        => Ok(await _db.Products.AsNoTracking()
            .Where(p => p.StockQuantity <= p.LowStockThreshold)
            .OrderBy(p => p.StockQuantity)
            .ToListAsync());

    [HttpGet("{id:int}")]
    public async Task<ActionResult<Product>> Get(int id)
    {
        var p = await _db.Products.FindAsync(id);
        return p is null ? NotFound() : p;
    }

    [HttpPost]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult<Product>> Create(ProductRequest req)
    {
        if (await _db.Products.AnyAsync(x => x.Sku == req.Sku))
            return Conflict(new { message = "SKU already exists" });

        var p = new Product
        {
            Name = req.Name, Sku = req.Sku, Price = req.Price,
            StockQuantity = req.StockQuantity, LowStockThreshold = req.LowStockThreshold
        };
        _db.Products.Add(p);
        await _db.SaveChangesAsync();
        return CreatedAtAction(nameof(Get), new { id = p.Id }, p);
    }

    [HttpPut("{id:int}")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Update(int id, ProductRequest req)
    {
        var p = await _db.Products.FindAsync(id);
        if (p is null) return NotFound();
        if (await _db.Products.AnyAsync(x => x.Sku == req.Sku && x.Id != id))
            return Conflict(new { message = "SKU already exists" });

        p.Name = req.Name; p.Sku = req.Sku; p.Price = req.Price;
        p.StockQuantity = req.StockQuantity; p.LowStockThreshold = req.LowStockThreshold;
        await _db.SaveChangesAsync();
        return NoContent();
    }

    [HttpDelete("{id:int}")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Delete(int id)
    {
        var p = await _db.Products.FindAsync(id);
        if (p is null) return NotFound();
        _db.Products.Remove(p);
        await _db.SaveChangesAsync();
        return NoContent();
    }
}