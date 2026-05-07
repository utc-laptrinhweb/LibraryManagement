using Microsoft.EntityFrameworkCore;
using LibraryManagement.Models;

namespace LibraryManagement.Data;

public class LibraryDbContext : DbContext
{
    public LibraryDbContext(DbContextOptions<LibraryDbContext> options) : base(options)
    {
    }

    public DbSet<Book> Books => Set<Book>();
    public DbSet<Category> Categories => Set<Category>();
    public DbSet<User> Users => Set<User>();
    public DbSet<BorrowRecord> BorrowRecords => Set<BorrowRecord>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // ===== Category =====
        modelBuilder.Entity<Category>(entity =>
        {
            entity.HasKey(c => c.Id);
            entity.Property(c => c.Name).IsRequired().HasMaxLength(100);
            entity.HasIndex(c => c.Name).IsUnique();
        });

        // ===== Book =====
        modelBuilder.Entity<Book>(entity =>
        {
            entity.HasKey(b => b.Id);
            entity.Property(b => b.Title).IsRequired().HasMaxLength(200);
            entity.Property(b => b.Author).IsRequired().HasMaxLength(150);
            entity.Property(b => b.Quantity).HasDefaultValue(0);
            entity.Property(b => b.CoverImagePath).HasMaxLength(500);
            entity.Property(b => b.Summary).HasMaxLength(2000);

            // Quan hệ Book - Category (Many-to-One)
            entity.HasOne(b => b.Category)
                .WithMany(c => c.Books)
                .HasForeignKey(b => b.CategoryId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasIndex(b => b.Title);
            entity.HasIndex(b => b.CategoryId);
        });

        // ===== User =====
        modelBuilder.Entity<User>(entity =>
        {
            entity.HasKey(u => u.Id);
            entity.Property(u => u.Username).IsRequired().HasMaxLength(50);
            entity.Property(u => u.PasswordHash).IsRequired();
            entity.Property(u => u.Role).IsRequired().HasMaxLength(20).HasDefaultValue("Reader");
            entity.HasIndex(u => u.Username).IsUnique();
        });

        // ===== BorrowRecord =====
        modelBuilder.Entity<BorrowRecord>(entity =>
        {
            entity.HasKey(br => br.Id);
            entity.Property(br => br.BorrowDate).IsRequired();
            entity.Property(br => br.Status).IsRequired().HasMaxLength(20).HasDefaultValue("Borrowed");

            // Quan hệ BorrowRecord - User (Many-to-One)
            entity.HasOne(br => br.User)
                .WithMany(u => u.BorrowRecords)
                .HasForeignKey(br => br.UserId)
                .OnDelete(DeleteBehavior.Restrict);

            // Quan hệ BorrowRecord - Book (Many-to-One)
            entity.HasOne(br => br.Book)
                .WithMany(b => b.BorrowRecords)
                .HasForeignKey(br => br.BookId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasIndex(br => br.UserId);
            entity.HasIndex(br => br.BookId);
            entity.HasIndex(br => br.Status);
        });
    }
}
