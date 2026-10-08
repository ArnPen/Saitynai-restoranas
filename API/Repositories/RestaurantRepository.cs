using Microsoft.EntityFrameworkCore;
using RestaurantApi.Data;
using RestaurantApi.Models;

namespace RestaurantApi.Repositories;

public interface IRestaurantRepository
{
    Task<List<Restaurant>> GetByApprovalAsync(bool approved);
    Task<List<Restaurant>> GetByOwnerAsync(int ownerId);
    Task<Restaurant?> GetByIdAsync(int id);
    Task AddAsync(Restaurant restaurant);
    Task SaveAsync();
    Task DeleteAsync(Restaurant restaurant);
}

public class RestaurantRepository(AppDbContext db) : IRestaurantRepository
{
    public Task<List<Restaurant>> GetByApprovalAsync(bool approved) =>
        db.Restaurants.AsNoTracking().Where(r => r.IsApproved == approved).OrderBy(r => r.Name).ToListAsync();

    public Task<List<Restaurant>> GetByOwnerAsync(int ownerId) =>
        db.Restaurants.AsNoTracking().Where(r => r.OwnerId == ownerId).OrderBy(r => r.Name).ToListAsync();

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
}
