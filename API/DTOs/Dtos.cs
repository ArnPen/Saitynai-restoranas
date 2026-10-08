using System.ComponentModel.DataAnnotations;

namespace RestaurantApi.DTOs;

public record RegisterRequest
{
    [Required, StringLength(50, MinimumLength = 3)] public string Username { get; init; } = "";
    [Required, EmailAddress, StringLength(255)] public string Email { get; init; } = "";
    [Required, StringLength(100, MinimumLength = 8)] public string Password { get; init; } = "";
}

public record LoginRequest
{
    [Required] public string Email { get; init; } = "";
    [Required] public string Password { get; init; } = "";
}

public record RefreshRequest
{
    [Required] public string RefreshToken { get; init; } = "";
}

public record AuthResponse(string AccessToken, string RefreshToken, DateTime AccessTokenExpiresAt, UserDto User);

public record UserDto(int Id, string Username, string Email, string Role, DateTime CreatedAt);

public record CreateUserRequest
{
    [Required, StringLength(50, MinimumLength = 3)] public string Username { get; init; } = "";
    [Required, EmailAddress, StringLength(255)] public string Email { get; init; } = "";
    [Required, StringLength(100, MinimumLength = 8)] public string Password { get; init; } = "";
    [Required] public string Role { get; init; } = "User";
}

public record UpdateUserRequest
{
    [Required, StringLength(50, MinimumLength = 3)] public string Username { get; init; } = "";
    [Required, EmailAddress, StringLength(255)] public string Email { get; init; } = "";
    public string? Role { get; init; }
}

public record RestaurantRequest
{
    [Required, StringLength(100)] public string Name { get; init; } = "";
    [StringLength(2000)] public string Description { get; init; } = "";
    [StringLength(200)] public string? Address { get; init; }
}

public record RestaurantDto(int Id, string Name, string Description, string? Address, string? ImageUrl, bool IsApproved, int OwnerId, DateTime CreatedAt);

public record CategoryRequest
{
    [Required, StringLength(100)] public string Name { get; init; } = "";
}

public record CategoryDto(int Id, string Name, int RestaurantId);

public record MenuCategoryDto(int Id, string Name, int RestaurantId, List<FoodDto> Foods);

public record FoodRequest
{
    [Required, StringLength(100)] public string Name { get; init; } = "";
    [StringLength(2000)] public string Description { get; init; } = "";
    [Range(0, 100000)] public decimal Price { get; init; }
}

public record FoodDto(int Id, string Name, string Description, decimal Price, string? ImageUrl, int CategoryId, int RestaurantId, double AverageRating, int ReviewCount);

public record ReviewRequest
{
    [Range(1, 5)] public int Rating { get; init; }
    [StringLength(2000)] public string Comment { get; init; } = "";
}

public record ReviewDto(int Id, int Rating, string Comment, DateTime CreatedAt, int FoodId, int UserId, string Username);
