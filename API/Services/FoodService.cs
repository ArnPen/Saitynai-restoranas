using RestaurantApi.DTOs;
using RestaurantApi.Models;
using RestaurantApi.Repositories;

namespace RestaurantApi.Services;

public interface IFoodService
{
    Task<FoodDto> GetAsync(int restaurantId, int categoryId, int foodId, Actor? actor);
    Task<FoodDto> CreateAsync(int restaurantId, int categoryId, FoodRequest request, Actor actor);
    Task<FoodDto> UpdateAsync(int restaurantId, int categoryId, int foodId, FoodRequest request, Actor actor);
    Task DeleteAsync(int restaurantId, int categoryId, int foodId, Actor actor);
    Task<FoodDto> SetImageAsync(int restaurantId, int categoryId, int foodId, IFormFile file, Actor actor);
}

public class FoodService(IFoodRepository foods, ICategoryRepository categories, IReviewRepository reviews, IImageService images) : IFoodService
{
    public async Task<FoodDto> GetAsync(int restaurantId, int categoryId, int foodId, Actor? actor)
    {
        var food = await GetFoodInScopeAsync(restaurantId, categoryId, foodId);
        if (!Access.CanView(food.Category.Restaurant, actor)) throw ApiException.NotFound("Food not found.");
        var result = (await foods.GetStatsAsync(foodId))!.ToDto();
        return actor is null ? result : result with { HasReviewed = await reviews.ExistsAsync(foodId, actor.Id) };
    }

    public async Task<FoodDto> CreateAsync(int restaurantId, int categoryId, FoodRequest request, Actor actor)
    {
        var category = await GetCategoryInScopeAsync(restaurantId, categoryId);
        Access.EnsureCanManage(category.Restaurant, actor);
        var food = new Food
        {
            Name = request.Name.Trim(),
            Description = request.Description.Trim(),
            Price = request.Price,
            CategoryId = categoryId
        };
        await foods.AddAsync(food);
        return (await foods.GetStatsAsync(food.Id))!.ToDto();
    }

    public async Task<FoodDto> UpdateAsync(
        int restaurantId, int categoryId, int foodId, FoodRequest request, Actor actor)
    {
        var food = await GetManageableAsync(restaurantId, categoryId, foodId, actor);
        food.Name = request.Name.Trim();
        food.Description = request.Description.Trim();
        food.Price = request.Price;
        await foods.SaveAsync();
        return (await foods.GetStatsAsync(foodId))!.ToDto();
    }

    public async Task DeleteAsync(int restaurantId, int categoryId, int foodId, Actor actor)
    {
        var food = await GetManageableAsync(restaurantId, categoryId, foodId, actor);
        await foods.DeleteAsync(food);
        images.Delete(food.ImageUrl);
    }

    public async Task<FoodDto> SetImageAsync(
        int restaurantId, int categoryId, int foodId, IFormFile file, Actor actor)
    {
        var food = await GetManageableAsync(restaurantId, categoryId, foodId, actor);
        var old = food.ImageUrl;
        food.ImageUrl = await images.SaveAsync(file);
        await foods.SaveAsync();
        images.Delete(old);
        return (await foods.GetStatsAsync(foodId))!.ToDto();
    }

    private async Task<Food> GetManageableAsync(int restaurantId, int categoryId, int foodId, Actor actor)
    {
        var food = await GetFoodInScopeAsync(restaurantId, categoryId, foodId);
        Access.EnsureCanManage(food.Category.Restaurant, actor);
        return food;
    }

    private async Task<MenuCategory> GetCategoryInScopeAsync(int restaurantId, int categoryId)
    {
        var category = await categories.GetByIdAsync(categoryId);
        if (category is null || category.RestaurantId != restaurantId)
            throw ApiException.NotFound("Category not found.");
        return category;
    }

    private async Task<Food> GetFoodInScopeAsync(int restaurantId, int categoryId, int foodId)
    {
        var food = await foods.GetByIdAsync(foodId);
        if (food is null || food.CategoryId != categoryId || food.Category.RestaurantId != restaurantId)
            throw ApiException.NotFound("Food not found.");
        return food;
    }
}
