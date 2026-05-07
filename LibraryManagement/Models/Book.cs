using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using LibraryManagement.Models.Validators;

namespace LibraryManagement.Models;

public class Book
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Tiêu đề sách không được để trống")]
    [MaxLength(200, ErrorMessage = "Tiêu đề sách không được vượt quá 200 ký tự")]
    public string Title { get; set; } = string.Empty;

    [Required(ErrorMessage = "Tên tác giả không được để trống")]
    [MaxLength(150, ErrorMessage = "Tên tác giả không được vượt quá 150 ký tự")]
    public string Author { get; set; } = string.Empty;

    [MaxCurrentYear(ErrorMessage = "Năm xuất bản không được lớn hơn năm hiện tại")]
    public int? PublishYear { get; set; }

    [Required]
    [Range(0, int.MaxValue, ErrorMessage = "Số lượng phải lớn hơn hoặc bằng 0")]
    public int Quantity { get; set; }

    [MaxLength(500)]
    public string? CoverImagePath { get; set; }

    [MaxLength(2000, ErrorMessage = "Tóm tắt không được vượt quá 2000 ký tự")]
    public string? Summary { get; set; }

    [Required]
    public int CategoryId { get; set; }

    // Navigation properties
    [ForeignKey("CategoryId")]
    public Category Category { get; set; } = null!;

    public ICollection<BorrowRecord> BorrowRecords { get; set; } = new List<BorrowRecord>();
}
