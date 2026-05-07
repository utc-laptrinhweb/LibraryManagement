using Microsoft.AspNetCore.Mvc;

namespace LibraryManagement.Controllers;

/// <summary>
/// MVC Controller — Trang phiếu mượn (Razor Views).
/// Yêu cầu đăng nhập. Admin thấy tất cả, Reader thấy của mình.
/// </summary>
[Route("Borrows")]
public class BorrowsViewController : Controller
{
    // GET: /Borrows
    [HttpGet("")]
    public IActionResult Index()
    {
        if (HttpContext.Session.GetInt32("UserId") == null)
        {
            TempData["Error"] = "Vui lòng đăng nhập để xem phiếu mượn.";
            return RedirectToAction("Login", "Account");
        }

        ViewData["Title"] = "Phiếu mượn sách";
        return View();
    }
}
