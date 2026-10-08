using RestaurantApi.DTOs;
using RestaurantApi.Models;
using RestaurantApi.Repositories;

namespace RestaurantApi.Services;

public interface IAuthService
{
    Task<AuthResponse> RegisterAsync(RegisterRequest request);
    Task<AuthResponse> LoginAsync(LoginRequest request);
    Task<AuthResponse> RefreshAsync(string refreshToken);
    Task LogoutAsync(string refreshToken);
}

public class AuthService(IUserRepository users, IRefreshTokenRepository refreshTokens, ITokenService tokens) : IAuthService
{
    public async Task<AuthResponse> RegisterAsync(RegisterRequest request)
    {
        var email = request.Email.Trim().ToLowerInvariant();
        var username = request.Username.Trim();
        if (await users.ExistsAsync(email, username))
            throw ApiException.Conflict("A user with this email or username already exists.");

        var user = new User
        {
            Username = username,
            Email = email,
            PasswordHash = BCrypt.Net.BCrypt.HashPassword(request.Password),
            Role = Roles.User
        };
        await users.AddAsync(user);
        return await IssueAsync(user);
    }

    public async Task<AuthResponse> LoginAsync(LoginRequest request)
    {
        var user = await users.GetByEmailAsync(request.Email.Trim().ToLowerInvariant());
        if (user is null || !BCrypt.Net.BCrypt.Verify(request.Password, user.PasswordHash))
            throw ApiException.Unauthorized("Invalid email or password.");
        return await IssueAsync(user);
    }

    // Rotation: each refresh token is single-use. Presenting an already-used token revokes the user's whole token family.
    public async Task<AuthResponse> RefreshAsync(string refreshToken)
    {
        var stored = await refreshTokens.GetByHashAsync(tokens.Hash(refreshToken))
            ?? throw ApiException.Unauthorized("Invalid refresh token.");

        if (stored.RevokedAt is not null)
        {
            await refreshTokens.RevokeAllForUserAsync(stored.UserId);
            throw ApiException.Unauthorized("Refresh token has been revoked.");
        }
        if (stored.ExpiresAt <= DateTime.UtcNow)
            throw ApiException.Unauthorized("Refresh token has expired.");

        stored.RevokedAt = DateTime.UtcNow;
        await refreshTokens.SaveAsync();
        return await IssueAsync(stored.User);
    }

    public async Task LogoutAsync(string refreshToken)
    {
        var stored = await refreshTokens.GetByHashAsync(tokens.Hash(refreshToken));
        if (stored is null || stored.RevokedAt is not null) return;
        stored.RevokedAt = DateTime.UtcNow;
        await refreshTokens.SaveAsync();
    }

    private async Task<AuthResponse> IssueAsync(User user)
    {
        var (access, expires) = tokens.CreateAccessToken(user);
        var (raw, hash) = tokens.CreateRefreshToken();
        await refreshTokens.AddAsync(new RefreshToken { UserId = user.Id, TokenHash = hash, ExpiresAt = tokens.RefreshExpiry() });
        return new AuthResponse(access, raw, expires, user.ToDto());
    }
}
