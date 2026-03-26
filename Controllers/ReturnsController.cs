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
public class ReturnsController : Controller
{
    private readonly ApplicationDbContext _context;
    private readonly ILogger<ReturnsController> _logger;

    public ReturnsController(ApplicationDbContext context, ILogger<ReturnsController> logger)
    {
        _context = context;
        _logger = logger;
    }

    public async Task<IActionResult> Index(string searchString, string status, DateTime? startDate, DateTime? endDate)
    {
        var query = _context.ReturnRequests
            .Include(r => r.RetailTransaction)
            .Include(r => r.WholesaleOrder)
            .Include(r => r.Items)
            .ThenInclude(i => i.Product)
            .AsQueryable();

        if (!string.IsNullOrEmpty(searchString))
        {
            query = query.Where(r => r.ReturnNumber.Contains(searchString) ||
                (r.CustomerName != null && r.CustomerName.Contains(searchString)));
        }

        if (!string.IsNullOrEmpty(status) && Enum.TryParse<ReturnStatus>(status, out var returnStatus))
        {
            query = query.Where(r => r.Status == returnStatus);
        }

        if (startDate.HasValue)
        {
            query = query.Where(r => r.CreatedAt >= startDate.Value);
        }

        if (endDate.HasValue)
        {
            query = query.Where(r => r.CreatedAt <= endDate.Value.AddDays(1));
        }

        var returns = await query.OrderByDescending(r => r.CreatedAt).ToListAsync();

        ViewBag.StatusList = new SelectList(Enum.GetValues<ReturnStatus>());
        ViewBag.SearchString = searchString;
        ViewBag.Status = status;
        ViewBag.StartDate = startDate?.ToString("yyyy-MM-dd");
        ViewBag.EndDate = endDate?.ToString("yyyy-MM-dd");

        return View(returns);
    }

    public async Task<IActionResult> Details(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var returnRequest = await _context.ReturnRequests
            .Include(r => r.RetailTransaction)
            .Include(r => r.WholesaleOrder)
            .Include(r => r.Items)
            .ThenInclude(i => i.Product)
            .Include(r => r.Items)
            .ThenInclude(i => i.Imei)
            .FirstOrDefaultAsync(r => r.ReturnId == id);

        if (returnRequest == null)
        {
            return NotFound();
        }

        return View(returnRequest);
    }

