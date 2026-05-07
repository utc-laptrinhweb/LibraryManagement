using System.ComponentModel.DataAnnotations;

namespace LibraryManagement.DTOs;

/// <summary>
/// DTO yêu cầu mượn sách — Reader gửi kèm ngày trả dự kiến
/// </summary>
public class BorrowRequestDto
{
    [Required(ErrorMessage = "Mã sách không được để trống")]
    public int BookId { get; set; }

    [Required(ErrorMessage = "Ngày trả dự kiến không được để trống")]
    public DateTime ExpectedReturnDate { get; set; }
}

/// <summary>
/// DTO trả về thông tin phiếu mượn
/// </summary>
public class BorrowResponseDto
{
    public int Id { get; set; }
    public int UserId { get; set; }
    public string Username { get; set; } = string.Empty;
    public int BookId { get; set; }
    public string BookTitle { get; set; } = string.Empty;
    public DateTime BorrowDate { get; set; }
    public DateTime ExpectedReturnDate { get; set; }
    public DateTime? ActualReturnDate { get; set; }
    public string Status { get; set; } = string.Empty;
}
