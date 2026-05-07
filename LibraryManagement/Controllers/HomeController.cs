using Microsoft.AspNetCore.Mvc;

namespace LibraryManagement.Controllers;

/// <summary>
/// MVC Controller — Trang chủ và Chi tiết sách (Razor Views)
/// </summary>
public class HomeController : Controller
{
    public IActionResult Index()
    {
        ViewData["Title"] = "Trang chủ";
        return View();
    }

    public IActionResult Detail(int id)
    {
        ViewData["Title"] = "Chi tiết sách";
        ViewBag.BookId = id;
        return View();
    }
}
