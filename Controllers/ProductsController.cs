using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using PhoneShop.Data;
using PhoneShop.Models;
using PhoneShop.Models.Entities;
using PhoneShop.ViewModels;
using System.Globalization;

namespace PhoneShop.Controllers;

[Authorize]
public class ProductsController : Controller
{
    private readonly ApplicationDbContext _context;
    private readonly ILogger<ProductsController> _logger;

    public ProductsController(ApplicationDbContext context, ILogger<ProductsController> logger)
    {
        _context = context;
        _logger = logger;
    }

    [HttpGet]
    public async Task<IActionResult> Index(string? search, int? categoryId, int? brandId, bool? hasImei)
    {
        var query = _context.Products
            .Include(p => p.Category)
            .Include(p => p.Brand)
            .Include(p => p.Stock)
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(search))
        {
            query = query.Where(p => p.Name.Contains(search) || (p.SKU != null && p.SKU.Contains(search)));
        }

        if (categoryId.HasValue)
        {
            query = query.Where(p => p.CategoryId == categoryId.Value);
        }

        if (brandId.HasValue)
        {
            query = query.Where(p => p.BrandId == brandId.Value);
        }

        if (hasImei.HasValue)
        {
            query = query.Where(p => p.HasImei == hasImei.Value);
        }

        var products = await query
            .OrderBy(p => p.Name)
            .ToListAsync();

        var viewModels = products.Select(p => new ProductViewModel
        {
            ProductId = p.ProductId,
            Name = p.Name,
            CategoryName = p.Category.Name,
            BrandName = p.Brand.Name,
            SKU = p.SKU,
            HasImei = p.HasImei,
            PurchasePrice = p.PurchasePrice,
            SalePrice = p.SalePrice,
            StockQuantity = p.Stock?.Quantity ?? 0,
            MinStock = p.MinStock,
            IsActive = p.IsActive
        }).ToList();

        ViewBag.Categories = new SelectList(_context.Categories.Where(c => c.IsActive).OrderBy(c => c.Name).ToList(), "CategoryId", "Name");
        ViewBag.Brands = new SelectList(_context.Brands.Where(b => b.IsActive).OrderBy(b => b.Name).ToList(), "BrandId", "Name");
        ViewBag.Search = search;
        ViewBag.CategoryId = categoryId;
        ViewBag.BrandId = brandId;
        ViewBag.HasImei = hasImei;

