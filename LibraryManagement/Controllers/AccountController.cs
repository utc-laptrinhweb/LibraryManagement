using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using LibraryManagement.Data;
using LibraryManagement.DTOs;

namespace LibraryManagement.Controllers;

/// <summary>
/// MVC Controller — Đăng nhập, Đăng ký, Đăng xuất (Razor Views)
/// </summary>
public class AccountController : Controller
{
    private readonly LibraryDbContext _context;

    public AccountController(LibraryDbContext context)
    {
        _context = context;
    }

    // GET: /Account/Login
    public IActionResult Login()
    {
        // Đã đăng nhập rồi thì chuyển về trang chủ
        if (HttpContext.Session.GetInt32("UserId") != null)
            return RedirectToAction("Index", "Home");

        ViewData["Title"] = "Đăng nhập";
        return View();
    }

    // POST: /Account/Login
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Login(LoginDto dto)
    {
        ViewData["Title"] = "Đăng nhập";

        if (!ModelState.IsValid)
            return View(dto);

        var user = await _context.Users.FirstOrDefaultAsync(u => u.Username == dto.Username);
        if (user == null || !BCrypt.Net.BCrypt.Verify(dto.Password, user.PasswordHash))
        {
            ModelState.AddModelError("", "Tên đăng nhập hoặc mật khẩu không đúng");
            return View(dto);
        }

        // Lưu Session
        HttpContext.Session.SetInt32("UserId", user.Id);
        HttpContext.Session.SetString("Username", user.Username);
        HttpContext.Session.SetString("UserRole", user.Role);

        TempData["Success"] = $"Xin chào {user.Username}! Đăng nhập thành công.";
        return RedirectToAction("Index", "Home");
    }

    // GET: /Account/Register
    public IActionResult Register()
    {
        if (HttpContext.Session.GetInt32("UserId") != null)
            return RedirectToAction("Index", "Home");

        ViewData["Title"] = "Đăng ký";
        return View();
    }

    // POST: /Account/Register
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Register(RegisterDto dto)
    {
        ViewData["Title"] = "Đăng ký";

        if (!ModelState.IsValid)
            return View(dto);

        var userExists = await _context.Users.AnyAsync(u => u.Username == dto.Username);
        if (userExists)
        {
            ModelState.AddModelError("Username", "Tên đăng nhập đã tồn tại");
            return View(dto);
        }

        var user = new Models.User
        {
            Username = dto.Username,
            PasswordHash = BCrypt.Net.BCrypt.HashPassword(dto.Password),
            Role = dto.Role
        };

        _context.Users.Add(user);
        await _context.SaveChangesAsync();

        // Tự động đăng nhập sau khi đăng ký
        HttpContext.Session.SetInt32("UserId", user.Id);
        HttpContext.Session.SetString("Username", user.Username);
        HttpContext.Session.SetString("UserRole", user.Role);

        TempData["Success"] = "Đăng ký thành công!";
        return RedirectToAction("Index", "Home");
    }

    // GET: /Account/Logout
    public IActionResult Logout()
    {
        HttpContext.Session.Clear();
        TempData["Success"] = "Đã đăng xuất thành công.";
        return RedirectToAction("Login");
    }
}
