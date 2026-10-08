using RestaurantApi.DTOs;
using RestaurantApi.Models;
using RestaurantApi.Repositories;

namespace RestaurantApi.Services;

public interface ICategoryService
{
    Task<List<CategoryDto>> GetByRestaurantAsync(int restaurantId, Actor? actor);
    Task<List<MenuCategoryDto>> GetMenuAsync(int restaurantId, Actor? actor);
    Task<CategoryDto> GetAsync(int id, Actor? actor);
    Task<CategoryDto> CreateAsync(int restaurantId, CategoryRequest request, Actor actor);
    Task<CategoryDto> UpdateAsync(int id, CategoryRequest request, Actor actor);
    Task DeleteAsync(int id, Actor actor);
}

public class CategoryService(ICategoryRepository categories, IRestaurantRepository restaurants, IFoodRepository foods) : ICategoryService
{
    public async Task<List<CategoryDto>> GetByRestaurantAsync(int restaurantId, Actor? actor)
    {
        await GetVisibleRestaurantAsync(restaurantId, actor);
        return (await categories.GetByRestaurantAsync(restaurantId)).Select(c => c.ToDto()).ToList();
    }

    public async Task<List<MenuCategoryDto>> GetMenuAsync(int restaurantId, Actor? actor)
    {
        await GetVisibleRestaurantAsync(restaurantId, actor);
        var cats = await categories.GetByRestaurantAsync(restaurantId);
        var items = (await foods.GetByRestaurantAsync(restaurantId)).ToLookup(f => f.Food.CategoryId);
        return cats.Select(c => new MenuCategoryDto(c.Id, c.Name, c.RestaurantId, items[c.Id].Select(f => f.ToDto()).ToList())).ToList();
    }

    public async Task<CategoryDto> GetAsync(int id, Actor? actor)
    {
        var category = await categories.GetByIdAsync(id);
        if (category is null || !Access.CanView(category.Restaurant, actor)) throw ApiException.NotFound("Category not found.");
        return category.ToDto();
    }

    public async Task<CategoryDto> CreateAsync(int restaurantId, CategoryRequest request, Actor actor)
    {
        var restaurant = await GetVisibleRestaurantAsync(restaurantId, actor);
        Access.EnsureCanManage(restaurant, actor);
        var category = new MenuCategory { Name = request.Name.Trim(), RestaurantId = restaurantId };
        await categories.AddAsync(category);
        return category.ToDto();
    }

    public async Task<CategoryDto> UpdateAsync(int id, CategoryRequest request, Actor actor)
    {
        var category = await GetManageableAsync(id, actor);
        category.Name = request.Name.Trim();
        await categories.SaveAsync();
        return category.ToDto();
    }

    public async Task DeleteAsync(int id, Actor actor) =>
        await categories.DeleteAsync(await GetManageableAsync(id, actor));

    private async Task<Restaurant> GetVisibleRestaurantAsync(int restaurantId, Actor? actor)
    {
        var restaurant = await restaurants.GetByIdAsync(restaurantId);
        if (restaurant is null || !Access.CanView(restaurant, actor)) throw ApiException.NotFound("Restaurant not found.");
        return restaurant;
    }

    private async Task<MenuCategory> GetManageableAsync(int id, Actor actor)
    {
        var category = await categories.GetByIdAsync(id) ?? throw ApiException.NotFound("Category not found.");
        Access.EnsureCanManage(category.Restaurant, actor);
        return category;
    }
}
