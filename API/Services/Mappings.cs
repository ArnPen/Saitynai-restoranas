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
        new(r.Id, r.Name, r.Description, r.Address, r.ImageUrl, r.IsApproved, r.OwnerId, r.CreatedAt);

    public static CategoryDto ToDto(this MenuCategory c) => new(c.Id, c.Name, c.RestaurantId);

    public static FoodDto ToDto(this FoodStats s) =>
        new(s.Food.Id, s.Food.Name, s.Food.Description, s.Food.Price, s.Food.ImageUrl, s.Food.CategoryId, s.RestaurantId,
            Math.Round(s.AverageRating, 1), s.ReviewCount);

    public static ReviewDto ToDto(this Review r) =>
        new(r.Id, r.Rating, r.Comment, r.CreatedAt, r.FoodId, r.UserId, r.User.Username);
}
