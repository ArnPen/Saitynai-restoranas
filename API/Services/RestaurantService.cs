using RestaurantApi.DTOs;
using RestaurantApi.Models;
using RestaurantApi.Repositories;

namespace RestaurantApi.Services;

public interface IRestaurantService
{
    Task<PagedData<RestaurantDto>> GetAllAsync(bool pendingOnly, string? search, string sort, int page, int pageSize, Actor? actor);
    Task<PagedData<RestaurantDto>> GetMineAsync(Actor actor, string? search, string sort, int page, int pageSize);
    Task<RestaurantDto> GetAsync(int id, Actor? actor);
    Task<RestaurantDto> CreateAsync(RestaurantRequest request, Actor actor);
    Task<RestaurantDto> UpdateAsync(int id, RestaurantRequest request, Actor actor);
    Task DeleteAsync(int id, Actor actor);
    Task<RestaurantDto> ApproveAsync(int id);
    Task<RestaurantDto> SetImageAsync(int id, IFormFile file, Actor actor);
}

public class RestaurantService(IRestaurantRepository restaurants, IImageService images) : IRestaurantService
{
    public async Task<PagedData<RestaurantDto>> GetAllAsync(bool pendingOnly, string? search, string sort, int page, int pageSize, Actor? actor)
    {
        if (pendingOnly && actor is not { IsAdmin: true }) throw ApiException.Forbidden();
        var result = await restaurants.GetByApprovalAsync(!pendingOnly, search, sort, page, pageSize);
        return new PagedData<RestaurantDto>(result.Items.Select(r => r.ToDto()).ToList(), result.TotalItems);
    }

    public async Task<PagedData<RestaurantDto>> GetMineAsync(Actor actor, string? search, string sort, int page, int pageSize)
    {
        var result = await restaurants.GetByOwnerAsync(actor.Id, search, sort, page, pageSize);
        return new PagedData<RestaurantDto>(result.Items.Select(r => r.ToDto()).ToList(), result.TotalItems);
    }

    public async Task<RestaurantDto> GetAsync(int id, Actor? actor)
    {
        var restaurant = await restaurants.GetByIdAsync(id);
        if (restaurant is null || !Access.CanView(restaurant, actor)) throw ApiException.NotFound("Restaurant not found.");
        return restaurant.ToDto();
    }

    public async Task<RestaurantDto> CreateAsync(RestaurantRequest request, Actor actor)
    {
        var restaurant = new Restaurant
        {
            Name = request.Name.Trim(),
            Description = request.Description.Trim(),
            Address = request.Address?.Trim(),
            OwnerId = actor.Id,
            IsApproved = actor.IsAdmin
        };
        await restaurants.AddAsync(restaurant);
        return restaurant.ToDto();
    }

    public async Task<RestaurantDto> UpdateAsync(int id, RestaurantRequest request, Actor actor)
    {
        var restaurant = await GetManageableAsync(id, actor);
        restaurant.Name = request.Name.Trim();
        restaurant.Description = request.Description.Trim();
        restaurant.Address = request.Address?.Trim();
        await restaurants.SaveAsync();
        return restaurant.ToDto();
    }

    public async Task DeleteAsync(int id, Actor actor)
    {
        var restaurant = await GetManageableAsync(id, actor);
        await restaurants.DeleteAsync(restaurant);
        images.Delete(restaurant.ImageUrl);
    }

    public async Task<RestaurantDto> ApproveAsync(int id)
    {
        var restaurant = await restaurants.GetByIdAsync(id) ?? throw ApiException.NotFound("Restaurant not found.");
        restaurant.IsApproved = true;
        await restaurants.SaveAsync();
        return restaurant.ToDto();
    }

    public async Task<RestaurantDto> SetImageAsync(int id, IFormFile file, Actor actor)
    {
        var restaurant = await GetManageableAsync(id, actor);
        var old = restaurant.ImageUrl;
        restaurant.ImageUrl = await images.SaveAsync(file);
        await restaurants.SaveAsync();
        images.Delete(old);
        return restaurant.ToDto();
    }

    private async Task<Restaurant> GetManageableAsync(int id, Actor actor)
    {
        var restaurant = await restaurants.GetByIdAsync(id) ?? throw ApiException.NotFound("Restaurant not found.");
        Access.EnsureCanManage(restaurant, actor);
        return restaurant;
    }
}
