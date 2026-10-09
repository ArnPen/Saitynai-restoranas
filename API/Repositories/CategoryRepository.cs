using Microsoft.EntityFrameworkCore;
using RestaurantApi.Data;
using RestaurantApi.Models;

namespace RestaurantApi.Repositories;

public interface ICategoryRepository
{
    Task<PagedData<MenuCategory>> GetByRestaurantAsync(int restaurantId, int page, int pageSize);
    Task<MenuCategory?> GetByIdAsync(int id);
    Task AddAsync(MenuCategory category);
    Task SaveAsync();
    Task DeleteAsync(MenuCategory category);
}

public class CategoryRepository(AppDbContext db) : ICategoryRepository
{
    public Task<PagedData<MenuCategory>> GetByRestaurantAsync(int restaurantId, int page, int pageSize) =>
        db.Categories.AsNoTracking().Where(c => c.RestaurantId == restaurantId).OrderBy(c => c.Id)
            .ToPagedDataAsync(page, pageSize);

    public Task<MenuCategory?> GetByIdAsync(int id) =>
        db.Categories.Include(c => c.Restaurant).FirstOrDefaultAsync(c => c.Id == id);

    public async Task AddAsync(MenuCategory category)
    {
        db.Categories.Add(category);
        await db.SaveChangesAsync();
    }

    public Task SaveAsync() => db.SaveChangesAsync();

    public async Task DeleteAsync(MenuCategory category)
    {
        db.Categories.Remove(category);
        await db.SaveChangesAsync();
    }
}
