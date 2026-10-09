using Microsoft.EntityFrameworkCore;
using RestaurantApi.Data;
using RestaurantApi.Models;

namespace RestaurantApi.Repositories;

public interface IReviewRepository
{
    Task<PagedData<Review>> GetByFoodAsync(int foodId, int page, int pageSize);
    Task<Review?> GetByIdAsync(int id);
    Task<bool> ExistsAsync(int foodId, int userId);
    Task AddAsync(Review review);
    Task SaveAsync();
    Task DeleteAsync(Review review);
}

public class ReviewRepository(AppDbContext db) : IReviewRepository
{
    public Task<PagedData<Review>> GetByFoodAsync(int foodId, int page, int pageSize) =>
        db.Reviews.AsNoTracking().Include(r => r.User).Where(r => r.FoodId == foodId)
            .OrderByDescending(r => r.CreatedAt).ThenByDescending(r => r.Id).ToPagedDataAsync(page, pageSize);

    public Task<Review?> GetByIdAsync(int id) =>
        db.Reviews.Include(r => r.User).Include(r => r.Food).ThenInclude(f => f.Category).ThenInclude(c => c.Restaurant)
            .FirstOrDefaultAsync(r => r.Id == id);

    public Task<bool> ExistsAsync(int foodId, int userId) =>
        db.Reviews.AnyAsync(r => r.FoodId == foodId && r.UserId == userId);

    public async Task AddAsync(Review review)
    {
        db.Reviews.Add(review);
        await db.SaveChangesAsync();
    }

    public Task SaveAsync() => db.SaveChangesAsync();

    public async Task DeleteAsync(Review review)
    {
        db.Reviews.Remove(review);
        await db.SaveChangesAsync();
    }
}
