using Microsoft.AspNetCore.Mvc;

namespace LibraryManagement.Controllers;

/// <summary>
/// MVC Controller — Trang quản trị (chỉ Admin). Giao diện gọi API qua AJAX.
/// </summary>
public class AdminController : Controller
{
    // GET: /Admin/Books
    public IActionResult Books()
    {
        if (HttpContext.Session.GetString("UserRole") != "Admin")
        {
            TempData["Error"] = "Bạn không có quyền truy cập trang này.";
            return RedirectToAction("Index", "Home");
        }

        ViewData["Title"] = "Quản lý sách";
        return View();
    }

    // GET: /Admin/Categories
    public IActionResult Categories()
    {
        if (HttpContext.Session.GetString("UserRole") != "Admin")
        {
            TempData["Error"] = "Bạn không có quyền truy cập trang này.";
            return RedirectToAction("Index", "Home");
        }

        ViewData["Title"] = "Quản lý danh mục";
        return View();
    }
}
