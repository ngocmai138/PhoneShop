using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using PhoneShop.Data;
using PhoneShop.Models.Entities;
using PhoneShop.Models.Enums;
using PhoneShop.ViewModels;
using System.Globalization;

namespace PhoneShop.Controllers;

[Authorize]
public class ReportsController : Controller
{
    private readonly ApplicationDbContext _context;
    private readonly ILogger<ReportsController> _logger;

    public ReportsController(ApplicationDbContext context, ILogger<ReportsController> logger)
    {
        _context = context;
        _logger = logger;
    }

    public IActionResult Index()
    {
        return View();
    }

    public async Task<IActionResult> AgentStock(string category, string brand)
    {
        var query = _context.Stocks
            .Include(s => s.Product)
            .ThenInclude(p => p != null ? p.Category : null)
            .Include(s => s.Product)
            .ThenInclude(p => p != null ? p.Brand : null)
            .Where(s => s.Product != null && s.Product.IsActive);

        if (!string.IsNullOrEmpty(category) && int.TryParse(category, out int catId))
        {
            query = query.Where(s => s.Product != null && s.Product.CategoryId == catId);
        }

        if (!string.IsNullOrEmpty(brand) && int.TryParse(brand, out int brandId))
        {
            query = query.Where(s => s.Product != null && s.Product.BrandId == brandId);
        }

        var stocks = await query.ToListAsync();

        ViewBag.Categories = new SelectList(_context.Categories.Where(c => c.IsActive), "CategoryId", "Name");
        ViewBag.Brands = new SelectList(_context.Brands.Where(b => b.IsActive), "BrandId", "Name");
        ViewBag.Category = category;
        ViewBag.Brand = brand;

        return View(stocks);
    }

    public async Task<IActionResult> AgentOutput(DateTime? startDate, DateTime? endDate)
    {
        var query = _context.WholesaleOrders
            .Include(o => o.Items)
            .ThenInclude(i => i.Product)
            .Where(o => o.Status == WholesaleOrderStatus.Confirmed || 
                        o.Status == WholesaleOrderStatus.Shipped || 
                        o.Status == WholesaleOrderStatus.Completed);

        if (startDate.HasValue)
        {
            query = query.Where(o => o.CreatedAt >= startDate.Value);
        }

        if (endDate.HasValue)
        {
            query = query.Where(o => o.CreatedAt <= endDate.Value.AddDays(1));
        }

        var orders = await query.OrderByDescending(o => o.CreatedAt).ToListAsync();

        ViewBag.StartDate = startDate?.ToString("yyyy-MM-dd");
        ViewBag.EndDate = endDate?.ToString("yyyy-MM-dd");

        return View(orders);
    }

    public async Task<IActionResult> CompanyImportExport(DateTime? startDate, DateTime? endDate, int? productId)
    {
        var query = _context.InventoryMovements
            .Include(m => m.Product)
            .AsQueryable();

        if (startDate.HasValue)
        {
            query = query.Where(m => m.Timestamp >= startDate.Value);
        }

        if (endDate.HasValue)
        {
            query = query.Where(m => m.Timestamp <= endDate.Value.AddDays(1));
        }

        if (productId.HasValue)
        {
            query = query.Where(m => m.ProductId == productId.Value);
        }

        var movements = await query.OrderByDescending(m => m.Timestamp).ToListAsync();

        ViewBag.StartDate = startDate?.ToString("yyyy-MM-dd");
        ViewBag.EndDate = endDate?.ToString("yyyy-MM-dd");
        ViewBag.Products = new SelectList(_context.Products.Where(p => p.IsActive), "ProductId", "Name");
        ViewBag.ProductId = productId;

        return View(movements);
    }

    public async Task<IActionResult> SalesByDay(DateTime? startDate, DateTime? endDate)
    {
        var start = startDate ?? DateTime.Today.AddDays(-30);
        var end = endDate ?? DateTime.Today;

        var retailSales = await _context.RetailTransactions
            .Where(t => t.Status == RetailTransactionStatus.Completed && t.CreatedAt >= start && t.CreatedAt <= end.AddDays(1))
            .ToListAsync();

        var wholesaleSales = await _context.WholesaleOrders
            .Where(o => (o.Status == WholesaleOrderStatus.Confirmed || o.Status == WholesaleOrderStatus.Completed) && o.CreatedAt >= start && o.CreatedAt <= end.AddDays(1))
            .ToListAsync();

        var salesByDay = retailSales
            .Concat(wholesaleSales.Select(w => new RetailTransaction { CreatedAt = w.CreatedAt, Total = w.Total }))
            .GroupBy(t => t.CreatedAt.Date)
            .Select(g => new SalesByDayViewModel
            {
                Date = g.Key,
                TransactionCount = g.Count(),
                TotalRevenue = g.Sum(t => t.Total)
            })
            .OrderByDescending(s => s.Date)
            .ToList();

        ViewBag.StartDate = start.ToString("yyyy-MM-dd");
        ViewBag.EndDate = end.ToString("yyyy-MM-dd");

        return View(salesByDay);
    }

