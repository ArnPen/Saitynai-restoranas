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
                new ResourceLinkDto("menu", $"/api/restaurants/{r.Id}/menu")
            ]
        };

    public static CategoryDto ToDto(this MenuCategory c) =>
        new(c.Id, c.Name, c.RestaurantId) { Links = CategoryLinks(c.RestaurantId) };

    public static MenuCategoryDto ToMenuDto(this MenuCategory c, IEnumerable<FoodDto> foods) =>
        new(c.Id, c.Name, c.RestaurantId, foods.ToList()) { Links = CategoryLinks(c.RestaurantId) };

    public static FoodDto ToDto(this FoodStats s) =>
        new(s.Food.Id, s.Food.Name, s.Food.Description, s.Food.Price, s.Food.ImageUrl, s.Food.CategoryId, s.RestaurantId,
            Math.Round(s.AverageRating, 1), s.ReviewCount)
        {
            Links =
            [
                new ResourceLinkDto("self", $"/api/restaurants/{s.RestaurantId}/categories/{s.Food.CategoryId}/foods/{s.Food.Id}"),
                new ResourceLinkDto("menu", $"/api/restaurants/{s.RestaurantId}/menu"),
                new ResourceLinkDto("reviews", $"/api/restaurants/{s.RestaurantId}/categories/{s.Food.CategoryId}/foods/{s.Food.Id}/reviews")
            ]
        };

    public static ReviewDto ToDto(this Review r) =>
        new(r.Id, r.Rating, r.Comment, r.CreatedAt, r.FoodId, r.UserId, r.User.Username)
        {
            Links =
            [
                new ResourceLinkDto("reviews", $"/api/restaurants/{r.Food.Category.RestaurantId}/categories/{r.Food.CategoryId}/foods/{r.FoodId}/reviews"),
                new ResourceLinkDto("food", $"/api/restaurants/{r.Food.Category.RestaurantId}/categories/{r.Food.CategoryId}/foods/{r.FoodId}")
            ]
        };

    private static IReadOnlyList<ResourceLinkDto> CategoryLinks(int restaurantId) =>
    [
        new ResourceLinkDto("restaurant", $"/api/restaurants/{restaurantId}"),
        new ResourceLinkDto("menu", $"/api/restaurants/{restaurantId}/menu")
    ];
}