        return View(viewModels);
    }

    [HttpGet]
    public async Task<IActionResult> Create()
    {
        var model = new CreateProductViewModel
        {
            Categories = await _context.Categories.Where(c => c.IsActive).OrderBy(c => c.Name).ToListAsync(),
            Brands = await _context.Brands.Where(b => b.IsActive).OrderBy(b => b.Name).ToListAsync()
        };
        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(CreateProductViewModel model)
    {
        if (ModelState.IsValid)
        {
            if (!string.IsNullOrWhiteSpace(model.SKU))
            {
                var existingSku = await _context.Products.FirstOrDefaultAsync(p => p.SKU == model.SKU);
                if (existingSku != null)
                {
                    ModelState.AddModelError("SKU", "SKU này đã tồn tại");
                    model.Categories = await _context.Categories.Where(c => c.IsActive).OrderBy(c => c.Name).ToListAsync();
                    model.Brands = await _context.Brands.Where(b => b.IsActive).OrderBy(b => b.Name).ToListAsync();
                    return View(model);
                }
            }

            var product = new Product
            {
                Name = model.Name,
                CategoryId = model.CategoryId,
                BrandId = model.BrandId,
                SKU = model.SKU,
                HasImei = model.HasImei,
                PurchasePrice = model.PurchasePrice,
                SalePrice = model.SalePrice,
                MinStock = model.MinStock,
                IsActive = model.IsActive,
                CreatedAt = DateTime.Now
            };

            _context.Products.Add(product);
            await _context.SaveChangesAsync();

            var stock = new Stock
            {
                ProductId = product.ProductId,
                Quantity = 0,
                ReservedQuantity = 0
            };
            _context.Stocks.Add(stock);
            await _context.SaveChangesAsync();

            _logger.LogInformation("Product {Name} created", model.Name);
            TempData["Success"] = $"Đã thêm sản phẩm '{model.Name}' thành công";

            return RedirectToAction(nameof(Index));
        }

        model.Categories = await _context.Categories.Where(c => c.IsActive).OrderBy(c => c.Name).ToListAsync();
        model.Brands = await _context.Brands.Where(b => b.IsActive).OrderBy(b => b.Name).ToListAsync();
        return View(model);
    }

    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        var product = await _context.Products.FindAsync(id);
        if (product == null)
        {
            return NotFound();
        }

        var hasExistingImeis = await _context.Imeis.AnyAsync(i => i.ProductId == id);

        var model = new EditProductViewModel
        {
            ProductId = product.ProductId,
            Name = product.Name,
            CategoryId = product.CategoryId,
            BrandId = product.BrandId,
            SKU = product.SKU,
            HasImei = product.HasImei,
            HasExistingImeis = hasExistingImeis,
            PurchasePrice = product.PurchasePrice,
            SalePrice = product.SalePrice,
            MinStock = product.MinStock,
            IsActive = product.IsActive,
            Categories = await _context.Categories.Where(c => c.IsActive).OrderBy(c => c.Name).ToListAsync(),
            Brands = await _context.Brands.Where(b => b.IsActive).OrderBy(b => b.Name).ToListAsync()
        };

        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, EditProductViewModel model)
    {
        if (id != model.ProductId)
        {
            return NotFound();
        }

        if (ModelState.IsValid)
        {
            if (!string.IsNullOrWhiteSpace(model.SKU))
            {
                var existingSku = await _context.Products.FirstOrDefaultAsync(p => p.SKU == model.SKU && p.ProductId != id);
                if (existingSku != null)
                {
                    ModelState.AddModelError("SKU", "SKU này đã tồn tại");
                    model.Categories = await _context.Categories.Where(c => c.IsActive).OrderBy(c => c.Name).ToListAsync();
                    model.Brands = await _context.Brands.Where(b => b.IsActive).OrderBy(b => b.Name).ToListAsync();
                    return View(model);
                }
            }

            var product = await _context.Products.FindAsync(id);
            if (product == null)
            {
                return NotFound();
            }

            if (model.HasExistingImeis && product.HasImei != model.HasImei)
            {
                ModelState.AddModelError("HasImei", "Không thể thay đổi IMEI khi đã có IMEI trong hệ thống");
                model.Categories = await _context.Categories.Where(c => c.IsActive).OrderBy(c => c.Name).ToListAsync();
                model.Brands = await _context.Brands.Where(b => b.IsActive).OrderBy(b => b.Name).ToListAsync();
                return View(model);
            }

            product.Name = model.Name;
            product.CategoryId = model.CategoryId;
            product.BrandId = model.BrandId;
            product.SKU = model.SKU;
            product.HasImei = model.HasImei;
            product.PurchasePrice = model.PurchasePrice;
            product.SalePrice = model.SalePrice;
            product.MinStock = model.MinStock;
            product.IsActive = model.IsActive;
            product.UpdatedAt = DateTime.Now;

            await _context.SaveChangesAsync();

            _logger.LogInformation("Product {Id} updated", id);
            TempData["Success"] = $"Đã cập nhật sản phẩm '{model.Name}' thành công";

            return RedirectToAction(nameof(Index));
        }

        model.Categories = await _context.Categories.Where(c => c.IsActive).OrderBy(c => c.Name).ToListAsync();
        model.Brands = await _context.Brands.Where(b => b.IsActive).OrderBy(b => b.Name).ToListAsync();
        return View(model);
    }

    [HttpGet]
    public async Task<IActionResult> Details(int id)
    {
        var product = await _context.Products
            .Include(p => p.Category)
            .Include(p => p.Brand)
            .Include(p => p.Stock)
            .Include(p => p.Imeis)
            .FirstOrDefaultAsync(p => p.ProductId == id);

        if (product == null)
        {
            return NotFound();
        }

        var model = new ProductDetailViewModel
        {
            ProductId = product.ProductId,
            Name = product.Name,
            CategoryName = product.Category?.Name ?? "",
            BrandName = product.Brand?.Name ?? "",
            SKU = product.SKU,
            HasImei = product.HasImei,
            PurchasePrice = product.PurchasePrice,
            SalePrice = product.SalePrice,
            StockQuantity = product.Stock?.Quantity ?? 0,
            MinStock = product.MinStock,
            IsActive = product.IsActive,
            Imeis = product.Imeis.Select(i => new ImeiListItem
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
    public async Task<IActionResult> Delete(int id)
    {
        var product = await _context.Products
            .Include(p => p.Stock)
            .FirstOrDefaultAsync(p => p.ProductId == id);

        if (product == null)
        {
            return NotFound();
        }

        if (product.Stock != null && product.Stock.Quantity > 0)
        {
            TempData["Error"] = $"Không thể xóa sản phẩm '{product.Name}' vì còn tồn kho";
            return RedirectToAction(nameof(Index));
        }

        var model = new ProductDetailViewModel
        {
            ProductId = product.ProductId,
            Name = product.Name,
            CategoryName = "",
            BrandName = "",
            SKU = product.SKU,
            IsActive = product.IsActive
        };

        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var product = await _context.Products.FindAsync(id);
        if (product == null)
        {
            return NotFound();
        }

        var stock = await _context.Stocks.FirstOrDefaultAsync(s => s.ProductId == id);
        if (stock != null)
        {
            _context.Stocks.Remove(stock);
        }

        _context.Products.Remove(product);
        await _context.SaveChangesAsync();

        _logger.LogInformation("Product {Id} deleted", id);
        TempData["Success"] = $"Đã xóa sản phẩm '{product.Name}' thành công";

        return RedirectToAction(nameof(Index));
    }

    private static string GetImeiStatusText(Models.Enums.ImeiStatus status) => status switch
    {
        Models.Enums.ImeiStatus.Available => "Khả dụng",
        Models.Enums.ImeiStatus.Sold => "Đã bán",
        Models.Enums.ImeiStatus.Warranty => "Bảo hành",
        Models.Enums.ImeiStatus.Returned => "Trả lại",
        _ => status.ToString()
    };
}
