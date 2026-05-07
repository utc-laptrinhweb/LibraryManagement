using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using LibraryManagement.Data;
using LibraryManagement.Models;

namespace LibraryManagement.Controllers;

[ApiController]
[Route("api/[controller]")]
public class CategoriesController : ControllerBase
{
    private readonly LibraryDbContext _context;

    public CategoriesController(LibraryDbContext context)
    {
        _context = context;
    }

    /// <summary>
    /// GET /api/categories — Lấy danh sách tất cả danh mục
    /// </summary>
    [HttpGet]
    public async Task<ActionResult<IEnumerable<Category>>> GetCategories()
    {
        var categories = await _context.Categories
            .OrderBy(c => c.Name)
            .ToListAsync();

        return Ok(categories);
    }

    /// <summary>
    /// GET /api/categories/{id} — Lấy chi tiết danh mục theo Id
    /// </summary>
    [HttpGet("{id}")]
    public async Task<ActionResult<Category>> GetCategory(int id)
    {
        var category = await _context.Categories.FindAsync(id);

        if (category == null)
            return NotFound(new { message = "Không tìm thấy danh mục" });

        return Ok(category);
    }

    /// <summary>
    /// POST /api/categories — Thêm danh mục mới
    /// </summary>
    [HttpPost]
    public async Task<ActionResult<Category>> CreateCategory([FromBody] Category category)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        // Kiểm tra tên danh mục đã tồn tại chưa
        var exists = await _context.Categories.AnyAsync(c => c.Name == category.Name);
        if (exists)
            return BadRequest(new { message = "Tên danh mục đã tồn tại" });

        _context.Categories.Add(category);
        await _context.SaveChangesAsync();

        return CreatedAtAction(nameof(GetCategory), new { id = category.Id }, category);
    }

    /// <summary>
    /// PUT /api/categories/{id} — Cập nhật danh mục
    /// </summary>
    [HttpPut("{id}")]
    public async Task<ActionResult<Category>> UpdateCategory(int id, [FromBody] Category category)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        var existingCategory = await _context.Categories.FindAsync(id);
        if (existingCategory == null)
            return NotFound(new { message = "Không tìm thấy danh mục" });

        // Kiểm tra tên mới có trùng không (trừ chính nó)
        var nameExists = await _context.Categories
            .AnyAsync(c => c.Name == category.Name && c.Id != id);
        if (nameExists)
            return BadRequest(new { message = "Tên danh mục đã tồn tại" });

        existingCategory.Name = category.Name;
        await _context.SaveChangesAsync();

        return Ok(existingCategory);
    }

    /// <summary>
    /// DELETE /api/categories/{id} — Xóa danh mục
    /// </summary>
    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteCategory(int id)
    {
        var category = await _context.Categories.FindAsync(id);
        if (category == null)
            return NotFound(new { message = "Không tìm thấy danh mục" });

        // Kiểm tra có sách trong danh mục không
        var hasBooks = await _context.Books.AnyAsync(b => b.CategoryId == id);
        if (hasBooks)
            return BadRequest(new { message = "Không thể xóa danh mục đang chứa sách" });

        _context.Categories.Remove(category);
        await _context.SaveChangesAsync();

        return Ok(new { message = "Xóa danh mục thành công" });
    }
}
