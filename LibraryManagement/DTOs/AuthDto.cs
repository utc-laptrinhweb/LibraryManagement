using System.ComponentModel.DataAnnotations;

namespace LibraryManagement.DTOs;

/// <summary>
/// DTO đăng ký tài khoản
/// </summary>
public class RegisterDto
{
    [Required(ErrorMessage = "Tên đăng nhập không được để trống")]
    [MinLength(3, ErrorMessage = "Tên đăng nhập phải có ít nhất 3 ký tự")]
    [MaxLength(50, ErrorMessage = "Tên đăng nhập không được vượt quá 50 ký tự")]
    public string Username { get; set; } = string.Empty;

    [Required(ErrorMessage = "Mật khẩu không được để trống")]
    [MinLength(6, ErrorMessage = "Mật khẩu phải có ít nhất 6 ký tự")]
    public string Password { get; set; } = string.Empty;

    [RegularExpression("^(Admin|Reader)$", ErrorMessage = "Vai trò phải là 'Admin' hoặc 'Reader'")]
    public string Role { get; set; } = "Reader";
}

/// <summary>
/// DTO đăng nhập
/// </summary>
public class LoginDto
{
    [Required(ErrorMessage = "Tên đăng nhập không được để trống")]
    public string Username { get; set; } = string.Empty;

    [Required(ErrorMessage = "Mật khẩu không được để trống")]
    public string Password { get; set; } = string.Empty;
}

/// <summary>
/// DTO trả về thông tin user (không bao gồm password)
/// </summary>
public class UserResponseDto
{
    public int Id { get; set; }
    public string Username { get; set; } = string.Empty;
    public string Role { get; set; } = string.Empty;
}
