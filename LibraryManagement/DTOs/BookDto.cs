using System.ComponentModel.DataAnnotations;

namespace LibraryManagement.DTOs;

// ===== Request DTOs =====

/// <summary>
/// DTO nhận dữ liệu tạo sách mới (hỗ trợ upload file ảnh bìa)
/// </summary>
public class BookCreateDto
{
    [Required(ErrorMessage = "Tiêu đề sách không được để trống")]
    public string Title { get; set; } = string.Empty;

    [Required(ErrorMessage = "Tên tác giả không được để trống")]
    public string Author { get; set; } = string.Empty;

    public int? PublishYear { get; set; }

    [Range(0, int.MaxValue, ErrorMessage = "Số lượng phải lớn hơn hoặc bằng 0")]
    public int Quantity { get; set; }

    public string? Summary { get; set; }

    [Required(ErrorMessage = "Danh mục không được để trống")]
    public int CategoryId { get; set; }

    /// <summary>
    /// File ảnh bìa sách (upload qua form)
    /// </summary>
    public IFormFile? CoverImage { get; set; }
}

/// <summary>
/// DTO cập nhật thông tin sách
/// </summary>
public class BookUpdateDto
{
    [Required(ErrorMessage = "Tiêu đề sách không được để trống")]
    public string Title { get; set; } = string.Empty;

    [Required(ErrorMessage = "Tên tác giả không được để trống")]
    public string Author { get; set; } = string.Empty;

    public int? PublishYear { get; set; }

    [Range(0, int.MaxValue, ErrorMessage = "Số lượng phải lớn hơn hoặc bằng 0")]
    public int Quantity { get; set; }

    public string? Summary { get; set; }

    [Required(ErrorMessage = "Danh mục không được để trống")]
    public int CategoryId { get; set; }

    public IFormFile? CoverImage { get; set; }
}

// ===== Response DTOs =====

/// <summary>
/// DTO trả về thông tin sách
/// </summary>
public class BookResponseDto
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Author { get; set; } = string.Empty;
    public int? PublishYear { get; set; }
    public int Quantity { get; set; }
    public string? CoverImagePath { get; set; }
    public string? Summary { get; set; }
    public int CategoryId { get; set; }
    public string CategoryName { get; set; } = string.Empty;
}

/// <summary>
/// DTO phân trang generic
/// </summary>
public class PagedResult<T>
{
    public List<T> Items { get; set; } = new();
    public int TotalItems { get; set; }
    public int TotalPages { get; set; }
    public int CurrentPage { get; set; }
    public int PageSize { get; set; }
}
