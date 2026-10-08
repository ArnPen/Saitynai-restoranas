using RestaurantApi.DTOs;
using RestaurantApi.Models;
using RestaurantApi.Repositories;

namespace RestaurantApi.Services;

public interface IUserService
{
    Task<List<UserDto>> GetAllAsync();
    Task<UserDto> GetAsync(int id, Actor actor);
    Task<UserDto> CreateAsync(CreateUserRequest request);
    Task<UserDto> UpdateAsync(int id, UpdateUserRequest request, Actor actor);
    Task DeleteAsync(int id, Actor actor);
}

public class UserService(IUserRepository users) : IUserService
{
    private static readonly string[] ValidRoles = [Roles.User, Roles.Admin];

    public async Task<List<UserDto>> GetAllAsync() => (await users.GetAllAsync()).Select(u => u.ToDto()).ToList();

    public async Task<UserDto> GetAsync(int id, Actor actor)
    {
        EnsureSelfOrAdmin(id, actor);
        return (await users.GetByIdAsync(id) ?? throw ApiException.NotFound("User not found.")).ToDto();
    }

    public async Task<UserDto> CreateAsync(CreateUserRequest request)
    {
        if (!ValidRoles.Contains(request.Role)) throw ApiException.BadRequest("Invalid role.");
        var email = request.Email.Trim().ToLowerInvariant();
        var username = request.Username.Trim();
        if (await users.ExistsAsync(email, username))
            throw ApiException.Conflict("A user with this email or username already exists.");

        var user = new User
        {
            Username = username,
            Email = email,
            PasswordHash = BCrypt.Net.BCrypt.HashPassword(request.Password),
            Role = request.Role
        };
        await users.AddAsync(user);
        return user.ToDto();
    }

    public async Task<UserDto> UpdateAsync(int id, UpdateUserRequest request, Actor actor)
    {
        EnsureSelfOrAdmin(id, actor);
        var user = await users.GetByIdAsync(id) ?? throw ApiException.NotFound("User not found.");

        var email = request.Email.Trim().ToLowerInvariant();
        var username = request.Username.Trim();
        if (await users.ExistsAsync(email, username, id))
            throw ApiException.Conflict("A user with this email or username already exists.");

        if (request.Role is not null && request.Role != user.Role)
        {
            if (!actor.IsAdmin) throw ApiException.Forbidden("Only administrators can change roles.");
            if (!ValidRoles.Contains(request.Role)) throw ApiException.BadRequest("Invalid role.");
            user.Role = request.Role;
        }

        user.Email = email;
        user.Username = username;
        await users.UpdateAsync(user);
        return user.ToDto();
    }

    public async Task DeleteAsync(int id, Actor actor)
    {
        if (!actor.IsAdmin) throw ApiException.Forbidden();
        if (actor.Id == id) throw ApiException.BadRequest("Administrators cannot delete their own account.");
        var user = await users.GetByIdAsync(id) ?? throw ApiException.NotFound("User not found.");
        await users.DeleteAsync(user);
    }

    private static void EnsureSelfOrAdmin(int id, Actor actor)
    {
        if (!actor.IsAdmin && actor.Id != id) throw ApiException.Forbidden();
    }
}
