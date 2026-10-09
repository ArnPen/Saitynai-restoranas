using Microsoft.EntityFrameworkCore;
using RestaurantApi.Data;
using RestaurantApi.Models;

namespace RestaurantApi.Repositories;

public interface IRestaurantRepository
{
    Task<PagedData<Restaurant>> GetByApprovalAsync(bool approved, string? search, string sort, int page, int pageSize);
    Task<PagedData<Restaurant>> GetByOwnerAsync(int ownerId, string? search, string sort, int page, int pageSize);
    Task<Restaurant?> GetByIdAsync(int id);
    Task AddAsync(Restaurant restaurant);
    Task SaveAsync();
    Task DeleteAsync(Restaurant restaurant);
}

public class RestaurantRepository(AppDbContext db) : IRestaurantRepository
{
    public Task<PagedData<Restaurant>> GetByApprovalAsync(bool approved, string? search, string sort, int page, int pageSize) =>
        GetFilteredRestaurants(db.Restaurants.AsNoTracking().Where(r => r.IsApproved == approved), search, sort)
            .ToPagedDataAsync(page, pageSize);

    public Task<PagedData<Restaurant>> GetByOwnerAsync(int ownerId, string? search, string sort, int page, int pageSize) =>
        GetFilteredRestaurants(db.Restaurants.AsNoTracking().Where(r => r.OwnerId == ownerId), search, sort)
            .ToPagedDataAsync(page, pageSize);

    public Task<Restaurant?> GetByIdAsync(int id) => db.Restaurants.FirstOrDefaultAsync(r => r.Id == id);

    public async Task AddAsync(Restaurant restaurant)
    {
        db.Restaurants.Add(restaurant);
        await db.SaveChangesAsync();
    }

    public Task SaveAsync() => db.SaveChangesAsync();

    public async Task DeleteAsync(Restaurant restaurant)
    {
        db.Restaurants.Remove(restaurant);
        await db.SaveChangesAsync();
    }

    private static IQueryable<Restaurant> GetFilteredRestaurants(IQueryable<Restaurant> query, string? search, string sort)
    {
        var normalizedSearch = search?.Trim().ToLowerInvariant();
        if (!string.IsNullOrEmpty(normalizedSearch))
            query = query.Where(r =>
                r.Name.ToLower().Contains(normalizedSearch) ||
                (r.Address != null && r.Address.ToLower().Contains(normalizedSearch)));

        return sort switch
        {
            "nameDesc" => query.OrderByDescending(r => r.Name).ThenBy(r => r.Id),
            "newest" => query.OrderByDescending(r => r.CreatedAt).ThenByDescending(r => r.Id),
            _ => query.OrderBy(r => r.Name).ThenBy(r => r.Id)
        };
    }
}
