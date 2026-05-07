using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using LibraryManagement.Data;
using LibraryManagement.DTOs;
using LibraryManagement.Models;

namespace LibraryManagement.Controllers;

[ApiController]
[Route("api/[controller]")]
public class BorrowsController : ControllerBase
{
    private readonly LibraryDbContext _context;

    public BorrowsController(LibraryDbContext context)
    {
        _context = context;
    }

    /// <summary>
    /// GET /api/borrows — Lấy danh sách phiếu mượn
    /// Admin: xem tất cả | Reader: chỉ xem của mình
    /// </summary>
    [HttpGet]
    public async Task<ActionResult<IEnumerable<BorrowResponseDto>>> GetBorrows()
    {
        var userId = HttpContext.Session.GetInt32("UserId");
        var userRole = HttpContext.Session.GetString("UserRole");

        if (userId == null)
            return Unauthorized(new { message = "Vui lòng đăng nhập" });

        var query = _context.BorrowRecords
            .Include(br => br.User)
            .Include(br => br.Book)
            .AsQueryable();

        // Reader chỉ xem phiếu mượn của mình
        if (userRole != "Admin")
        {
            query = query.Where(br => br.UserId == userId.Value);
        }

        var borrows = await query
            .OrderByDescending(br => br.BorrowDate)
            .Select(br => new BorrowResponseDto
            {
                Id = br.Id,
                UserId = br.UserId,
                Username = br.User.Username,
                BookId = br.BookId,
                BookTitle = br.Book.Title,
                BorrowDate = br.BorrowDate,
                ExpectedReturnDate = br.ExpectedReturnDate,
                ActualReturnDate = br.ActualReturnDate,
                Status = br.Status
            })
            .ToListAsync();

        return Ok(borrows);
    }

    /// <summary>
    /// POST /api/borrows — Gửi yêu cầu mượn sách
    /// - Reader: tạo phiếu với Status = "Pending" (chờ Admin duyệt, chưa trừ Quantity)
    /// - Admin: tự động Approved luôn (trừ Quantity ngay)
    /// </summary>
    [HttpPost]
    public async Task<ActionResult<BorrowResponseDto>> BorrowBook([FromBody] BorrowRequestDto dto)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        var userId = HttpContext.Session.GetInt32("UserId");
        var userRole = HttpContext.Session.GetString("UserRole");

        if (userId == null)
            return Unauthorized(new { message = "Vui lòng đăng nhập" });

        // Validate ngày trả phải sau ngày hiện tại
        if (dto.ExpectedReturnDate.Date <= DateTime.Now.Date)
            return BadRequest(new { message = "Ngày trả dự kiến phải sau ngày hôm nay" });

        using var transaction = await _context.Database.BeginTransactionAsync();

