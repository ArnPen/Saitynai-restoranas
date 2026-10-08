using Microsoft.EntityFrameworkCore;
using RestaurantApi.Data;
using RestaurantApi.Models;

namespace RestaurantApi.Repositories;

public interface IUserRepository
{
    Task<List<User>> GetAllAsync();
    Task<User?> GetByIdAsync(int id);
    Task<User?> GetByEmailAsync(string email);
    Task<bool> ExistsAsync(string email, string username, int? excludeId = null);
    Task AddAsync(User user);
    Task UpdateAsync(User user);
    Task DeleteAsync(User user);
}

public class UserRepository(AppDbContext db) : IUserRepository
{
    public Task<List<User>> GetAllAsync() => db.Users.AsNoTracking().OrderBy(u => u.Id).ToListAsync();

    public Task<User?> GetByIdAsync(int id) => db.Users.FirstOrDefaultAsync(u => u.Id == id);

    public Task<User?> GetByEmailAsync(string email) => db.Users.FirstOrDefaultAsync(u => u.Email == email);

    public Task<bool> ExistsAsync(string email, string username, int? excludeId = null) =>
        db.Users.AnyAsync(u => u.Id != excludeId && (u.Email == email || u.Username == username));

    public async Task AddAsync(User user)
    {
        db.Users.Add(user);
        await db.SaveChangesAsync();
    }

    public Task UpdateAsync(User user) => db.SaveChangesAsync();

    public async Task DeleteAsync(User user)
    {
        db.Users.Remove(user);
        await db.SaveChangesAsync();
    }
}
