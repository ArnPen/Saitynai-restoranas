using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RestaurantApi.DTOs;
using RestaurantApi.Services;

namespace RestaurantApi.Controllers;

[ApiController]
[Route("api/restaurants/{restaurantId:int}/categories")]
[ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest, "application/json")]
[ProducesResponseType(typeof(ValidationProblemDetails), StatusCodes.Status400BadRequest, "application/problem+json")]
[ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status401Unauthorized, "application/json")]
[ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status403Forbidden, "application/json")]
[ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound, "application/json")]
public class CategoriesController(ICategoryService categories) : ControllerBase
{
    [HttpPost]
    [Authorize]
    [ProducesResponseType(typeof(CategoryDto), StatusCodes.Status201Created)]
    public async Task<ActionResult<CategoryDto>> Create(int restaurantId, CategoryRequest request)
    {
        var created = await categories.CreateAsync(restaurantId, request, User.GetActor());
        return CreatedAtAction(nameof(RestaurantsController.GetMenu), "Restaurants", new { restaurantId }, created);
    }

    [HttpPut("{categoryId:int}")]
    [Authorize]
    [ProducesResponseType(typeof(CategoryDto), StatusCodes.Status200OK)]
    public async Task<ActionResult<CategoryDto>> Update(int restaurantId, int categoryId, CategoryRequest request) =>
        await categories.UpdateAsync(restaurantId, categoryId, request, User.GetActor());

    [HttpDelete("{categoryId:int}")]
    [Authorize]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<IActionResult> Delete(int restaurantId, int categoryId)
    {
        await categories.DeleteAsync(restaurantId, categoryId, User.GetActor());
        return NoContent();
    }
}
