using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using LibraryManagement.Data;
using LibraryManagement.DTOs;
using LibraryManagement.Models;
using LibraryManagement.Models.Validators;

namespace LibraryManagement.Controllers;

[ApiController]
[Route("api/[controller]")]
public class BooksController : ControllerBase
{
    private readonly LibraryDbContext _context;
    private readonly IWebHostEnvironment _env;

    public BooksController(LibraryDbContext context, IWebHostEnvironment env)
    {
        _context = context;
        _env = env;
    }

    /// <summary>
    /// GET /api/books — Lấy danh sách sách có phân trang và lọc theo CategoryId
    /// </summary>
    [HttpGet]
    public async Task<ActionResult<PagedResult<BookResponseDto>>> GetBooks(
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 10,
        [FromQuery] int? categoryId = null,
        [FromQuery] string? search = null)
    {
        if (page < 1) page = 1;
        if (pageSize < 1) pageSize = 10;
        if (pageSize > 50) pageSize = 50;

        var query = _context.Books
            .Include(b => b.Category)
            .AsQueryable();

        // Lọc theo CategoryId
        if (categoryId.HasValue)
        {
            query = query.Where(b => b.CategoryId == categoryId.Value);
        }

        // Tìm kiếm theo tên sách hoặc tác giả
        if (!string.IsNullOrWhiteSpace(search))
        {
            query = query.Where(b =>
                b.Title.Contains(search) || b.Author.Contains(search));
        }

        var totalItems = await query.CountAsync();
        var totalPages = (int)Math.Ceiling(totalItems / (double)pageSize);

        var books = await query
            .OrderByDescending(b => b.Id)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(b => new BookResponseDto
            {
                Id = b.Id,
                Title = b.Title,
                Author = b.Author,
                PublishYear = b.PublishYear,
                Quantity = b.Quantity,
                CoverImagePath = b.CoverImagePath,
                Summary = b.Summary,
                CategoryId = b.CategoryId,
                CategoryName = b.Category.Name
            })
            .ToListAsync();

        var result = new PagedResult<BookResponseDto>
        {
            Items = books,
            TotalItems = totalItems,
            TotalPages = totalPages,
            CurrentPage = page,
            PageSize = pageSize
        };

        return Ok(result);
    }

    /// <summary>
    /// GET /api/books/{id} — Lấy chi tiết sách theo Id
    /// </summary>
    [HttpGet("{id}")]
    public async Task<ActionResult<BookResponseDto>> GetBook(int id)
    {
        var book = await _context.Books
            .Include(b => b.Category)
            .FirstOrDefaultAsync(b => b.Id == id);

        if (book == null)
            return NotFound(new { message = "Không tìm thấy sách" });

        var response = new BookResponseDto
        {
            Id = book.Id,
            Title = book.Title,
            Author = book.Author,
            PublishYear = book.PublishYear,
            Quantity = book.Quantity,
            CoverImagePath = book.CoverImagePath,
            Summary = book.Summary,
            CategoryId = book.CategoryId,
            CategoryName = book.Category.Name
        };

        return Ok(response);
    }

    /// <summary>
    /// POST /api/books — Thêm sách mới (nhận [FromForm] để upload ảnh bìa)
    /// </summary>
    [HttpPost]
    public async Task<ActionResult<BookResponseDto>> CreateBook([FromForm] BookCreateDto dto)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        // Validate PublishYear (custom check)
        if (dto.PublishYear.HasValue && dto.PublishYear.Value > DateTime.Now.Year)
        {
            return BadRequest(new { message = $"Năm xuất bản không được lớn hơn năm hiện tại ({DateTime.Now.Year})" });
        }

        // Kiểm tra Category có tồn tại không
        var categoryExists = await _context.Categories.AnyAsync(c => c.Id == dto.CategoryId);
        if (!categoryExists)
            return BadRequest(new { message = "Danh mục không tồn tại" });

        var book = new Book
        {
            Title = dto.Title,
            Author = dto.Author,
            PublishYear = dto.PublishYear,
            Quantity = dto.Quantity,
            Summary = dto.Summary,
            CategoryId = dto.CategoryId
        };

        // Xử lý upload ảnh bìa
        if (dto.CoverImage != null && dto.CoverImage.Length > 0)
        {
            book.CoverImagePath = await SaveCoverImage(dto.CoverImage);
        }

        _context.Books.Add(book);
        await _context.SaveChangesAsync();

        // Load Category để trả về response
        await _context.Entry(book).Reference(b => b.Category).LoadAsync();

        var response = new BookResponseDto
        {
            Id = book.Id,
            Title = book.Title,
            Author = book.Author,
            PublishYear = book.PublishYear,
            Quantity = book.Quantity,
            CoverImagePath = book.CoverImagePath,
            Summary = book.Summary,
            CategoryId = book.CategoryId,
            CategoryName = book.Category.Name
        };

