using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PhoneShop.Data;
using PhoneShop.ViewModels;

namespace PhoneShop.Controllers;

[Authorize]
public class SuppliersController : Controller
{
    private readonly ApplicationDbContext _context;
    private readonly ILogger<SuppliersController> _logger;

    public SuppliersController(ApplicationDbContext context, ILogger<SuppliersController> logger)
    {
        _context = context;
        _logger = logger;
    }

    [HttpGet]
    public async Task<IActionResult> Index(string? search)
    {
        var query = _context.Suppliers.AsQueryable();

        if (!string.IsNullOrWhiteSpace(search))
        {
            query = query.Where(s => s.Name.Contains(search) || (s.Email != null && s.Email.Contains(search)));
        }

        var suppliers = await query
            .OrderBy(s => s.Name)
            .ToListAsync();

        ViewBag.Search = search;
        return View(suppliers);
    }

    [HttpGet]
    public IActionResult Create()
    {
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(SupplierViewModel model)
    {
        if (ModelState.IsValid)
        {
            var supplier = new Models.Entities.Supplier
            {
                Name = model.Name,
                Phone = model.Phone,
                Email = model.Email,
                Address = model.Address,
                IsActive = model.IsActive,
                CreatedAt = DateTime.Now
            };

            _context.Suppliers.Add(supplier);
            await _context.SaveChangesAsync();

            _logger.LogInformation("Supplier {Name} created", model.Name);
            TempData["Success"] = $"Đã thêm nhà cung cấp '{model.Name}' thành công";

            return RedirectToAction(nameof(Index));
        }

        return View(model);
    }

    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        var supplier = await _context.Suppliers.FindAsync(id);
        if (supplier == null)
        {
            return NotFound();
        }

        var model = new SupplierViewModel
        {
            SupplierId = supplier.SupplierId,
            Name = supplier.Name,
            Phone = supplier.Phone,
            Email = supplier.Email,
            Address = supplier.Address,
            IsActive = supplier.IsActive
        };

        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, SupplierViewModel model)
    {
        if (id != model.SupplierId)
        {
            return NotFound();
        }

        if (ModelState.IsValid)
        {
            var supplier = await _context.Suppliers.FindAsync(id);
            if (supplier == null)
            {
                return NotFound();
            }

            supplier.Name = model.Name;
            supplier.Phone = model.Phone;
            supplier.Email = model.Email;
            supplier.Address = model.Address;
            supplier.IsActive = model.IsActive;
            supplier.UpdatedAt = DateTime.Now;

            await _context.SaveChangesAsync();

            _logger.LogInformation("Supplier {Id} updated", id);
            TempData["Success"] = $"Đã cập nhật nhà cung cấp '{model.Name}' thành công";

            return RedirectToAction(nameof(Index));
        }

        return View(model);
    }

    [HttpGet]
    public async Task<IActionResult> Delete(int id)
    {
        var supplier = await _context.Suppliers.FindAsync(id);
        if (supplier == null)
        {
            return NotFound();
        }

        var hasImports = await _context.Imports.AnyAsync(i => i.SupplierId == id);
        if (hasImports)
        {
            TempData["Error"] = $"Không thể xóa nhà cung cấp '{supplier.Name}' vì có lịch sử nhập hàng";
            return RedirectToAction(nameof(Index));
        }

        return View(supplier);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var supplier = await _context.Suppliers.FindAsync(id);
        if (supplier == null)
        {
            return NotFound();
        }

        _context.Suppliers.Remove(supplier);
        await _context.SaveChangesAsync();

        _logger.LogInformation("Supplier {Id} deleted", id);
        TempData["Success"] = $"Đã xóa nhà cung cấp '{supplier.Name}' thành công";

        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> Details(int id)
    {
        var supplier = await _context.Suppliers
            .Include(s => s.Imports)
            .ThenInclude(i => i.Details)
            .ThenInclude(d => d.Product)
            .FirstOrDefaultAsync(s => s.SupplierId == id);

        if (supplier == null)
        {
            return NotFound();
        }

        return View(supplier);
    }
}
