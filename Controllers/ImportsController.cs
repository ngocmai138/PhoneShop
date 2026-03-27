using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using PhoneShop.Data;
using PhoneShop.Models;
using PhoneShop.Models.Entities;
using PhoneShop.Models.Enums;
using PhoneShop.ViewModels;
using System.Globalization;

namespace PhoneShop.Controllers;

[Authorize]
public class ImportsController : Controller
{
    private readonly ApplicationDbContext _context;
    private readonly ILogger<ImportsController> _logger;

    public ImportsController(ApplicationDbContext context, ILogger<ImportsController> logger)
    {
        _context = context;
        _logger = logger;
    }

    [HttpGet]
    public async Task<IActionResult> Index(string? search, DateTime? fromDate, DateTime? toDate)
    {
        var query = _context.Imports
            .Include(i => i.Supplier)
            .Include(i => i.Details)
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(search))
        {
            query = query.Where(i => (i.InvoiceNumber != null && i.InvoiceNumber.Contains(search)) || i.Supplier.Name.Contains(search));
        }

        if (fromDate.HasValue)
        {
            query = query.Where(i => i.ImportDate >= fromDate.Value);
        }

        if (toDate.HasValue)
        {
            query = query.Where(i => i.ImportDate <= toDate.Value.AddDays(1));
        }

        var imports = await query
            .OrderByDescending(i => i.ImportDate)
            .ToListAsync();

        var viewModels = imports.Select(i => new ImportViewModel
        {
            ImportId = i.ImportId,
            SupplierName = i.Supplier.Name,
            InvoiceNumber = i.InvoiceNumber,
            ImportDate = i.ImportDate,
            TotalAmount = i.TotalAmount,
            StatusText = GetStatusText(i.Status),
            DetailsCount = i.Details.Sum(d => d.Quantity)
        }).ToList();

