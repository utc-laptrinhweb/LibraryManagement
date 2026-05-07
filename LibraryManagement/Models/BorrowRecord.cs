using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace LibraryManagement.Models;

public class BorrowRecord
{
    public int Id { get; set; }

    [Required]
    public int UserId { get; set; }

    [Required]
    public int BookId { get; set; }

    [Required]
    public DateTime BorrowDate { get; set; } = DateTime.Now;

    /// <summary>
    /// Ngày trả dự kiến (Reader chọn khi gửi yêu cầu mượn)
    /// </summary>
    [Required(ErrorMessage = "Ngày trả dự kiến không được để trống")]
    public DateTime ExpectedReturnDate { get; set; }

    /// <summary>
    /// Ngày trả thực tế (Admin set khi xác nhận trả)
    /// </summary>
    public DateTime? ActualReturnDate { get; set; }

    /// <summary>
    /// Trạng thái: Pending | Approved | Rejected | Returned
    /// - Pending: Reader gửi yêu cầu, chờ Admin duyệt
    /// - Approved: Admin duyệt, sách đã được mượn (Quantity -1)
    /// - Rejected: Admin từ chối
    /// - Returned: Admin xác nhận đã trả (Quantity +1)
    /// Nếu Admin mượn thì tự động Approved luôn
    /// </summary>
    [Required]
    [RegularExpression("^(Pending|Approved|Rejected|Returned)$",
        ErrorMessage = "Trạng thái phải là 'Pending', 'Approved', 'Rejected' hoặc 'Returned'")]
    public string Status { get; set; } = "Pending";

    // Navigation properties
    [ForeignKey("UserId")]
    public User User { get; set; } = null!;

    [ForeignKey("BookId")]
    public Book Book { get; set; } = null!;
}
