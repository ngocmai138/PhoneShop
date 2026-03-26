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
public class RetailController : Controller
{
    private readonly ApplicationDbContext _context;
    private readonly ILogger<RetailController> _logger;

    public RetailController(ApplicationDbContext context, ILogger<RetailController> logger)
    {
        _context = context;
        _logger = logger;
    }

    public async Task<IActionResult> Index(DateTime? date)
    {
        var targetDate = date ?? DateTime.Today;

        var transactions = await _context.RetailTransactions
            .Include(t => t.Items)
            .ThenInclude(i => i.Product)
            .Where(t => t.CreatedAt.Date == targetDate.Date)
            .OrderByDescending(t => t.CreatedAt)
            .ToListAsync();

        ViewBag.Date = targetDate.ToString("yyyy-MM-dd");
        return View(transactions);
    }

    public IActionResult New()
    {
        return View();
    }

    [HttpGet]
    public async Task<IActionResult> Search(string query)
    {
        if (string.IsNullOrWhiteSpace(query))
        {
            return Json(new List<object>());
        }

        // Search by transaction number or IMEI
        var transactions = await _context.RetailTransactions
            .Include(t => t.Items)
            .ThenInclude(i => i.Product)
            .Where(t => t.TransactionNumber.Contains(query))
            .Take(10)
            .ToListAsync();

        var imeiSearch = await _context.Imeis
            .Include(i => i.Product)
            .Where(i => i.ImeiNumber.Contains(query))
            .ToListAsync();

        var result = new List<object>();

        foreach (var t in transactions)
        {
            result.Add(new
            {
                type = "transaction",
                id = t.TransactionId,
                number = t.TransactionNumber,
                total = t.Total,
                date = t.CreatedAt.ToString("dd/MM/yyyy HH:mm"),
                customerName = t.CustomerName
            });
        }

        foreach (var imei in imeiSearch)
        {
            var transactionItem = await _context.RetailTransactionItems
                .Include(i => i.Transaction)
                .FirstOrDefaultAsync(i => i.ImeiId == imei.ImeiId);

            result.Add(new
            {
                type = "imei",
                id = imei.ImeiId,
                imei = imei.ImeiNumber,
                status = imei.Status.ToString(),
                productName = imei.Product.Name,
                transactionNumber = transactionItem?.Transaction?.TransactionNumber,
                soldAt = imei.SoldAt?.ToString("dd/MM/yyyy HH:mm")
            });
        }

        return Json(result);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("CustomerName,CustomerPhone,Notes,PaymentMethod,AmountPaid")] RetailTransaction transaction)
    {
        if (ModelState.IsValid)
        {
            transaction.TransactionNumber = GenerateTransactionNumber();
            transaction.Status = RetailTransactionStatus.Completed;
            transaction.CreatedBy = User.Identity?.Name;
            
            // Calculate totals
            transaction.Subtotal = 0; // Will be updated when items are added
            transaction.Tax = 0;
            transaction.Total = 0;
            transaction.Change = 0;

            _context.RetailTransactions.Add(transaction);
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(AddItem), new { id = transaction.TransactionId });
        }

        return View(transaction);
    }

    public async Task<IActionResult> AddItem(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var transaction = await _context.RetailTransactions
            .Include(t => t.Items)
            .ThenInclude(i => i.Product)
            .FirstOrDefaultAsync(t => t.TransactionId == id);

        if (transaction == null)
        {
            return NotFound();
        }

        ViewData["ProductId"] = new SelectList(_context.Products.Where(p => p.IsActive), "ProductId", "Name");
        return View(transaction);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> AddItem([Bind("TransactionId,ProductId,Quantity,UnitPrice,Discount,ImeiId")] RetailTransactionItem item)
    {
        var product = await _context.Products.FindAsync(item.ProductId);
        if (product == null)
        {
            return NotFound();
        }

        // If product has IMEI and no IMEI selected, check availability
        if (product.HasImei && item.ImeiId == null)
        {
            ModelState.AddModelError("", "Vui lòng chọn IMEI cho sản phẩm điện thoại");
            
            var transaction = await _context.RetailTransactions
                .Include(t => t.Items)
                .ThenInclude(i => i.Product)
                .FirstOrDefaultAsync(t => t.TransactionId == item.TransactionId);
            
            ViewData["ProductId"] = new SelectList(_context.Products.Where(p => p.IsActive), "ProductId", "Name");
            return View(transaction);
        }

        // Validate IMEI availability
        if (item.ImeiId.HasValue)
        {
            var imei = await _context.Imeis.FindAsync(item.ImeiId);
            if (imei == null || imei.Status != ImeiStatus.Available)
            {
                ModelState.AddModelError("", "IMEI không khả dụng");
                
                var transaction = await _context.RetailTransactions
                    .Include(t => t.Items)
                    .ThenInclude(i => i.Product)
                    .FirstOrDefaultAsync(t => t.TransactionId == item.TransactionId);
                
                ViewData["ProductId"] = new SelectList(_context.Products.Where(p => p.IsActive), "ProductId", "Name");
                return View(transaction);
            }
        }

        // If product doesn't have IMEI but IMEI is provided, that's an error
        if (!product.HasImei && item.ImeiId.HasValue)
        {
            ModelState.AddModelError("", "Sản phẩm này không yêu cầu IMEI");
            
            var transaction = await _context.RetailTransactions
                .Include(t => t.Items)
                .ThenInclude(i => i.Product)
                .FirstOrDefaultAsync(t => t.TransactionId == item.TransactionId);
            
            ViewData["ProductId"] = new SelectList(_context.Products.Where(p => p.IsActive), "ProductId", "Name");
            return View(transaction);
        }

        item.Total = (item.UnitPrice - item.Discount) * item.Quantity;
        _context.RetailTransactionItems.Add(item);

        // Update order totals
        await UpdateTransactionTotals(item.TransactionId);

        // Deduct inventory
        await DeductInventory(item);

        // Update IMEI status if applicable
        if (item.ImeiId.HasValue)
        {
            var imei = await _context.Imeis.FindAsync(item.ImeiId);
            if (imei != null)
            {
                imei.Status = ImeiStatus.Sold;
                imei.SoldAt = DateTime.Now;
            }
        }

        await _context.SaveChangesAsync();
        
        // Check if this was the last item (user clicked "Complete Sale" or similar)
        return RedirectToAction(nameof(AddItem), new { id = item.TransactionId });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> CompleteSale(int transactionId, decimal amountPaid, PaymentMethod paymentMethod)
    {
        var transaction = await _context.RetailTransactions
            .Include(t => t.Items)
            .FirstOrDefaultAsync(t => t.TransactionId == transactionId);

        if (transaction == null)
        {
            return NotFound();
        }

        if (!transaction.Items.Any())
        {
            ModelState.AddModelError("", "Cần ít nhất một sản phẩm");
            return RedirectToAction(nameof(AddItem), new { id = transactionId });
        }

        transaction.AmountPaid = amountPaid;
        transaction.PaymentMethod = paymentMethod;
        transaction.Total = transaction.Subtotal - transaction.Discount + transaction.Tax;
        transaction.Change = amountPaid - transaction.Total;

        if (transaction.Change < 0)
        {
            ModelState.AddModelError("", "Số tiền thanh toán không đủ");
            return RedirectToAction(nameof(AddItem), new { id = transactionId });
        }

        transaction.UpdatedAt = DateTime.Now;
        await _context.SaveChangesAsync();

        return RedirectToAction(nameof(Details), new { id = transactionId });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> RemoveItem(int itemId, int transactionId)
    {
        var item = await _context.RetailTransactionItems
            .Include(i => i.Imei)
            .FirstOrDefaultAsync(i => i.ItemId == itemId);

        if (item == null)
        {
            return NotFound();
        }

        // Restore IMEI if applicable
        if (item.ImeiId.HasValue && item.Imei != null)
        {
            item.Imei.Status = ImeiStatus.Available;
            item.Imei.SoldAt = null;
        }

        // Restore inventory
        var stock = await _context.Stocks.FirstOrDefaultAsync(s => s.ProductId == item.ProductId);
        if (stock != null)
        {
            stock.Quantity += item.Quantity;
        }

        _context.RetailTransactionItems.Remove(item);
        
        await UpdateTransactionTotals(transactionId);
        await _context.SaveChangesAsync();

        return RedirectToAction(nameof(AddItem), new { id = transactionId });
    }

    private async Task DeductInventory(RetailTransactionItem item)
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
                ReferenceId = item.TransactionId,
                ReferenceType = "RetailTransaction",
                UserId = User.Identity?.Name
            });
        }
    }

    private async Task UpdateTransactionTotals(int transactionId)
    {
        var transaction = await _context.RetailTransactions
            .Include(t => t.Items)
            .FirstOrDefaultAsync(t => t.TransactionId == transactionId);

        if (transaction != null)
        {
            transaction.Subtotal = transaction.Items.Sum(i => i.Total);
            transaction.Total = transaction.Subtotal - transaction.Discount + transaction.Tax;
        }
    }

    private string GenerateTransactionNumber()
    {
        return $"RT{DateTime.Now:yyyyMMddHHmmss}";
    }

    public async Task<IActionResult> Details(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var transaction = await _context.RetailTransactions
            .Include(t => t.Items)
            .ThenInclude(i => i.Product)
            .Include(t => t.Items)
            .ThenInclude(i => i.Imei)
            .FirstOrDefaultAsync(t => t.TransactionId == id);

        if (transaction == null)
        {
            return NotFound();
        }

        return View(transaction);
    }

    [HttpGet]
    public async Task<IActionResult> GetAvailableImeis(int productId)
    {
        var imeis = await _context.Imeis
            .Where(i => i.ProductId == productId && i.Status == ImeiStatus.Available)
            .Select(i => new { id = i.ImeiId, imei = i.ImeiNumber })
            .ToListAsync();

        return Json(imeis);
    }

    [HttpGet]
    public async Task<IActionResult> GetProductInfo(int productId)
    {
        var product = await _context.Products.FindAsync(productId);
        if (product == null)
        {
            return NotFound();
        }

        var stock = await _context.Stocks.FirstOrDefaultAsync(s => s.ProductId == productId);

        return Json(new
        {
            salePrice = product.SalePrice,
            hasImei = product.HasImei,
            availableQuantity = stock?.AvailableQuantity ?? 0
        });
    }

    [HttpGet]
    public async Task<IActionResult> GetProducts(string query)
    {
        if (string.IsNullOrWhiteSpace(query))
        {
            var products = await _context.Products
                .Include(p => p.Stock)
                .Where(p => p.IsActive)
                .Take(20)
                .Select(p => new
                {
                    id = p.ProductId,
                    name = p.Name,
                    sku = p.SKU,
                    price = p.SalePrice,
                    hasImei = p.HasImei,
                    stock = p.Stock != null ? p.Stock.AvailableQuantity : 0
                })
                .ToListAsync();
            
            return Json(products);
        }

        var searchResults = await _context.Products
            .Include(p => p.Stock)
            .Where(p => p.IsActive && (p.Name.Contains(query) || (p.SKU != null && p.SKU.Contains(query))))
            .Take(20)
            .Select(p => new
            {
                id = p.ProductId,
                name = p.Name,
                sku = p.SKU,
                price = p.SalePrice,
                hasImei = p.HasImei,
                stock = p.Stock != null ? p.Stock.AvailableQuantity : 0
            })
            .ToListAsync();

        return Json(searchResults);
    }
}
