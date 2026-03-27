using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PhoneShop.Data;
using PhoneShop.Models.Enums;
using PhoneShop.ViewModels;

namespace PhoneShop.Controllers;

[Authorize]
public class InventoryController : Controller
{
    private readonly ApplicationDbContext _context;
    private readonly ILogger<InventoryController> _logger;

    public InventoryController(ApplicationDbContext context, ILogger<InventoryController> logger)
    {
        _context = context;
        _logger = logger;
    }

    [HttpGet]
    public async Task<IActionResult> Index()
    {
        var stocks = await _context.Stocks
            .Include(s => s.Product)
            .ThenInclude(p => p.Category)
            .Where(s => s.Quantity > 0 || s.Product.IsActive)
            .OrderBy(s => s.Product.Name)
            .ToListAsync();

        var viewModels = stocks.Select(s => new InventoryViewModel
        {
            ProductId = s.ProductId,
            ProductName = s.Product.Name,
            SKU = s.Product.SKU,
            CategoryName = s.Product.Category?.Name ?? "",
            Quantity = s.Quantity,
            ReservedQuantity = s.ReservedQuantity,
            AvailableQuantity = s.AvailableQuantity,
            MinStock = s.Product.MinStock,
            HasImei = s.Product.HasImei
        }).ToList();

        var totalValue = viewModels.Sum(v => v.AvailableQuantity * (_context.Products.Find(v.ProductId)?.PurchasePrice ?? 0));

        ViewBag.TotalProducts = viewModels.Count;
        ViewBag.TotalStock = viewModels.Sum(v => v.Quantity);
        ViewBag.LowStock = viewModels.Count(v => v.AvailableQuantity <= v.MinStock && v.AvailableQuantity > 0);
        ViewBag.OutOfStock = viewModels.Count(v => v.AvailableQuantity <= 0);
        ViewBag.TotalValue = totalValue;

        return View(viewModels);
    }

    [HttpGet]
    public async Task<IActionResult> ByProduct(int id)
    {
        var stock = await _context.Stocks
            .Include(s => s.Product)
            .ThenInclude(p => p.Category)
            .Include(s => s.Product)
            .ThenInclude(p => p.Brand)
            .Include(s => s.Product)
            .ThenInclude(p => p.Imeis)
            .FirstOrDefaultAsync(s => s.ProductId == id);

        if (stock == null)
        {
            return NotFound();
        }

        var model = new StockDetailViewModel
        {
            ProductId = stock.ProductId,
            ProductName = stock.Product.Name,
            SKU = stock.Product.SKU,
            CategoryName = stock.Product.Category?.Name ?? "",
            BrandName = stock.Product.Brand?.Name ?? "",
            Quantity = stock.Quantity,
            ReservedQuantity = stock.ReservedQuantity,
            AvailableQuantity = stock.AvailableQuantity,
            MinStock = stock.Product.MinStock,
            HasImei = stock.Product.HasImei,
            PurchasePrice = stock.Product.PurchasePrice,
            SalePrice = stock.Product.SalePrice,
            Imeis = stock.Product.Imeis.Select(i => new ImeiListItem
            {
                ImeiId = i.ImeiId,
                ImeiNumber = i.ImeiNumber,
                StatusText = GetImeiStatusText(i.Status),
                ImportedAt = i.ImportedAt
            }).ToList()
        };

        return View(model);
    }

    [HttpGet]
    public async Task<IActionResult> Movements(int? productId, DateTime? fromDate, DateTime? toDate)
    {
        var query = _context.InventoryMovements
            .Include(m => m.Product)
            .AsQueryable();

        if (productId.HasValue)
        {
            query = query.Where(m => m.ProductId == productId.Value);
        }

        if (fromDate.HasValue)
        {
            query = query.Where(m => m.Timestamp >= fromDate.Value);
        }

        if (toDate.HasValue)
        {
            query = query.Where(m => m.Timestamp <= toDate.Value.AddDays(1));
        }

        var movements = await query
            .OrderByDescending(m => m.Timestamp)
            .Take(100)
            .ToListAsync();

        var viewModels = movements.Select(m => new InventoryMovementViewModel
        {
            MovementId = m.MovementId,
            ProductId = m.ProductId,
            ProductName = m.Product?.Name ?? "",
            MovementTypeText = GetMovementTypeText(m.MovementType),
            Quantity = m.Quantity,
            ReferenceType = m.ReferenceType,
            UserId = m.UserId,
            Timestamp = m.Timestamp,
            Note = m.Note
        }).ToList();

        ViewBag.Products = await _context.Products.OrderBy(p => p.Name).ToListAsync();
        ViewBag.ProductId = productId;
        ViewBag.FromDate = fromDate;
        ViewBag.ToDate = toDate;

        return View(viewModels);
    }

    private static string GetImeiStatusText(ImeiStatus status) => status switch
    {
        ImeiStatus.Available => "Khả dụng",
        ImeiStatus.Sold => "Đã bán",
        ImeiStatus.Warranty => "Bảo hành",
        ImeiStatus.Returned => "Trả lại",
        _ => status.ToString()
    };

    private static string GetMovementTypeText(MovementType type) => type switch
    {
        MovementType.Import => "Nhập kho",
        MovementType.Sale => "Bán hàng",
        MovementType.Return => "Trả hàng",
        MovementType.Adjustment => "Điều chỉnh",
        MovementType.Warranty => "Bảo hành",
        _ => type.ToString()
    };
}
