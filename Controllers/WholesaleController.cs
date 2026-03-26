using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using PhoneShop.Data;
using PhoneShop.Models.Entities;
using PhoneShop.Models.Enums;
using System.Globalization;

namespace PhoneShop.Controllers;

[Authorize]
public class WholesaleController : Controller
{
    private readonly ApplicationDbContext _context;
    private readonly ILogger<WholesaleController> _logger;

    public WholesaleController(ApplicationDbContext context, ILogger<WholesaleController> logger)
    {
        _context = context;
        _logger = logger;
    }

    public async Task<IActionResult> Index(string searchString, string status, DateTime? startDate, DateTime? endDate)
    {
        var query = _context.WholesaleOrders
            .Include(o => o.Items)
            .ThenInclude(i => i.Product)
            .AsQueryable();

        if (!string.IsNullOrEmpty(searchString))
        {
            query = query.Where(o => o.OrderNumber.Contains(searchString) ||
                (o.CustomerName != null && o.CustomerName.Contains(searchString)));
        }

        if (!string.IsNullOrEmpty(status) && Enum.TryParse<WholesaleOrderStatus>(status, out var orderStatus))
        {
            query = query.Where(o => o.Status == orderStatus);
        }

        if (startDate.HasValue)
        {
            query = query.Where(o => o.CreatedAt >= startDate.Value);
        }

        if (endDate.HasValue)
        {
            query = query.Where(o => o.CreatedAt <= endDate.Value.AddDays(1));
        }

        var orders = await query.OrderByDescending(o => o.CreatedAt).ToListAsync();

        ViewBag.StatusList = new SelectList(Enum.GetValues<WholesaleOrderStatus>());
        ViewBag.SearchString = searchString;
        ViewBag.Status = status;
        ViewBag.StartDate = startDate?.ToString("yyyy-MM-dd");
        ViewBag.EndDate = endDate?.ToString("yyyy-MM-dd");

        return View(orders);
    }

    public async Task<IActionResult> Details(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var order = await _context.WholesaleOrders
            .Include(o => o.Items)
            .ThenInclude(i => i.Product)
            .FirstOrDefaultAsync(o => o.OrderId == id);

        if (order == null)
        {
            return NotFound();
        }

        return View(order);
    }

