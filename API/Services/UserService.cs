using RestaurantApi.DTOs;
using RestaurantApi.Models;
using RestaurantApi.Repositories;

namespace RestaurantApi.Services;

public interface IUserService
{
    Task<List<UserDto>> GetAllAsync();
    Task DeleteAsync(int id, Actor actor);
}

public class UserService(IUserRepository users) : IUserService
{
    public async Task<List<UserDto>> GetAllAsync() => (await users.GetAllAsync()).Select(u => u.ToDto()).ToList();

    public async Task DeleteAsync(int id, Actor actor)
    {
        if (!actor.IsAdmin) throw ApiException.Forbidden();
        if (actor.Id == id) throw ApiException.BadRequest("Administrators cannot delete their own account.");
        var user = await users.GetByIdAsync(id) ?? throw ApiException.NotFound("User not found.");
        await users.DeleteAsync(user);
    }

}
