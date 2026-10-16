using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RestaurantApi.DTOs;
using RestaurantApi.Models;
using RestaurantApi.Services;

namespace RestaurantApi.Controllers;

[ApiController]
[Route("api/restaurants")]
[ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest, "application/json")]
[ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest, "application/problem+json")]
[ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized, "application/json")]
[ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status403Forbidden, "application/json")]
[ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound, "application/json")]
public class RestaurantsController(IRestaurantService restaurants, ICategoryService categories) : ControllerBase
{
    /// <param name="status">Omit for approved restaurants; "pending" (admin only) for restaurants awaiting approval.</param>
    [HttpGet]
    [AllowAnonymous]
    [ProducesResponseType(typeof(PagedResponseDto<RestaurantDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<PagedResponseDto<RestaurantDto>>> GetAll(
        [FromQuery] string? status,
        [FromQuery] RestaurantListQuery query)
    {
        var result = await restaurants.GetAllAsync(
            string.Equals(status, "pending", StringComparison.OrdinalIgnoreCase),
            query.Search,
            query.Sort,
            query.Page,
            query.PageSize,
            User.TryGetActor());
        return PagedResponseFactory.Create(result, query.Page, query.PageSize, Request);
    }

    [HttpGet("mine")]
    [Authorize]
    [ProducesResponseType(typeof(PagedResponseDto<RestaurantDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<PagedResponseDto<RestaurantDto>>> GetMine([FromQuery] RestaurantListQuery query)
    {
        var result = await restaurants.GetMineAsync(User.GetActor(), query.Search, query.Sort, query.Page, query.PageSize);
        return PagedResponseFactory.Create(result, query.Page, query.PageSize, Request);
    }

    [HttpGet("{restaurantId:int}/menu")]
    [AllowAnonymous]
    [ProducesResponseType(typeof(PagedResponseDto<MenuCategoryDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<PagedResponseDto<MenuCategoryDto>>> GetMenu(
        int restaurantId, [FromQuery] PaginationQuery query)
    {
        var result = await categories.GetMenuAsync(
            restaurantId, query.Page, query.PageSize, User.TryGetActor());
        return PagedResponseFactory.Create(result, query.Page, query.PageSize, Request);
    }

    [HttpGet("{id:int}")]
    [AllowAnonymous]
    [ProducesResponseType(typeof(RestaurantDto), StatusCodes.Status200OK)]
    public async Task<ActionResult<RestaurantDto>> Get(int id) => await restaurants.GetAsync(id, User.TryGetActor());

    [HttpPost]
    [Authorize]
    [ProducesResponseType(typeof(RestaurantDto), StatusCodes.Status201Created)]
    public async Task<ActionResult<RestaurantDto>> Create(RestaurantRequest request)
    {
        var created = await restaurants.CreateAsync(request, User.GetActor());
        return CreatedAtAction(nameof(Get), new { id = created.Id }, created);
    }

    [HttpPut("{id:int}")]
    [Authorize]
    [ProducesResponseType(typeof(RestaurantDto), StatusCodes.Status200OK)]
    public async Task<ActionResult<RestaurantDto>> Update(int id, RestaurantRequest request) =>
        await restaurants.UpdateAsync(id, request, User.GetActor());

    [HttpDelete("{id:int}")]
    [Authorize]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<IActionResult> Delete(int id)
    {
        await restaurants.DeleteAsync(id, User.GetActor());
        return NoContent();
    }

    [HttpPost("{id:int}/approve")]
    [Authorize(Roles = Roles.Admin)]
    [ProducesResponseType(typeof(RestaurantDto), StatusCodes.Status200OK)]
    public async Task<ActionResult<RestaurantDto>> Approve(int id) => await restaurants.ApproveAsync(id);

    [HttpPost("{id:int}/image")]
    [Authorize]
    [ProducesResponseType(typeof(RestaurantDto), StatusCodes.Status200OK)]
    public async Task<ActionResult<RestaurantDto>> UploadImage(int id, IFormFile file) =>
        await restaurants.SetImageAsync(id, file, User.GetActor());
}
