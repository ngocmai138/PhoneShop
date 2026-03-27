using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PhoneShop.Data;
using PhoneShop.Models;

namespace PhoneShop.Controllers;

public class HomeController : Controller
{
    private readonly ILogger<HomeController> _logger;
    private readonly ApplicationDbContext _context;

    public HomeController(ILogger<HomeController> logger, ApplicationDbContext context)
    {
        _logger = logger;
        _context = context;
    }

    public async Task<IActionResult> Index()
    {
        ViewBag.TotalProducts = await _context.Products.CountAsync(p => p.IsActive);
        ViewBag.TotalStock = await _context.Stocks.SumAsync(s => s.Quantity);
        ViewBag.LowStockCount = await _context.Stocks
            .Include(s => s.Product)
            .CountAsync(s => s.Quantity - s.ReservedQuantity <= s.Product.MinStock && (s.Quantity - s.ReservedQuantity) > 0);
        ViewBag.RecentImports = await _context.Imports
            .Where(i => i.ImportDate >= DateTime.Now.AddDays(-7))
            .CountAsync();

        return View();
    }

    public IActionResult Privacy()
    {
        return View();
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}
