namespace RestaurantApi.Models;

public static class Roles
{
    public const string User = "User";
    public const string Admin = "Admin";
}

public class User
{
    public int Id { get; set; }
    public string Username { get; set; } = "";
    public string Email { get; set; } = "";
    public string PasswordHash { get; set; } = "";
    public string Role { get; set; } = Roles.User;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public List<Restaurant> Restaurants { get; set; } = [];
    public List<Review> Reviews { get; set; } = [];
    public List<RefreshToken> RefreshTokens { get; set; } = [];
}

public class Restaurant
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
    public string Description { get; set; } = "";
    public string? Address { get; set; }
    public string? ImageUrl { get; set; }
    public bool IsApproved { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public int OwnerId { get; set; }
    public User Owner { get; set; } = null!;
    public List<MenuCategory> Categories { get; set; } = [];
}

public class MenuCategory
{
    public int Id { get; set; }
    public string Name { get; set; } = "";

    public int RestaurantId { get; set; }
    public Restaurant Restaurant { get; set; } = null!;
    public List<Food> Foods { get; set; } = [];
}

public class Food
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
    public string Description { get; set; } = "";
    public decimal Price { get; set; }
    public string? ImageUrl { get; set; }

    public int CategoryId { get; set; }
    public MenuCategory Category { get; set; } = null!;
    public List<Review> Reviews { get; set; } = [];
}

public class Review
{
    public int Id { get; set; }
    public int Rating { get; set; }
    public string Comment { get; set; } = "";
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public int FoodId { get; set; }
    public Food Food { get; set; } = null!;
    public int UserId { get; set; }
    public User User { get; set; } = null!;
}

public class RefreshToken
{
    public int Id { get; set; }
    public string TokenHash { get; set; } = "";
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime ExpiresAt { get; set; }
    public DateTime? RevokedAt { get; set; }

    public int UserId { get; set; }
    public User User { get; set; } = null!;

    public bool IsActive => RevokedAt == null && ExpiresAt > DateTime.UtcNow;
}
