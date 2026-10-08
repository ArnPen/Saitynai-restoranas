using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RestaurantApi.DTOs;
using RestaurantApi.Services;

namespace RestaurantApi.Controllers;

[ApiController]
[Route("api")]
public class CategoriesController(ICategoryService categories) : ControllerBase
{
    [HttpGet("restaurants/{restaurantId:int}/categories")]
    [AllowAnonymous]
    public async Task<ActionResult<List<CategoryDto>>> GetByRestaurant(int restaurantId) =>
        await categories.GetByRestaurantAsync(restaurantId, User.TryGetActor());

    /// <summary>Hierarchical view: all categories of a restaurant with their foods.</summary>
    [HttpGet("restaurants/{restaurantId:int}/menu")]
    [AllowAnonymous]
    public async Task<ActionResult<List<MenuCategoryDto>>> GetMenu(int restaurantId) =>
        await categories.GetMenuAsync(restaurantId, User.TryGetActor());

    [HttpPost("restaurants/{restaurantId:int}/categories")]
    [Authorize]
    public async Task<ActionResult<CategoryDto>> Create(int restaurantId, CategoryRequest request)
    {
        var created = await categories.CreateAsync(restaurantId, request, User.GetActor());
        return CreatedAtAction(nameof(Get), new { id = created.Id }, created);
    }

    [HttpGet("categories/{id:int}")]
    [AllowAnonymous]
    public async Task<ActionResult<CategoryDto>> Get(int id) => await categories.GetAsync(id, User.TryGetActor());

    [HttpPut("categories/{id:int}")]
    [Authorize]
    public async Task<ActionResult<CategoryDto>> Update(int id, CategoryRequest request) =>
        await categories.UpdateAsync(id, request, User.GetActor());

    [HttpDelete("categories/{id:int}")]
    [Authorize]
    public async Task<IActionResult> Delete(int id)
    {
        await categories.DeleteAsync(id, User.GetActor());
        return NoContent();
    }
}
