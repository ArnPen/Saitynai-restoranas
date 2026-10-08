using Microsoft.EntityFrameworkCore;
using RestaurantApi.Data;
using RestaurantApi.Models;
using RestaurantApi.Services;

namespace RestaurantApi.Repositories;

public interface IFoodRepository
{
    Task<List<FoodStats>> GetByCategoryAsync(int categoryId);
    Task<List<FoodStats>> GetByRestaurantAsync(int restaurantId);
    Task<FoodStats?> GetStatsAsync(int id);
    Task<Food?> GetByIdAsync(int id);
    Task AddAsync(Food food);
    Task SaveAsync();
    Task DeleteAsync(Food food);
}

public class FoodRepository(AppDbContext db) : IFoodRepository
{
    private IQueryable<FoodStats> Stats(IQueryable<Food> foods) =>
        foods.AsNoTracking().OrderBy(f => f.Id).Select(f => new FoodStats
        {
            Food = f,
            RestaurantId = f.Category.RestaurantId,
            AverageRating = f.Reviews.Average(r => (double?)r.Rating) ?? 0,
            ReviewCount = f.Reviews.Count
        });

    public Task<List<FoodStats>> GetByCategoryAsync(int categoryId) =>
        Stats(db.Foods.Where(f => f.CategoryId == categoryId)).ToListAsync();

    public Task<List<FoodStats>> GetByRestaurantAsync(int restaurantId) =>
        Stats(db.Foods.Where(f => f.Category.RestaurantId == restaurantId)).ToListAsync();

    public Task<FoodStats?> GetStatsAsync(int id) =>
        Stats(db.Foods.Where(f => f.Id == id)).FirstOrDefaultAsync();

    public Task<Food?> GetByIdAsync(int id) =>
        db.Foods.Include(f => f.Category).ThenInclude(c => c.Restaurant).FirstOrDefaultAsync(f => f.Id == id);

    public async Task AddAsync(Food food)
    {
        db.Foods.Add(food);
        await db.SaveChangesAsync();
    }

    public Task SaveAsync() => db.SaveChangesAsync();

    public async Task DeleteAsync(Food food)
    {
        db.Foods.Remove(food);
        await db.SaveChangesAsync();
    }
}