        return CreatedAtAction(nameof(GetBook), new { id = book.Id }, response);
    }

    /// <summary>
    /// PUT /api/books/{id} — Cập nhật thông tin sách
    /// </summary>
    [HttpPut("{id}")]
    public async Task<ActionResult<BookResponseDto>> UpdateBook(int id, [FromForm] BookUpdateDto dto)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        var book = await _context.Books.FindAsync(id);
        if (book == null)
            return NotFound(new { message = "Không tìm thấy sách" });

        // Validate PublishYear
        if (dto.PublishYear.HasValue && dto.PublishYear.Value > DateTime.Now.Year)
        {
            return BadRequest(new { message = $"Năm xuất bản không được lớn hơn năm hiện tại ({DateTime.Now.Year})" });
        }

        book.Title = dto.Title;
        book.Author = dto.Author;
        book.PublishYear = dto.PublishYear;
        book.Quantity = dto.Quantity;
        book.Summary = dto.Summary;
        book.CategoryId = dto.CategoryId;

        // Xử lý upload ảnh bìa mới (nếu có)
        if (dto.CoverImage != null && dto.CoverImage.Length > 0)
        {
            // Xóa ảnh cũ nếu có
            if (!string.IsNullOrEmpty(book.CoverImagePath))
            {
                DeleteCoverImage(book.CoverImagePath);
            }
            book.CoverImagePath = await SaveCoverImage(dto.CoverImage);
        }

        await _context.SaveChangesAsync();

        await _context.Entry(book).Reference(b => b.Category).LoadAsync();

        var response = new BookResponseDto
        {
            Id = book.Id,
            Title = book.Title,
            Author = book.Author,
            PublishYear = book.PublishYear,
            Quantity = book.Quantity,
            CoverImagePath = book.CoverImagePath,
            Summary = book.Summary,
            CategoryId = book.CategoryId,
            CategoryName = book.Category.Name
        };

        return Ok(response);
    }

    /// <summary>
    /// DELETE /api/books/{id} — Xóa sách
    /// </summary>
    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteBook(int id)
    {
        var book = await _context.Books.FindAsync(id);
        if (book == null)
            return NotFound(new { message = "Không tìm thấy sách" });

        // Kiểm tra có phiếu mượn chưa trả không (Pending hoặc Approved)
        var hasActiveBorrows = await _context.BorrowRecords
            .AnyAsync(br => br.BookId == id && (br.Status == "Pending" || br.Status == "Approved"));
        if (hasActiveBorrows)
            return BadRequest(new { message = "Không thể xóa sách đang có người mượn hoặc yêu cầu mượn" });

        // Xóa tất cả các phiếu mượn cũ (Rejected hoặc Returned) liên quan đến sách này để tránh lỗi khóa ngoại (FK Constraint)
        var historicalBorrows = await _context.BorrowRecords
            .Where(br => br.BookId == id)
            .ToListAsync();
        
        if (historicalBorrows.Any())
        {
            _context.BorrowRecords.RemoveRange(historicalBorrows);
        }

        // Xóa ảnh bìa
        if (!string.IsNullOrEmpty(book.CoverImagePath))
        {
            DeleteCoverImage(book.CoverImagePath);
        }

        _context.Books.Remove(book);
        await _context.SaveChangesAsync();

        return Ok(new { message = "Xóa sách thành công" });
    }

    // ===== Private Helper Methods =====

    /// <summary>
    /// Lưu file ảnh bìa vào wwwroot/images/books và trả về đường dẫn tương đối
    /// </summary>
    private async Task<string> SaveCoverImage(IFormFile file)
    {
        // Tạo thư mục nếu chưa có
        var uploadsFolder = Path.Combine(_env.WebRootPath, "images", "books");
        Directory.CreateDirectory(uploadsFolder);

        // Tạo tên file unique để tránh trùng
        var fileName = $"{Guid.NewGuid()}{Path.GetExtension(file.FileName)}";
        var filePath = Path.Combine(uploadsFolder, fileName);

        // Lưu file
        using (var stream = new FileStream(filePath, FileMode.Create))
        {
            await file.CopyToAsync(stream);
        }

        // Trả về đường dẫn tương đối (để Frontend có thể truy cập qua URL)
        return $"/images/books/{fileName}";
    }

    /// <summary>
    /// Xóa file ảnh bìa khỏi hệ thống
    /// </summary>
    private void DeleteCoverImage(string imagePath)
    {
        var fullPath = Path.Combine(_env.WebRootPath, imagePath.TrimStart('/'));
        if (System.IO.File.Exists(fullPath))
        {
            System.IO.File.Delete(fullPath);
        }
    }
}