    public IActionResult Create()
    {
        ViewData["ProductId"] = new SelectList(_context.Products.Where(p => p.IsActive), "ProductId", "Name");
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("CustomerName,CustomerAddress,CustomerPhone,Notes")] WholesaleOrder order)
    {
        if (ModelState.IsValid)
        {
            order.OrderNumber = GenerateOrderNumber();
            order.Status = WholesaleOrderStatus.Pending;
            order.CreatedBy = User.Identity?.Name;
            
            _context.WholesaleOrders.Add(order);
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Edit), new { id = order.OrderId });
        }

        ViewData["ProductId"] = new SelectList(_context.Products.Where(p => p.IsActive), "ProductId", "Name");
        return View(order);
    }

    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var order = await _context.WholesaleOrders
            .Include(o => o.Items)
            .ThenInclude(i => i.Product)
            .FirstOrDefaultAsync(o => o.OrderId == id);

        if (order == null)
        {
            return NotFound();
        }

        ViewData["ProductId"] = new SelectList(_context.Products.Where(p => p.IsActive), "ProductId", "Name");
        return View(order);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, [Bind("OrderId,Status,Notes")] WholesaleOrder order)
    {
        if (id != order.OrderId)
        {
            return NotFound();
        }

        var existingOrder = await _context.WholesaleOrders
            .Include(o => o.Items)
            .FirstOrDefaultAsync(o => o.OrderId == id);

        if (existingOrder == null)
        {
            return NotFound();
        }

        var oldStatus = existingOrder.Status;
        existingOrder.Status = order.Status;
        existingOrder.Notes = order.Notes;
        existingOrder.UpdatedAt = DateTime.Now;

        // If status changed to Confirmed, deduct inventory
        if (oldStatus != WholesaleOrderStatus.Confirmed && order.Status == WholesaleOrderStatus.Confirmed)
        {
            await ConfirmOrderInventoryDeduction(existingOrder);
        }

        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    private async Task ConfirmOrderInventoryDeduction(WholesaleOrder order)
    {
        foreach (var item in order.Items)
        {
            var stock = await _context.Stocks.FirstOrDefaultAsync(s => s.ProductId == item.ProductId);
            if (stock != null)
            {
                stock.Quantity -= item.Quantity;
                
                _context.InventoryMovements.Add(new InventoryMovement
                {
                    ProductId = item.ProductId,
                    MovementType = Models.Enums.MovementType.Sale,
                    Quantity = -item.Quantity,
                    ReferenceId = order.OrderId,
                    ReferenceType = "WholesaleOrder",
                    UserId = User.Identity?.Name
                });
            }
        }
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> AddItem([Bind("OrderId,ProductId,Quantity,UnitPrice,Discount")] WholesaleOrderItem item)
    {
        var order = await _context.WholesaleOrders.FindAsync(item.OrderId);
        if (order == null)
        {
            return NotFound();
        }

        item.Total = (item.UnitPrice - item.Discount) * item.Quantity;
        _context.WholesaleOrderItems.Add(item);

        // Update order totals
        await UpdateOrderTotals(item.OrderId);

        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Edit), new { id = item.OrderId });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> RemoveItem(int itemId, int orderId)
    {
        var item = await _context.WholesaleOrderItems.FindAsync(itemId);
        if (item != null)
        {
            _context.WholesaleOrderItems.Remove(item);
            await UpdateOrderTotals(orderId);
            await _context.SaveChangesAsync();
        }

        return RedirectToAction(nameof(Edit), new { id = orderId });
    }

    private async Task UpdateOrderTotals(int orderId)
    {
        var order = await _context.WholesaleOrders
            .Include(o => o.Items)
            .FirstOrDefaultAsync(o => o.OrderId == orderId);

        if (order != null)
        {
            order.Subtotal = order.Items.Sum(i => i.Total);
            order.Total = order.Subtotal - order.Discount;
        }
    }

    private string GenerateOrderNumber()
    {
        return $"WS{DateTime.Now:yyyyMMddHHmmss}";
    }

    public async Task<IActionResult> Delete(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var order = await _context.WholesaleOrders
            .FirstOrDefaultAsync(o => o.OrderId == id);

        if (order == null)
        {
            return NotFound();
        }

        return View(order);
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var order = await _context.WholesaleOrders.FindAsync(id);
        if (order != null)
        {
            // Soft delete
            order.Status = WholesaleOrderStatus.Cancelled;
            order.UpdatedAt = DateTime.Now;
        }

        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> GetPriceTiers(int productId, int quantity)
    {
        var tiers = await _context.WholesalePriceTiers
            .Where(t => t.ProductId == productId && t.IsActive)
            .OrderBy(t => t.MinQuantity)
            .ToListAsync();

        var applicableTier = tiers.FirstOrDefault(t => 
            quantity >= t.MinQuantity && 
            (!t.MaxQuantity.HasValue || quantity <= t.MaxQuantity));

        if (applicableTier != null)
        {
            return Json(new { discountPercent = applicableTier.DiscountPercent });
        }

        return Json(new { discountPercent = 0 });
    }

    [HttpGet]
    public async Task<IActionResult> GetProductPrice(int productId)
    {
        var product = await _context.Products.FindAsync(productId);
        if (product == null)
        {
            return NotFound();
        }

        return Json(new { 
            salePrice = product.SalePrice,
            hasImei = product.HasImei,
            availableStock = _context.Stocks.FirstOrDefault(s => s.ProductId == productId)?.AvailableQuantity ?? 0
        });
    }
}
