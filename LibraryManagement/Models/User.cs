using System.ComponentModel.DataAnnotations;

namespace LibraryManagement.Models;

public class User
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Tên đăng nhập không được để trống")]
    [MaxLength(50, ErrorMessage = "Tên đăng nhập không được vượt quá 50 ký tự")]
    public string Username { get; set; } = string.Empty;

    [Required]
    public string PasswordHash { get; set; } = string.Empty;

    [Required(ErrorMessage = "Vai trò không được để trống")]
    [RegularExpression("^(Admin|Reader)$", ErrorMessage = "Vai trò phải là 'Admin' hoặc 'Reader'")]
    public string Role { get; set; } = "Reader";

    // Navigation property
    public ICollection<BorrowRecord> BorrowRecords { get; set; } = new List<BorrowRecord>();
}
