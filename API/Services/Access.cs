using System.Security.Claims;
using RestaurantApi.Models;

namespace RestaurantApi.Services;

public class ApiException(int statusCode, string message) : Exception(message)
{
    public int StatusCode { get; } = statusCode;

    public static ApiException NotFound(string message = "Resource not found.") => new(StatusCodes.Status404NotFound, message);
    public static ApiException Forbidden(string message = "You do not have permission to perform this action.") => new(StatusCodes.Status403Forbidden, message);
    public static ApiException Conflict(string message) => new(StatusCodes.Status409Conflict, message);
    public static ApiException Unauthorized(string message) => new(StatusCodes.Status401Unauthorized, message);
    public static ApiException BadRequest(string message) => new(StatusCodes.Status400BadRequest, message);
}

public record Actor(int Id, string Role)
{
    public bool IsAdmin => Role == Roles.Admin;
}

public static class ActorExtensions
{
    public static Actor? TryGetActor(this ClaimsPrincipal principal)
    {
        var id = principal.FindFirstValue("sub");
        var role = principal.FindFirstValue("role");
        return int.TryParse(id, out var userId) && role is not null ? new Actor(userId, role) : null;
    }

    public static Actor GetActor(this ClaimsPrincipal principal) =>
        principal.TryGetActor() ?? throw ApiException.Unauthorized("Authentication required.");
}

public static class Access
{
    public static bool CanView(Restaurant r, Actor? actor) =>
        r.IsApproved || (actor is not null && (actor.IsAdmin || actor.Id == r.OwnerId));

    public static void EnsureCanManage(Restaurant r, Actor actor)
    {
        if (!actor.IsAdmin && actor.Id != r.OwnerId) throw ApiException.Forbidden();
    }
}
