using Microsoft.EntityFrameworkCore;
using LibraryManagement.Data;
using LibraryManagement.Models;

var builder = WebApplication.CreateBuilder(args);

// ===== ĐĂNG KÝ SERVICES =====

// 1. Đăng ký DbContext với SQL Server
builder.Services.AddDbContext<LibraryDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// 2. Đăng ký Controllers — hỗ trợ cả MVC Views VÀ API Controllers
builder.Services.AddControllersWithViews();

// 3. Cấu hình Session
builder.Services.AddDistributedMemoryCache();
builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromMinutes(30);
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
});

// 4. Cấu hình CORS cho trường hợp Frontend riêng (giữ lại)
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowReactApp", policy =>
    {
        policy.WithOrigins("http://localhost:3000", "http://localhost:5173")
            .AllowAnyHeader()
            .AllowAnyMethod()
            .AllowCredentials();
    });
});

// 5. Swagger (API documentation)
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// ===== CẤU HÌNH MIDDLEWARE PIPELINE =====

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}
else
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();

// Phục vụ file tĩnh từ wwwroot (ảnh bìa sách, JS, CSS)
app.UseStaticFiles();

app.UseRouting();
app.UseCors("AllowReactApp");

// Session
app.UseSession();

app.UseAuthorization();

// MVC Route mặc định (cho Razor Views)
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

// API Controllers cũng được map tự động qua [ApiController] + [Route]
app.MapControllers();

// ===== AUTO MIGRATE DATABASE & SEED DATA =====
using (var scope = app.Services.CreateScope())
{
    var context = scope.ServiceProvider.GetRequiredService<LibraryDbContext>();
    context.Database.Migrate();

    // Seed Admin mặc định
    if (!context.Users.Any(u => u.Role == "Admin"))
    {
        var adminUser = new User
        {
            Username = "admin",
            PasswordHash = BCrypt.Net.BCrypt.HashPassword("admin123"),
            Role = "Admin"
        };
        context.Users.Add(adminUser);
        context.SaveChanges();
        Console.WriteLine("✅ Đã tạo tài khoản Admin mặc định: admin / admin123");
    }

    // Seed danh mục mẫu
    if (!context.Categories.Any())
    {
        context.Categories.AddRange(
            new Category { Name = "Văn học" },
            new Category { Name = "Khoa học" },
            new Category { Name = "Công nghệ" },
            new Category { Name = "Lịch sử" },
            new Category { Name = "Kinh tế" }
        );
        context.SaveChanges();
        Console.WriteLine("✅ Đã tạo danh mục mẫu");
    }
}

Console.WriteLine("🚀 Library Management đang chạy...");
app.Run();