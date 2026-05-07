using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using LibraryManagement.Data;
using LibraryManagement.DTOs;
using LibraryManagement.Models;

namespace LibraryManagement.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly LibraryDbContext _context;

    public AuthController(LibraryDbContext context)
    {
        _context = context;
    }

    /// <summary>
    /// POST /api/auth/register — Đăng ký tài khoản mới
    /// Mật khẩu được mã hóa bằng BCrypt trước khi lưu vào DB
    /// </summary>
    [HttpPost("register")]
    public async Task<ActionResult<UserResponseDto>> Register([FromBody] RegisterDto dto)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        // Kiểm tra username đã tồn tại chưa
        var userExists = await _context.Users.AnyAsync(u => u.Username == dto.Username);
        if (userExists)
            return BadRequest(new { message = "Tên đăng nhập đã tồn tại" });

        // Mã hóa mật khẩu bằng BCrypt
        var passwordHash = BCrypt.Net.BCrypt.HashPassword(dto.Password);

        var user = new User
        {
            Username = dto.Username,
            PasswordHash = passwordHash,
            Role = dto.Role
        };

        _context.Users.Add(user);
        await _context.SaveChangesAsync();

        var response = new UserResponseDto
        {
            Id = user.Id,
            Username = user.Username,
            Role = user.Role
        };

        return CreatedAtAction(nameof(GetProfile), response);
    }

    /// <summary>
    /// POST /api/auth/login — Đăng nhập
    /// Xác thực bằng BCrypt.Verify, lưu thông tin vào Session
    /// </summary>
    [HttpPost("login")]
    public async Task<ActionResult<UserResponseDto>> Login([FromBody] LoginDto dto)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        // Tìm user theo username
        var user = await _context.Users
            .FirstOrDefaultAsync(u => u.Username == dto.Username);

        if (user == null)
            return Unauthorized(new { message = "Tên đăng nhập hoặc mật khẩu không đúng" });

        // Verify mật khẩu bằng BCrypt
        var isPasswordValid = BCrypt.Net.BCrypt.Verify(dto.Password, user.PasswordHash);
        if (!isPasswordValid)
            return Unauthorized(new { message = "Tên đăng nhập hoặc mật khẩu không đúng" });

        // Lưu thông tin user vào Session
        HttpContext.Session.SetInt32("UserId", user.Id);
        HttpContext.Session.SetString("Username", user.Username);
        HttpContext.Session.SetString("UserRole", user.Role);

        var response = new UserResponseDto
        {
            Id = user.Id,
            Username = user.Username,
            Role = user.Role
        };

        return Ok(response);
    }

    /// <summary>
    /// POST /api/auth/logout — Đăng xuất (xóa Session)
    /// </summary>
    [HttpPost("logout")]
    public IActionResult Logout()
    {
        HttpContext.Session.Clear();
        return Ok(new { message = "Đăng xuất thành công" });
    }

    /// <summary>
    /// GET /api/auth/profile — Lấy thông tin user đang đăng nhập
    /// </summary>
    [HttpGet("profile")]
    public async Task<ActionResult<UserResponseDto>> GetProfile()
    {
        var userId = HttpContext.Session.GetInt32("UserId");
        if (userId == null)
            return Unauthorized(new { message = "Vui lòng đăng nhập" });

        var user = await _context.Users.FindAsync(userId.Value);
        if (user == null)
            return NotFound(new { message = "Không tìm thấy thông tin người dùng" });

        var response = new UserResponseDto
        {
            Id = user.Id,
            Username = user.Username,
            Role = user.Role
        };

        return Ok(response);
    }
}
