using RestaurantApi.DTOs;
using RestaurantApi.Models;
using RestaurantApi.Repositories;

namespace RestaurantApi.Services;

public interface IFoodService
{
    Task<PagedData<FoodDto>> GetByCategoryAsync(int categoryId, int page, int pageSize, Actor? actor);
    Task<FoodDto> GetAsync(int id, Actor? actor);
    Task<FoodDto> CreateAsync(int categoryId, FoodRequest request, Actor actor);
    Task<FoodDto> UpdateAsync(int id, FoodRequest request, Actor actor);
    Task DeleteAsync(int id, Actor actor);
    Task<FoodDto> SetImageAsync(int id, IFormFile file, Actor actor);
}

public class FoodService(IFoodRepository foods, ICategoryRepository categories, IReviewRepository reviews, IImageService images) : IFoodService
{
    public async Task<PagedData<FoodDto>> GetByCategoryAsync(int categoryId, int page, int pageSize, Actor? actor)
    {
        var category = await categories.GetByIdAsync(categoryId);
        if (category is null || !Access.CanView(category.Restaurant, actor)) throw ApiException.NotFound("Category not found.");
        var result = await foods.GetByCategoryAsync(categoryId, page, pageSize);
        return new PagedData<FoodDto>(result.Items.Select(f => f.ToDto()).ToList(), result.TotalItems);
    }

    public async Task<FoodDto> GetAsync(int id, Actor? actor)
    {
        var food = await foods.GetByIdAsync(id);
        if (food is null || !Access.CanView(food.Category.Restaurant, actor)) throw ApiException.NotFound("Food not found.");
        var result = (await foods.GetStatsAsync(id))!.ToDto();
        return actor is null ? result : result with { HasReviewed = await reviews.ExistsAsync(id, actor.Id) };
    }

    public async Task<FoodDto> CreateAsync(int categoryId, FoodRequest request, Actor actor)
    {
        var category = await categories.GetByIdAsync(categoryId) ?? throw ApiException.NotFound("Category not found.");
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

    public async Task<FoodDto> UpdateAsync(int id, FoodRequest request, Actor actor)
    {
        var food = await GetManageableAsync(id, actor);
        food.Name = request.Name.Trim();
        food.Description = request.Description.Trim();
        food.Price = request.Price;
        await foods.SaveAsync();
        return (await foods.GetStatsAsync(id))!.ToDto();
    }

    public async Task DeleteAsync(int id, Actor actor)
    {
        var food = await GetManageableAsync(id, actor);
        await foods.DeleteAsync(food);
        images.Delete(food.ImageUrl);
    }

    public async Task<FoodDto> SetImageAsync(int id, IFormFile file, Actor actor)
    {
        var food = await GetManageableAsync(id, actor);
        var old = food.ImageUrl;
        food.ImageUrl = await images.SaveAsync(file);
        await foods.SaveAsync();
        images.Delete(old);
        return (await foods.GetStatsAsync(id))!.ToDto();
    }

    private async Task<Food> GetManageableAsync(int id, Actor actor)
    {
        var food = await foods.GetByIdAsync(id) ?? throw ApiException.NotFound("Food not found.");
        Access.EnsureCanManage(food.Category.Restaurant, actor);
        return food;
    }
}
