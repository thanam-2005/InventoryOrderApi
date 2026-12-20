using System.Security.Claims;
using InventoryOrderApi.Data;
using InventoryOrderApi.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace InventoryOrderApi.Controllers;

public record OrderItemRequest(int ProductId, int Quantity);
public record CreateOrderRequest(List<OrderItemRequest> Items);

public record OrderItemResponse(int ProductId, string ProductName, int Quantity, decimal UnitPrice);
public record OrderResponse(int Id, DateTime CreatedAtUtc, string CreatedBy, decimal Total, List<OrderItemResponse> Items);

[ApiController]
[Route("api/orders")]
[Authorize]
public class OrdersController : ControllerBase
{
    private readonly AppDbContext _db;
    public OrdersController(AppDbContext db) => _db = db;

    private static OrderResponse Map(Order o) => new(
        o.Id, o.CreatedAtUtc, o.CreatedBy, o.Total,
        o.Items.Select(i => new OrderItemResponse(
            i.ProductId, i.Product?.Name ?? "", i.Quantity, i.UnitPrice)).ToList());

    // POST /api/orders : transaction + stock validation
    [HttpPost]
    public async Task<IActionResult> Create(CreateOrderRequest req)
    {
        if (req.Items is null || req.Items.Count == 0)
            return BadRequest(new { message = "Order-la at least oru item venum" });
        if (req.Items.Any(i => i.Quantity <= 0))
            return BadRequest(new { message = "Quantity 1-ku mela irukkanum" });

        // oru product rendu thadava vandha merge pannu
        var lines = req.Items.GroupBy(i => i.ProductId)
            .Select(g => new { ProductId = g.Key, Qty = g.Sum(x => x.Quantity) })
            .ToList();
        var ids = lines.Select(l => l.ProductId).ToList();

        await using var tx = await _db.Database.BeginTransactionAsync();
        try
        {
            var products = await _db.Products
                .Where(p => ids.Contains(p.Id))
                .ToDictionaryAsync(p => p.Id);

            // Step 1: ellathayum mudhalla validate pannu
            var errors = new List<string>();
            foreach (var l in lines)
            {
                if (!products.TryGetValue(l.ProductId, out var p))
                    errors.Add($"Product {l.ProductId} not found");
                else if (p.StockQuantity < l.Qty)
                    errors.Add($"Not enough stock for '{p.Name}': need {l.Qty}, have {p.StockQuantity}");
            }
            if (errors.Count > 0)
            {
                await tx.RollbackAsync();
                return BadRequest(new { message = "Order failed", errors });
            }

            // Step 2: validate aana apuram dhaan stock kuraikkanum
            var order = new Order { CreatedBy = User.Identity?.Name ?? "unknown" };
            foreach (var l in lines)
            {
                var p = products[l.ProductId];
                p.StockQuantity -= l.Qty;
                order.Items.Add(new OrderItem
                {
                    ProductId = p.Id,
                    Quantity = l.Qty,
                    UnitPrice = p.Price   // order pannum bodhu irundha price
                });
            }
            order.Total = order.Items.Sum(i => i.UnitPrice * i.Quantity);

            _db.Orders.Add(order);
            await _db.SaveChangesAsync();
            await tx.CommitAsync();

            foreach (var i in order.Items) i.Product = products[i.ProductId];
            return CreatedAtAction(nameof(Get), new { id = order.Id }, Map(order));
        }
        catch
        {
            await tx.RollbackAsync();
            throw;
        }
    }

    [HttpGet("{id:int}")]
    public async Task<IActionResult> Get(int id)
    {
        var o = await _db.Orders.AsNoTracking()
            .Include(x => x.Items).ThenInclude(i => i.Product)
            .FirstOrDefaultAsync(x => x.Id == id);
        return o is null ? NotFound() : Ok(Map(o));
    }

    // GET /api/orders?page=1&pageSize=10
    [HttpGet]
    public async Task<IActionResult> GetAll(int page = 1, int pageSize = 10)
    {
        page = Math.Max(page, 1);
        pageSize = Math.Clamp(pageSize, 1, 100);

        var q = _db.Orders.AsNoTracking()
            .Include(o => o.Items).ThenInclude(i => i.Product)
            .OrderByDescending(o => o.CreatedAtUtc);

        var total = await q.CountAsync();
        var items = await q.Skip((page - 1) * pageSize).Take(pageSize).ToListAsync();

        return Ok(new { items = items.Select(Map), page, pageSize, totalCount = total });
    }
}