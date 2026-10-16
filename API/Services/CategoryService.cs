using RestaurantApi.DTOs;
using RestaurantApi.Models;
using RestaurantApi.Repositories;

namespace RestaurantApi.Services;

public interface ICategoryService
{
    Task<PagedData<MenuCategoryDto>> GetMenuAsync(int restaurantId, int page, int pageSize, Actor? actor);
    Task<CategoryDto> CreateAsync(int restaurantId, CategoryRequest request, Actor actor);
    Task<CategoryDto> UpdateAsync(int restaurantId, int categoryId, CategoryRequest request, Actor actor);
    Task DeleteAsync(int restaurantId, int categoryId, Actor actor);
}

public class CategoryService(ICategoryRepository categories, IRestaurantRepository restaurants, IFoodRepository foods) : ICategoryService
{
    public async Task<PagedData<MenuCategoryDto>> GetMenuAsync(int restaurantId, int page, int pageSize, Actor? actor)
    {
        await GetVisibleRestaurantAsync(restaurantId, actor);
        var cats = await categories.GetByRestaurantAsync(restaurantId, page, pageSize);
        var items = (await foods.GetByRestaurantAsync(restaurantId)).ToLookup(f => f.Food.CategoryId);
        var menu = cats.Items
            .Select(c => c.ToMenuDto(items[c.Id].Select(f => f.ToDto())))
            .ToList();
        return new PagedData<MenuCategoryDto>(menu, cats.TotalItems);
    }

    public async Task<CategoryDto> CreateAsync(int restaurantId, CategoryRequest request, Actor actor)
    {
        var restaurant = await GetVisibleRestaurantAsync(restaurantId, actor);
        Access.EnsureCanManage(restaurant, actor);
        var category = new MenuCategory { Name = request.Name.Trim(), RestaurantId = restaurantId };
        await categories.AddAsync(category);
        return category.ToDto();
    }

    public async Task<CategoryDto> UpdateAsync(int restaurantId, int categoryId, CategoryRequest request, Actor actor)
    {
        var category = await GetManageableAsync(restaurantId, categoryId, actor);
        category.Name = request.Name.Trim();
        await categories.SaveAsync();
        return category.ToDto();
    }

    public async Task DeleteAsync(int restaurantId, int categoryId, Actor actor) =>
        await categories.DeleteAsync(await GetManageableAsync(restaurantId, categoryId, actor));

    private async Task<Restaurant> GetVisibleRestaurantAsync(int restaurantId, Actor? actor)
    {
        var restaurant = await restaurants.GetByIdAsync(restaurantId);
        if (restaurant is null || !Access.CanView(restaurant, actor)) throw ApiException.NotFound("Restaurant not found.");
        return restaurant;
    }

    private async Task<MenuCategory> GetManageableAsync(int restaurantId, int categoryId, Actor actor)
    {
        var category = await GetInScopeAsync(restaurantId, categoryId);
        Access.EnsureCanManage(category.Restaurant, actor);
        return category;
    }

    private async Task<MenuCategory> GetInScopeAsync(int restaurantId, int categoryId)
    {
        var category = await categories.GetByIdAsync(categoryId);
        if (category is null || category.RestaurantId != restaurantId)
            throw ApiException.NotFound("Category not found.");
        return category;
    }
}