    public IActionResult Create()
    {
        ViewData["ReturnReason"] = new SelectList(Enum.GetValues<ReturnReason>());
        ViewData["RefundMethod"] = new SelectList(Enum.GetValues<RefundMethod>());
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("Type,RetailTransactionId,WholesaleOrderId,CustomerName,CustomerPhone,Reason,ReasonDescription,RefundAmount,RefundMethod,Notes")] ReturnRequest returnRequest)
    {
        if (ModelState.IsValid)
        {
            returnRequest.ReturnNumber = GenerateReturnNumber();
            returnRequest.Status = ReturnStatus.Pending;
            returnRequest.CreatedBy = User.Identity?.Name;
            
            _context.ReturnRequests.Add(returnRequest);
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Edit), new { id = returnRequest.ReturnId });
        }

        ViewData["ReturnReason"] = new SelectList(Enum.GetValues<ReturnReason>());
        ViewData["RefundMethod"] = new SelectList(Enum.GetValues<RefundMethod>());
        return View(returnRequest);
    }

    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var returnRequest = await _context.ReturnRequests
            .Include(r => r.Items)
            .ThenInclude(i => i.Product)
            .FirstOrDefaultAsync(r => r.ReturnId == id);

        if (returnRequest == null)
        {
            return NotFound();
        }

        ViewData["ReturnReason"] = new SelectList(Enum.GetValues<ReturnReason>());
        ViewData["RefundMethod"] = new SelectList(Enum.GetValues<RefundMethod>());
        return View(returnRequest);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, [Bind("ReturnId,Reason,ReasonDescription,RefundAmount,RefundMethod,Notes")] ReturnRequest returnRequest)
    {
        if (id != returnRequest.ReturnId)
        {
            return NotFound();
        }

        var existingReturn = await _context.ReturnRequests.FindAsync(id);
        if (existingReturn == null)
        {
            return NotFound();
        }

        existingReturn.Reason = returnRequest.Reason;
        existingReturn.ReasonDescription = returnRequest.ReasonDescription;
        existingReturn.RefundAmount = returnRequest.RefundAmount;
        existingReturn.RefundMethod = returnRequest.RefundMethod;
        existingReturn.Notes = returnRequest.Notes;
        existingReturn.UpdatedAt = DateTime.Now;

        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> LookupTransaction(string transactionNumber)
    {
        var transaction = await _context.RetailTransactions
            .Include(t => t.Items)
            .ThenInclude(i => i.Product)
            .FirstOrDefaultAsync(t => t.TransactionNumber == transactionNumber);

        if (transaction == null)
        {
            return Json(new { error = "Không tìm thấy giao dịch" });
        }

        return Json(new
        {
            id = transaction.TransactionId,
            number = transaction.TransactionNumber,
            date = transaction.CreatedAt.ToString("dd/MM/yyyy HH:mm"),
            customerName = transaction.CustomerName,
            customerPhone = transaction.CustomerPhone,
            total = transaction.Total,
            items = transaction.Items.Select(i => new
            {
                id = i.ItemId,
                productName = i.Product.Name,
                quantity = i.Quantity,
                unitPrice = i.UnitPrice,
                total = i.Total,
                imeiId = i.ImeiId,
                imei = i.Imei?.ImeiNumber
            })
        });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> AddItem([Bind("ReturnId,RetailTransactionItemId,ProductId,Quantity,UnitPrice,Total,ImeiId,Condition,Notes")] ReturnItem item)
    {
        var returnRequest = await _context.ReturnRequests.FindAsync(item.ReturnId);
        if (returnRequest == null)
        {
            return NotFound();
        }

        _context.ReturnItems.Add(item);

        // Update return request totals
        await UpdateReturnTotals(item.ReturnId);

        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Edit), new { id = item.ReturnId });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> RemoveItem(int itemId, int returnId)
    {
        var item = await _context.ReturnItems.FindAsync(itemId);
        if (item != null)
        {
            _context.ReturnItems.Remove(item);
            await UpdateReturnTotals(returnId);
            await _context.SaveChangesAsync();
        }

        return RedirectToAction(nameof(Edit), new { id = returnId });
    }

    private async Task UpdateReturnTotals(int returnId)
    {
        var returnRequest = await _context.ReturnRequests
            .Include(r => r.Items)
            .FirstOrDefaultAsync(r => r.ReturnId == returnId);

        if (returnRequest != null)
        {
            returnRequest.RefundAmount = returnRequest.Items.Sum(i => i.Total);
        }
    }

    private string GenerateReturnNumber()
    {
        return $"RTN{DateTime.Now:yyyyMMddHHmmss}";
    }

    public async Task<IActionResult> Approve(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var returnRequest = await _context.ReturnRequests
            .Include(r => r.Items)
            .ThenInclude(i => i.Imei)
            .FirstOrDefaultAsync(r => r.ReturnId == id);

        if (returnRequest == null)
        {
            return NotFound();
        }

        return View(returnRequest);
    }

    [HttpPost, ActionName("Approve")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ApproveConfirmed(int id)
    {
        var returnRequest = await _context.ReturnRequests
            .Include(r => r.Items)
            .ThenInclude(i => i.Imei)
            .FirstOrDefaultAsync(r => r.ReturnId == id);

        if (returnRequest == null)
        {
            return NotFound();
        }

        // Process each returned item
        foreach (var item in returnRequest.Items)
        {
            // Restore inventory
            var stock = await _context.Stocks.FirstOrDefaultAsync(s => s.ProductId == item.ProductId);
            if (stock != null)
            {
                stock.Quantity += item.Quantity;

                _context.InventoryMovements.Add(new InventoryMovement
                {
                    ProductId = item.ProductId,
                    MovementType = Models.Enums.MovementType.Return,
                    Quantity = item.Quantity,
                    ReferenceId = returnRequest.ReturnId,
                    ReferenceType = "ReturnRequest",
                    UserId = User.Identity?.Name
                });
            }

            // Restore IMEI if applicable
            if (item.ImeiId.HasValue && item.Imei != null)
            {
                item.Imei.Status = ImeiStatus.Available;
                item.Imei.SoldAt = null;
            }
        }

        returnRequest.Status = ReturnStatus.Approved;
        returnRequest.ProcessedBy = User.Identity?.Name;
        returnRequest.ProcessedAt = DateTime.Now;
        returnRequest.UpdatedAt = DateTime.Now;

        // If this was a retail transaction, update the transaction status
        if (returnRequest.RetailTransactionId.HasValue)
        {
            var transaction = await _context.RetailTransactions.FindAsync(returnRequest.RetailTransactionId);
            if (transaction != null)
            {
                transaction.Status = RetailTransactionStatus.Refunded;
            }
        }

        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Reject(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var returnRequest = await _context.ReturnRequests.FindAsync(id);
        if (returnRequest == null)
        {
            return NotFound();
        }

        return View(returnRequest);
    }

    [HttpPost, ActionName("Reject")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> RejectConfirmed(int id)
    {
        var returnRequest = await _context.ReturnRequests.FindAsync(id);
        if (returnRequest == null)
        {
            return NotFound();
        }

        returnRequest.Status = ReturnStatus.Rejected;
        returnRequest.ProcessedBy = User.Identity?.Name;
        returnRequest.ProcessedAt = DateTime.Now;
        returnRequest.UpdatedAt = DateTime.Now;

        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }
}
