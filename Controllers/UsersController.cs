using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using PhoneShop.Models;
using PhoneShop.ViewModels;

namespace PhoneShop.Controllers;

[Authorize(Roles = "Admin")]
public class UsersController : Controller
{
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly RoleManager<IdentityRole> _roleManager;
    private readonly ILogger<UsersController> _logger;

    public UsersController(
        UserManager<ApplicationUser> userManager,
        RoleManager<IdentityRole> roleManager,
        ILogger<UsersController> logger)
    {
        _userManager = userManager;
        _roleManager = roleManager;
        _logger = logger;
    }

    [HttpGet]
    public async Task<IActionResult> Index()
    {
        var users = await _userManager.Users
            .Select(u => new UserViewModel
            {
                Id = u.Id,
                Email = u.Email!,
                FullName = u.FullName,
                IsLocked = u.LockoutEnd.HasValue && u.LockoutEnd > DateTime.Now,
                EmailConfirmed = u.EmailConfirmed,
                Roles = new List<string>()
            })
            .ToListAsync();

        foreach (var user in users)
        {
            var appUser = await _userManager.FindByIdAsync(user.Id);
            if (appUser != null)
            {
                user.Roles = await _userManager.GetRolesAsync(appUser) as IList<string> ?? new List<string>();
            }
        }

        return View(users);
    }

    [HttpGet]
    public async Task<IActionResult> Create()
    {
        var roles = await _roleManager.Roles.Select(r => r.Name!).ToListAsync();
        var model = new CreateUserViewModel();
        ViewBag.Roles = roles;
        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(CreateUserViewModel model)
    {
        if (ModelState.IsValid)
        {
            var user = new ApplicationUser
            {
                UserName = model.Email,
                Email = model.Email,
                FullName = model.FullName,
                CreatedAt = DateTime.Now
            };

            var result = await _userManager.CreateAsync(user, model.Password);

            if (result.Succeeded)
            {
                _logger.LogInformation("Admin created new user {Email}", model.Email);

                if (!string.IsNullOrEmpty(model.Role))
                {
                    await _userManager.AddToRoleAsync(user, model.Role);
                }

                TempData["Success"] = $"Đã tạo người dùng {model.Email} thành công";
                return RedirectToAction(nameof(Index));
            }

            foreach (var error in result.Errors)
            {
                ModelState.AddModelError(string.Empty, error.Description);
            }
        }

        var roles = await _roleManager.Roles.Select(r => r.Name!).ToListAsync();
        ViewBag.Roles = roles;
        return View(model);
    }

    [HttpGet]
    public async Task<IActionResult> Edit(string id)
    {
        var user = await _userManager.FindByIdAsync(id);
        if (user == null)
        {
            return NotFound();
        }

        var roles = await _userManager.GetRolesAsync(user);
        var currentUserId = _userManager.GetUserId(User);

        var model = new EditUserViewModel
        {
            Id = user.Id,
            Email = user.Email!,
            FullName = user.FullName,
            IsLocked = user.LockoutEnd.HasValue && user.LockoutEnd > DateTime.Now,
            Role = roles.FirstOrDefault() ?? "",
            IsCurrentUser = user.Id == currentUserId
        };

        ViewBag.AllRoles = await _roleManager.Roles.Select(r => r.Name!).ToListAsync();
        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(EditUserViewModel model)
    {
        if (ModelState.IsValid)
        {
            var user = await _userManager.FindByIdAsync(model.Id);
            if (user == null)
            {
                return NotFound();
            }

            user.FullName = model.FullName;

            if (model.IsLocked && (!user.LockoutEnd.HasValue || user.LockoutEnd <= DateTime.Now))
            {
                await _userManager.SetLockoutEndDateAsync(user, DateTime.Now.AddYears(100));
            }
            else if (!model.IsLocked && user.LockoutEnd.HasValue && user.LockoutEnd > DateTime.Now)
            {
                await _userManager.SetLockoutEndDateAsync(user, DateTime.Now.AddMinutes(-1));
            }

            var currentRoles = await _userManager.GetRolesAsync(user);
            if (currentRoles.Any() && !currentRoles.Contains(model.Role))
            {
                await _userManager.RemoveFromRolesAsync(user, currentRoles);
            }

            if (!string.IsNullOrEmpty(model.Role) && !currentRoles.Contains(model.Role))
            {
                await _userManager.AddToRoleAsync(user, model.Role);
            }

            var result = await _userManager.UpdateAsync(user);

            if (result.Succeeded)
            {
                _logger.LogInformation("Admin updated user {Email}", model.Email);
                TempData["Success"] = $"Đã cập nhật người dùng {model.Email} thành công";
                return RedirectToAction(nameof(Index));
            }

            foreach (var error in result.Errors)
            {
                ModelState.AddModelError(string.Empty, error.Description);
            }
        }

        ViewBag.AllRoles = await _roleManager.Roles.Select(r => r.Name!).ToListAsync();
        return View(model);
    }

    [HttpGet]
    public async Task<IActionResult> Delete(string id)
    {
        var user = await _userManager.FindByIdAsync(id);
        if (user == null)
        {
            return NotFound();
        }

        var currentUserId = _userManager.GetUserId(User);
        if (user.Id == currentUserId)
        {
            TempData["Error"] = "Bạn không thể xóa tài khoản của chính mình";
            return RedirectToAction(nameof(Index));
        }

        var model = new UserViewModel
        {
            Id = user.Id,
            Email = user.Email!,
            FullName = user.FullName,
            IsLocked = user.LockoutEnd.HasValue && user.LockoutEnd > DateTime.Now,
            Roles = await _userManager.GetRolesAsync(user) as IList<string> ?? new List<string>()
        };

        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(string id)
    {
        var user = await _userManager.FindByIdAsync(id);
        if (user == null)
        {
            return NotFound();
        }

        var currentUserId = _userManager.GetUserId(User);
        if (user.Id == currentUserId)
        {
            TempData["Error"] = "Bạn không thể xóa tài khoản của chính mình";
            return RedirectToAction(nameof(Index));
        }

        var result = await _userManager.DeleteAsync(user);

        if (result.Succeeded)
        {
            _logger.LogInformation("Admin deleted user {Email}", user.Email);
            TempData["Success"] = $"Đã xóa người dùng {user.Email} thành công";
            return RedirectToAction(nameof(Index));
        }

        TempData["Error"] = "Không thể xóa người dùng. Vui lòng thử lại.";
        return RedirectToAction(nameof(Index));
    }
}
