using System.ComponentModel.DataAnnotations;

namespace LibraryManagement.Models;

public class Category
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Tên danh mục không được để trống")]
    [MaxLength(100, ErrorMessage = "Tên danh mục không được vượt quá 100 ký tự")]
    public string Name { get; set; } = string.Empty;

    // Navigation property
    public ICollection<Book> Books { get; set; } = new List<Book>();
}