    public async Task<IActionResult> SalesByEmployee(DateTime? startDate, DateTime? endDate)
    {
        var start = startDate ?? DateTime.Today.AddDays(-30);
        var end = endDate ?? DateTime.Today;

        var sales = await _context.RetailTransactions
            .Where(t => t.Status == RetailTransactionStatus.Completed && t.CreatedAt >= start && t.CreatedAt <= end.AddDays(1) && t.CreatedBy != null)
            .ToListAsync();

        var byEmployee = sales
            .GroupBy(t => t.CreatedBy)
            .Select(g => new SalesByEmployeeViewModel
            {
                Employee = g.Key ?? "Unknown",
                TransactionCount = g.Count(),
                TotalRevenue = g.Sum(t => t.Total)
            })
            .OrderByDescending(s => s.TotalRevenue)
            .ToList();

        ViewBag.StartDate = start.ToString("yyyy-MM-dd");
        ViewBag.EndDate = end.ToString("yyyy-MM-dd");

        return View(byEmployee);
    }

    public async Task<IActionResult> Revenue(string period, DateTime? startDate, DateTime? endDate)
    {
        ViewBag.Period = period ?? "day";
        ViewBag.StartDate = startDate?.ToString("yyyy-MM-dd") ?? DateTime.Today.AddDays(-30).ToString("yyyy-MM-dd");
        ViewBag.EndDate = endDate?.ToString("yyyy-MM-dd") ?? DateTime.Today.ToString("yyyy-MM-dd");

        var start = startDate ?? DateTime.Today.AddDays(-30);
        var end = endDate ?? DateTime.Today;

        var retailSales = await _context.RetailTransactions
            .Where(t => t.Status == RetailTransactionStatus.Completed && t.CreatedAt >= start && t.CreatedAt <= end.AddDays(1))
            .ToListAsync();

        var wholesaleSales = await _context.WholesaleOrders
            .Where(o => (o.Status == WholesaleOrderStatus.Confirmed || o.Status == WholesaleOrderStatus.Completed) && o.CreatedAt >= start && o.CreatedAt <= end.AddDays(1))
            .ToListAsync();

        var allSales = retailSales.Concat(wholesaleSales.Select(w => new RetailTransaction { CreatedAt = w.CreatedAt, Total = w.Total })).ToList();

        List<RevenueViewModel> result;
        string periodLabel;

        switch (period)
        {
            case "month":
                result = allSales
                    .GroupBy(t => new { t.CreatedAt.Year, t.CreatedAt.Month })
                    .Select(g => new RevenueViewModel
                    {
                        Period = $"{g.Key.Year}-{g.Key.Month:D2}",
                        TotalRevenue = g.Sum(t => t.Total),
                        TransactionCount = g.Count()
                    })
                    .OrderByDescending(r => r.Period)
                    .ToList();
                periodLabel = "Tháng";
                break;
            case "year":
                result = allSales
                    .GroupBy(t => t.CreatedAt.Year)
                    .Select(g => new RevenueViewModel
                    {
                        Period = g.Key.ToString(),
                        TotalRevenue = g.Sum(t => t.Total),
                        TransactionCount = g.Count()
                    })
                    .OrderByDescending(r => r.Period)
                    .ToList();
                periodLabel = "Năm";
                break;
            default:
                result = allSales
                    .GroupBy(t => t.CreatedAt.Date)
                    .Select(g => new RevenueViewModel
                    {
                        Period = g.Key.ToString("dd/MM/yyyy"),
                        TotalRevenue = g.Sum(t => t.Total),
                        TransactionCount = g.Count()
                    })
                    .OrderByDescending(r => r.Period)
                    .ToList();
                periodLabel = "Ngày";
                break;
        }

        ViewBag.PeriodLabel = periodLabel;
        ViewBag.Result = result;

        return View(result);
    }
}