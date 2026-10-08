using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Antiforgery;
using Microsoft.Extensions.Options;
using RestaurantApi.DTOs;
using RestaurantApi.Services;

namespace RestaurantApi.Controllers;

[ApiController]
[Route("api/auth")]
[ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest, "application/json")]
[ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest, "application/problem+json")]
[ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized, "application/json")]
public class AuthController(
IAuthService auth,
IAntiforgery antiforgery,
IOptions<JwtOptions> jwtOptions,
IWebHostEnvironment environment) : ControllerBase
{
[HttpGet("csrf")]
[AllowAnonymous]
[ProducesResponseType(typeof(CsrfTokenResponse), StatusCodes.Status200OK)]
public ActionResult<CsrfTokenResponse> GetCsrfToken()
{
    var tokens = antiforgery.GetAndStoreTokens(HttpContext);
    return Ok(new CsrfTokenResponse(
        tokens.RequestToken ?? throw new InvalidOperationException("Failed to generate a CSRF request token.")));
}

[HttpPost("register")]
[AllowAnonymous]
[ProducesResponseType(typeof(UserDto), StatusCodes.Status201Created)]
[ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict, "application/json")]
public async Task<ActionResult<UserDto>> Register(RegisterRequest request)
{
    var result = await auth.RegisterAsync(request);
    SetAuthCookies(result);
    return StatusCode(StatusCodes.Status201Created, result.User);
}

[HttpPost("login")]
[AllowAnonymous]
[ProducesResponseType(typeof(UserDto), StatusCodes.Status200OK)]
public async Task<ActionResult<UserDto>> Login(LoginRequest request)
{
    var result = await auth.LoginAsync(request);
    SetAuthCookies(result);
    return Ok(result.User);
}

[HttpPost("refresh")]
[AllowAnonymous]
[ProducesResponseType(typeof(UserDto), StatusCodes.Status200OK)]
public async Task<ActionResult<UserDto>> Refresh()
{
    var refreshToken = Request.Cookies[AuthCookieNames.RefreshToken]
        ?? throw ApiException.Unauthorized("Refresh token is missing.");
    var result = await auth.RefreshAsync(refreshToken);
    SetAuthCookies(result);
    return Ok(result.User);
}

[HttpPost("logout")]
[AllowAnonymous]
[ProducesResponseType(StatusCodes.Status204NoContent)]
public async Task<IActionResult> Logout()
{
    if (Request.Cookies.TryGetValue(AuthCookieNames.RefreshToken, out var refreshToken))
        await auth.LogoutAsync(refreshToken);

    ClearAuthCookies();
    return NoContent();
}

private void SetAuthCookies(AuthResponse response)
{
    var cookieSettings = new CookieOptions
    {
        HttpOnly = true,
        Secure = !environment.IsDevelopment() || Request.IsHttps,
        SameSite = SameSiteMode.Strict,
        IsEssential = true
    };

    Response.Cookies.Append(AuthCookieNames.AccessToken, response.AccessToken, new CookieOptions
    {
        HttpOnly = cookieSettings.HttpOnly,
        Secure = cookieSettings.Secure,
        SameSite = cookieSettings.SameSite,
        IsEssential = cookieSettings.IsEssential,
        Path = "/api",
        Expires = new DateTimeOffset(response.AccessTokenExpiresAt)
    });

    Response.Cookies.Append(AuthCookieNames.RefreshToken, response.RefreshToken, new CookieOptions
    {
        HttpOnly = cookieSettings.HttpOnly,
        Secure = cookieSettings.Secure,
        SameSite = cookieSettings.SameSite,
        IsEssential = cookieSettings.IsEssential,
        Path = "/api/auth",
        Expires = DateTimeOffset.UtcNow.AddDays(jwtOptions.Value.RefreshTokenDays)
    });
}

private void ClearAuthCookies()
{
    var secure = !environment.IsDevelopment() || Request.IsHttps;
    Response.Cookies.Delete(AuthCookieNames.AccessToken, new CookieOptions
    {
        HttpOnly = true,
        Secure = secure,
        SameSite = SameSiteMode.Strict,
        Path = "/api"
    });
    Response.Cookies.Delete(AuthCookieNames.RefreshToken, new CookieOptions
    {
        HttpOnly = true,
        Secure = secure,
        SameSite = SameSiteMode.Strict,
        Path = "/api/auth"
    });
}
}
