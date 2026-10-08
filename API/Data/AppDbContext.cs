using Microsoft.EntityFrameworkCore;
using RestaurantApi.Models;

namespace RestaurantApi.Data;

public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<User> Users => Set<User>();
    public DbSet<Restaurant> Restaurants => Set<Restaurant>();
    public DbSet<MenuCategory> Categories => Set<MenuCategory>();
    public DbSet<Food> Foods => Set<Food>();
    public DbSet<Review> Reviews => Set<Review>();
    public DbSet<RefreshToken> RefreshTokens => Set<RefreshToken>();

    protected override void OnModelCreating(ModelBuilder b)
    {
        b.Entity<User>(e =>
        {
            e.ToTable("users");
            e.HasIndex(u => u.Email).IsUnique();
            e.HasIndex(u => u.Username).IsUnique();
            e.Property(u => u.Username).HasMaxLength(50);
            e.Property(u => u.Email).HasMaxLength(255);
            e.Property(u => u.Role).HasMaxLength(20);
        });

        b.Entity<Restaurant>(e =>
        {
            e.ToTable("restaurants");
            e.Property(r => r.Name).HasMaxLength(100);
            e.Property(r => r.Description).HasMaxLength(2000);
            e.Property(r => r.Address).HasMaxLength(200);
            e.Property(r => r.ImageUrl).HasMaxLength(500);
            e.HasOne(r => r.Owner).WithMany(u => u.Restaurants).HasForeignKey(r => r.OwnerId).OnDelete(DeleteBehavior.Cascade);
        });

        b.Entity<MenuCategory>(e =>
        {
            e.ToTable("menu_categories");
            e.Property(c => c.Name).HasMaxLength(100);
            e.HasOne(c => c.Restaurant).WithMany(r => r.Categories).HasForeignKey(c => c.RestaurantId).OnDelete(DeleteBehavior.Cascade);
        });

        b.Entity<Food>(e =>
        {
            e.ToTable("foods");
            e.Property(f => f.Name).HasMaxLength(100);
            e.Property(f => f.Description).HasMaxLength(2000);
            e.Property(f => f.Price).HasColumnType("numeric(10,2)");
            e.Property(f => f.ImageUrl).HasMaxLength(500);
            e.HasOne(f => f.Category).WithMany(c => c.Foods).HasForeignKey(f => f.CategoryId).OnDelete(DeleteBehavior.Cascade);
        });

        b.Entity<Review>(e =>
        {
            e.ToTable("reviews");
            e.Property(r => r.Comment).HasMaxLength(2000);
            e.HasIndex(r => new { r.FoodId, r.UserId }).IsUnique();
            e.ToTable(t => t.HasCheckConstraint("ck_reviews_rating", "rating BETWEEN 1 AND 5"));
            e.HasOne(r => r.Food).WithMany(f => f.Reviews).HasForeignKey(r => r.FoodId).OnDelete(DeleteBehavior.Cascade);
            e.HasOne(r => r.User).WithMany(u => u.Reviews).HasForeignKey(r => r.UserId).OnDelete(DeleteBehavior.Cascade);
        });

        b.Entity<RefreshToken>(e =>
        {
            e.ToTable("refresh_tokens");
            e.HasIndex(t => t.TokenHash).IsUnique();
            e.Property(t => t.TokenHash).HasMaxLength(64);
            e.Ignore(t => t.IsActive);
            e.HasOne(t => t.User).WithMany(u => u.RefreshTokens).HasForeignKey(t => t.UserId).OnDelete(DeleteBehavior.Cascade);
        });
    }
}
