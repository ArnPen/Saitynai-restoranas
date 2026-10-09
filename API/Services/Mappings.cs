using RestaurantApi.DTOs;
using RestaurantApi.Models;

namespace RestaurantApi.Services;

public class FoodStats
{
    public Food Food { get; set; } = null!;
    public int RestaurantId { get; set; }
    public double AverageRating { get; set; }
    public int ReviewCount { get; set; }
}

public static class Mappings
{
    public static UserDto ToDto(this User u) => new(u.Id, u.Username, u.Email, u.Role, u.CreatedAt);

    public static RestaurantDto ToDto(this Restaurant r) =>
        new(r.Id, r.Name, r.Description, r.Address, r.ImageUrl, r.IsApproved, r.OwnerId, r.CreatedAt)
        {
            Links =
            [
                new ResourceLinkDto("self", $"/api/restaurants/{r.Id}"),
                new ResourceLinkDto("categories", $"/api/restaurants/{r.Id}/categories"),
                new ResourceLinkDto("menu", $"/api/restaurants/{r.Id}/menu")
            ]
        };

    public static CategoryDto ToDto(this MenuCategory c) =>
        new(c.Id, c.Name, c.RestaurantId) { Links = CategoryLinks(c.Id, c.RestaurantId) };

    public static MenuCategoryDto ToMenuDto(this MenuCategory c, IEnumerable<FoodDto> foods) =>
        new(c.Id, c.Name, c.RestaurantId, foods.ToList()) { Links = CategoryLinks(c.Id, c.RestaurantId) };

    public static FoodDto ToDto(this FoodStats s) =>
        new(s.Food.Id, s.Food.Name, s.Food.Description, s.Food.Price, s.Food.ImageUrl, s.Food.CategoryId, s.RestaurantId,
            Math.Round(s.AverageRating, 1), s.ReviewCount)
        {
            Links =
            [
                new ResourceLinkDto("self", $"/api/foods/{s.Food.Id}"),
                new ResourceLinkDto("category", $"/api/categories/{s.Food.CategoryId}"),
                new ResourceLinkDto("reviews", $"/api/foods/{s.Food.Id}/reviews")
            ]
        };

    public static ReviewDto ToDto(this Review r) =>
        new(r.Id, r.Rating, r.Comment, r.CreatedAt, r.FoodId, r.UserId, r.User.Username)
        {
            Links =
            [
                new ResourceLinkDto("self", $"/api/reviews/{r.Id}"),
                new ResourceLinkDto("food", $"/api/foods/{r.FoodId}")
            ]
        };

    private static IReadOnlyList<ResourceLinkDto> CategoryLinks(int categoryId, int restaurantId) =>
    [
        new ResourceLinkDto("self", $"/api/categories/{categoryId}"),
        new ResourceLinkDto("restaurant", $"/api/restaurants/{restaurantId}"),
        new ResourceLinkDto("foods", $"/api/categories/{categoryId}/foods")
    ];
}
