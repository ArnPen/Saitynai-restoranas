using Microsoft.EntityFrameworkCore;
using RestaurantApi.Models;

namespace RestaurantApi.Data;

public static class DbInitializer
{
    public static async Task InitializeAsync(IServiceProvider services, IConfiguration config)
    {
        using var scope = services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        await db.Database.EnsureCreatedAsync();

        if (await db.Users.AnyAsync(u => u.Role == Roles.Admin)) return;

        var email = config["Seed:AdminEmail"] ?? "admin@restaurants.local";
        var password = config["Seed:AdminPassword"] ?? "Admin123!";
        db.Users.Add(new User
        {
            Username = "admin",
            Email = email.ToLowerInvariant(),
            PasswordHash = BCrypt.Net.BCrypt.HashPassword(password),
            Role = Roles.Admin
        });
        await db.SaveChangesAsync();
    }
}