        try
        {
            var book = await _context.Books.FirstOrDefaultAsync(b => b.Id == dto.BookId);
            if (book == null)
            {
                await transaction.RollbackAsync();
                return NotFound(new { message = "Không tìm thấy sách" });
            }

            if (book.Quantity <= 0)
            {
                await transaction.RollbackAsync();
                return BadRequest(new { message = "Sách đã hết" });
            }

            // Kiểm tra xem người dùng đã mượn hoặc đang chờ duyệt cuốn sách này chưa
            var hasActiveBorrow = await _context.BorrowRecords
                .AnyAsync(br => br.UserId == userId.Value 
                             && br.BookId == dto.BookId 
                             && (br.Status == "Pending" || br.Status == "Approved"));

            if (hasActiveBorrow)
            {
                await transaction.RollbackAsync();
                return BadRequest(new { message = "Bạn đang mượn hoặc đã gửi yêu cầu mượn cuốn sách này rồi. Vui lòng trả sách trước khi mượn lại." });
            }

            // Admin: tự động Approved, trừ Quantity ngay
            // Reader: Pending, chờ duyệt
            var isAdmin = userRole == "Admin";

            var borrowRecord = new BorrowRecord
            {
                UserId = userId.Value,
                BookId = dto.BookId,
                BorrowDate = DateTime.Now,
                ExpectedReturnDate = dto.ExpectedReturnDate,
                Status = isAdmin ? "Approved" : "Pending"
            };

            _context.BorrowRecords.Add(borrowRecord);

            // Chỉ trừ Quantity nếu là Admin (auto-approved)
            if (isAdmin)
            {
                book.Quantity -= 1;
            }

            await _context.SaveChangesAsync();
            await transaction.CommitAsync();

            await _context.Entry(borrowRecord).Reference(br => br.User).LoadAsync();
            await _context.Entry(borrowRecord).Reference(br => br.Book).LoadAsync();

            return CreatedAtAction(nameof(GetBorrows), new BorrowResponseDto
            {
                Id = borrowRecord.Id,
                UserId = borrowRecord.UserId,
                Username = borrowRecord.User.Username,
                BookId = borrowRecord.BookId,
                BookTitle = borrowRecord.Book.Title,
                BorrowDate = borrowRecord.BorrowDate,
                ExpectedReturnDate = borrowRecord.ExpectedReturnDate,
                ActualReturnDate = borrowRecord.ActualReturnDate,
                Status = borrowRecord.Status
            });
        }
        catch (Exception)
        {
            await transaction.RollbackAsync();
            return StatusCode(500, new { message = "Đã xảy ra lỗi khi mượn sách. Vui lòng thử lại." });
        }
    }

    /// <summary>
    /// POST /api/borrows/{id}/approve — Admin duyệt yêu cầu mượn
    /// Chuyển Pending → Approved, trừ Quantity -1
    /// </summary>
    [HttpPost("{id}/approve")]
    public async Task<ActionResult<BorrowResponseDto>> ApproveRequest(int id)
    {
        var userRole = HttpContext.Session.GetString("UserRole");
        if (userRole != "Admin")
            return Forbid();

        using var transaction = await _context.Database.BeginTransactionAsync();

        try
        {
            var record = await _context.BorrowRecords
                .Include(br => br.Book)
                .Include(br => br.User)
                .FirstOrDefaultAsync(br => br.Id == id);

            if (record == null)
            {
                await transaction.RollbackAsync();
                return NotFound(new { message = "Không tìm thấy phiếu mượn" });
            }

            if (record.Status != "Pending")
            {
                await transaction.RollbackAsync();
                return BadRequest(new { message = $"Không thể duyệt phiếu có trạng thái '{record.Status}'" });
            }

            if (record.Book.Quantity <= 0)
            {
                await transaction.RollbackAsync();
                return BadRequest(new { message = "Sách đã hết, không thể duyệt" });
            }

            record.Status = "Approved";
            record.Book.Quantity -= 1;

            await _context.SaveChangesAsync();
            await transaction.CommitAsync();

            return Ok(MapToDto(record));
        }
        catch (Exception)
        {
            await transaction.RollbackAsync();
            return StatusCode(500, new { message = "Lỗi khi duyệt phiếu mượn" });
        }
    }

    /// <summary>
    /// POST /api/borrows/{id}/reject — Admin từ chối yêu cầu mượn
    /// Chuyển Pending → Rejected (không ảnh hưởng Quantity)
    /// </summary>
    [HttpPost("{id}/reject")]
    public async Task<ActionResult<BorrowResponseDto>> RejectRequest(int id)
    {
        var userRole = HttpContext.Session.GetString("UserRole");
        if (userRole != "Admin")
            return Forbid();

        var record = await _context.BorrowRecords
            .Include(br => br.Book)
            .Include(br => br.User)
            .FirstOrDefaultAsync(br => br.Id == id);

        if (record == null)
            return NotFound(new { message = "Không tìm thấy phiếu mượn" });

        if (record.Status != "Pending")
            return BadRequest(new { message = $"Không thể từ chối phiếu có trạng thái '{record.Status}'" });

        record.Status = "Rejected";
        await _context.SaveChangesAsync();

        return Ok(MapToDto(record));
    }

    /// <summary>
    /// POST /api/borrows/{id}/return — Admin xác nhận trả sách
    /// Chuyển Approved → Returned, set ActualReturnDate, cộng Quantity +1
    /// </summary>
    [HttpPost("{id}/return")]
    public async Task<ActionResult<BorrowResponseDto>> ReturnBook(int id)
    {
        var userRole = HttpContext.Session.GetString("UserRole");
        if (userRole != "Admin")
            return Forbid();

        using var transaction = await _context.Database.BeginTransactionAsync();

        try
        {
            var record = await _context.BorrowRecords
                .Include(br => br.Book)
                .Include(br => br.User)
                .FirstOrDefaultAsync(br => br.Id == id);

            if (record == null)
            {
                await transaction.RollbackAsync();
                return NotFound(new { message = "Không tìm thấy phiếu mượn" });
            }

            if (record.Status != "Approved")
            {
                await transaction.RollbackAsync();
                return BadRequest(new { message = $"Chỉ có thể trả sách với phiếu đã được duyệt (Approved)" });
            }

            record.Status = "Returned";
            record.ActualReturnDate = DateTime.Now;
            record.Book.Quantity += 1;

            await _context.SaveChangesAsync();
            await transaction.CommitAsync();

            return Ok(MapToDto(record));
        }
        catch (Exception)
        {
            await transaction.RollbackAsync();
            return StatusCode(500, new { message = "Lỗi khi xác nhận trả sách" });
        }
    }

    /// <summary>
    /// Helper: Map BorrowRecord → BorrowResponseDto
    /// </summary>
    private static BorrowResponseDto MapToDto(BorrowRecord record) => new()
    {
        Id = record.Id,
        UserId = record.UserId,
        Username = record.User.Username,
        BookId = record.BookId,
        BookTitle = record.Book.Title,
        BorrowDate = record.BorrowDate,
        ExpectedReturnDate = record.ExpectedReturnDate,
        ActualReturnDate = record.ActualReturnDate,
        Status = record.Status
    };
}
