using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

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

public record AuthResponse(string AccessToken, string RefreshToken, DateTime AccessTokenExpiresAt, UserDto User);

public record CsrfTokenResponse(string RequestToken);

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

public record PaginationQuery
{
    [Range(1, int.MaxValue)] public int Page { get; init; } = 1;
    [Range(1, 100)] public int PageSize { get; init; } = 20;
}

public record RestaurantListQuery : PaginationQuery
{
    [StringLength(100)] public string? Search { get; init; }
    [RegularExpression("^(name|nameDesc|newest)$")] public string Sort { get; init; } = "name";
}

public record ResourceLinkDto(string Rel, string Href, string Method = "GET");

public record PagedResponseDto<T>(List<T> Items, int Page, int PageSize, int TotalItems, int TotalPages)
{
    [JsonPropertyName("_links")]
    public IReadOnlyList<ResourceLinkDto> Links { get; init; } = [];
}

public record RestaurantDto(int Id, string Name, string Description, string? Address, string? ImageUrl, bool IsApproved, int OwnerId, DateTime CreatedAt)
{
    [JsonPropertyName("_links")]
    public IReadOnlyList<ResourceLinkDto> Links { get; init; } = [];
}

public record CategoryRequest
{
    [Required, StringLength(100)] public string Name { get; init; } = "";
}

public record CategoryDto(int Id, string Name, int RestaurantId)
{
    [JsonPropertyName("_links")]
    public IReadOnlyList<ResourceLinkDto> Links { get; init; } = [];
}

public record MenuCategoryDto(int Id, string Name, int RestaurantId, List<FoodDto> Foods)
{
    [JsonPropertyName("_links")]
    public IReadOnlyList<ResourceLinkDto> Links { get; init; } = [];
}

public record FoodRequest
{
    [Required, StringLength(100)] public string Name { get; init; } = "";
    [StringLength(2000)] public string Description { get; init; } = "";
    [Range(0, 100000)] public decimal Price { get; init; }
}

public record FoodDto(int Id, string Name, string Description, decimal Price, string? ImageUrl, int CategoryId, int RestaurantId, double AverageRating, int ReviewCount)
{
    [JsonPropertyName("_links")]
    public IReadOnlyList<ResourceLinkDto> Links { get; init; } = [];
    public bool HasReviewed { get; init; }
}

public record ReviewRequest
{
    [Range(1, 5)] public int Rating { get; init; }
    [StringLength(2000)] public string Comment { get; init; } = "";
}

public record ReviewDto(int Id, int Rating, string Comment, DateTime CreatedAt, int FoodId, int UserId, string Username)
{
    [JsonPropertyName("_links")]
    public IReadOnlyList<ResourceLinkDto> Links { get; init; } = [];
}