        ViewBag.Search = search;
        ViewBag.FromDate = fromDate;
        ViewBag.ToDate = toDate;
        return View(viewModels);
    }

    [HttpGet]
    public async Task<IActionResult> Create()
    {
        var suppliers = await _context.Suppliers
            .Where(s => s.IsActive)
            .OrderBy(s => s.Name)
            .Select(s => new SupplierSelectItem
            {
                SupplierId = s.SupplierId,
                Name = s.Name
            })
            .ToListAsync();

        var products = await _context.Products
            .Include(p => p.Category)
            .Where(p => p.IsActive)
            .OrderBy(p => p.Name)
            .Select(p => new ProductSelectItem
            {
                ProductId = p.ProductId,
                Name = p.Name,
                CategoryName = p.Category != null ? p.Category.Name : "",
                HasImei = p.HasImei,
                PurchasePrice = p.PurchasePrice
            })
            .ToListAsync();

        var model = new CreateImportViewModel
        {
            Suppliers = suppliers,
            Products = products,
            ImportDate = DateTime.Now
        };

        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(CreateImportViewModel model)
    {
        if (model.Details == null || !model.Details.Any() || model.Details.All(d => d.Quantity <= 0))
        {
            ModelState.AddModelError("", "Vui lòng thêm ít nhất một sản phẩm");
            await RepopulateCreateViewModel(model);
            return View(model);
        }

        if (ModelState.IsValid)
        {
            var import = new Import
            {
                SupplierId = model.SupplierId,
                InvoiceNumber = model.InvoiceNumber,
                ImportDate = model.ImportDate,
                Status = ImportStatus.Draft,
                CreatedBy = User.Identity?.Name,
                CreatedAt = DateTime.Now
            };

            _context.Imports.Add(import);
            await _context.SaveChangesAsync();

            decimal totalAmount = 0;
            foreach (var detail in model.Details.Where(d => d.Quantity > 0))
            {
                var product = await _context.Products.FindAsync(detail.ProductId);
                if (product == null) continue;

                var importDetail = new ImportDetail
                {
                    ImportId = import.ImportId,
                    ProductId = detail.ProductId,
                    Quantity = detail.Quantity,
                    UnitPrice = detail.UnitPrice > 0 ? detail.UnitPrice : product.PurchasePrice
                };
                _context.ImportDetails.Add(importDetail);
                totalAmount += importDetail.TotalAmount;
            }

            import.TotalAmount = totalAmount;
            await _context.SaveChangesAsync();

            _logger.LogInformation("Import {Id} created", import.ImportId);
            TempData["Success"] = "Đã tạo đơn nhập hàng thành công";

            return RedirectToAction(nameof(Details), new { id = import.ImportId });
        }

        await RepopulateCreateViewModel(model);
        return View(model);
    }

    private async Task RepopulateCreateViewModel(CreateImportViewModel model)
    {
        model.Suppliers = await _context.Suppliers
            .Where(s => s.IsActive)
            .OrderBy(s => s.Name)
            .Select(s => new SupplierSelectItem
            {
                SupplierId = s.SupplierId,
                Name = s.Name
            })
            .ToListAsync();

        model.Products = await _context.Products
            .Include(p => p.Category)
            .Where(p => p.IsActive)
            .OrderBy(p => p.Name)
            .Select(p => new ProductSelectItem
            {
                ProductId = p.ProductId,
                Name = p.Name,
                CategoryName = p.Category != null ? p.Category.Name : "",
                HasImei = p.HasImei,
                PurchasePrice = p.PurchasePrice
            })
            .ToListAsync();
    }

    [HttpGet]
    public async Task<IActionResult> Details(int id)
    {
        var import = await _context.Imports
            .Include(i => i.Supplier)
            .Include(i => i.Details)
            .ThenInclude(d => d.Product)
            .Include(i => i.Details)
            .ThenInclude(d => d.Imeis)
            .FirstOrDefaultAsync(i => i.ImportId == id);

        if (import == null)
        {
            return NotFound();
        }

        var model = new ImportDetailViewModel
        {
            ImportId = import.ImportId,
            SupplierName = import.Supplier.Name,
            InvoiceNumber = import.InvoiceNumber,
            ImportDate = import.ImportDate,
            TotalAmount = import.TotalAmount,
            StatusText = GetStatusText(import.Status),
            Details = import.Details.Select(d => new ImportDetailItemViewModel
            {
                ImportDetailId = d.ImportDetailId,
                ProductName = d.Product?.Name ?? "",
                HasImei = d.Product?.HasImei ?? false,
                Quantity = d.Quantity,
                UnitPrice = d.UnitPrice,
                TotalAmount = d.TotalAmount,
                ImeiCount = d.Imeis?.Count ?? 0,
                Imeis = d.Imeis?.Select(i => new ImeiListItem
                {
                    ImeiId = i.ImeiId,
                    ImeiNumber = i.ImeiNumber,
                    StatusText = GetImeiStatusText(i.Status),
                    ImportedAt = i.ImportedAt
                }).ToList() ?? new()
            }).ToList()
        };

        return View(model);
    }

    [HttpGet]
    public async Task<IActionResult> AddImeis(int id, int detailId)
    {
        var detail = await _context.ImportDetails
            .Include(d => d.Product)
            .Include(d => d.Imeis)
            .FirstOrDefaultAsync(d => d.ImportDetailId == detailId && d.ImportId == id);

        if (detail == null)
        {
            return NotFound();
        }

        if (!detail.Product.HasImei)
        {
            TempData["Error"] = "Sản phẩm này không yêu cầu IMEI";
            return RedirectToAction(nameof(Details), new { id });
        }

        var model = new AddImeisViewModel
        {
            ImportId = id,
            ImportDetailId = detailId,
            ProductName = detail.Product.Name,
            Quantity = detail.Quantity,
            AddedCount = detail.Imeis.Count
        };

        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> AddImeis(AddImeisViewModel model)
    {
        var detail = await _context.ImportDetails
            .Include(d => d.Product)
            .Include(d => d.Imeis)
            .FirstOrDefaultAsync(d => d.ImportDetailId == model.ImportDetailId && d.ImportId == model.ImportId);

        if (detail == null)
        {
            return NotFound();
        }

        var imeiList = model.ImeiNumbers
            .Split(new[] { '\r', '\n', ',', ';' }, StringSplitOptions.RemoveEmptyEntries)
            .Select(s => s.Trim())
            .Where(s => !string.IsNullOrEmpty(s))
            .Distinct()
            .ToList();

        var existingImeis = await _context.Imeis
            .Where(i => imeiList.Contains(i.ImeiNumber))
            .Select(i => i.ImeiNumber)
            .ToListAsync();

        if (existingImeis.Any())
        {
            ModelState.AddModelError("ImeiNumbers", $"IMEI đã tồn tại: {string.Join(", ", existingImeis)}");
            model.ProductName = detail.Product.Name;
            model.AddedCount = detail.Imeis.Count;
            return View(model);
        }

        int totalImeis = detail.Imeis.Count + imeiList.Count;
        if (totalImeis > detail.Quantity)
        {
            ModelState.AddModelError("ImeiNumbers", $"Số lượng IMEI ({totalImeis}) vượt quá số lượng nhập ({detail.Quantity}). Còn có thể thêm {detail.Quantity - detail.Imeis.Count} IMEI.");
            model.ProductName = detail.Product.Name;
            model.AddedCount = detail.Imeis.Count;
            return View(model);
        }

        foreach (var imeiNumber in imeiList)
        {
            if (!IsValidImei(imeiNumber))
            {
                ModelState.AddModelError("ImeiNumbers", $"IMEI không hợp lệ: {imeiNumber}");
                model.ProductName = detail.Product.Name;
                model.AddedCount = detail.Imeis.Count;
                return View(model);
            }

            var imei = new Imei
            {
                ImeiNumber = imeiNumber,
                ProductId = detail.ProductId,
                Status = ImeiStatus.Available,
                ImportedAt = DateTime.Now,
                PurchasePrice = detail.UnitPrice,
                ImportDetailId = detail.ImportDetailId
            };
            _context.Imeis.Add(imei);
        }

        await _context.SaveChangesAsync();

        _logger.LogInformation("Added {Count} IMEIs to ImportDetail {Id}", imeiList.Count, detail.ImportDetailId);
        TempData["Success"] = $"Đã thêm {imeiList.Count} IMEI thành công";

        return RedirectToAction(nameof(Details), new { id = model.ImportId });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Confirm(int id)
    {
        var import = await _context.Imports
            .Include(i => i.Details)
            .ThenInclude(d => d.Product)
            .FirstOrDefaultAsync(i => i.ImportId == id);

        if (import == null)
        {
            return NotFound();
        }

        if (import.Status != ImportStatus.Draft)
        {
            TempData["Error"] = "Chỉ có thể xác nhận đơn ở trạng thái nháp";
            return RedirectToAction(nameof(Details), new { id });
        }

        foreach (var detail in import.Details)
        {
            if (detail.Product.HasImei)
            {
                var imeiCount = await _context.Imeis.CountAsync(i => i.ImportDetailId == detail.ImportDetailId);
                if (imeiCount < detail.Quantity)
                {
                    TempData["Error"] = $"Sản phẩm '{detail.Product.Name}' yêu cầu {detail.Quantity} IMEI nhưng chỉ có {imeiCount} IMEI được thêm";
                    return RedirectToAction(nameof(Details), new { id });
                }
            }

            var stock = await _context.Stocks.FirstOrDefaultAsync(s => s.ProductId == detail.ProductId);
            if (stock == null)
            {
                stock = new Stock { ProductId = detail.ProductId, Quantity = 0, ReservedQuantity = 0 };
                _context.Stocks.Add(stock);
                await _context.SaveChangesAsync();
            }
            stock.Quantity += detail.Quantity;
            stock.UpdatedAt = DateTime.Now;

            var movement = new InventoryMovement
            {
                ProductId = detail.ProductId,
                MovementType = MovementType.Import,
                Quantity = detail.Quantity,
                ReferenceId = import.ImportId,
                ReferenceType = "Import",
                UserId = User.Identity?.Name,
                Timestamp = DateTime.Now,
                Note = $"Nhập hàng từ đơn #{import.InvoiceNumber ?? import.ImportId.ToString()}"
            };
            _context.InventoryMovements.Add(movement);
        }

        import.Status = ImportStatus.Completed;
        import.UpdatedAt = DateTime.Now;
        await _context.SaveChangesAsync();

        _logger.LogInformation("Import {Id} confirmed", id);
        TempData["Success"] = "Đã xác nhận đơn nhập hàng thành công. Tồn kho đã được cập nhật.";

        return RedirectToAction(nameof(Index));
    }

    private static string GetStatusText(ImportStatus status) => status switch
    {
        ImportStatus.Draft => "Nháp",
        ImportStatus.Confirmed => "Đã xác nhận",
        ImportStatus.Completed => "Hoàn thành",
        _ => status.ToString()
    };

    private static string GetImeiStatusText(ImeiStatus status) => status switch
    {
        ImeiStatus.Available => "Khả dụng",
        ImeiStatus.Sold => "Đã bán",
        ImeiStatus.Warranty => "Bảo hành",
        ImeiStatus.Returned => "Trả lại",
        _ => status.ToString()
    };

    private static bool IsValidImei(string imei)
    {
        if (string.IsNullOrWhiteSpace(imei) || imei.Length != 15)
            return false;

        return imei.All(char.IsDigit);
    }
}
