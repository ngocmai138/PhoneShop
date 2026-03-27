using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PhoneShop.Data;
using PhoneShop.ViewModels;

namespace PhoneShop.Controllers;

[Authorize]
public class BrandsController : Controller
{
    private readonly ApplicationDbContext _context;
    private readonly ILogger<BrandsController> _logger;

    public BrandsController(ApplicationDbContext context, ILogger<BrandsController> logger)
    {
        _context = context;
        _logger = logger;
    }

    [HttpGet]
    public async Task<IActionResult> Index()
    {
        var brands = await _context.Brands
            .OrderBy(b => b.Name)
            .ToListAsync();

        return View(brands);
    }

    [HttpGet]
    public IActionResult Create()
    {
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(BrandViewModel model)
    {
        if (ModelState.IsValid)
        {
            var brand = new Models.Entities.Brand
            {
                Name = model.Name,
                Country = model.Country,
                IsActive = model.IsActive,
                CreatedAt = DateTime.Now
            };

            _context.Brands.Add(brand);
            await _context.SaveChangesAsync();

            _logger.LogInformation("Brand {Name} created", model.Name);
            TempData["Success"] = $"Đã thêm thương hiệu '{model.Name}' thành công";

            return RedirectToAction(nameof(Index));
        }

        return View(model);
    }

    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        var brand = await _context.Brands.FindAsync(id);
        if (brand == null)
        {
            return NotFound();
        }

        var model = new BrandViewModel
        {
            BrandId = brand.BrandId,
            Name = brand.Name,
            Country = brand.Country,
            IsActive = brand.IsActive
        };

        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, BrandViewModel model)
    {
        if (id != model.BrandId)
        {
            return NotFound();
        }

        if (ModelState.IsValid)
        {
            var brand = await _context.Brands.FindAsync(id);
            if (brand == null)
            {
                return NotFound();
            }

            brand.Name = model.Name;
            brand.Country = model.Country;
            brand.IsActive = model.IsActive;
            brand.UpdatedAt = DateTime.Now;

            await _context.SaveChangesAsync();

            _logger.LogInformation("Brand {Id} updated", id);
            TempData["Success"] = $"Đã cập nhật thương hiệu '{model.Name}' thành công";

            return RedirectToAction(nameof(Index));
        }

        return View(model);
    }

    [HttpGet]
    public async Task<IActionResult> Delete(int id)
    {
        var brand = await _context.Brands.FindAsync(id);
        if (brand == null)
        {
            return NotFound();
        }

        var productCount = await _context.Products.CountAsync(p => p.BrandId == id);
        if (productCount > 0)
        {
            TempData["Error"] = $"Không thể xóa thương hiệu '{brand.Name}' vì có {productCount} sản phẩm đang sử dụng";
            return RedirectToAction(nameof(Index));
        }

        return View(brand);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var brand = await _context.Brands.FindAsync(id);
        if (brand == null)
        {
            return NotFound();
        }

        _context.Brands.Remove(brand);
        await _context.SaveChangesAsync();

        _logger.LogInformation("Brand {Id} deleted", id);
        TempData["Success"] = $"Đã xóa thương hiệu '{brand.Name}' thành công";

        return RedirectToAction(nameof(Index));
    }
}
