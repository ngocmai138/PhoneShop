using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PhoneShop.Data;
using PhoneShop.Models.Enums;
using PhoneShop.ViewModels;

namespace PhoneShop.Controllers;

[Authorize]
public class ImeisController : Controller
{
    private readonly ApplicationDbContext _context;

    public ImeisController(ApplicationDbContext context)
    {
        _context = context;
    }

    [HttpGet]
    public async Task<IActionResult> Index(string? search, ImeiStatus? status)
    {
        var query = _context.Imeis
            .Include(i => i.Product)
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(search))
        {
            query = query.Where(i => i.ImeiNumber.Contains(search) || (i.Product != null && i.Product.Name.Contains(search)));
        }

        if (status.HasValue)
        {
            query = query.Where(i => i.Status == status.Value);
        }

        var imeis = await query
            .OrderByDescending(i => i.ImportedAt)
            .Take(100)
            .ToListAsync();

        var viewModels = imeis.Select(i => new ImeiViewModel
        {
            ImeiId = i.ImeiId,
            ImeiNumber = i.ImeiNumber,
            ProductName = i.Product?.Name ?? "",
            StatusText = GetStatusText(i.Status),
            ImportedAt = i.ImportedAt,
            SoldAt = i.SoldAt
        }).ToList();

        ViewBag.Search = search;
        ViewBag.Status = status;
        return View(viewModels);
    }

    [HttpGet]
    public async Task<IActionResult> Lookup(string? imei)
    {
        if (string.IsNullOrWhiteSpace(imei))
        {
            return View();
        }

        var foundImei = await _context.Imeis
            .Include(i => i.Product)
            .ThenInclude(p => p!.Category)
            .FirstOrDefaultAsync(i => i.ImeiNumber == imei);

        if (foundImei == null)
        {
            ViewBag.NotFound = true;
            ViewBag.SearchedImei = imei;
            return View();
        }

        var movements = await _context.InventoryMovements
            .Where(m => m.ImeiId == foundImei.ImeiId)
            .OrderByDescending(m => m.Timestamp)
            .ToListAsync();

        var model = new ImeiDetailViewModel
        {
            ImeiId = foundImei.ImeiId,
            ImeiNumber = foundImei.ImeiNumber,
            ProductName = foundImei.Product?.Name ?? "",
            CategoryName = foundImei.Product?.Category?.Name,
            StatusText = GetStatusText(foundImei.Status),
            PurchasePrice = foundImei.PurchasePrice,
            ImportedAt = foundImei.ImportedAt,
            SoldAt = foundImei.SoldAt,
            Movements = movements.Select(m => new ImeiMovementItem
            {
                MovementId = m.MovementId,
                MovementTypeText = GetMovementTypeText(m.MovementType),
                Quantity = m.Quantity,
                ReferenceType = m.ReferenceType,
                UserId = m.UserId,
                Timestamp = m.Timestamp,
                Note = m.Note
            }).ToList()
        };

        return View(model);
    }

    private static string GetStatusText(ImeiStatus status) => status switch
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
