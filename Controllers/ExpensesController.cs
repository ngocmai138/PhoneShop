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
public class ExpensesController : Controller
{
    private readonly ApplicationDbContext _context;
    private readonly ILogger<ExpensesController> _logger;

    public ExpensesController(ApplicationDbContext context, ILogger<ExpensesController> logger)
    {
        _context = context;
        _logger = logger;
    }

    public async Task<IActionResult> Index(string searchString, string category, DateTime? startDate, DateTime? endDate)
    {
        var query = _context.Expenses.AsQueryable();

        if (!string.IsNullOrEmpty(searchString))
        {
            query = query.Where(e => e.Description != null && e.Description.Contains(searchString));
        }

        if (!string.IsNullOrEmpty(category) && Enum.TryParse<ExpenseCategory>(category, out var expenseCategory))
        {
            query = query.Where(e => e.Category == expenseCategory);
        }

        if (startDate.HasValue)
        {
            query = query.Where(e => e.ExpenseDate >= startDate.Value);
        }

        if (endDate.HasValue)
        {
            query = query.Where(e => e.ExpenseDate <= endDate.Value.AddDays(1));
        }

        var expenses = await query.OrderByDescending(e => e.ExpenseDate).ToListAsync();

        ViewBag.CategoryList = new SelectList(Enum.GetValues<ExpenseCategory>());
        ViewBag.SearchString = searchString;
        ViewBag.Category = category;
        ViewBag.StartDate = startDate?.ToString("yyyy-MM-dd");
        ViewBag.EndDate = endDate?.ToString("yyyy-MM-dd");

        return View(expenses);
    }

    public IActionResult Create()
    {
        ViewData["Category"] = new SelectList(Enum.GetValues<ExpenseCategory>());
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("Category,Amount,ExpenseDate,Description")] Expense expense)
    {
        if (ModelState.IsValid)
        {
            expense.CreatedBy = User.Identity?.Name;
            expense.CreatedAt = DateTime.Now;
            _context.Expenses.Add(expense);
            await _context.SaveChangesAsync();
            TempData["Success"] = "Thêm chi phí thành công!";
            return RedirectToAction(nameof(Index));
        }

        ViewData["Category"] = new SelectList(Enum.GetValues<ExpenseCategory>());
        return View(expense);
    }

    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var expense = await _context.Expenses.FindAsync(id);
        if (expense == null)
        {
            return NotFound();
        }

        ViewData["Category"] = new SelectList(Enum.GetValues<ExpenseCategory>(), expense.Category);
        return View(expense);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, [Bind("ExpenseId,Category,Amount,ExpenseDate,Description")] Expense expense)
    {
        if (id != expense.ExpenseId)
        {
            return NotFound();
        }

        if (ModelState.IsValid)
        {
            var existingExpense = await _context.Expenses.FindAsync(id);
            if (existingExpense == null)
            {
                return NotFound();
            }

            existingExpense.Category = expense.Category;
            existingExpense.Amount = expense.Amount;
            existingExpense.ExpenseDate = expense.ExpenseDate;
            existingExpense.Description = expense.Description;

            await _context.SaveChangesAsync();
            TempData["Success"] = "Cập nhật chi phí thành công!";
            return RedirectToAction(nameof(Index));
        }

        ViewData["Category"] = new SelectList(Enum.GetValues<ExpenseCategory>(), expense.Category);
        return View(expense);
    }

    public async Task<IActionResult> Delete(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var expense = await _context.Expenses.FindAsync(id);
        if (expense == null)
        {
            return NotFound();
        }

        return View(expense);
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var expense = await _context.Expenses.FindAsync(id);
        if (expense != null)
        {
            _context.Expenses.Remove(expense);
            await _context.SaveChangesAsync();
            TempData["Success"] = "Xóa chi phí thành công!";
        }
        return RedirectToAction(nameof(Index));
    }
}