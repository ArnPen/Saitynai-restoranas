using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RestaurantApi.DTOs;
using RestaurantApi.Services;

namespace RestaurantApi.Controllers;

[ApiController]
[Route("api")]
[ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest, "application/json")]
[ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest, "application/problem+json")]
[ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized, "application/json")]
[ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status403Forbidden, "application/json")]
[ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound, "application/json")]
public class CategoriesController(ICategoryService categories) : ControllerBase
{
    [HttpGet("restaurants/{restaurantId:int}/categories")]
    [AllowAnonymous]
    [ProducesResponseType(typeof(PagedResponseDto<CategoryDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<PagedResponseDto<CategoryDto>>> GetByRestaurant(int restaurantId, [FromQuery] PaginationQuery query)
    {
        var result = await categories.GetByRestaurantAsync(restaurantId, query.Page, query.PageSize, User.TryGetActor());
        return PagedResponseFactory.Create(result, query.Page, query.PageSize, Request);
    }

    /// <summary>A paged hierarchical view of a restaurant's categories and their foods.</summary>
    [HttpGet("restaurants/{restaurantId:int}/menu")]
    [AllowAnonymous]
    [ProducesResponseType(typeof(PagedResponseDto<MenuCategoryDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<PagedResponseDto<MenuCategoryDto>>> GetMenu(int restaurantId, [FromQuery] PaginationQuery query)
    {
        var result = await categories.GetMenuAsync(restaurantId, query.Page, query.PageSize, User.TryGetActor());
        return PagedResponseFactory.Create(result, query.Page, query.PageSize, Request);
    }

    [HttpPost("restaurants/{restaurantId:int}/categories")]
    [Authorize]
    [ProducesResponseType(typeof(CategoryDto), StatusCodes.Status201Created)]
    public async Task<ActionResult<CategoryDto>> Create(int restaurantId, CategoryRequest request)
    {
        var created = await categories.CreateAsync(restaurantId, request, User.GetActor());
        return CreatedAtAction(nameof(Get), new { id = created.Id }, created);
    }

    [HttpGet("categories/{id:int}")]
    [AllowAnonymous]
    [ProducesResponseType(typeof(CategoryDto), StatusCodes.Status200OK)]
    public async Task<ActionResult<CategoryDto>> Get(int id) => await categories.GetAsync(id, User.TryGetActor());

    [HttpPut("categories/{id:int}")]
    [Authorize]
    [ProducesResponseType(typeof(CategoryDto), StatusCodes.Status200OK)]
    public async Task<ActionResult<CategoryDto>> Update(int id, CategoryRequest request) =>
        await categories.UpdateAsync(id, request, User.GetActor());

    [HttpDelete("categories/{id:int}")]
    [Authorize]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<IActionResult> Delete(int id)
    {
        await categories.DeleteAsync(id, User.GetActor());
        return NoContent();
    }
}
